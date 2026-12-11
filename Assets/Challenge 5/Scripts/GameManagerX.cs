
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManagerX : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI gameOverText;
    public TextMeshProUGUI timerText;

    public GameObject titleScreen;
    public Button restartButton;

    public List<GameObject> targetPrefabs;

    private int score;
    private float spawnRate = 1.5f;
    private float timeLeft = 60f;

    public bool isGameActive;

    private float spaceBetweenSquares = 2.5f;
    private float minValueX = -3.75f;
    private float minValueY = -3.75f;

    // Start game with selected difficulty
    public void StartGame(int difficulty)
    {
        if (isGameActive)
            return;

        // Stop any previous spawning coroutine
        StopAllCoroutines();

        // Set spawn speed according to difficulty
        switch (difficulty)
        {
            case 1: // Easy
                spawnRate = 1.5f;
                break;

            case 2: // Medium
                spawnRate = 0.75f;
                break;

            case 3: // Hard
                spawnRate = 0.5f;
                break;

            default:
                spawnRate = 1.5f;
                break;
        }

        score = 0;
        timeLeft = 60f;
        isGameActive = true;

        UpdateScore(0);
        timerText.text = "Time: 60";

        gameOverText.gameObject.SetActive(false);
        restartButton.gameObject.SetActive(false);
        titleScreen.SetActive(false);

        StartCoroutine(SpawnTarget());
    }

    // Countdown timer
    void Update()
    {
        if (!isGameActive)
            return;

        timeLeft -= Time.deltaTime;

        if (timeLeft <= 0)
        {
            timeLeft = 0;
            timerText.text = "Time: 0";
            GameOver();
            return;
        }

        timerText.text = "Time: " + Mathf.CeilToInt(timeLeft);
    }

    // Spawn targets while the game is active
    IEnumerator SpawnTarget()
    {
        while (isGameActive)
        {
            yield return new WaitForSeconds(spawnRate);

            if (!isGameActive)
                yield break;

            if (targetPrefabs == null || targetPrefabs.Count == 0)
            {
                Debug.LogWarning("Please add target prefabs in the Inspector.");
                yield break;
            }

            int index = Random.Range(0, targetPrefabs.Count);

            Instantiate(
                targetPrefabs[index],
                RandomSpawnPosition(),
                targetPrefabs[index].transform.rotation
            );
        }
    }

    // Generate random target position
    Vector3 RandomSpawnPosition()
    {
        float spawnPosX =
            minValueX + RandomSquareIndex() * spaceBetweenSquares;

        float spawnPosY =
            minValueY + RandomSquareIndex() * spaceBetweenSquares;

        return new Vector3(spawnPosX, spawnPosY, 0);
    }

    // Generate random square index from 0 to 3
    int RandomSquareIndex()
    {
        return Random.Range(0, 4);
    }

    // Update score
    public void UpdateScore(int scoreToAdd)
    {
        score += scoreToAdd;
        scoreText.text = "Score: " + score;
    }

    // Game over
    public void GameOver()
    {
        if (!isGameActive)
            return;

        isGameActive = false;

        gameOverText.gameObject.SetActive(true);
        restartButton.gameObject.SetActive(true);
    }

    // Restart current scene
    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
