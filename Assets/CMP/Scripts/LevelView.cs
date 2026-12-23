using CMP.Scripts.Helper;
using UnityEngine;

namespace CMP.Scripts
{
    // Creates what a level looks like: the map, the image behind it and the camera's view of them.
    public static class LevelView
    {
        public static void Create(GridData gridData)
        {
            var settings = AssetDatabase.Instance.MapVisualSettings;
            CreateMap(gridData, settings);
            Object.Instantiate(AssetDatabase.Instance.LevelBackgroundPrefab)
                .Initialize(gridData.BackgroundImage, settings.backgroundImageBrightness);
            AdjustCamera(gridData);
        }

        private static void CreateMap(GridData gridData, MapVisualSettings settings)
        {
            var texture = MapTextureGenerator.Generate(gridData, settings);
            var textureArea = new Rect(0f, 0f, texture.width, texture.height);

            var map = new GameObject("Map").AddComponent<SpriteRenderer>();
            map.sprite = Sprite.Create(texture, textureArea, Vector2.zero, settings.pixelsPerCell);
            map.sortingOrder = -2;

            // Cells are centred on whole numbers, so the map starts half a cell earlier.
            map.transform.position = new Vector3(-0.5f, -0.5f, 0f);
        }

        private static void AdjustCamera(GridData gridData)
        {
            var camera = Camera.main;
            camera.orthographicSize = gridData.Height + GameSettings.CameraPadding;
            camera.transform.position = new Vector3(gridData.Width / 2f - 0.5f, GameSettings.CameraVerticalOffset, -10f);
        }
    }
}
