using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [Header("Nama Scene")]
    [SerializeField] private string gameSceneName = "Alfons";
    [SerializeField] private string mainMenuSceneName = "Mainmenu";

    // Panggil fungsi ini pada tombol Play/Start di Main Menu
    public void PlayGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(gameSceneName);
    }

    // Panggil fungsi ini pada tombol Main Menu di dalam Pause Panel
    public void BackToMainMenu()
    {
        // Sangat penting: kembalikan waktu ke normal sebelum pindah scene dari Pause Menu
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }

    // Panggil fungsi ini pada tombol Quit/Exit
    public void QuitGame()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}