using System;
using System.Collections;
using System.Collections.Generic;
using DiscoverHumanBody.Core;
using UnityEngine;

namespace DiscoverHumanBody.Audio
{
    public enum SfxId
    {
        Button,
        TargetFound,
        TargetLost,
        OrganSelect,
        Correct,
        Incorrect,
        PanelOpen,
        PanelClose
    }

    /// <summary>
    /// Centralised audio: three independent channels (music, narration, sfx),
    /// music ducking while narration plays, and settings-driven volumes.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("Mix")]
        [Range(0f, 1f)] public float narrationDuckAmount = 0.35f;
        public float duckFadeSeconds = 0.35f;

        AudioSource _music;
        AudioSource _voice;
        AudioSource[] _sfxPool;
        int _sfxIndex;

        readonly Dictionary<string, AudioClip> _clipCache = new Dictionary<string, AudioClip>();
        readonly Dictionary<SfxId, AudioClip> _sfxClips = new Dictionary<SfxId, AudioClip>();

        Coroutine _duckRoutine;
        float _musicTargetVolume;

        public bool IsNarrating => _voice != null && _voice.isPlaying;
        public bool IsNarrationPaused => _voice != null && !_voice.isPlaying && _voice.time > 0f;

        /// <summary>Fired with true when narration starts, false when it stops/pauses.</summary>
        public event Action<bool> NarrationStateChanged;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            BuildSources();
            LoadSfx();
            ApplySettings();
        }

        void BuildSources()
        {
            _music = gameObject.AddComponent<AudioSource>();
            _music.playOnAwake = false;
            _music.loop = true;
            _music.spatialBlend = 0f;

            _voice = gameObject.AddComponent<AudioSource>();
            _voice.playOnAwake = false;
            _voice.loop = false;
            _voice.spatialBlend = 0f;

            _sfxPool = new AudioSource[4];
            for (int i = 0; i < _sfxPool.Length; i++)
            {
                var s = gameObject.AddComponent<AudioSource>();
                s.playOnAwake = false;
                s.loop = false;
                s.spatialBlend = 0f;
                _sfxPool[i] = s;
            }
        }

        void LoadSfx()
        {
            foreach (SfxId id in Enum.GetValues(typeof(SfxId)))
            {
                string path = "Audio/SoundEffects/" + id.ToString().ToLowerInvariant();
                AudioClip clip = Resources.Load<AudioClip>(path);
                if (clip == null) clip = ProceduralAudio.Synthesise(id);
                if (clip != null) _sfxClips[id] = clip;
            }
        }

        public void ApplySettings()
        {
            bool muted = AppSettings.Muted;
            float music = muted ? 0f : AppSettings.MusicVolume;
            _musicTargetVolume = music;
            if (_duckRoutine == null) _music.volume = music;
            _voice.volume = muted ? 0f : AppSettings.VoiceVolume;
            for (int i = 0; i < _sfxPool.Length; i++)
                _sfxPool[i].volume = muted ? 0f : AppSettings.SfxVolume;
        }

        // ---------- Music ----------

        public void PlayMusic(string resourcePath = "Audio/BackgroundMusic/ambient_loop")
        {
            if (_music.isPlaying && _music.clip != null) return;
            AudioClip clip = LoadClip(resourcePath);
            if (clip == null)
            {
                Debug.LogWarning("[AudioManager] No background music at Resources/" + resourcePath +
                                 " - using procedural ambient bed.");
                clip = ProceduralAudio.AmbientBed();
            }
            if (clip == null) return;
            _music.clip = clip;
            _music.volume = _musicTargetVolume;
            _music.Play();
        }

        public void StopMusic()
        {
            if (_music != null) _music.Stop();
        }

        // ---------- SFX ----------

        public void PlaySfx(SfxId id)
        {
            if (AppSettings.Muted) return;
            if (!_sfxClips.TryGetValue(id, out AudioClip clip) || clip == null) return;
            AudioSource src = _sfxPool[_sfxIndex];
            _sfxIndex = (_sfxIndex + 1) % _sfxPool.Length;
            src.pitch = UnityEngine.Random.Range(0.97f, 1.03f);
            src.PlayOneShot(clip, AppSettings.SfxVolume);
        }

        // ---------- Narration ----------

        public bool HasNarration(string clipId)
        {
            if (string.IsNullOrEmpty(clipId)) return false;
            return LoadClip("Audio/VoiceOvers/" + clipId) != null;
        }

        public void PlayNarration(string clipId, bool restartIfSame = false)
        {
            if (string.IsNullOrEmpty(clipId))
            {
                Debug.LogWarning("[AudioManager] PlayNarration called with empty clip id.");
                return;
            }

            AudioClip clip = LoadClip("Audio/VoiceOvers/" + clipId);
            if (clip == null)
            {
                Debug.LogWarning("[AudioManager] Missing narration clip: " + clipId);
                NarrationStateChanged?.Invoke(false);
                return;
            }

            if (_voice.clip == clip && _voice.isPlaying && !restartIfSame) return;

            _voice.Stop();
            _voice.clip = clip;
            _voice.volume = AppSettings.Muted ? 0f : AppSettings.VoiceVolume;
            _voice.Play();
            StartDucking();
            NarrationStateChanged?.Invoke(true);
            CancelInvoke(nameof(CheckNarrationFinished));
            InvokeRepeating(nameof(CheckNarrationFinished), 0.25f, 0.25f);
        }

        public void PauseNarration()
        {
            if (!IsNarrating) return;
            _voice.Pause();
            EndDucking();
            NarrationStateChanged?.Invoke(false);
        }

        public void ResumeNarration()
        {
            if (IsNarrating || _voice.clip == null) return;
            _voice.UnPause();
            StartDucking();
            NarrationStateChanged?.Invoke(true);
        }

        public void StopNarration()
        {
            if (_voice == null) return;
            _voice.Stop();
            _voice.clip = null;
            EndDucking();
            CancelInvoke(nameof(CheckNarrationFinished));
            NarrationStateChanged?.Invoke(false);
        }

        public void ReplayNarration(string clipId) => PlayNarration(clipId, true);

        void CheckNarrationFinished()
        {
            if (_voice.isPlaying) return;
            CancelInvoke(nameof(CheckNarrationFinished));
            EndDucking();
            NarrationStateChanged?.Invoke(false);
        }

        // ---------- Ducking ----------

        void StartDucking()
        {
            if (_duckRoutine != null) StopCoroutine(_duckRoutine);
            _duckRoutine = StartCoroutine(FadeMusicTo(_musicTargetVolume * narrationDuckAmount));
        }

        void EndDucking()
        {
            if (_duckRoutine != null) StopCoroutine(_duckRoutine);
            _duckRoutine = StartCoroutine(FadeMusicTo(_musicTargetVolume));
        }

        IEnumerator FadeMusicTo(float target)
        {
            float start = _music.volume;
            float t = 0f;
            while (t < duckFadeSeconds)
            {
                t += Time.unscaledDeltaTime;
                _music.volume = Mathf.Lerp(start, target, t / duckFadeSeconds);
                yield return null;
            }
            _music.volume = target;
            _duckRoutine = null;
        }

        // ---------- Loading ----------

        AudioClip LoadClip(string resourcePath)
        {
            if (string.IsNullOrEmpty(resourcePath)) return null;
            if (_clipCache.TryGetValue(resourcePath, out AudioClip cached)) return cached;
            AudioClip clip = Resources.Load<AudioClip>(resourcePath);
            _clipCache[resourcePath] = clip;
            return clip;
        }

        public static AudioManager Ensure()
        {
            if (Instance != null) return Instance;
            var go = new GameObject("AudioManager");
            return go.AddComponent<AudioManager>();
        }
    }
}
