using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ResultsPodium : MonoBehaviour
{
    [SerializeField] private Text songTitleText;
    [SerializeField] private Text currentScoreText;
    [SerializeField] private Text firstPlaceText;
    [SerializeField] private Text secondPlaceText;
    [SerializeField] private Text thirdPlaceText;

    [SerializeField] private string gameplaySceneName = "Gameplay";
    [SerializeField] private string listaSceneName = "Lista";
    [SerializeField] private string menuSceneName = "Menu";

    private void Start()
    {
        int songIndex = SongResultData.LastSongIndex;

        if (songTitleText != null)
        {
            songTitleText.text = GetSongName(songIndex);
        }

        if (currentScoreText != null)
        {
            currentScoreText.text = "TU PUNTUACION: " + SongResultData.LastScore;
        }

        List<int> podium = SongResultData.GetTopScores(songIndex);

        if (firstPlaceText != null) firstPlaceText.text = "1° - " + podium[0] + " pts";
        if (secondPlaceText != null) secondPlaceText.text = "2° - " + podium[1] + " pts";
        if (thirdPlaceText != null) thirdPlaceText.text = "3° - " + podium[2] + " pts";
    }

    private string GetSongName(int index)
    {
        switch (index)
        {
            case 0: return "ESTRELLITA";
            case 1: return "HIMNO A LA ALEGRIA";
            case 2: return "FELIZ CUMPLEANOS";
            default: return "CANCION";
        }
    }

    public void RetrySong()
    {
        SceneManager.LoadScene(gameplaySceneName);
    }

    public void GoToLista()
    {
        SceneManager.LoadScene(listaSceneName);
    }

    public void GoToMenu()
    {
        SceneManager.LoadScene(menuSceneName);
    }
}