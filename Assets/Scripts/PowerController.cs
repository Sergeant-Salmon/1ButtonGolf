using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class PowerController : MonoBehaviour
{
    [Header("Shooting")]
    public Slider powerBar;
    public float powerSpeed = 1f;
    public Rigidbody2D ball;
    public Transform aimPivot;
    public float maxShotForce = 8f;

    [Header("Hole Settings")]
    public int par = 3;
    public TMP_Text resultText;
    public TMP_Text completionMessage;
    public GameObject restartButton;

    [Header("Result Colours")]
    public Color holeInOneColour = new Color(1f, 0.75f, 0.1f);
    public Color birdieColour = new Color(0.3f, 1f, 0.4f);
    public Color parColour = Color.white;
    public Color bogeyColour = new Color(1f, 0.35f, 0.25f);

    [Header("Result Animation")]
    public float resultAnimationDuration = 0.3f;
    public float resultStartScale = 0.6f;
    public float resultBounceScale = 1.2f;

    [Header("Effects")]
    public BallEffects ballEffects;
    public Image powerFill;
    public Color lowPowerColour = Color.green;
    public Color mediumPowerColour = Color.yellow;
    public Color highPowerColour = Color.red;
    public ParticleSystem grassParticle;
    public CameraShake cameraShake;
    public ShotImpactRing shotImpactRing;

    [Header("UI")]
    public TMP_Text shotCounterText;
    public TMP_Text actionPromptText;

    [Header("Course")]
    public CourseManager courseManager;

    [Header("Ball Stopping")]
    public float stopSpeed = 0.08f;
    public float stopDelay = 0.7f;

    private int shots = 0;
    private bool charging = false;
    private bool locked = false;
    private bool waitingForBall = false;
    private float stoppedTimer = 0f;
    private TrailRenderer ballTrail;

    private Vector3 resultOriginalScale;
    private Coroutine resultAnimation;

    public float CurrentPower { get; private set; }

    void Awake()
    {
        if (ball != null)
        {
            ballTrail = ball.GetComponentInChildren<TrailRenderer>();

            if (ballTrail != null)
            {
                ballTrail.emitting = false;
                ballTrail.Clear();
            }
        }

        if (resultText != null)
            resultOriginalScale = resultText.transform.localScale;
    }

    void LateUpdate()
    {
        if (actionPromptText == null)
            return;

        bool completed = locked && !waitingForBall && !charging;

        actionPromptText.gameObject.SetActive(!completed);

        if (completed)
            return;

        if (waitingForBall || (ball != null && !ball.simulated))
        {
            actionPromptText.text = "BALL IN MOTION";
        }
        else if (charging)
        {
            actionPromptText.text = "PRESS SPACE TO SHOOT";
        }
        else
        {
            actionPromptText.text = "PRESS SPACE TO LOCK AIM";
        }
    }

    void Update()
    {
        if (waitingForBall)
        {
            if (!ball.simulated) { stoppedTimer = 0f; return; }
            if (ball.linearVelocity.magnitude < stopSpeed)
            {
                stoppedTimer += Time.deltaTime;

                if (stoppedTimer >= stopDelay)
                {
                    waitingForBall = false;
                    stoppedTimer = 0f;
                    StartNextShot();
                }
            }
            else
            {
                stoppedTimer = 0f;
            }

            return;
        }

        if (!charging || locked)
            return;

        float power = Mathf.PingPong(Time.time * powerSpeed, 1f);
        CurrentPower = power;
        powerBar.value = power;

        if (powerFill != null)
        {
            if (power < 0.4f)
                powerFill.color = lowPowerColour;
            else if (power < 0.75f)
                powerFill.color = mediumPowerColour;
            else
                powerFill.color = highPowerColour;
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            locked = true;
            Shoot(powerBar.value);
        }
    }

    public void StartCharging()
    {
        SpiniAudio.Cue(a=>a.aimLock);
        charging = true;
        locked = false;
    }

    void Shoot(float power)
    {
        if (ballTrail != null)
        {
            ballTrail.Clear();
            ballTrail.emitting = true;
        }

        Vector2 direction = aimPivot.right;

        AimController aim = aimPivot.GetComponent<AimController>();

        if (aim != null)
            aim.HideAim();

        ball.AddForce(
            direction * power * maxShotForce,
            ForceMode2D.Impulse
        );

        if (powerFill != null)
            powerFill.color = Color.white;

        if (grassParticle != null)
            grassParticle.gameObject.SetActive(true);

        if (ballEffects != null)
            ballEffects.PlayShotEffect(power);

        if (cameraShake != null)
            cameraShake.ShotShake(power);
        
        if (shotImpactRing != null)
            shotImpactRing.PlayRing(ball.position, power);

        shots++;
        UpdateShotCounter();

        charging = false;
        waitingForBall = true;
        stoppedTimer = 0f;
    }

    void StartNextShot()
    {
        if (courseManager != null && courseManager.CheckExhausted()) return;
        if (ballTrail != null)
        {
            ballTrail.emitting = false;
            ballTrail.Clear();
        }

        charging = false;
        locked = false;

        if (grassParticle != null)
            grassParticle.gameObject.SetActive(false);

        AimController aim = aimPivot.GetComponent<AimController>();

        if (aim != null)
            aim.ResetAim();

        Debug.Log("Ball stopped. Ready for the next shot.");
    }

    void UpdateShotCounter()
    {
        if (shotCounterText != null)
            shotCounterText.text = "SHOTS " + shots;
        if (courseManager != null) courseManager.UpdateStrokeHUD(shots);
    }

    public void CompleteHole()
    {
        if (locked && !waitingForBall && !charging)
        {
            if (restartButton != null && restartButton.activeSelf)
                return;
        }

        charging = false;
        locked = true;
        waitingForBall = false;

        ball.linearVelocity = Vector2.zero;
        ball.angularVelocity = 0f;

        string result;
        Color resultColour;

        if (shots == 1)
        {
            result = "HOLE IN ONE!";
            resultColour = holeInOneColour;
        }
        else if (shots < par)
        {
            result = "BIRDIE!";
            resultColour = birdieColour;
        }
        else if (shots == par)
        {
            result = "PAR!";
            resultColour = parColour;
        }
        else
        {
            result = "BOGEY!";
            resultColour = bogeyColour;
        }

        if (completionMessage != null)
        {
            completionMessage.gameObject.SetActive(true);
            completionMessage.text =
                "HOLE COMPLETED!\nShots: " + shots;
        }

        if (resultText != null)
        {
            resultText.gameObject.SetActive(true);
            resultText.text = result;
            resultText.color = resultColour;

            if (resultAnimation != null)
                StopCoroutine(resultAnimation);

            resultAnimation = StartCoroutine(AnimateResultText());
        }

        if (restartButton != null)
            restartButton.SetActive(true);

        if (courseManager != null)
            courseManager.CompleteCurrentHole(shots);

        Debug.Log(result + " Completed in " + shots + " shots.");
    }

    IEnumerator AnimateResultText()
    {
        Transform textTransform = resultText.transform;

        textTransform.localScale =
            resultOriginalScale * resultStartScale;

        float elapsed = 0f;
        float halfDuration = resultAnimationDuration * 0.65f;

        while (elapsed < halfDuration)
        {
            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(elapsed / halfDuration);
            float easedProgress = 1f - Mathf.Pow(1f - progress, 3f);

            float scale = Mathf.Lerp(
                resultStartScale,
                resultBounceScale,
                easedProgress
            );

            textTransform.localScale = resultOriginalScale * scale;

            yield return null;
        }

        elapsed = 0f;

        float settleDuration = resultAnimationDuration * 0.35f;

        while (elapsed < settleDuration)
        {
            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(elapsed / settleDuration);
            float easedProgress = Mathf.SmoothStep(0f, 1f, progress);

            float scale = Mathf.Lerp(
                resultBounceScale,
                1f,
                easedProgress
            );

            textTransform.localScale = resultOriginalScale * scale;

            yield return null;
        }

        textTransform.localScale = resultOriginalScale;
        resultAnimation = null;
    }

    public void AddPenaltyStroke()
    {
        shots++;
        UpdateShotCounter();

        if (courseManager != null)
        {
            courseManager.ResetStreak();
        }

        Debug.Log("Water hazard! Penalty stroke added.");
    }

    public void PrepareForHole(int newPar, Vector3 startPosition)
    {
        if (ballTrail != null)
        {
            ballTrail.emitting = false;
            ballTrail.Clear();
        }

        if (resultAnimation != null)
        {
            StopCoroutine(resultAnimation);
            resultAnimation = null;
        }

        if (resultText != null)
        {
            resultText.transform.localScale = resultOriginalScale;
        }

        par = newPar;
        shots = 0;

        charging = false;
        locked = false;
        waitingForBall = false;
        stoppedTimer = 0f;
        CurrentPower = 0f;

        ball.linearVelocity = Vector2.zero;
        ball.angularVelocity = 0f;
        ball.simulated = true;
        ball.position = startPosition;

        TrailRenderer trail = ball.GetComponent<TrailRenderer>();

        if (trail != null)
        {
            trail.Clear();
        }

        ball.position = startPosition;

        if (trail != null)
        {
            StartCoroutine(ResetBallTrail(trail));
        }

        if (ballEffects != null)
            ballEffects.enabled = true;

        if (powerBar != null)
            powerBar.value = 0f;

        if (powerFill != null)
            powerFill.color = lowPowerColour;

        if (completionMessage != null)
            completionMessage.gameObject.SetActive(false);

        if (resultText != null)
            resultText.gameObject.SetActive(false);

        if (restartButton != null)
            restartButton.SetActive(false);

        UpdateShotCounter();

        AimController aim = aimPivot.GetComponent<AimController>();

        if (aim != null)
            aim.ResetAim();

        Debug.Log("Prepared next hole. Par: " + par);
    }

    private IEnumerator ResetBallTrail(TrailRenderer trail)
    {
        trail.emitting = false;
        trail.Clear();

        yield return new WaitForEndOfFrame();

        trail.Clear();
        trail.emitting = false;
    }
}