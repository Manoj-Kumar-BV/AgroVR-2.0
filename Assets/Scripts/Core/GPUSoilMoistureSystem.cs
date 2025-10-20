using UnityEngine;
using Unity.Collections;
using Unity.Jobs;
using Unity.Burst;
using Unity.Mathematics;

namespace AgroVR
{
    /// <summary>
    /// AgroVR 2.0 - GPU Soil Moisture System
    /// Parallel Architecture: Grid-based parallel diffusion on GPU
    /// Computer Graphics: Real-time moisture heatmap visualization
    /// SDG Alignment: Water conservation (SDG 6)
    /// </summary>
    public class GPUSoilMoistureSystem : MonoBehaviour
    {
        [Header("Compute Shader")]
        public ComputeShader soilMoistureCompute;
        
        [Header("Grid Configuration")]
        public int gridWidth = 128;
        public int gridHeight = 128;
        public float cellSize = 0.5f;
        
        [Header("Soil Parameters")]
        [Range(0f, 1f)] public float evaporationRate = 0.02f;
        [Range(0f, 1f)] public float diffusionRate = 0.1f;
        public float soilPermeability = 0.5f;
        
        [Header("Visualization")]
        public Material heatmapMaterial;
        public Texture2D moistureTexture;
        public bool showMoistureMap = true;
        
        // GPU Buffers
        private ComputeBuffer soilGridBuffer;
        private ComputeBuffer soilGridTempBuffer;
        private SoilCell[] soilCells;
        
        // Kernel IDs
        private int updateMoistureKernel;
        private int diffuseMoistureKernel;
        
        // Visualization
        private Renderer groundRenderer;
        
        // Soil cell structure (matches compute shader)
        struct SoilCell
        {
            public float moisture;
            public float nutrients;
            public float temperature;
            public float permeability;
            public Vector3 position;
        }
        
        void Start()
        {
            InitializeComputeShader();
            InitializeSoilGrid();
            CreateVisualization();
        }
        
        void InitializeComputeShader()
        {
            if (soilMoistureCompute == null)
            {
                Debug.LogError("Soil Moisture Compute Shader not assigned!");
                return;
            }
            
            // Get kernel IDs
            updateMoistureKernel = soilMoistureCompute.FindKernel("UpdateSoilMoisture");
            diffuseMoistureKernel = soilMoistureCompute.FindKernel("DiffuseMoisture");
            
            // Create buffers
            int totalCells = gridWidth * gridHeight;
            int stride = sizeof(float) * 8; // SoilCell size
            soilGridBuffer = new ComputeBuffer(totalCells, stride);
            soilGridTempBuffer = new ComputeBuffer(totalCells, stride);
            
            soilCells = new SoilCell[totalCells];
        }
        
        void InitializeSoilGrid()
        {
            // Initialize soil cells
            for (int y = 0; y < gridHeight; y++)
            {
                for (int x = 0; x < gridWidth; x++)
                {
                    int index = y * gridWidth + x;
                    
                    float worldX = (x - gridWidth / 2f) * cellSize;
                    float worldZ = (y - gridHeight / 2f) * cellSize;
                    
                    soilCells[index] = new SoilCell
                    {
                        moisture = 0.5f,
                        nutrients = 0.7f,
                        temperature = 20f,
                        permeability = soilPermeability,
                        position = new Vector3(worldX, 0, worldZ)
                    };
                }
            }
            
            // Upload to GPU
            soilGridBuffer.SetData(soilCells);
            soilGridTempBuffer.SetData(soilCells);
        }
        
        void CreateVisualization()
        {
            // Create texture for heatmap
            moistureTexture = new Texture2D(gridWidth, gridHeight, TextureFormat.RGB24, false);
            moistureTexture.filterMode = FilterMode.Bilinear;
            
            // Create ground plane for visualization
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.transform.parent = transform;
            ground.transform.localPosition = Vector3.zero;
            ground.transform.localScale = new Vector3(gridWidth * cellSize / 10f, 1, gridHeight * cellSize / 10f);
            ground.name = "SoilMoistureVisualization";
            
            groundRenderer = ground.GetComponent<Renderer>();
            if (heatmapMaterial != null)
            {
                groundRenderer.material = heatmapMaterial;
            }
            groundRenderer.material.mainTexture = moistureTexture;
        }
        
        void Update()
        {
            if (soilMoistureCompute == null || soilGridBuffer == null) return;
            
            // Update soil moisture on GPU
            UpdateMoistureOnGPU();
            
            // Apply diffusion
            DiffuseMoistureOnGPU();
            
            // Update visualization
            if (showMoistureMap && Time.frameCount % 5 == 0)
            {
                UpdateMoistureVisualization();
            }
        }
        
