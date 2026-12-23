using UnityEngine;
using EchoesBelow.Core;

namespace EchoesBelow.Data
{
    [CreateAssetMenu(fileName = "GraphicsPreset", menuName = "Echoes Below/Graphics Quality Preset")]
    public class GraphicsQualityPreset : ScriptableObject
    {
        public GraphicsTier tier = GraphicsTier.High;
        public float shadowDistance = 52f;
        public float fogDensity = 0.028f;
        public float lodBias = 1.4f;
        public bool enableVolumetricShafts = true;
        public bool enablePostProcessing = true;
        public int maxUnderwaterParticles = 400;
    }
}
