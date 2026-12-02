using System;
using System.Collections.Generic;

using UnityEngine;


namespace GalaxyRush
{
    /// <summary>
    /// Multilingual system.
    /// - Tables are keyed strings: { key, Chinese, English }.
    /// - Scene texts are auto-bound by matching their current content against
    ///   either language table, so no per-object setup is needed in scenes.
    /// - Runtime texts call Get / Format directly.
    /// - Call BindScene (or Bind) once per scene load, SetLanguage to switch.
    /// </summary>
    public static class Localization
    {
        public static readonly string[] LanguageNames = { "中文", "English" };
        private const string preferenceKey = "GalaxyRush.Language";

        // { key, zh, en }
        private static readonly string[][] entries = new string[][]
        {
            // Main Menu
            new[] { "main.title", "银河冲刺", "Galaxy Rush" },
            new[] { "main.play", "开始游戏", "Play" },
            new[] { "main.chapters", "章节", "Chapters" },
            new[] { "main.settings", "设置", "Settings" },
            new[] { "main.credits", "制作人员", "Credits" },

            // Chapters
            new[] { "chapters.title", "章节", "Chapters" },
            new[] { "chapters.level0", "0 - 教程\n<size=30>最高分 : x\n最佳时间 : x</size>", "0 - Tutorial\n<size=30>High Score : x\nBest Time : x</size>" },
            new[] { "chapters.level1", "1 - 救赎\n<size=30>最高分 : x\n最佳时间 : x</size>", "1 - Absolution\n<size=30>High Score : x\nBest Time : x</size>" },
            new[] { "chapters.level2", "2 - 飞升\n<size=30>最高分 : x\n最佳时间 : x</size>", "2 - Ascension\n<size=30>High Score : x\nBest Time : x</size>" },
            new[] { "chapters.level_format", "{0} - {1}\n<size=30>最高分 : {2}\n最佳时间 : {3}</size>", "{0} - {1}\n<size=30>High Score : {2}\nBest Time : {3}</size>" },
            new[] { "level.0", "教程", "Tutorial" },
            new[] { "level.1", "救赎", "Absolution" },
            new[] { "level.2", "飞升", "Ascension" },

            // Settings
            new[] { "settings.title", "设置", "Settings" },
            new[] { "settings.language", "语言", "Language" },
            new[] { "settings.cursor_sensitivity", "指针\n灵敏度", "Cursor\nSensitivity" },
            new[] { "settings.look_sensitivity", "视角\n灵敏度", "Look\nSensitivity" },
            new[] { "settings.cursor_size", "指针大小", "Cursor Size" },
            new[] { "settings.cursor_color", "指针\n颜色", "Cursor\nColor" },
            new[] { "settings.cursor_focused_color", "指针\n聚焦\n颜色", "Cursor\nFocused\nColor" },
            new[] { "settings.slider_placeholder", "滑块", "Slider" },
            new[] { "settings.fov", "视野", "FOV" },
            new[] { "settings.brightness", "亮度", "Brightness" },
            new[] { "settings.contrast", "对比度", "Contrast" },
            new[] { "settings.gamma", "伽马", "Gamma" },
            new[] { "settings.saturation", "饱和度", "Saturation" },
            new[] { "settings.hue_shift", "色相偏移", "Hue Shift" },
            new[] { "settings.bloom", "泛光", "Bloom" },
            new[] { "settings.chromatic_aberration", "色差", "Chromatic\nAberration" },
            new[] { "settings.sfx_volume", "音效音量", "SFX Volume" },
            new[] { "settings.music_volume", "音乐\n音量", "Music\nVolume" },
            new[] { "settings.click", "点击", "Click" },
            new[] { "settings.escape", "取消", "Escape" },
            new[] { "settings.shoot", "射击", "Shoot" },
            new[] { "settings.aim", "瞄准", "Aim" },
            new[] { "settings.speed_up", "加速", "Speed Up" },
            new[] { "settings.slow_down", "减速", "Slow Down" },
            new[] { "settings.strafe_right", "右移", "Strafe Right" },
            new[] { "settings.strafe_left", "左移", "Strafe Left" },
            new[] { "settings.dash", "冲刺", "Dash" },
            new[] { "settings.jump", "跳跃", "Jump" },
            new[] { "settings.keycode_placeholder", "按键", "Keycode" },
            new[] { "settings.editing_keybind", "编辑按键中", "Editing Keybind" },

            // Pause
            new[] { "pause.title", "已暂停", "Paused" },
            new[] { "pause.resume", "继续", "Resume" },
            new[] { "pause.reset", "重新开始", "Reset" },
            new[] { "pause.settings", "设置", "Settings" },
            new[] { "pause.quit", "退出至主菜单", "Quit To Menu" },

            // Results
            new[] { "results.title0", "第 0 关 : 教程", "Level 0 : Tutorial" },
            new[] { "results.title1", "第 1 关 : 救赎", "Level 1 : Absolution" },
            new[] { "results.title2", "第 2 关 : 飞升", "Level 2 : Ascension" },
            new[] { "results.stats", "时间 - {0}\n死亡 - {1}\n射击 - {2}", "Time - {0}\nDeaths - {1}\nShots - {2}" },
            new[] { "results.score", "得分:\n{0}", "Score:\n{0}" },
            new[] { "results.next", "下一关", "Next Level" },
            new[] { "results.quit", "主菜单", "Main Menu" },

            // Tutorial hints
            new[] { "hint.0", "击碎激活器,清除障碍并开辟通路\n\n\n射击 : [左键]", "Break activators to clear obstacles and open paths\n\n\nShoot : [Left Click]" },
            new[] { "hint.1", "加速 : [W]\n减速 : [S]", "Speed Up : [W]\nSlow Down : [S]" },
            new[] { "hint.2", "冲刺 [左Shift]", "Dash [Left Shift]" },
            new[] { "hint.3", "你的力量可以改变时间的流动\n\n瞄准 / 减时 : [右键]", "Your powers allow you to alter the flow of time\n\nAim / Slow Time : [Right Click]" },
            new[] { "hint.4", "跳跃 : [空格]", "Jump : [Spacebar]" },
            new[] { "hint.5", "空中再次跳跃\n即可二段跳", "Jump again midair\nto double jump" },
            new[] { "hint.6", "击碎星星获得额外分数", "Break stars to earn bonus points" },
            new[] { "hint.7", "右移 : [D]", "Strafe Right : [D]" },
            new[] { "hint.8", "左移 : [A]", "Strafe Left : [A]" },
            new[] { "hint.9", "在空中同时使用冲刺与二段跳,跨越大型沟壑\n\n跳跃 : [空格]\n冲刺 : [左Shift]", "Utilize both your dash and double jump in midair to cross large gaps\n\nJump : [Space]\nDash : [Left Shift]" },
            new[] { "hint.10", "部分激活器可以重新激活\n\n使陷阱重新出现", "Some activators can reactivate\n\ncausing traps to reappear" },
            new[] { "hint.14", "减慢时间,击碎所有箱子\n\n射击 : [左键]\n瞄准 / 减时 : [右键]", "Slow down time and\nbreak all the boxes\n\nShoot : [Left Click]\nAim / Slow Time : [Right Click]" },

            // Ending
            new[] { "end.thanks", "感谢游玩!", "Thanks for Playing!" },

            // Credits
            new[] { "credits.text", "- 音乐 -\nA Himitsu\n<size=16>soundcloud.com/a-himitsu\ntwitter.com/ahimitsu1</size>\n\n\n- 音效 -\nZapsplat\n<size=16>zapsplat.com</size>\n\n\n- 星球贴图 -\nSolar System Scope\n<size=16>solarsystemscope.com/textures</size>\n\n\n- 字体 -\n字魂白鸽天行体\n<size=16>商用需授权</size>", "- Music -\nA Himitsu\n<size=16>soundcloud.com/a-himitsu\ntwitter.com/ahimitsu1</size>\n\n\n- Sound Effects -\nZapsplat\n<size=16>zapsplat.com</size>\n\n\n- Planet Textures -\nSolar System Scope\n<size=16>solarsystemscope.com/textures</size>\n\n\n- Font -\nOlga\n<size=16>1001fonts.com/olga-font.html</size>" },

            // Extra
            new[] { "extra.0", "Replit Kajam 2021\n游戏 Jam 参赛作品", "Replit's Kajam 2021\nGame Jam Submission" },
            new[] { "extra.2", "按 [F11] 开启全屏", "Press [F11] To Fullscreen" },
        };

