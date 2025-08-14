using UnityEngine;
using UnityEngine.UI;

public class SpriteGifPlayer : MonoBehaviour
{
    public Image imageComponent;        // La única Image del Canvas
    public Sprite[] gifFrames;          // Sprites individuales, no GameObjects
    public float framesPerSecond = 5f;

    private int currentFrame = 0;
    private float timer;

    void Update()
    {
        if (imageComponent == null || gifFrames == null || gifFrames.Length == 0)
            return;

        timer += Time.deltaTime;

        if (timer >= 1f / framesPerSecond)
        {
            timer -= 1f / framesPerSecond;
            currentFrame = (currentFrame + 1) % gifFrames.Length;
            imageComponent.sprite = gifFrames[currentFrame];
        }
    }
}
