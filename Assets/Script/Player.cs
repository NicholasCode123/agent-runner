using System.Runtime.InteropServices;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SocialPlatforms.Impl;
public class PlayerController : MonoBehaviour
{
    public Rigidbody rb;
    public RunnerAgent agent;
    private Vector3 initialPosition;
    public UIManager uiManager;
    public TileManager tileManager;
    public AudioSource bgmSource;
    public AudioSource sfxSource;
    public BoxCollider bodyCollider;
    public AudioClip bgmMusic;
    public AudioClip jumpSFX;
    public AudioClip rollSFX;
    public AudioClip gameOverSFX;
    public Animator anim;
    private float[] lanePositions = new float[] { 0.1f, 0.75f, 1.6f };
    private int currentLane = 2;
    private bool isGrounded = true;
    private bool isRolling = false;
    public int CurrentLane => currentLane;
    public bool IsGrounded => isGrounded;
    public bool IsRolling => isRolling;
    public float laneChangeSpeed;
    public float runSpeed;   
    public float jumpForce;

    private int score = 0;

    public bool restartGame;
    private int bestScore = 0;
    private float scoreTimer = 0f;
    public float scoreInterval = 0.5f;


    private Vector3 normalSize;
    private Vector3 normalCenter;

    private void Awake()
    {
        Screen.SetResolution(1920, 1080, FullScreenMode.Windowed);
        initialPosition = transform.position;
        normalSize = bodyCollider.size;
        normalCenter = bodyCollider.center;
        

        
    }


    private void Start()
    {
        anim.SetFloat("Speed", 1f);

        bgmSource.clip = bgmMusic;
        bgmSource.Play();
    }


    void Update()
    {


        scoreTimer += Time.deltaTime;

        if (uiManager.gameIsPlaying == true)
        {

            if (scoreTimer >= scoreInterval)
            {
                score++;
                scoreTimer = 0f;
                uiManager.scoreText.text = "Score : " + score;
                uiManager.pauseScoreText.text = uiManager.scoreText.text;


            }
        }



        //Vector3 targetPosition = transform.position;
        if (Keyboard.current.aKey.wasPressedThisFrame || Keyboard.current.leftArrowKey.wasPressedThisFrame)
        {
            MoveLeft();

        }
        else if (Keyboard.current.dKey.wasPressedThisFrame || Keyboard.current.rightArrowKey.wasPressedThisFrame)
        {
            MoveRight();
        }
        else if ((Keyboard.current.sKey.wasPressedThisFrame ||
          Keyboard.current.downArrowKey.wasPressedThisFrame) && !isRolling)
        {
            Roll();
        }
        else if (Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.upArrowKey.wasPressedThisFrame)
        {

            Jump();

        }

        if (rb.linearVelocity.y < -0.2f)
        {
            anim.SetBool("Fall", true);
        }
        else
        {
            anim.SetBool("Fall", false);
        }
        //SC.prediction = "";


        //targetPosition.x = lanePositions[currentLane];
        //targetPosition.z += forwardSpeed * Time.deltaTime;
        //transform.position = Vector3.Lerp(transform.position, targetPosition, laneChangeSpeed * Time.deltaTime);
    }
    

    void FixedUpdate()
    {
        Vector3 p = transform.position;
        p.x = Mathf.Lerp(p.x, lanePositions[currentLane], laneChangeSpeed * Time.fixedDeltaTime);
        p.z += runSpeed * Time.fixedDeltaTime;
        transform.position = p;
    }
    public void MoveLeft()
    {
        ChangeLane(-1);
    }

    public void MoveRight()
    {
        ChangeLane(1);
    }

    public void Jump()
    {
        if (!isGrounded || isRolling)
            return;

        sfxSource.PlayOneShot(jumpSFX);

        Vector3 v = rb.linearVelocity;
        v.y = jumpForce;
        rb.linearVelocity = v;

        anim.SetBool("Jump", true);
        anim.SetBool("Hang", false);

        isGrounded = false;
    }

    public void Roll()
    {
        if (isRolling)
            return;

        isRolling = true;

        sfxSource.PlayOneShot(rollSFX);
        anim.SetBool("Roll", true);

        bodyCollider.size = new Vector3(
            normalSize.x, 0.84f, normalSize.z
        );

        bodyCollider.center = new Vector3(
            normalCenter.x, 0.41f, normalCenter.z
        );

        Invoke(nameof(cancelRoll), 0.3f);
    }

    public void cancelRoll()
    {
        anim.SetBool("Roll", false);

        bodyCollider.size = normalSize;
        bodyCollider.center = normalCenter;

        isRolling = false;
    }
    public void ChangeLane(int direction)
    {

        currentLane += direction;
        currentLane = Mathf.Clamp(currentLane, 0, lanePositions.Length - 1);
    }

    public void ResetRunner()
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        currentLane = 2;
        transform.position = initialPosition;
        isGrounded = true;
        isRolling = false;

        bodyCollider.size = normalSize;
        bodyCollider.center = normalCenter;

        anim.SetBool("Jump", false);
        anim.SetBool("Hang", false);
        anim.SetBool("Fall", false);
        anim.SetBool("Roll", false);


        CancelInvoke(nameof(cancelRoll));
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
            anim.SetBool("Jump", false);
        }


        if (collision.gameObject.CompareTag("Obstacle") || collision.transform.parent.CompareTag("Obstacle"))
        {

            sfxSource.PlayOneShot(gameOverSFX);
            restartGame = true;
            print(restartGame);

            //Time.timeScale = 0f;
            //uiManager.gameOverMenu.SetActive(true);
            //uiManager.hudMenu.SetActive(false);

            agent.HandleObstacleCollision();

            if (bestScore < score)
            {
                bestScore = score;
            }
            //ResetRunner();
            //tileManager.ResetTrack();

            uiManager.bestScoreText.text = "Best Score : " + bestScore;
            score = 0;
            uiManager.scoreText.text = "Score : " + score;
        }
    }
}