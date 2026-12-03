using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class VRPhoneGallery : MonoBehaviour
{
    [Header("Referensi UI Galeri")]
    [SerializeField] private Transform galleryGridContent;
    [SerializeField] private GameObject photoSlotPrefab;
    [SerializeField] private RawImage fullScreenPreview;
    [SerializeField] private int maxPhotos = 30;

    private string galleryFolderPath;
    private List<GameObject> spawnedSlots = new List<GameObject>();
    private List<string> photoFilePaths = new List<string>();

    // Fungsi tambahan di dalam VRPhoneGallery.cs untuk mencegah error path1 null
    private void EnsureGalleryFolderReady()
    {
        if (string.IsNullOrEmpty(galleryFolderPath))
        {
            galleryFolderPath = Path.Combine(Application.persistentDataPath, "VRPhoneGallery");
        }

        if (!Directory.Exists(galleryFolderPath))
        {
            Directory.CreateDirectory(galleryFolderPath);
        }
    }

    void Awake()
    {
        EnsureGalleryFolderReady();
    }

    void Start()
    {
        LoadAllSavedPhotos();
    }

    public void AddPhotoToGallery(Texture2D newPhoto)
    {
        EnsureGalleryFolderReady();

        if (photoFilePaths.Count >= maxPhotos)
        {
            DeletePhotoAt(0);
        }

        string fileName = "IMG_" + System.DateTime.Now.ToString("yyyyMMdd_HHmmss_fff") + ".png";
        string fullPath = Path.Combine(galleryFolderPath, fileName);
        File.WriteAllBytes(fullPath, newPhoto.EncodeToPNG());

        CreateSlotUI(newPhoto, fullPath);
    }

    private void LoadAllSavedPhotos()
    {
        EnsureGalleryFolderReady();

        string[] files = Directory.GetFiles(galleryFolderPath, "*.png")
                                  .OrderBy(f => File.GetCreationTime(f))
                                  .ToArray();

        foreach (string filePath in files)
        {
            byte[] fileData = File.ReadAllBytes(filePath);
            Texture2D tex = new Texture2D(2, 2);
            if (tex.LoadImage(fileData))
            {
                CreateSlotUI(tex, filePath);
            }
        }
    }

    private void CreateSlotUI(Texture2D photoTex, string filePath)
    {
        photoFilePaths.Add(filePath);

        GameObject slot = Instantiate(photoSlotPrefab, galleryGridContent);
        spawnedSlots.Add(slot);

        if (slot.TryGetComponent(out RawImage rawImg))
            rawImg.texture = photoTex;

        if (slot.TryGetComponent(out Button btn) && fullScreenPreview != null)
            btn.onClick.AddListener(() => ShowFullPreview(photoTex));

        Transform deleteBtnObj = slot.transform.Find("DeleteButton");
        if (deleteBtnObj != null && deleteBtnObj.TryGetComponent(out Button deleteBtn))
            deleteBtn.onClick.AddListener(() => DeletePhotoByPath(filePath));
    }

    public void DeletePhotoByPath(string filePath)
    {
        int index = photoFilePaths.IndexOf(filePath);
        if (index != -1) DeletePhotoAt(index);
    }

    private void DeletePhotoAt(int index)
    {
        if (File.Exists(photoFilePaths[index]))
            File.Delete(photoFilePaths[index]);

        if (spawnedSlots[index].TryGetComponent(out RawImage rawImg) && rawImg.texture != null)
            Destroy(rawImg.texture);

        Destroy(spawnedSlots[index]);
        spawnedSlots.RemoveAt(index);
        photoFilePaths.RemoveAt(index);
    }

    public void ShowFullPreview(Texture2D photo)
    {
        if (fullScreenPreview != null)
        {
            fullScreenPreview.gameObject.SetActive(true);
            fullScreenPreview.texture = photo;
        }
    }

    public void CloseFullPreview()
    {
        if (fullScreenPreview != null)
            fullScreenPreview.gameObject.SetActive(false);
    }
}