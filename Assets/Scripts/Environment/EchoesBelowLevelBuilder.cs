using UnityEngine;
using EchoesBelow.Core;
using EchoesBelow.Data;
using EchoesBelow.Gameplay;
using EchoesBelow.Player;

namespace EchoesBelow.Environment
{
    /// <summary>
    /// Builds the complete 9-zone Echoes Below vertical slice procedurally in either
    /// Editor mode (via EchoesBelowProjectSetup) or at runtime as a fallback so the
    /// scene is immediately navigable with lighting, fog, shafts, flora, and all objectives.
    /// </summary>
    public class EchoesBelowLevelBuilder : MonoBehaviour
    {
        [SerializeField] private bool buildOnStartIfEmpty = true;

        private Material seabedMat;
        private Material rockMat;
        private Material metalMat;
        private Material rustMat;
        private Material glassMat;
        private Material kelpMat;
        private Material bioMat;
        private Material beaconMat;
        private Material shaftMat;

        private void Start()
        {
            if (buildOnStartIfEmpty && transform.childCount == 0)
            {
                BuildVerticalSlice();
            }
        }

        public void BuildVerticalSlice()
        {
            InitMaterials();
            ConfigureAtmosphere();

            var root = new GameObject("VerticalSlice_World").transform;
            root.SetParent(transform, false);

            // 1. Ocean Floor & Canyon Cliffs
            CreateBlock("Seabed", root, new Vector3(0f, -14f, 38f), new Vector3(90f, 1f, 130f), seabedMat);
            CreateBlock("Cliff_Left", root, new Vector3(-28f, -4f, 32f), new Vector3(12f, 24f, 110f), rockMat);
            CreateBlock("Cliff_Right", root, new Vector3(28f, -4f, 32f), new Vector3(12f, 24f, 110f), rockMat);

            // 2. Volumetric Light Shafts (Zone 1 & 2)
            for (int i = 0; i < 6; i++)
            {
                var shaft = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                shaft.name = $"LightShaft_{i}";
                shaft.transform.SetParent(root, false);
                shaft.transform.position = new Vector3(Mathf.Sin(i * 1.9f) * 8f, -1f, i * 8f - 4f);
                shaft.transform.rotation = Quaternion.Euler(14f, 0f, -8f);
                shaft.transform.localScale = new Vector3(3.2f, 14f, 3.2f);
                var col = shaft.GetComponent<Collider>();
                if (col != null) DestroyImmediate(col);
                shaft.GetComponent<Renderer>().sharedMaterial = shaftMat;
            }

            // 3. Extraction Tether Beacon (Zone 1 & 9)
            var extractionObj = CreateBlock("Extraction_Beacon", root, new Vector3(0f, -10.5f, -4f), new Vector3(2.2f, 5f, 2.2f), beaconMat);
            extractionObj.AddComponent<ExtractionZone>();
            AddPointLight("Extraction_Light", extractionObj.transform, new Color(0.2f, 0.95f, 1f), 16f, 20f);
            AddOxygenRefill("Refill_Entry", root, new Vector3(3.5f, -11.5f, -2f));

            // 4. Deep Approach Tether Buoys & Distant Silhouette Event (Zone 2)
            for (int i = 1; i <= 3; i++)
            {
                var buoy = CreateSphere($"TetherBuoy_{i}", root, new Vector3(Mathf.Sin(i) * 2.5f, -10f + i * 0.3f, i * 7.5f), 0.7f, beaconMat);
                AddPointLight($"BuoyLight_{i}", buoy.transform, new Color(0.2f, 0.85f, 1f), 8f, 12f);
            }

            var leviathan = CreateBlock("Distant_Leviathan_Silhouette", root, new Vector3(-24f, -3f, 24f), new Vector3(16f, 3.2f, 4f), rockMat);
            var silTrigger = CreateTriggerVolume("Silhouette_Event_Trigger", root, new Vector3(0f, -9f, 12f), new Vector3(24f, 14f, 4f));
            silTrigger.AddComponent<DistantSilhouetteEvent>().Configure(leviathan.transform, new Vector3(52f, 3f, 0f), 5.2f);

            // 5. Kelp & Bioluminescent Flora
            for (int i = 0; i < 16; i++)
            {
                float x = (i % 2 == 0 ? -1f : 1f) * Random.Range(6f, 18f);
                float z = Random.Range(-4f, 30f);
                var kelp = CreateBlock($"Kelp_{i}", root, new Vector3(x, -11f, z), new Vector3(0.28f, Random.Range(4f, 8.5f), 0.28f), kelpMat);
                kelp.AddComponent<KelpSway>();
                if (i % 3 == 0)
                {
                    var flora = CreateSphere($"BioFlora_{i}", root, new Vector3(x * 0.85f, -12.6f, z + 1.2f), 0.65f, bioMat);
                    var light = AddPointLight($"BioLight_{i}", flora.transform, new Color(0.15f, 0.95f, 0.88f), 2.5f, 8f);
                    flora.AddComponent<BioluminescentPulse>();
                }
            }

            // 6. Research Station Exterior & Objective 01 (Zone 3)
            var stationPos = new Vector3(0f, -9.5f, 36f);
            CreateBlock("Station_Floor", root, stationPos + new Vector3(0f, -4f, 18f), new Vector3(28f, 1f, 52f), metalMat);
            CreateBlock("Station_Roof", root, stationPos + new Vector3(0f, 5f, 18f), new Vector3(28f, 1f, 52f), metalMat);
            CreateBlock("Station_Wall_Left", root, stationPos + new Vector3(-13.5f, 0.5f, 18f), new Vector3(1f, 9f, 52f), rustMat);
            CreateBlock("Station_Wall_Right", root, stationPos + new Vector3(13.5f, 0.5f, 18f), new Vector3(1f, 9f, 52f), rustMat);
            CreateBlock("Station_BackWall", root, stationPos + new Vector3(0f, 0.5f, 44f), new Vector3(28f, 9f, 1f), metalMat);
            CreateBlock("Station_Front_Left", root, stationPos + new Vector3(-8.5f, 0.5f, -8f), new Vector3(10f, 9f, 1f), rustMat);
            CreateBlock("Station_Front_Right", root, stationPos + new Vector3(8.5f, 0.5f, -8f), new Vector3(10f, 9f, 1f), rustMat);
            CreateBlock("Station_Viewport", root, stationPos + new Vector3(-12.9f, 1f, 14f), new Vector3(0.2f, 4.5f, 12f), glassMat);

            var reachTrigger = CreateTriggerVolume("Objective01_Trigger", root, stationPos + new Vector3(0f, 0f, -10f), new Vector3(18f, 10f, 6f));
            reachTrigger.AddComponent<ObjectiveManager>().Configure("obj_reach_station", "Station Borealis-7 located. Restore emergency power.");

            // 7. Exterior Relay Switch (Objective 02) & Bulkhead Door (Zone 4)
            var relay = CreateBlock("Exterior_Power_Switch", root, stationPos + new Vector3(6.5f, -1.8f, -10f), new Vector3(1.1f, 2.2f, 0.8f), rustMat);
            var indicator = CreateSphere("Power_Indicator", relay.transform, Vector3.up * 0.9f, 0.35f, beaconMat);
            indicator.GetComponent<Renderer>().sharedMaterial.color = new Color(1f, 0.25f, 0.2f);
            relay.AddComponent<PowerSwitch>().SetIndicator(indicator.GetComponent<Renderer>());

            var door = CreateBlock("Main_Bulkhead_Door", root, stationPos + new Vector3(0f, -0.5f, -8f), new Vector3(6.8f, 7f, 0.8f), metalMat);
            door.AddComponent<BulkheadDoor>().Configure(new Vector3(0f, 6.2f, 0f), true);

            // Emergency Lights inside station (activated by EventBus.OnPowerRestored)
            var l1 = AddPointLight("EmergencyLight_Lab", root, new Color(1f, 0.55f, 0.2f), 0f, 18f);
            l1.transform.position = stationPos + new Vector3(0f, 3.2f, 8f);
            l1.enabled = false;
            var l2 = AddPointLight("EmergencyLight_Wing", root, new Color(1f, 0.55f, 0.2f), 0f, 18f);
            l2.transform.position = stationPos + new Vector3(0f, 3.2f, 28f);
            l2.enabled = false;
            var flicker = l1.gameObject.AddComponent<LightFlickerEvent>();
            var evMgr = FindFirstObjectByType<EnvironmentalEventManager>();
            if (evMgr != null) evMgr.SetEmergencyLights(new[] { l1, l2 });

            // 8. Research Lab & Audio Log (Zone 5 — Objective 03)
            AddOxygenRefill("Refill_Lab", root, stationPos + new Vector3(-9f, -2.5f, 6f));
            var console = CreateBlock("Archive_Console", root, stationPos + new Vector3(-5f, -2.2f, 10f), new Vector3(2.4f, 1.4f, 1.2f), metalMat);
            var logData = AudioLogData.CreateRuntime(
                "log_dr_lin",
                "Log 04 — The Hum",
                "Dr. Mara Lin",
                "DAY 142 · 03:18",
                "The trench didn't just reflect our sonar. It answered back using our own voices. We locked the black-box in the rear chamber before cutting the relay."
            );
            console.AddComponent<AudioLogTrigger>().Configure(logData, "obj_find_archive");

            // 9. Storage & Salvage Bay (Zone 6)
            var accessCard = CreateBlock("Restricted_Access_Card", root, stationPos + new Vector3(7f, -2.4f, 16f), new Vector3(0.6f, 0.08f, 0.4f), beaconMat);
            var cardData = ItemData.CreateRuntime("item_access_card", "Restricted Wing Keycard", ItemCategory.AccessCard, "Unlocks the sealed Borealis-7 discovery chamber.", 250, true);
            accessCard.AddComponent<SalvagePickup>().Configure(cardData, "", false);

            var sample = CreateSphere("Bio_Specimen_Core", root, stationPos + new Vector3(8.5f, -2.2f, 10f), 0.45f, bioMat);
            var sampleData = ItemData.CreateRuntime("item_specimen", "Bioluminescent Core", ItemCategory.Specimen, "Rare deep-trench organism pulsing at 1.4 Hz.", 400, false);
            sample.AddComponent<SalvagePickup>().Configure(sampleData, "", false);

            // 10. Restricted Door & Final Discovery Chamber (Zones 7 & 8 — Objective 04)
            var innerDoor = CreateBlock("Restricted_Bulkhead", root, stationPos + new Vector3(0f, -0.5f, 22f), new Vector3(6.8f, 7f, 0.8f), rustMat);
            innerDoor.AddComponent<BulkheadDoor>().Configure(new Vector3(0f, 6.2f, 0f), true, "item_access_card");

            var blackBox = CreateBlock("BlackBox_Core", root, stationPos + new Vector3(0f, -1.6f, 34f), new Vector3(1.1f, 0.8f, 1.1f), beaconMat);
            var bbData = ItemData.CreateRuntime("item_blackbox", "Borealis-7 Black-Box", ItemCategory.ResearchData, "Encrypted sonar & crew telemetry from the night the station vanished.", 1000, true);
            blackBox.AddComponent<SalvagePickup>().Configure(bbData, "obj_recover_blackbox", true);
            AddPointLight("Discovery_Light", blackBox.transform, new Color(0.18f, 0.92f, 1f), 14f, 18f);
        }