        private static bool initialized;

        private static Dictionary<string, string> chinese;
        private static Dictionary<string, string> english;
        private static Dictionary<string, string> chineseReverse;
        private static Dictionary<string, string> englishReverse;
        private static List<KeyValuePair<TMPro.TMP_Text, string>> bindings = new List<KeyValuePair<TMPro.TMP_Text, string>>();

        private static int language;
        public static int Language
        {
            get { Initialize(); return language; }
        }


        public static void Initialize()
        {
            if (initialized) return;
            initialized = true;

            chinese = new Dictionary<string, string>();
            english = new Dictionary<string, string>();
            chineseReverse = new Dictionary<string, string>();
            englishReverse = new Dictionary<string, string>();

            foreach (string[] entry in entries)
            {
                if (!chinese.ContainsKey(entry[0])) chinese.Add(entry[0], entry[1]);
                if (!english.ContainsKey(entry[0])) english.Add(entry[0], entry[2]);

                // Reverse maps: current scene content -> key (first entry wins).
                if (!chineseReverse.ContainsKey(entry[1])) chineseReverse.Add(entry[1], entry[0]);
                if (!englishReverse.ContainsKey(entry[2])) englishReverse.Add(entry[2], entry[0]);
            }

            language = Mathf.Clamp(PlayerPrefs.GetInt(preferenceKey, 0), 0, LanguageNames.Length - 1);
        }

