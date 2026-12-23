using UnityEngine;
using UnityEngine.UI;

namespace CMP.Scripts
{
    // Fills the screen behind the map, cropping the image where its shape does not match.
    public class LevelBackground : MonoBehaviour
    {
        public Canvas Canvas;
        public Image Image;
        public AspectRatioFitter AspectRatioFitter;

        public void Initialize(Sprite sprite, float brightness)
        {
            Canvas.worldCamera = Camera.main;
            Image.sprite = sprite;
            Image.color = new Color(brightness, brightness, brightness);
            AspectRatioFitter.aspectRatio = sprite.rect.width / sprite.rect.height;
        }
    }
}
