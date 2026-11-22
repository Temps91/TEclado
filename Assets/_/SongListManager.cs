using UnityEngine;
using UnityEngine.SceneManagement;

public class SongListManager : MonoBehaviour
{
    public static int SelectedSongIndex = 0;

    [SerializeField] private string gameplaySceneName = "SampleScene";
    [SerializeField] private string menuSceneName = "Menu";

    public void SelectSong(int songIndex)
    {
        SelectedSongIndex = songIndex;
        SceneManager.LoadScene(gameplaySceneName);
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene(menuSceneName);
    }
}