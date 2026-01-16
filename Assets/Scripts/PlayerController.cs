using TMPro;
using Unity.Android.Gradle.Manifest;
using UnityEditor.SearchService;
using UnityEditor.Timeline;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;
using UnityEngine.SceneManagement;

//A lot of the game functions under PlayerContoller, including the UI
//This approach should not be implemented in future projects

public class PlayerController : MonoBehaviour
{
    // ENCAPSULATION
    private const float gravity = 9.8f;
    private float speed = 5.0f;
    private float attackHeight = 1.0f;
    bool gameOver;

    //Rotation speed has to be extremely fast for instantaneous direction change or there will be glitching when changing directions
    private float rotSpeed = 200.0f; 

    private float horizontalInput;
    private float verticalInput;
    private Vector3 moveDirection;
    private Quaternion targetRotation;

    //UI Variables
    public TextMeshProUGUI timerText;
    public float timeRemaining = 5.0f;

    public TextMeshProUGUI shardText;
    public int shardsCollected;
    public int shardsRemaining = 20;

    public TextMeshProUGUI gameOverText;
    private Vector3 front;

    public GameObject resetButton;

    //Attack Prefab
    public GameObject attackPrefab;
    public GameObject collectPrefab;

    //Using Rigidbody to control direction facing
    private Rigidbody playerRb;
    private CharacterController characterController;
    private Animator playerAnim;
    private GameObject cameraFocus;

    private SpawnManager spawnManager;
    private GameManager instance;

    private void Awake()
    {
        resetButton.SetActive(false);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameOver = false;

        playerRb = GetComponent<Rigidbody>();
        characterController = GetComponent<CharacterController>();
        playerAnim = GetComponent<Animator>();
        cameraFocus = GameObject.Find("Main Camera");
        spawnManager = FindFirstObjectByType<SpawnManager>();
 
        shardsCollected = 0;
        SetShardsText();
    }

    void SetTimerText()
    {
        if (timeRemaining > 0 && !gameOver)
        {
            timerText.text = "Time Remaining: " + Mathf.FloorToInt(timeRemaining -= Time.deltaTime).ToString();
        }
        else if (timeRemaining <= 0)
        {  
            gameOverText.text = "Game Over!";
            timerText.text = "Time Remaining: 0" ;
            GameOver();
        }
    }

    // Update is called once per frame
    void Update()
    {  

        if (gameOver == false)            
        { 
            if (GameObject.FindWithTag("Attack") == null)
            {
                Move();
            }

            if (Input.GetKeyDown(KeyCode.Space))
            {
                AttackAction();
            }  
        }
    }

    private void LateUpdate()
    {
        SetTimerText();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Shard"))
        {
            Instantiate(collectPrefab, other.transform.position, collectPrefab.transform.rotation);
            other.gameObject.SetActive(false);
            UpdateShards(1);
        }
    }

    private void SetShardsText()
    {
        shardText.text = "Shards Collected: " + shardsCollected.ToString() + "/" + shardsRemaining.ToString();

        if (shardsCollected >= shardsRemaining)
        {
            gameOverText.text = "You Win!";
            GameOver();
        }
    }

    private void UpdateShards(int shards)
    {
        shardsCollected += shards;
        SetShardsText();
    }

    public void Move()
    {

            horizontalInput = Input.GetAxis("Horizontal");
            verticalInput = Input.GetAxis("Vertical");

            // Camera's direction vectors *****
            Vector3 cameraForward = cameraFocus.transform.forward;
            Vector3 cameraRight = cameraFocus.transform.right;

            // Movement is based off camera view, rather than player
            // This ensures movement stays flat on the ground and prevents vertical movement
            cameraForward.y = 0f;
            cameraRight.y = 0f;
            cameraForward.Normalize();
            cameraRight.Normalize();
            //*******

            //Movement determined by camera and input
            moveDirection = cameraForward * verticalInput + cameraRight * horizontalInput;
            moveDirection.Normalize(); // Normalize to ensure consistent speed when moving diagonally

            if (moveDirection != Vector3.zero)
            {
                //Rotation determined by movement direction
                targetRotation = Quaternion.LookRotation(moveDirection);
            }

            playerAnim.SetFloat("Speed_f", moveDirection.sqrMagnitude);

            //Rotate in direction of movement
            characterController.transform.rotation = Quaternion.Slerp(characterController.transform.rotation, targetRotation, rotSpeed * Time.deltaTime);

            //Move
            characterController.Move(moveDirection * speed * Time.deltaTime);

            // Keeps character on the ground
            characterController.Move(Vector3.down * gravity * Time.deltaTime);

    }

    public void AttackAction()
    {
        if (GameObject.FindWithTag("Attack") == null)
        { 
            //Launch a projectile/attack from the player
            //playerAnim.SetTrigger("Shoot_b");
            Instantiate(attackPrefab, transform.position + transform.forward + Vector3.up * attackHeight, transform.rotation * Quaternion.Euler(0f, 90f, 90));
        }
    }

    private void GameOver()
    {
        gameOver = true;
        spawnManager.spawning = false;
        resetButton.SetActive(true);
    }

    public void ResetGame()
    {
        instance.StartGame();
    }

<<<<<<< Updated upstream
=======
    // ABSTRACTION
>>>>>>> Stashed changes
    public void StartGame()
    {
        SceneManager.LoadScene(1);
    }
}
