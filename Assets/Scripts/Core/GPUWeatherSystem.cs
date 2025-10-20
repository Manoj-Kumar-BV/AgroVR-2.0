using UnityEngine;

namespace AgroVR
{
    /// <summary>
    /// AgroVR 2.0 - GPU Weather Simulation System
    /// Parallel Architecture: Massively parallel particle updates on GPU
    /// Computer Graphics: Real-time weather effects (rain, clouds)
    /// SDG Alignment: Climate simulation (SDG 13)
    /// </summary>
    public class GPUWeatherSystem : MonoBehaviour
    {
        [Header("Compute Shader")]
        public ComputeShader weatherParticleCompute;
        
        [Header("Weather Configuration")]
        public int numberOfParticles = 10000;
        [Range(0f, 1f)] public float weatherIntensity = 0.5f;
        public WeatherType currentWeather = WeatherType.Clear;
        
        [Header("Particle Rendering")]
        public Material rainParticleMaterial;
        public Mesh particleMesh;
        
        [Header("Environment")]
        public Vector3 emitterPosition = new Vector3(0, 20, 0);
        public Vector3 emitterSize = new Vector3(50, 5, 50);
        public Vector3 windVelocity = new Vector3(1, 0, 0);
        public Vector3 gravity = new Vector3(0, -9.8f, 0);
        
        // GPU Buffers
        private ComputeBuffer particleBuffer;
        private ComputeBuffer argsBuffer;
        private WeatherParticle[] particleArray;
        
        // Kernel IDs
        private int initKernel;
        private int updateRainKernel;
        private int updateCloudKernel;
        
        // Rendering
        private uint[] args = new uint[5] { 0, 0, 0, 0, 0 };
        private Bounds bounds;
        
        public enum WeatherType
        {
            Clear,
            LightRain,
            HeavyRain,
            Cloudy
        }
        
        struct WeatherParticle
        {
            public Vector3 position;
            public Vector3 velocity;
            public float life;
            public float size;
            public Vector4 color;
            public int type;
        }
        
        void Start()
        {
            InitializeComputeShader();
            InitializeParticles();
            SetupRendering();
        }
        
        void InitializeComputeShader()
        {
            if (weatherParticleCompute == null)
            {
                Debug.LogWarning("Weather Particle Compute Shader not assigned!");
                return;
            }
            
            // Get kernel IDs
            initKernel = weatherParticleCompute.FindKernel("InitializeParticles");
            updateRainKernel = weatherParticleCompute.FindKernel("UpdateRainParticles");
            updateCloudKernel = weatherParticleCompute.FindKernel("UpdateCloudParticles");
            
            // Create buffer
            int stride = sizeof(float) * 11 + sizeof(int);
            particleBuffer = new ComputeBuffer(numberOfParticles, stride);
            
            particleArray = new WeatherParticle[numberOfParticles];
        }
        
        void InitializeParticles()
        {
            // Set parameters
            weatherParticleCompute.SetBuffer(initKernel, "particles", particleBuffer);
            weatherParticleCompute.SetInt("particleCount", numberOfParticles);
            weatherParticleCompute.SetVector("emitterPosition", emitterPosition);
            weatherParticleCompute.SetVector("emitterSize", emitterSize);
            
            // Dispatch
            int threadGroups = Mathf.CeilToInt(numberOfParticles / 256f);
            weatherParticleCompute.Dispatch(initKernel, threadGroups, 1, 1);
        }
        
        void SetupRendering()
        {
            if (particleMesh == null)
            {
                // Create simple quad mesh for particles
                particleMesh = CreateQuadMesh();
            }
            
            // Setup args buffer for instanced rendering
            argsBuffer = new ComputeBuffer(1, args.Length * sizeof(uint), ComputeBufferType.IndirectArguments);
            
            if (particleMesh != null)
            {
                args[0] = particleMesh.GetIndexCount(0);
                args[1] = (uint)numberOfParticles;
                args[2] = particleMesh.GetIndexStart(0);
                args[3] = particleMesh.GetBaseVertex(0);
            }
            
            argsBuffer.SetData(args);
            
            // Set bounds for culling
            bounds = new Bounds(emitterPosition, emitterSize * 2);
        }
        
