using System.Collections.Generic;
using Lexoria.Save;
using UnityEngine;

namespace Lexoria.Utilities
{
    /// <summary>Applies fullscreen, resolution and VSync from the settings.</summary>
    public static class DisplaySettings
    {
        /// <summary>16:9 sizes offered in the Settings scene (filtered to what the screen supports).</summary>
        private static readonly Vector2Int[] Sizes =
        {
            new Vector2Int(1280, 720), new Vector2Int(1600, 900), new Vector2Int(1920, 1080), new Vector2Int(2560, 1440), new Vector2Int(3840, 2160)
        };

        public static List<Vector2Int> AvailableSizes()
        {
            var list = new List<Vector2Int>();
            int maxWidth = Mathf.Max(Screen.currentResolution.width, 1280);
            foreach (Vector2Int size in Sizes)
            {
                if (size.x <= maxWidth)
                {
                    list.Add(size);
                }
            }

            return list;
        }

        public static string SizeLabel(int index)
        {
            List<Vector2Int> sizes = AvailableSizes();
            if (index < 0 || index >= sizes.Count)
            {
                return Loc.Get("settings.resolution.native");
            }

            return sizes[index].x + " x " + sizes[index].y;
        }

        public static void Apply(SettingsData settings)
        {
            if (settings == null)
            {
                return;
            }

            QualitySettings.vSyncCount = settings.VSync ? 1 : 0;
            Application.targetFrameRate = settings.VSync ? -1 : 60;
            if (Application.isMobilePlatform)
            {
                return;
            }

            FullScreenMode mode = settings.Fullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
            List<Vector2Int> sizes = AvailableSizes();
            if (settings.ResolutionIndex >= 0 && settings.ResolutionIndex < sizes.Count)
            {
                Vector2Int size = sizes[settings.ResolutionIndex];
                Screen.SetResolution(size.x, size.y, mode);
            }
            else
            {
                Screen.SetResolution(Screen.currentResolution.width, Screen.currentResolution.height, mode);
            }
        }
    }
}
