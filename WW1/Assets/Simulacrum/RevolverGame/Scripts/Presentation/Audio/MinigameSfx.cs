using UnityEngine;

namespace Minigame_Synthesis
{
    public class MinigameSfx : MonoBehaviour
    {
        [SerializeField] private SfxBank bank;
        [SerializeField] private AudioSource source;

        private void Awake()
        {
            if (!source) source = GetComponent<AudioSource>();
            if (!source) source = gameObject.AddComponent<AudioSource>();

            source.playOnAwake = false;
            source.loop = false;
            source.spatialBlend = 0.0f;
        }

        public void Play(SfxID id)
        {
            if (!TryGetEntry(id, out var entry)) return;
            var clip = Pick(entry.clips);
            if (!clip) return;
            
            source.pitch = entry.pitch + Random.Range(-entry.pitchJitter, entry.pitchJitter);
            source.PlayOneShot(clip, entry.volume);
        }

        private bool TryGetEntry(SfxID id, out SfxEntry entry)
        {
            entry = null;
            if (!bank || bank.entries == null) return false;

            foreach (SfxEntry sfx in bank.entries)
            {
                if (sfx.id != id) continue;
                entry = sfx;
                return true;
            }

            return false;
        }

        private static AudioClip Pick(AudioClip[] clips)
        {
            if (clips == null || clips.Length == 0) return null;
            return clips[Random.Range(0, clips.Length)];
        }
    }
}