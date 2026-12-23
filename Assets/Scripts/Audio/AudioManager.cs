using UnityEngine;
using EchoesBelow.Core;
using EchoesBelow.Data;

namespace EchoesBelow.Audio
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [SerializeField] private AudioSource ambienceSource;
        [SerializeField] private AudioSource sfxSource;

        private AudioClip sonarClip;
        private AudioClip collectClip;
        private AudioClip powerClip;
        private AudioClip lowO2Clip;
        private AudioClip discoveryClip;

        private bool lowO2Active;
        private float lowO2Timer;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            if (ambienceSource == null)
            {
                ambienceSource = gameObject.AddComponent<AudioSource>();
                ambienceSource.loop = true;
                ambienceSource.spatialBlend = 0f;
                ambienceSource.volume = 0.52f;
            }
            if (sfxSource == null)
            {
                sfxSource = gameObject.AddComponent<AudioSource>();
                sfxSource.spatialBlend = 0f;
                sfxSource.volume = 0.8f;
            }

            ambienceSource.clip = ProceduralUnderwaterAudio.CreateOceanAmbience();
            sonarClip = ProceduralUnderwaterAudio.CreateSonarPing();
            collectClip = ProceduralUnderwaterAudio.CreateCollectChime();
            powerClip = ProceduralUnderwaterAudio.CreatePowerOnRumble();
            lowO2Clip = ProceduralUnderwaterAudio.CreateLowOxygenPulse();
            discoveryClip = ProceduralUnderwaterAudio.CreateDiscoveryChord();
            ambienceSource.Play();
        }

        private void OnEnable()
        {
            EventBus.OnScanPulse += HandleScanPulse;
            EventBus.OnItemCollected += HandleItemCollected;
            EventBus.OnPowerRestored += HandlePowerRestored;
            EventBus.OnLowOxygenWarning += HandleLowOxygen;
            EventBus.OnObjectiveCompleted += HandleObjectiveCompleted;
            EventBus.OnAudioLogPlayed += HandleAudioLog;
        }

        private void OnDisable()
        {
            EventBus.OnScanPulse -= HandleScanPulse;
            EventBus.OnItemCollected -= HandleItemCollected;
            EventBus.OnPowerRestored -= HandlePowerRestored;
            EventBus.OnLowOxygenWarning -= HandleLowOxygen;
            EventBus.OnObjectiveCompleted -= HandleObjectiveCompleted;
            EventBus.OnAudioLogPlayed -= HandleAudioLog;
        }

        private void Update()
        {
            if (!lowO2Active || GameManager.Instance == null || GameManager.Instance.CurrentState != GameState.Playing)
                return;

            lowO2Timer += Time.deltaTime;
            if (lowO2Timer >= 1.25f)
            {
                lowO2Timer = 0f;
                PlayOneShot(lowO2Clip, 0.7f);
            }
        }

        private void PlayOneShot(AudioClip clip, float volume = 1f)
        {
            if (clip != null && sfxSource != null)
            {
                sfxSource.PlayOneShot(clip, volume);
            }
        }

        private void HandleScanPulse(bool active, float progress)
        {
            if (active && progress <= 0.01f) PlayOneShot(sonarClip, 0.75f);
        }

        private void HandleItemCollected(ItemData item) => PlayOneShot(collectClip, 0.85f);
        private void HandlePowerRestored() => PlayOneShot(powerClip, 0.9f);
        private void HandleLowOxygen(bool active) { lowO2Active = active; lowO2Timer = 1.25f; }
        private void HandleObjectiveCompleted(string id) => PlayOneShot(discoveryClip, 0.65f);
        private void HandleAudioLog(AudioLogData log)
        {
            if (log != null && log.optionalVoiceClip != null)
                PlayOneShot(log.optionalVoiceClip, 0.9f);
            else
                PlayOneShot(sonarClip, 0.4f);
        }
    }
}