        void UpdateMoistureOnGPU()
        {
            // Get rainfall from crop manager if available
            GPUCropGrowthManager cropManager = FindObjectOfType<GPUCropGrowthManager>();
            float rainfall = cropManager != null ? cropManager.globalRainfall : 0f;
            
            // Set parameters
            soilMoistureCompute.SetBuffer(updateMoistureKernel, "soilGrid", soilGridBuffer);
            soilMoistureCompute.SetInt("gridWidth", gridWidth);
            soilMoistureCompute.SetInt("gridHeight", gridHeight);
            soilMoistureCompute.SetFloat("deltaTime", Time.deltaTime);
            soilMoistureCompute.SetFloat("evaporationRate", evaporationRate);
            soilMoistureCompute.SetFloat("rainfallAmount", rainfall);
            
            // Dispatch (parallel across GPU)
            int threadGroupsX = Mathf.CeilToInt(gridWidth / 16f);
            int threadGroupsY = Mathf.CeilToInt(gridHeight / 16f);
            soilMoistureCompute.Dispatch(updateMoistureKernel, threadGroupsX, threadGroupsY, 1);
        }
        
        void DiffuseMoistureOnGPU()
        {
            // Set parameters
            soilMoistureCompute.SetBuffer(diffuseMoistureKernel, "soilGrid", soilGridBuffer);
            soilMoistureCompute.SetBuffer(diffuseMoistureKernel, "soilGridTemp", soilGridTempBuffer);
            soilMoistureCompute.SetInt("gridWidth", gridWidth);
            soilMoistureCompute.SetInt("gridHeight", gridHeight);
            soilMoistureCompute.SetFloat("deltaTime", Time.deltaTime);
            soilMoistureCompute.SetFloat("diffusionRate", diffusionRate);
            
            // Dispatch
            int threadGroupsX = Mathf.CeilToInt(gridWidth / 16f);
            int threadGroupsY = Mathf.CeilToInt(gridHeight / 16f);
            soilMoistureCompute.Dispatch(diffuseMoistureKernel, threadGroupsX, threadGroupsY, 1);
            
            // Swap buffers (double buffering for diffusion)
            var temp = soilGridBuffer;
            soilGridBuffer = soilGridTempBuffer;
            soilGridTempBuffer = temp;
        }
        
        void UpdateMoistureVisualization()
        {
            // Read back data from GPU
            soilGridBuffer.GetData(soilCells);
            
            // Update texture colors (heatmap)
            Color[] pixels = new Color[gridWidth * gridHeight];
            for (int i = 0; i < soilCells.Length; i++)
            {
                float moisture = soilCells[i].moisture;
                
                // Color gradient: Brown (dry) -> Green (moist) -> Blue (wet)
                Color color;
                if (moisture < 0.3f)
                {
                    color = Color.Lerp(new Color(0.6f, 0.4f, 0.2f), Color.yellow, moisture / 0.3f);
                }
                else if (moisture < 0.7f)
                {
                    color = Color.Lerp(Color.yellow, Color.green, (moisture - 0.3f) / 0.4f);
                }
                else
                {
                    color = Color.Lerp(Color.green, Color.blue, (moisture - 0.7f) / 0.3f);
                }
                
                pixels[i] = color;
            }
            
            moistureTexture.SetPixels(pixels);
            moistureTexture.Apply();
        }
        
        public void AddWaterAtPosition(Vector3 worldPosition, float radius, float amount)
        {
            // Convert world position to grid coordinates
            int gridX = Mathf.RoundToInt((worldPosition.x / cellSize) + gridWidth / 2f);
            int gridY = Mathf.RoundToInt((worldPosition.z / cellSize) + gridHeight / 2f);
            
            // Add water to nearby cells
            int radiusCells = Mathf.CeilToInt(radius / cellSize);
            
            soilGridBuffer.GetData(soilCells);
            
            for (int dy = -radiusCells; dy <= radiusCells; dy++)
            {
                for (int dx = -radiusCells; dx <= radiusCells; dx++)
                {
                    int x = gridX + dx;
                    int y = gridY + dy;
                    
                    if (x >= 0 && x < gridWidth && y >= 0 && y < gridHeight)
                    {
                        int index = y * gridWidth + x;
                        float distance = Mathf.Sqrt(dx * dx + dy * dy);
                        
                        if (distance <= radiusCells)
                        {
                            float falloff = 1f - (distance / radiusCells);
                            soilCells[index].moisture = Mathf.Clamp01(soilCells[index].moisture + amount * falloff);
                        }
                    }
                }
            }
            
            soilGridBuffer.SetData(soilCells);
        }
        
        public float GetMoistureAtPosition(Vector3 worldPosition)
        {
            int gridX = Mathf.RoundToInt((worldPosition.x / cellSize) + gridWidth / 2f);
            int gridY = Mathf.RoundToInt((worldPosition.z / cellSize) + gridHeight / 2f);
            
            if (gridX >= 0 && gridX < gridWidth && gridY >= 0 && gridY < gridHeight)
            {
                int index = gridY * gridWidth + gridX;
                return soilCells[index].moisture;
            }
            
            return 0f;
        }
        
        void OnDestroy()
        {
            soilGridBuffer?.Release();
            soilGridTempBuffer?.Release();
        }
    }
}
