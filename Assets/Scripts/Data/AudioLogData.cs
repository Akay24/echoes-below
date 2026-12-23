using UnityEngine;

namespace EchoesBelow.Data
{
    [CreateAssetMenu(fileName = "NewAudioLog", menuName = "Echoes Below/Audio Log Data")]
    public class AudioLogData : ScriptableObject
    {
        public string logId;
        public string title;
        public string speaker;
        public string timestampLabel;
        [TextArea(3, 8)] public string transcript;
        public float durationSeconds = 8f;
        public AudioClip optionalVoiceClip;

        public static AudioLogData CreateRuntime(string id, string title, string speaker, string timestamp, string transcript, float duration = 8f)
        {
            var data = CreateInstance<AudioLogData>();
            data.logId = id;
            data.title = title;
            data.speaker = speaker;
            data.timestampLabel = timestamp;
            data.transcript = transcript;
            data.durationSeconds = duration;
            return data;
        }
    }
}