        private void InitMaterials()
        {
            Shader lit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            Shader shaft = Shader.Find("EchoesBelow/UnderwaterLightShaft") ?? Shader.Find("Universal Render Pipeline/Unlit");
            Shader bio = Shader.Find("EchoesBelow/BioluminescentFlora") ?? lit;

            seabedMat = MakeMat("EB_Seabed", lit, new Color(0.05f, 0.11f, 0.14f), 0.1f, 0.15f);
            rockMat = MakeMat("EB_Rock", lit, new Color(0.07f, 0.11f, 0.14f), 0.05f, 0.25f);
            metalMat = MakeMat("EB_Metal", lit, new Color(0.16f, 0.22f, 0.27f), 0.72f, 0.58f);
            rustMat = MakeMat("EB_Rust", lit, new Color(0.26f, 0.15f, 0.11f), 0.45f, 0.32f);
            glassMat = MakeMat("EB_Glass", lit, new Color(0.25f, 0.65f, 0.78f, 0.35f), 0.2f, 0.9f);
            kelpMat = MakeMat("EB_Kelp", lit, new Color(0.06f, 0.26f, 0.18f), 0f, 0.25f);
            bioMat = new Material(bio) { name = "EB_Biolum" };
            beaconMat = MakeMat("EB_Beacon", lit, new Color(0.2f, 0.9f, 1f), 0.1f, 0.7f);
            shaftMat = new Material(shaft) { name = "EB_LightShaft" };
        }