        public static string Get(string key)
        {
            Initialize();

            string text;
            if (Language == 0) { if (chinese.TryGetValue(key, out text)) return text; }
            else { if (english.TryGetValue(key, out text)) return text; }

            if (chinese.TryGetValue(key, out text)) return text;
            if (english.TryGetValue(key, out text)) return text;
            return key;
        }
        public static string Format(string key, params object[] args) => string.Format(Get(key), args);

        public static void SetLanguage(int value)
        {
            Initialize();

            language = Mathf.Clamp(value, 0, LanguageNames.Length - 1);
            PlayerPrefs.SetInt(preferenceKey, language);

            Refresh();
        }

        public static void BindScene()
        {
            Initialize();

            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            foreach (GameObject root in scene.GetRootGameObjects())
                Bind(root);
        }
        public static void Bind(GameObject root)
        {
            Initialize();

            TMPro.TMP_Text[] texts = root.GetComponentsInChildren<TMPro.TMP_Text>(true);
            foreach (TMPro.TMP_Text text in texts)
            {
                string key = FindKey(text.text);
                if (key == null) continue;

                SetBinding(text, key);
                text.text = Get(key);
            }
        }

        public static void Refresh()
        {
            Initialize();

            for (int i = bindings.Count - 1; i >= 0; i--)
            {
                TMPro.TMP_Text text = bindings[i].Key;

                if (text == null)
                {
                    bindings.RemoveAt(i);
                    continue;
                }

                text.text = Get(bindings[i].Value);
            }
        }

        private static string FindKey(string content)
        {
            if (string.IsNullOrEmpty(content)) return null;

            string key;
            if (Language == 0)
            {
                if (chineseReverse.TryGetValue(content, out key)) return key;
                if (englishReverse.TryGetValue(content, out key)) return key;
            }
            else
            {
                if (englishReverse.TryGetValue(content, out key)) return key;
                if (chineseReverse.TryGetValue(content, out key)) return key;
            }

            string trimmed = content.TrimEnd();
            if (trimmed != content)
            {
                if (Language == 0)
                {
                    if (chineseReverse.TryGetValue(trimmed, out key)) return key;
                    if (englishReverse.TryGetValue(trimmed, out key)) return key;
                }
                else
                {
                    if (englishReverse.TryGetValue(trimmed, out key)) return key;
                    if (chineseReverse.TryGetValue(trimmed, out key)) return key;
                }
            }

            return null;
        }

        private static void SetBinding(TMPro.TMP_Text text, string key)
        {
            for (int i = 0; i < bindings.Count; i++)
                if (bindings[i].Key == text)
                {
                    bindings[i] = new KeyValuePair<TMPro.TMP_Text, string>(text, key);
                    return;
                }

            bindings.Add(new KeyValuePair<TMPro.TMP_Text, string>(text, key));
        }
    }
}
