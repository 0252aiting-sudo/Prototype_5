
using UnityEngine;
using UnityEngine.UI;

public class DifficultyButtonX : MonoBehaviour
{
    private Button button;
    private GameManagerX gameManagerX;

    public int difficulty;

    void Start()
    {
        GameObject managerObject = GameObject.Find("Game Manager");

        if (managerObject == null)
        {
            Debug.LogError("Cannot find Game Manager!");
            return;
        }

        gameManagerX = managerObject.GetComponent<GameManagerX>();
        button = GetComponent<Button>();

        if (gameManagerX == null || button == null)
        {
            Debug.LogError("GameManagerX or Button component is missing!");
            return;
        }

        button.onClick.AddListener(SetDifficulty);
    }

    void SetDifficulty()
    {
        Debug.Log(button.gameObject.name + " was clicked");

        gameManagerX.StartGame(difficulty);
    }

    void OnDestroy()
    {
        if (button != null)
        {
            button.onClick.RemoveListener(SetDifficulty);
        }
    }
}
