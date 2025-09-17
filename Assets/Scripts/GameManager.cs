using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GameObject playerPrefab;
    public GameObject meteorPrefab;
    public GameObject bigMeteorPrefab;
    public GameObject orbitterPrefab;

    public bool gameOver = false;

    public int meteorCount = 0;
    private PlayerInput playerInput;
    // Start is called before the first frame update
    void Awake()
    {
        Instantiate(playerPrefab, transform.position, Quaternion.identity);
        InvokeRepeating("SpawnMeteor", 1f, 2f);
        playerInput = playerPrefab.GetComponent<PlayerInput>();
    }

    private void OnEnable()
    {
        playerInput.OnRestartEvent += PlayerInput_OnRestartEvent;
    }

    private void OnDisable()
    {
        playerInput.OnRestartEvent -= PlayerInput_OnRestartEvent;
    }

    // Update is called once per frame
    void Update()
    {
        if (gameOver)
        {
            CancelInvoke();
        }



        if (meteorCount == 5)
        {
            BigMeteor();
        }
    }

    private void PlayerInput_OnRestartEvent()
    {
        if (gameOver)
        {
            SceneManager.LoadScene("Week5Lab");
        }
    }
    void SpawnMeteor()
    {
        GameObject toInstantiate = (Random.Range(0, 2) == 0) ? meteorPrefab : orbitterPrefab;
        Instantiate(toInstantiate, new Vector3(Random.Range(-8, 8), 7.5f, 0), Quaternion.identity);
    }

    void BigMeteor()
    {
        meteorCount = 0;
        Instantiate(bigMeteorPrefab, new Vector3(Random.Range(-8, 8), 7.5f, 0), Quaternion.identity);
    }
}
