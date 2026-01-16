using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[DefaultExecutionOrder(1000)]
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    private string playerName;
    public TMP_InputField nameInput;

    public void Awake()
    {
        // start of new code
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        // end of new code

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

<<<<<<< Updated upstream
    public void StartGame()
    {
        SceneManager.LoadScene(1);
    }
=======
    public void PlayerName(string player)
    {
        GameManager.Instance.playerName = player;
    }
    public void StartGame()
    {
        SceneManager.LoadScene(1);
    }
>>>>>>> Stashed changes

    public void saveName(TMP_InputField name)
    {
        playerName = name.text;
        StartGame();
    }

}
