using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

namespace Kakera
{
    public class PickerController : MonoBehaviour
    {
        [SerializeField]
        private Unimgpicker imagePicker;
        public Text progressText;
        [SerializeField]
        private Image imageRenderer;

        private int[] sizes = {1024, 256, 16};

        void Awake()
        {
            imagePicker.Completed += (string path) =>
            {
                StartCoroutine(LoadImage(path, imageRenderer));
            };
        }

        public void OnPressShowPicker()
        {
            imagePicker.Show("Select Image", "unimgpicker");
        }

        private IEnumerator LoadImage(string path, Image output)
        {
            var url = "file://" + path;
            var unityWebRequestTexture = UnityWebRequestTexture.GetTexture(url);
            yield return unityWebRequestTexture.SendWebRequest();

            while (!unityWebRequestTexture.isDone)
            {
                // Calculate progress using downloaded and total bytes
                float progress = Mathf.Clamp01(unityWebRequestTexture.downloadedBytes / (float)unityWebRequestTexture.downloadedBytes) * 100f;
                progressText.text = "Loading: " + Mathf.RoundToInt(progress) + "%";

                yield return null; // Wait for the next frame
            }
            if (unityWebRequestTexture.result != UnityWebRequest.Result.Success)
            {
                progressText.text = "Failed To Upload!";
            }
            else
            {
                // Load the texture and assign it to the output image
                var texture = ((DownloadHandlerTexture)unityWebRequestTexture.downloadHandler).texture;
                if (texture != null)
                {
                    output.sprite = Sprite.Create(texture, new Rect(0.0f, 0.0f, texture.width, texture.height), Vector2.zero);
                    progressText.text = "Photo uploaded Successfully!";
                }
                else
                {
                    progressText.text = "Failed To Upload!";

                }
            }
            //var texture = ((DownloadHandlerTexture)unityWebRequestTexture.downloadHandler).texture;
            //if (texture == null)
            //{
            //    Debug.LogError("Failed to load texture url:" + url);
            //}

            //output.sprite = Sprite.Create(texture,new Rect(0.0f,0.0f,texture.width,texture.height),new Vector2(0,0));

        }
    }
}