        void Update()
        {
            if (weatherParticleCompute == null || particleBuffer == null) return;
            
            UpdateWeatherOnGPU();
            RenderParticles();
            
            // Update crop manager with rainfall
            UpdateEnvironment();
        }
        
        void UpdateWeatherOnGPU()
        {
            int kernel = currentWeather == WeatherType.Cloudy ? updateCloudKernel : updateRainKernel;
            
            // Adjust intensity based on weather type
            float intensity = 0f;
            switch (currentWeather)
            {
                case WeatherType.LightRain:
                    intensity = 0.3f;
                    break;
                case WeatherType.HeavyRain:
                    intensity = 1.0f;
                    break;
                case WeatherType.Cloudy:
                    intensity = 0.5f;
                    break;
            }
            
            // Set parameters
            weatherParticleCompute.SetBuffer(kernel, "particles", particleBuffer);
            weatherParticleCompute.SetInt("particleCount", numberOfParticles);
            weatherParticleCompute.SetFloat("deltaTime", Time.deltaTime);
            weatherParticleCompute.SetVector("windVelocity", windVelocity);
            weatherParticleCompute.SetVector("gravity", gravity);
            weatherParticleCompute.SetVector("emitterPosition", emitterPosition);
            weatherParticleCompute.SetVector("emitterSize", emitterSize);
            weatherParticleCompute.SetFloat("weatherIntensity", intensity * weatherIntensity);
            
            // Dispatch
            int threadGroups = Mathf.CeilToInt(numberOfParticles / 256f);
            weatherParticleCompute.Dispatch(kernel, threadGroups, 1, 1);
        }
        
        void RenderParticles()
        {
            if (rainParticleMaterial == null || particleMesh == null) return;
            
            // Set buffer for material
            rainParticleMaterial.SetBuffer("particles", particleBuffer);
            
            // Draw instanced (GPU renders all particles in parallel)
            Graphics.DrawMeshInstancedIndirect(
                particleMesh,
                0,
                rainParticleMaterial,
                bounds,
                argsBuffer,
                castShadows: UnityEngine.Rendering.ShadowCastingMode.Off
            );
        }
        
        void UpdateEnvironment()
        {
            GPUCropGrowthManager cropManager = FindObjectOfType<GPUCropGrowthManager>();
            if (cropManager != null)
            {
                float rainfall = 0f;
                
                switch (currentWeather)
                {
                    case WeatherType.LightRain:
                        rainfall = 0.1f;
                        break;
                    case WeatherType.HeavyRain:
                        rainfall = 0.3f;
                        break;
                }
                
                cropManager.globalRainfall = rainfall * weatherIntensity;
            }
        }
        
        public void SetWeather(WeatherType weather, float intensity = 0.5f)
        {
            currentWeather = weather;
            weatherIntensity = Mathf.Clamp01(intensity);
        }
        
        Mesh CreateQuadMesh()
        {
            Mesh mesh = new Mesh();
            
            Vector3[] vertices = new Vector3[4]
            {
                new Vector3(-0.05f, -0.1f, 0),
                new Vector3(0.05f, -0.1f, 0),
                new Vector3(-0.05f, 0.1f, 0),
                new Vector3(0.05f, 0.1f, 0)
            };
            
            int[] triangles = new int[6] { 0, 2, 1, 2, 3, 1 };
            Vector2[] uv = new Vector2[4]
            {
                new Vector2(0, 0),
                new Vector2(1, 0),
                new Vector2(0, 1),
                new Vector2(1, 1)
            };
            
            mesh.vertices = vertices;
            mesh.triangles = triangles;
            mesh.uv = uv;
            mesh.RecalculateNormals();
            
            return mesh;
        }
        
        void OnDestroy()
        {
            particleBuffer?.Release();
            argsBuffer?.Release();
        }
    }
}
