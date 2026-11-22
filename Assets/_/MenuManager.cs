using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    [SerializeField] private string listaSceneName = "Listas";

    public void GoToLista()
    {
        SceneManager.LoadScene(listaSceneName);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}