using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

namespace PhotonBotSimulator
{
    public sealed class SoundPlayer : MonoBehaviour
    {
        private readonly List<string> _files = new List<string>();
        private string _gameRoot = string.Empty;
        private string _soundsPath = string.Empty;
        private string _playingFile = string.Empty;
        private string _status = "Ready";
        private AudioSource _source = null!;
        private float _refreshTimer;

        public IReadOnlyList<string> Files => _files;
        public string Status => _status;

        private void Awake()
        {
            _gameRoot = Directory.GetParent(Application.dataPath)?.FullName ?? Application.dataPath;
            _soundsPath = Path.Combine(_gameRoot, "PhotonBotSimulator", "Sounds");
            Directory.CreateDirectory(_soundsPath);
            _source = gameObject.AddComponent<AudioSource>();
            _source.playOnAwake = false;
            _source.loop = false;
            _source.spatialBlend = 0f;
            Refresh();
        }

        private void Update()
        {
            _refreshTimer -= Time.unscaledDeltaTime;
            if (_refreshTimer <= 0f)
            {
                Refresh();
                _refreshTimer = 0.1f;
            }

            if (_playingFile.Length > 0 && !_source.isPlaying)
            {
                _playingFile = string.Empty;
                _status = "Ready";
            }
        }

        public bool IsPlaying(string path)
        {
            return _playingFile.Length > 0 && _playingFile == path;
        }

        public void Toggle(string path)
        {
            if (_playingFile == path)
            {
                _source.Stop();
                _playingFile = string.Empty;
                _status = "Stopped";
                return;
            }

            if (!File.Exists(path))
            {
                _status = "Missing";
                return;
            }

            StopAllCoroutines();
            _source.Stop();
            _playingFile = string.Empty;
            StartCoroutine(Play(path));
        }

        public void Stop()
        {
            StopAllCoroutines();
            _source.Stop();
            _playingFile = string.Empty;
            _status = "Stopped";
        }

        private void Refresh()
        {
            string[] found;
            try
            {
                found = Directory.GetFiles(_soundsPath);
            }
            catch (Exception)
            {
                _status = "Folder error";
                return;
            }

            List<string> next = new List<string>();
            foreach (string path in found)
            {
                string extension = Path.GetExtension(path);
                if (extension.Equals(".wav", StringComparison.OrdinalIgnoreCase) ||
                    extension.Equals(".mp3", StringComparison.OrdinalIgnoreCase))
                    next.Add(path);
            }
            next.Sort(StringComparer.OrdinalIgnoreCase);

            if (Same(_files, next))
                return;

            _files.Clear();
            _files.AddRange(next);
            if (_files.Count == 0)
                _status = "Drop mp3 or wav files in Sounds";
            else if (_status == "Drop mp3 or wav files in Sounds")
                _status = "Ready";
        }

        private static bool Same(List<string> current, List<string> next)
        {
            if (current.Count != next.Count)
                return false;
            for (int i = 0; i < current.Count; i++)
            {
                if (current[i] != next[i])
                    return false;
            }
            return true;
        }

        private IEnumerator Play(string path)
        {
            _status = "Loading " + Path.GetFileName(path);
            AudioType type = Path.GetExtension(path).Equals(".wav", StringComparison.OrdinalIgnoreCase)
                ? AudioType.WAV
                : AudioType.MPEG;

            UnityWebRequest request = UnityWebRequestMultimedia.GetAudioClip(new Uri(path).AbsoluteUri, type);
            request.timeout = 20;
            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                _status = "Load failed";
                Debug.LogWarning("[PhotonBotSimulator] Sound load failed: " + request.error);
                request.Dispose();
                yield break;
            }

            AudioClip clip = DownloadHandlerAudioClip.GetContent(request);
            request.Dispose();
            if (clip == null)
            {
                _status = "Load failed";
                yield break;
            }

            _source.Stop();
            _source.clip = clip;
            _source.Play();
            _playingFile = path;
            _status = "Playing " + Path.GetFileName(path);
        }

        private void OnDestroy()
        {
            StopAllCoroutines();
            if (_source != null)
                _source.Stop();
        }
    }
}
