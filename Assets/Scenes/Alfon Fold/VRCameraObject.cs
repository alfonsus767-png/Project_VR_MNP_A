using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(XRGrabInteractable))]
public class VRCameraObject : MonoBehaviour
{
    [Header("Komponen Kamera & Preview")]
    [Tooltip("Komponen Camera yang menjadi lensa kamera VR")]
    [SerializeField] private Camera lensCamera;
    [Tooltip("Objek layar Quad/Canvas di belakang bodi kamera")]
    [SerializeField] private GameObject viewfinderScreen;
    [Tooltip("Matikan layar otomatis saat kamera dilepas/ditaruh untuk menghemat performa Quest")]
    [SerializeField] private bool powerOffWhenReleased = true;

    [Header("Pengaturan Hasil Jepretan")]
    [SerializeField] private int photoWidth = 1024;
    [SerializeField] private int photoHeight = 1024;
    [SerializeField] private float cooldownTime = 0.5f;

    [Header("Efek Jepretan (Opsional)")]
    [SerializeField] private AudioSource shutterAudio;
    [SerializeField] private Light flashLight;
    [SerializeField] private float flashDuration = 0.1f;

    [Header("Event Hasil Foto")]
    [Tooltip("Hubungkan ke fungsi penerima Texture2D (misal: InGamePhotoGallery.AddPhotoToGallery)")]
    public UnityEvent<Texture2D> onPhotoCaptured;

    private XRGrabInteractable grabInteractable;
    private bool canTakePhoto = true;

    void Awake()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();

        if (flashLight != null)
            flashLight.enabled = false;

        if (powerOffWhenReleased)
            SetCameraPower(false);
    }

    void OnEnable()
    {
        if (grabInteractable != null)
        {
            grabInteractable.selectEntered.AddListener(OnCameraGrabbed);
            grabInteractable.selectExited.AddListener(OnCameraReleased);
            grabInteractable.activated.AddListener(OnTriggerPressed);
        }
    }

    void OnDisable()
    {
        if (grabInteractable != null)
        {
            grabInteractable.selectEntered.RemoveListener(OnCameraGrabbed);
            grabInteractable.selectExited.RemoveListener(OnCameraReleased);
            grabInteractable.activated.RemoveListener(OnTriggerPressed);
        }
    }

    private void OnCameraGrabbed(SelectEnterEventArgs args)
    {
        if (powerOffWhenReleased)
            SetCameraPower(true);
    }

    private void OnCameraReleased(SelectExitEventArgs args)
    {
        if (powerOffWhenReleased)
            SetCameraPower(false);
    }

    // Otomatis terpanggil jika pemain menekan Trigger saat memegang kamera
    private void OnTriggerPressed(ActivateEventArgs args)
    {
        CapturePhoto();
    }

    public void SetCameraPower(bool isOn)
    {
        if (lensCamera != null)
            lensCamera.enabled = isOn;

        if (viewfinderScreen != null)
            viewfinderScreen.SetActive(isOn);
    }

    // Fungsi PUBLIC: Bisa dipanggil dari tombol Trigger controller MAUPUN tombol UI/3D di bodi kamera
    public void CapturePhoto()
    {
        if (!canTakePhoto || lensCamera == null) return;
        StartCoroutine(CaptureRoutine());
    }

    private IEnumerator CaptureRoutine()
    {
        canTakePhoto = false;

        // 1. Putar suara jepretan & nyalakan lampu flash
        if (shutterAudio != null)
            shutterAudio.Play();

        if (flashLight != null)
            flashLight.enabled = true;

        // Tunggu akhir frame agar pencahayaan flash ikut terekam dalam foto
        yield return new WaitForEndOfFrame();

        // 2. Tangkap gambar dari Lens Camera tanpa merusak RenderTexture preview
        RenderTexture previousRT = lensCamera.targetTexture;
        RenderTexture tempRT = new RenderTexture(photoWidth, photoHeight, 24);

        lensCamera.targetTexture = tempRT;
        lensCamera.Render();

        RenderTexture.active = tempRT;
        Texture2D capturedTexture = new Texture2D(photoWidth, photoHeight, TextureFormat.RGB24, false);
        capturedTexture.ReadPixels(new Rect(0, 0, photoWidth, photoHeight), 0, 0);
        capturedTexture.Apply();

        // Kembalikan layar preview seperti semula
        lensCamera.targetTexture = previousRT;
        RenderTexture.active = null;
        Destroy(tempRT);

        // 3. Kirim hasil foto (Texture2D) ke Galeri atau objek lain yang terhubung
        onPhotoCaptured?.Invoke(capturedTexture);

        // 4. Matikan lampu flash & tunggu cooldown
        if (flashLight != null)
        {
            yield return new WaitForSeconds(flashDuration);
            flashLight.enabled = false;
        }

        yield return new WaitForSeconds(cooldownTime);
        canTakePhoto = true;
    }
}