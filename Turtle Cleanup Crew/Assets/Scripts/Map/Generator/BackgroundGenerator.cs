using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Networking;
using System.Collections;
using System.IO;

public class BackgroundGenerator : MonoBehaviour
{
    public Image targetImage;  // Drag your Image UI component here in the Inspector

    void Start()
    {
        string imagePath = LevelDirectManager.backgroundPath;
        StartCoroutine(LoadImage(imagePath));
    }

    public IEnumerator LoadImage(string imagePath)
    {
        byte[] imageData;

        // Check if the path is a URL
        if (imagePath.Contains("://") || imagePath.Contains(":///"))
        {
            UnityWebRequest www = UnityWebRequest.Get(imagePath);
            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Error loading image: " + www.error);
                yield break;
            }

            imageData = www.downloadHandler.data;
        }
        else
        {
            if (!File.Exists(imagePath))
            {
                Debug.LogError("Image not found: " + imagePath);
                yield break;
            }

            imageData = File.ReadAllBytes(imagePath);
        }

        Texture2D tex = new Texture2D(2, 2);
        if (tex.LoadImage(imageData))
        {
            Sprite newSprite = Sprite.Create(
                tex,
                new Rect(0, 0, tex.width, tex.height),
                new Vector2(0.5f, 0.5f)
            );
            targetImage.sprite = newSprite;
        }
        else
        {
            Debug.LogError("Failed to decode texture from data.");
        }
    }
}