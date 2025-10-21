using UnityEngine;
using Unity.Collections;
using Unity.Jobs;
using Unity.Burst;
using Unity.Mathematics;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace AgroVR
{
    /// <summary>
    /// AgroVR 2.0 - GPU-Accelerated Crop Growth Manager
    /// Parallel Architecture: Compute shader for massive parallelism
    /// Computer Graphics: Real-time procedural plant rendering
    /// SDG Alignment: Food security (SDG 2), Climate action (SDG 13)
    /// </summary>
    public class GPUCropGrowthManager : MonoBehaviour
    {
        [Header("Compute Shader")]
        public ComputeShader cropGrowthCompute;
        
        [Header("Crop Configuration")]
        public int numberOfCrops = 1000;
        public GameObject cropPrefab;
        public float fieldWidth = 50f;
        public float fieldDepth = 50f;
        
        [Header("Environmental Parameters")]
        [Range(0f, 1f)] public float globalSunlight = 0.8f;
        [Range(0f, 40f)] public float globalTemperature = 25f;
        [Range(0f, 1f)] public float globalRainfall = 0.1f;
        [Range(0f, 24f)] public float timeOfDay = 12f;
        public float timeScale = 1f;
        
        [Header("Growth Parameters")]
        [Range(15f, 30f)] public float optimalTempMin = 18f;
        [Range(20f, 35f)] public float optimalTempMax = 28f;
        [Range(0f, 1f)] public float optimalWaterLevel = 0.6f;
        public float growthRate = 0.1f;
        public float waterConsumptionRate = 0.05f;
        public float nutrientConsumptionRate = 0.02f;
        
        [Header("Visualization")]
        public bool showDebugInfo = true;
        public Material[] growthStageMaterials = new Material[6];
        
        [Header("SDG Metrics")]
        public float totalYield = 0f;
        public float waterEfficiency = 0f;
        public float averageHealth = 0f;
        
        // GPU Buffers
        private ComputeBuffer cropBuffer;
        private ComputeBuffer sdgMetricsBuffer;
        private CropData[] cropDataArray;
        private float[] sdgMetrics;
        
        // Kernel IDs
        private int updateGrowthKernel;
        private int calculateYieldKernel;
        
        // Visual instances
        private List<GameObject> cropInstances = new List<GameObject>();
        
        // Crop data structure (matches compute shader - 68 bytes total)
        [StructLayout(LayoutKind.Explicit, Size = 68)]
        struct CropData
        {
            [FieldOffset(0)] public Vector3 position;           // 12 bytes
            [FieldOffset(12)] public float growthStage;         // 4 bytes
            [FieldOffset(16)] public float health;              // 4 bytes
            [FieldOffset(20)] public float waterLevel;          // 4 bytes
            [FieldOffset(24)] public float nutrientLevel;       // 4 bytes
            [FieldOffset(28)] public float sunlightReceived;    // 4 bytes
            [FieldOffset(32)] public float temperature;         // 4 bytes
            [FieldOffset(36)] public float yield;               // 4 bytes
            [FieldOffset(40)] public Vector3 growthDirection;   // 12 bytes
            [FieldOffset(52)] public float age;                 // 4 bytes
            // Padding to 68 bytes is automatic with Size = 68
        }
        
        void Start()
        {
            InitializeComputeShader();
            InitializeCrops();
            CreateVisualInstances();
        }
        
        void InitializeComputeShader()
        {
            if (cropGrowthCompute == null)
            {
                Debug.LogError("Crop Growth Compute Shader not assigned!");
                return;
            }
            
            // Get kernel IDs
            updateGrowthKernel = cropGrowthCompute.FindKernel("UpdateCropGrowth");
            calculateYieldKernel = cropGrowthCompute.FindKernel("CalculateYield");
            
            // Create buffers - 68 bytes to match compute shader struct
            int stride = 68; // Explicit size matching GPU struct
            cropBuffer = new ComputeBuffer(numberOfCrops, stride);
            sdgMetricsBuffer = new ComputeBuffer(3, sizeof(float));
            
            cropDataArray = new CropData[numberOfCrops];
            sdgMetrics = new float[3];
        }
        
        void InitializeCrops()
        {
            // Initialize crop data with random positions
            for (int i = 0; i < numberOfCrops; i++)
            {
                float x = UnityEngine.Random.Range(-fieldWidth / 2, fieldWidth / 2);
                float z = UnityEngine.Random.Range(-fieldDepth / 2, fieldDepth / 2);
                
                cropDataArray[i] = new CropData
                {
                    position = new Vector3(x, 0, z),
                    growthStage = 0f,
                    health = 1f,
                    waterLevel = 0.5f,
                    nutrientLevel = 0.8f,
                    sunlightReceived = 0f,
                    temperature = globalTemperature,
                    yield = 0f,
                    growthDirection = Vector3.up,
                    age = 0f
                };
            }
            
            // Upload to GPU
            cropBuffer.SetData(cropDataArray);
        }
        
        void CreateVisualInstances()
        {
            if (cropPrefab == null) return;
            
            // Create visual instances for crops
            for (int i = 0; i < Mathf.Min(numberOfCrops, 1000); i++) // Limit visual instances
            {
                Vector3 pos = cropDataArray[i].position;
                GameObject instance = Instantiate(cropPrefab, pos, Quaternion.identity, transform);
                instance.name = $"Crop_{i}";
                cropInstances.Add(instance);
            }
        }
        
        void Update()
        {
            if (cropGrowthCompute == null || cropBuffer == null) return;
            
            // Update time of day
            timeOfDay += Time.deltaTime * timeScale / 3600f * 24f;
            if (timeOfDay >= 24f) timeOfDay = 0f;
            
            // Run GPU simulation
            UpdateGrowthOnGPU();
            
            // Update visuals
            UpdateVisualRepresentation();
            
            // Calculate SDG metrics periodically
            if (Time.frameCount % 60 == 0)
            {
                CalculateSDGMetrics();
            }
        }
        
        void UpdateGrowthOnGPU()
        {
            // Set parameters
            cropGrowthCompute.SetBuffer(updateGrowthKernel, "crops", cropBuffer);
            cropGrowthCompute.SetInt("cropCount", numberOfCrops);
            cropGrowthCompute.SetFloat("deltaTime", Time.deltaTime * timeScale);
            cropGrowthCompute.SetFloat("globalSunlight", globalSunlight);
            cropGrowthCompute.SetFloat("globalTemperature", globalTemperature);
            cropGrowthCompute.SetFloat("globalRainfall", globalRainfall);
            cropGrowthCompute.SetFloat("timeOfDay", timeOfDay);
            
            cropGrowthCompute.SetFloat("optimalTemperatureMin", optimalTempMin);
            cropGrowthCompute.SetFloat("optimalTemperatureMax", optimalTempMax);
            cropGrowthCompute.SetFloat("optimalWaterLevel", optimalWaterLevel);
            cropGrowthCompute.SetFloat("growthRate", growthRate);
            cropGrowthCompute.SetFloat("waterConsumptionRate", waterConsumptionRate);
            cropGrowthCompute.SetFloat("nutrientConsumptionRate", nutrientConsumptionRate);
            
            // Dispatch compute shader (parallel across GPU cores)
            int threadGroups = Mathf.CeilToInt(numberOfCrops / 128f);
            cropGrowthCompute.Dispatch(updateGrowthKernel, threadGroups, 1, 1);
        }
        
        void UpdateVisualRepresentation()
        {
            // Read back data from GPU (only for visible crops)
            cropBuffer.GetData(cropDataArray);
            
            for (int i = 0; i < cropInstances.Count; i++)
            {
                if (cropInstances[i] == null) continue;
                
                CropData crop = cropDataArray[i];
                
                // Update scale based on growth stage
                float scale = Mathf.Lerp(0.1f, 1.5f, crop.growthStage / 5f);
                cropInstances[i].transform.localScale = Vector3.one * scale;
                
                // Update color based on health
                Renderer renderer = cropInstances[i].GetComponent<Renderer>();
                if (renderer != null)
                {
                    Color healthColor = Color.Lerp(Color.red, Color.green, crop.health);
                    renderer.material.color = healthColor;
                    
                    // Use different materials for growth stages
                    int stageIndex = Mathf.Clamp((int)crop.growthStage, 0, 5);
                    if (growthStageMaterials.Length > stageIndex && growthStageMaterials[stageIndex] != null)
                    {
                        renderer.material = growthStageMaterials[stageIndex];
                    }
                }
                
                // Rotate slightly based on growth direction
                cropInstances[i].transform.rotation = Quaternion.LookRotation(crop.growthDirection);
            }
        }
        
        void CalculateSDGMetrics()
        {
            // Reset metrics
            sdgMetrics[0] = 0f;
            sdgMetrics[1] = 0f;
            sdgMetrics[2] = 0f;
            
            sdgMetricsBuffer.SetData(sdgMetrics);
            
            // Calculate yield on GPU
            cropGrowthCompute.SetBuffer(calculateYieldKernel, "crops", cropBuffer);
            cropGrowthCompute.SetBuffer(calculateYieldKernel, "sdgMetrics", sdgMetricsBuffer);
            cropGrowthCompute.SetInt("cropCount", numberOfCrops);
            
            int threadGroups = Mathf.CeilToInt(numberOfCrops / 128f);
            cropGrowthCompute.Dispatch(calculateYieldKernel, threadGroups, 1, 1);
            
            // Read back metrics
            sdgMetricsBuffer.GetData(sdgMetrics);
            
            waterEfficiency = sdgMetrics[0] / numberOfCrops;
            totalYield = sdgMetrics[1];
            averageHealth = sdgMetrics[2] / numberOfCrops;
        }
        
        void OnGUI()
        {
            if (!showDebugInfo) return;
            
            GUI.Box(new Rect(10, 10, 300, 250), "AgroVR 2.0 - GPU Crop Simulation");
            
            int y = 40;
            GUI.Label(new Rect(20, y, 280, 20), $"Crops: {numberOfCrops} (GPU Parallel)"); y += 25;
            GUI.Label(new Rect(20, y, 280, 20), $"Time of Day: {timeOfDay:F1}h"); y += 25;
            GUI.Label(new Rect(20, y, 280, 20), $"Temperature: {globalTemperature:F1}°C"); y += 25;
            GUI.Label(new Rect(20, y, 280, 20), $"Rainfall: {globalRainfall:F2}"); y += 25;
            GUI.Label(new Rect(20, y, 280, 20), $"Sunlight: {globalSunlight:F2}"); y += 25;
            
            y += 10;
            GUI.Label(new Rect(20, y, 280, 20), "=== SDG Metrics ==="); y += 25;
            GUI.Label(new Rect(20, y, 280, 20), $"Total Yield: {totalYield:F1} kg"); y += 25;
            GUI.Label(new Rect(20, y, 280, 20), $"Water Efficiency: {waterEfficiency:F2}"); y += 25;
            GUI.Label(new Rect(20, y, 280, 20), $"Avg Health: {averageHealth:F2}"); y += 25;
        }
        
        void OnDestroy()
        {
            // Clean up GPU buffers
            cropBuffer?.Release();
            sdgMetricsBuffer?.Release();
        }
        
        // Public API for VR interactions
        public void AddWater(float amount)
        {
            globalRainfall = Mathf.Clamp01(globalRainfall + amount);
        }
        
        public void AddFertilizer(Vector3 position, float radius, float amount)
        {
            // Could update specific crops near position
            // For now, just increase global nutrients
            nutrientConsumptionRate = Mathf.Max(0, nutrientConsumptionRate - amount * 0.01f);
        }
        
        public void SetWeather(float sunlight, float temp, float rain)
        {
            globalSunlight = Mathf.Clamp01(sunlight);
            globalTemperature = Mathf.Clamp(temp, 0f, 45f);
            globalRainfall = Mathf.Clamp01(rain);
        }
    }
}
