using UnityEngine;

public class TabletScreenController : MonoBehaviour
{
    [Header("Objek Layar Kamera")]
    [SerializeField] private GameObject layarPreview3D; // Tarik objek "Layar" ke sini
    [SerializeField] private GameObject cameraModePanel; // Tarik "CameraModePanel" ke sini
    [SerializeField] private Camera cameraLens;          // Tarik "Camera_Lens" ke sini

    [Header("Objek Layar Galeri")]
    [SerializeField] private GameObject galleryModePanel; // Tarik "GalleryModePanel" ke sini

    void Start()
    {
        ShowCameraMode();
    }

    public void ShowCameraMode()
    {
        if (layarPreview3D != null) layarPreview3D.SetActive(true);
        if (cameraModePanel != null) cameraModePanel.SetActive(true);
        if (galleryModePanel != null) galleryModePanel.SetActive(false);
        if (cameraLens != null) cameraLens.enabled = true;
    }

    public void ShowGalleryMode()
    {
        if (layarPreview3D != null) layarPreview3D.SetActive(false);
        if (cameraModePanel != null) cameraModePanel.SetActive(false);
        if (galleryModePanel != null) galleryModePanel.SetActive(true);
        if (cameraLens != null) cameraLens.enabled = false;
    }
}