        private static Material MakeMat(string name, Shader s, Color c, float metallic, float smoothness)
        {
            var m = new Material(s) { name = name, color = c };
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
            if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", metallic);
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smoothness);
            return m;
        }

        private static void ConfigureAtmosphere()
        {
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new Color(0.015f, 0.065f, 0.105f);
            RenderSettings.fogDensity = 0.028f;
            RenderSettings.ambientLight = new Color(0.04f, 0.12f, 0.18f);
        }

        private static GameObject CreateBlock(string name, Transform parent, Vector3 pos, Vector3 scale, Material mat)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            return go;
        }

        private static GameObject CreateSphere(string name, Transform parent, Vector3 pos, float diameter, Material mat)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            go.transform.localScale = Vector3.one * diameter;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            return go;
        }

        private static GameObject CreateTriggerVolume(string name, Transform parent, Vector3 pos, Vector3 size)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            var box = go.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = size;
            return go;
        }

        private void AddOxygenRefill(string name, Transform parent, Vector3 pos)
        {
            var pad = CreateSphere(name, parent, pos, 1.4f, bioMat);
            var col = pad.GetComponent<SphereCollider>();
            col.isTrigger = true;
            col.radius = 2.4f;
            pad.AddComponent<OxygenRefillStation>();
            AddPointLight(name + "_Light", pad.transform, new Color(0.15f, 1f, 0.8f), 6f, 10f);
        }

        private static Light AddPointLight(string name, Transform parent, Color color, float intensity, float range)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var l = go.AddComponent<Light>();
            l.type = LightType.Point;
            l.color = color;
            l.intensity = intensity;
            l.range = range;
            return l;
        }
    }
}
