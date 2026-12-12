using UnityEngine;
using System.IO;
using System.Linq;
using System.Collections;

public class GetImagesFromFolder : MonoBehaviour
{
    [Header("Folder Settings")]
    public string folderPath;
    public float checkInterval = 2f;

    private string lastFilePath = "";
    private float lastWriteTime = -1f;

    private Renderer rend;

    void Start()
    {
        rend = GetComponent<Renderer>();

        if (rend == null)
        {
            Debug.LogError("No Renderer found on this GameObject.");
            return;
        }

        StartCoroutine(FolderWatcher());
    }

    IEnumerator FolderWatcher()
    {
        while (true)
        {
            TryUpdateTexture();
            yield return new WaitForSeconds(checkInterval);
        }
    }

    void TryUpdateTexture()
    {
        if (string.IsNullOrEmpty(folderPath) || !Directory.Exists(folderPath))
            return;

        string[] files = Directory.GetFiles(folderPath)
            .Where(f =>
            {
                string ext = Path.GetExtension(f).ToLower();
                return ext == ".png" || ext == ".jpg" || ext == ".jpeg";
            })
            .ToArray();

        if (files.Length == 0)
            return;

        // Get newest file by modification date
        string newestFile = files
            .OrderByDescending(f => File.GetLastWriteTime(f))
            .FirstOrDefault();

        float writeTime = File.GetLastWriteTime(newestFile).Ticks;

        // Skip if unchanged
        if (newestFile == lastFilePath && writeTime == lastWriteTime)
            return;

        lastFilePath = newestFile;
        lastWriteTime = writeTime;

        LoadTexture(newestFile);
    }

    void LoadTexture(string file)
    {
        byte[] data = File.ReadAllBytes(file);

        Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        if (!tex.LoadImage(data))
        {
            Debug.LogWarning("Failed to load image: " + file);
            return;
        }

        rend.material.mainTexture = tex;

        Debug.Log("Updated texture: " + Path.GetFileName(file));
    }
}