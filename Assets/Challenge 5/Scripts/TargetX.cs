
using System.Collections;
using UnityEngine;

public class TargetX : MonoBehaviour
{
    private Rigidbody rb;
    private GameManagerX gameManagerX;

    public int pointValue;
    public GameObject explosionFx;
    public float timeOnScreen = 1.0f;

    private float minValueX = -3.75f;
    private float minValueY = -3.75f;
    private float spaceBetweenSquares = 2.5f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        GameObject managerObject = GameObject.Find("Game Manager");

        if (managerObject != null)
        {
            gameManagerX = managerObject.GetComponent<GameManagerX>();
        }

        if (gameManagerX == null)
        {
            Debug.LogError("GameManagerX could not be found!");
            return;
        }

        transform.position = RandomSpawnPosition();

        StartCoroutine(RemoveObjectRoutine());
    }

    // Destroy target only when clicked
    private void OnMouseDown()
    {
        if (gameManagerX == null || !gameManagerX.isGameActive)
            return;

        gameManagerX.UpdateScore(pointValue);

        Explode();

        Destroy(gameObject);
    }

    // Generate random spawn position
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

    // Handle Sensor collision
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Sensor"))
        {
            if (!gameObject.CompareTag("Bad"))
            {
                if (gameManagerX != null && gameManagerX.isGameActive)
                {
                    gameManagerX.GameOver();
                }
            }

            Destroy(gameObject);
        }
    }

    // Create explosion effect
    void Explode()
    {
        if (explosionFx != null)
        {
            Instantiate(
                explosionFx,
                transform.position,
                explosionFx.transform.rotation
            );
        }
    }

    // Move target toward Sensor after a delay
    IEnumerator RemoveObjectRoutine()
    {
        yield return new WaitForSeconds(timeOnScreen);

        if (gameManagerX != null && gameManagerX.isGameActive)
        {
            transform.Translate(Vector3.forward * 5, Space.World);
        }
    }
}
