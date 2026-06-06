using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

namespace KWS
{
    internal class BuoyancyPass : WaterPass
    {
        internal override string PassName => "Water.BuoyancyPass";

        ComputeShader _computeShader;

        private CommandBuffer _cmd;

        public static ComputeBuffer Buffer;
        public static AsyncTextureSynchronizer<SurfaceData> AsyncTextureSynchronizer = new AsyncTextureSynchronizer<SurfaceData>();

        static List<WaterSurfaceRequest> _newRequests = new List<WaterSurfaceRequest>();
        static List<WaterSurfaceRequest> _asyncLateRequests = new List<WaterSurfaceRequest>();
        static NativeArray<SurfaceData> _surfaceData;

        public override void Release()
        {
            Buffer?.Release();
            Buffer = null;

            AsyncTextureSynchronizer.ReleaseATSResources();
            AsyncTextureSynchronizer.DataUpdated = DataUpdated;

            if (_surfaceData.IsCreated) _surfaceData.Dispose();

            _asyncLateRequests.Clear();
            _newRequests.Clear();

            KW_Extensions.SafeDestroy(_computeShader);
            _computeShader = null;

            this.WaterLog(string.Empty, KW_Extensions.WaterLogMessageType.Release);
        }

        public override void ExecutePerFrame(HashSet<Camera> cameras, CustomFixedUpdates fixedUpdates)
        {
            UpdateBuoyancy();
        }
        public override void ExecuteBeforeCameraRendering(Camera cam)
        {
            //UpdateBuoyancy();

        }

        private void UpdateBuoyancy()
        {
#if UNITY_EDITOR
            if (KWS_CoreUtils.IsFrameDebuggerEnabled()) return;
#endif

            if (!Application.isPlaying) return;


            if (_cmd == null) _cmd = new CommandBuffer() { name = PassName };
            _cmd.Clear();

            ExecuteInstance(_cmd, WaterSharedResources.GlobalWaterSystem);
            Graphics.ExecuteCommandBuffer(_cmd);

        }

        void ExecuteInstance(CommandBuffer cmd, WaterSystem waterInstance)
        {
            if (_computeShader == null) _computeShader = KWS_CoreUtils.LoadComputeShader("Common/CommandPass/KWS_BuoyancyPass_HeightReaback");
            if (_computeShader == null)
            {
                Debug.LogError("Can't initialite water buoyancy compute shader");
                return;
            }

            if (_newRequests.Count == 0) return;
            if (AsyncTextureSynchronizer.IsBusy()) return;

            var length = 0;
            foreach (var request in _newRequests)
            {
                length += request.Result.Count;
            }

            _surfaceData = KWS_CoreUtils.GetOrUpdateNativeArray(ref _surfaceData, length, Allocator.Persistent);

            var nativeArrayIdx = 0;
            foreach (var request in _newRequests)
            {
                var count = request.Result.Count;
                for (int idx = 0; idx < count; idx++)
                {
                    _surfaceData[nativeArrayIdx] = request.Result[idx];
                    nativeArrayIdx++;
                }
                _asyncLateRequests.Add(request);
            }
            _newRequests.Clear();


            Buffer = KWS_CoreUtils.GetOrUpdateBuffer<SurfaceData>(ref Buffer, _surfaceData.Length);
            cmd.SetBufferData(Buffer, _surfaceData);

            cmd.SetComputeFloatParam(_computeShader, KWS_ShaderConstants.ConstantWaterParams.KWS_WavesCascades, waterInstance.Settings.CurrentFftWavesCascades);
            cmd.SetComputeFloatParam(_computeShader, KWS_ShaderConstants.ConstantWaterParams.KWS_WavesAreaScale, waterInstance.Settings.CurrentWavesAreaScale);
            cmd.SetComputeFloatParam(_computeShader, KWS_ShaderConstants.ConstantWaterParams.KW_WaterFarDistance, waterInstance.Settings.OceanDetailingFarDistance);
            cmd.SetComputeTextureParam(_computeShader, 0, KWS_ShaderConstants.FFT.KWS_FftWavesDisplace, WaterSharedResources.GetFftWavesDisplacementTexture(waterInstance));
            cmd.SetComputeTextureParam(_computeShader, 0, KWS_ShaderConstants.FFT.KWS_FftWavesNormal, WaterSharedResources.GetFftWavesNormalTexture(waterInstance));

            if (WaterSharedResources.IsAnyWaterUseDynamicWaves)
            {
                //cmd.SetComputeTextureParam(_computeShader, 0, KWS_ShaderConstants.DynamicWaves.KWS_DynamicWaves, WaterSharedResources.DynamicWavesRT);
                //cmd.SetComputeTextureParam(_computeShader, 0, KWS_ShaderConstants.DynamicWaves.KWS_DynamicWavesNormals, WaterSharedResources.DynamicWavesNormalsRT);
                //cmd.SetComputeTextureParam(_computeShader, 0, KWS_ShaderConstants.DynamicWaves.KWS_DynamicWavesAdditionalDataRT, WaterSharedResources.DynamicWavesAdditionalDataRT);
            }

            cmd.SetComputeBufferParam(_computeShader, 0, "SurfaceDataBuffer", Buffer);
            cmd.SetComputeIntParam(_computeShader, "KWS_SurfaceDataBufferCount", length);
            cmd.DispatchCompute(_computeShader, 0, Mathf.CeilToInt(length / 64f), 1, 1);

            AsyncTextureSynchronizer.EnqueueRequest(cmd, Buffer);
            
        }

        private void DataUpdated()
        {
            var bufferResult = AsyncTextureSynchronizer.CurrentBuffer();

            var nativeArrayIdx = 0;
            foreach (var request in _asyncLateRequests)
            {
                var count = request.Result.Count;
                for (int idx = 0; idx < count; idx++)
                {
                   
                    var result     =  bufferResult[nativeArrayIdx];
                    var waterLevel = WaterSystem.FindWaterLevelAtLocation(result.position);
                    var pos        = result.position;
                    pos.y                          += waterLevel;
                    result.position                =  pos;

                    request.Result[idx] = result;
                    nativeArrayIdx++;
                }

            }
            _asyncLateRequests.Clear();
        }

        public static bool TryGetWaterSurfaceData(WaterSurfaceRequest surfaceRequest)
        {
            if (surfaceRequest.Result.Count == 0)
            {
                Debug.LogError("You must use WaterSurfaceRequest.SetPositions before using TryGetWaterSurfaceData");
            }

            if (!_newRequests.Contains(surfaceRequest))
            {
                _newRequests.Add(surfaceRequest);
            }

            return true;
        }


    }

  

    public struct WaterSurfaceData
    {
        public bool    IsActualDataReady;
        public Vector3 Position;
        public Vector3 Normal;
    }

    public struct SurfaceData
    {
        public Vector3 position;
        public float velocityX;

        public Vector3 normal;
        public float velocityZ;
    };

    public class WaterSurfaceRequest
    {
        public List<SurfaceData> Result = new List<SurfaceData>();

        public void SetNewPositions(List<Vector3> positions)
        {
            if (positions.Count != Result.Count)
            {
                Result.Clear();
                for (int i = 0; i < positions.Count; i++)
                {
                    var data = new SurfaceData();
                    data.position = positions[i];
                    Result.Add(data);
                }
            }
            else
            {
                for (int i = 0; i < positions.Count; i++)
                {
                    var data = Result[i];
                    data.position.x = positions[i].x;
                    data.position.z = positions[i].z;
                    Result[i] = data;
                }
            }

        }

    }
}