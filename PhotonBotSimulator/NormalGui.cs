using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PhotonBotSimulator
{
    public sealed class NormalGui : MonoBehaviour
    {
        private const string WelcomeText = "Hello, Welcome To PhotonBotSimulator, Here you can larp/act as a photon bot, you can do stuff photon bots do aka spaz their body or arms! This mod isn't a mod to spawn, you're the \"Photon Bot\", Anyways this mod was made by Killa ( @.playfabauth. )";

        private static readonly string[] Pages = { "Movement", "Sounds" };

        private ModController _controller = null!;
        private Rect _window = new Rect(24f, 24f, 440f, 470f);
        private Vector2 _scroll;
        private int _page;
        private bool _open = true;
        private bool _started;
        private bool _stylesReady;
        private GUIStyle _windowStyle = null!;
        private GUIStyle _panel = null!;
        private GUIStyle _section = null!;
        private GUIStyle _muted = null!;
        private GUIStyle _welcome = null!;
        private GUIStyle _tabs = null!;
        private GUIStyle _startButton = null!;
        private GUIStyle _onButton = null!;
        private GUIStyle _offButton = null!;
        private GUIStyle _playButton = null!;
        private GUIStyle _stopButton = null!;

        public void Setup(ModController controller)
        {
            _controller = controller;
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
                return;
            if (keyboard.insertKey.wasPressedThisFrame || keyboard.f1Key.wasPressedThisFrame ||
                keyboard.rightShiftKey.wasPressedThisFrame)
                _open = !_open;
        }

        private static Texture2D Solid(Color color)
        {
            Texture2D texture = new Texture2D(1, 1)
            {
                hideFlags = HideFlags.HideAndDontSave
            };
            texture.SetPixel(0, 0, color);
            texture.Apply();
            return texture;
        }

        private static GUIStyle MakeButton(Color normal, Color hover, Color active, Color text)
        {
            GUIStyle style = new GUIStyle(GUI.skin.button)
            {
                fontSize = 12,
                alignment = TextAnchor.MiddleCenter,
                padding = new RectOffset(6, 6, 3, 3),
                margin = new RectOffset(0, 0, 1, 1)
            };
            style.normal.background = Solid(normal);
            style.hover.background = Solid(hover);
            style.active.background = Solid(active);
            style.onNormal.background = Solid(active);
            style.onHover.background = Solid(active);
            style.onActive.background = Solid(active);
            style.normal.textColor = text;
            style.hover.textColor = text;
            style.active.textColor = text;
            style.onNormal.textColor = text;
            style.onHover.textColor = text;
            style.onActive.textColor = text;
            return style;
        }

        private void EnsureStyles()
        {
            if (_stylesReady)
                return;

            _windowStyle = new GUIStyle(GUI.skin.window)
            {
                fontSize = 12,
                padding = new RectOffset(8, 8, 6, 6),
                border = new RectOffset(1, 1, 1, 1)
            };
            _windowStyle.normal.background = Solid(new Color(0.06f, 0.07f, 0.09f, 0.97f));
            _windowStyle.onNormal.background = _windowStyle.normal.background;
            _windowStyle.normal.textColor = new Color(0.88f, 0.91f, 0.96f);
            _windowStyle.onNormal.textColor = _windowStyle.normal.textColor;

            _panel = new GUIStyle(GUI.skin.box)
            {
                padding = new RectOffset(6, 6, 6, 6),
                margin = new RectOffset(0, 0, 2, 2)
            };
            _panel.normal.background = Solid(new Color(0.10f, 0.11f, 0.14f, 1f));

            _section = new GUIStyle(GUI.skin.label)
            {
                fontSize = 12,
                fontStyle = FontStyle.Bold
            };
            _section.normal.textColor = new Color(0.34f, 0.68f, 1f);

            _muted = new GUIStyle(GUI.skin.label)
            {
                fontSize = 11,
                wordWrap = true
            };
            _muted.normal.textColor = new Color(0.58f, 0.63f, 0.7f);

            _welcome = new GUIStyle(GUI.skin.label)
            {
                fontSize = 12,
                wordWrap = true,
                alignment = TextAnchor.UpperLeft
            };
            _welcome.normal.textColor = new Color(0.86f, 0.89f, 0.94f);

            _tabs = new GUIStyle(GUI.skin.button)
            {
                fontSize = 12,
                padding = new RectOffset(6, 6, 3, 3),
                margin = new RectOffset(0, 0, 0, 0)
            };
            _tabs.normal.background = Solid(new Color(0.10f, 0.11f, 0.14f, 1f));
            _tabs.hover.background = Solid(new Color(0.14f, 0.16f, 0.20f, 1f));
            _tabs.active.background = Solid(new Color(0.08f, 0.09f, 0.12f, 1f));
            _tabs.onNormal.background = Solid(new Color(0.12f, 0.35f, 0.62f, 1f));
            _tabs.onHover.background = Solid(new Color(0.16f, 0.45f, 0.78f, 1f));
            _tabs.onActive.background = Solid(new Color(0.10f, 0.28f, 0.50f, 1f));
            _tabs.normal.textColor = new Color(0.70f, 0.74f, 0.80f);
            _tabs.hover.textColor = Color.white;
            _tabs.active.textColor = Color.white;
            _tabs.onNormal.textColor = Color.white;
            _tabs.onHover.textColor = Color.white;
            _tabs.onActive.textColor = Color.white;

            _startButton = MakeButton(
                new Color(0.10f, 0.35f, 0.62f, 1f),
                new Color(0.14f, 0.45f, 0.78f, 1f),
                new Color(0.08f, 0.28f, 0.50f, 1f),
                Color.white);

            _onButton = MakeButton(
                new Color(0.10f, 0.30f, 0.18f, 1f),
                new Color(0.14f, 0.42f, 0.24f, 1f),
                new Color(0.08f, 0.22f, 0.14f, 1f),
                new Color(0.55f, 1f, 0.65f));

            _offButton = MakeButton(
                new Color(0.30f, 0.12f, 0.12f, 1f),
                new Color(0.42f, 0.16f, 0.16f, 1f),
                new Color(0.22f, 0.08f, 0.08f, 1f),
                new Color(1f, 0.55f, 0.55f));

            _playButton = MakeButton(
                new Color(0.10f, 0.30f, 0.45f, 1f),
                new Color(0.14f, 0.42f, 0.60f, 1f),
                new Color(0.08f, 0.22f, 0.34f, 1f),
                new Color(0.60f, 0.88f, 1f));

            _stopButton = MakeButton(
                new Color(0.34f, 0.16f, 0.12f, 1f),
                new Color(0.46f, 0.22f, 0.16f, 1f),
                new Color(0.24f, 0.11f, 0.08f, 1f),
                new Color(1f, 0.72f, 0.58f));

            _stylesReady = true;
        }

        private void OnGUI()
        {
            if (!_open)
                return;
            EnsureStyles();
            _window = GUI.Window(0x50424F53, _window, DrawWindow, "PhotonBotSimulator", _windowStyle);
        }

        private void DrawWindow(int id)
        {
            GUILayout.BeginVertical(_panel);
            GUILayout.Space(2f);

            if (!_started)
            {
                DrawStart();
                DrawFooter();
                GUILayout.EndVertical();
                return;
            }

            int next = GUILayout.Toolbar(_page, Pages, _tabs, GUILayout.Height(22f));
            if (next != _page)
            {
                _page = next;
                _scroll = Vector2.zero;
            }

            GUILayout.Space(6f);
            if (_page == 0)
                DrawMovement();
            else
                DrawSounds();

            DrawFooter();
            GUILayout.EndVertical();
        }

        private void DrawStart()
        {
            GUILayout.Label("Welcome", _section);
            GUILayout.Space(6f);
            GUILayout.Label(WelcomeText, _welcome);
            GUILayout.Space(14f);

            if (GUILayout.Button("Start", _startButton, GUILayout.Height(32f)))
                _started = true;
        }

        private void DrawFooter()
        {
            GUILayout.FlexibleSpace();
            GUILayout.BeginHorizontal();
            GUILayout.Label("Insert / F1 / Right Shift", _muted);
            if (GUILayout.Button("Hide", _muted, GUILayout.Width(56f)))
                _open = false;
            GUILayout.EndHorizontal();
        }

        private void DrawToggle(string label, bool enabled, Action action)
        {
            string text = label + (enabled ? "  ON" : "  OFF");
            GUIStyle style = enabled ? _onButton : _offButton;
            if (GUILayout.Button(text, style, GUILayout.Height(26f)))
                action();
        }

        private void DrawMovement()
        {
            GUILayout.Label("Movement", _section);
            GUILayout.Space(4f);

            DrawToggle("Spaz Head", _controller.SpazHeadEnabled, _controller.ToggleSpazHead);
            DrawToggle("Spaz Hands!", _controller.SpazHandsEnabled, _controller.ToggleSpazHands);

            GUILayout.Space(8f);
            GUILayout.Label("Toggles stay on until turned off.", _muted);
            GUILayout.Label("Spaz Head rotates the head only. Spaz Hands does not spin the body.", _muted);
        }

        private void DrawSounds()
        {
            GUILayout.Label("Sounds", _section);
            GUILayout.Label(_controller.Sounds.Status, _muted);
            GUILayout.Space(4f);

            _scroll = GUILayout.BeginScrollView(_scroll, GUILayout.Height(230f));
            foreach (string path in _controller.Sounds.Files)
            {
                bool playing = _controller.Sounds.IsPlaying(path);
                string label = (playing ? "Stop  " : "Play  ") + System.IO.Path.GetFileName(path);
                GUIStyle style = playing ? _stopButton : _playButton;
                if (GUILayout.Button(label, style, GUILayout.Height(24f)))
                    _controller.Sounds.Toggle(path);
            }
            GUILayout.EndScrollView();

            if (GUILayout.Button("Stop All", _stopButton, GUILayout.Height(24f)))
                _controller.Sounds.Stop();
        }
    }
}
