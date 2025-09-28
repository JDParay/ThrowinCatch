using UnityEngine;
using UnityEngine.UI;

public class HandSkills : MonoBehaviour
{
    public Transform holdPoint;
    public GameObject ballPrefab;
    public float chargeRate = 15f;
    public float maxPower = 30f;

    [Header("Throw Force Settings")]
    public float minThrowForce = 5f;
    public float maxThrowForce = 30f;
    public Vector3 throwDirection = new Vector3(0, 0.5f, 1f);

    [Header("UI")]
    public Slider powerSlider;
    public Image fillImage;
    public Gradient chargeGradient;

    private GameObject currentBall;
    private Rigidbody ballRb;
    private float chargePower;
    private bool isHolding = false;

    void Start()
    {
        SpawnBall();

        if (powerSlider != null)
        {
            powerSlider.minValue = 0;
            powerSlider.maxValue = maxPower;
            powerSlider.value = 0;
        }
    }

    void Update()
    {
        if (currentBall == null) return;

        if (isHolding)
        {
            currentBall.transform.position = holdPoint.position;
            currentBall.transform.rotation = holdPoint.rotation;

            if (Input.GetMouseButton(0))
            {
                chargePower += chargeRate * Time.deltaTime;
                chargePower = Mathf.Clamp(chargePower, 0, maxPower);

                if (powerSlider != null)
                {
                    powerSlider.value = chargePower;
                    if (fillImage != null)
                        fillImage.color = chargeGradient.Evaluate(chargePower / maxPower);
                }
            }

            if (Input.GetMouseButtonUp(0))
            {
                ThrowBall();
            }
        }
    }
    public void SpawnBall()
    {
        currentBall = Instantiate(ballPrefab, holdPoint.position, holdPoint.rotation);
        currentBall.transform.SetParent(holdPoint);
        ballRb = currentBall.GetComponent<Rigidbody>();
        ballRb.isKinematic = true;
        isHolding = true;
        chargePower = 0f;

        if (powerSlider != null) powerSlider.value = 0;
        if (fillImage != null) fillImage.color = chargeGradient.Evaluate(0f);
    }

    private void ThrowBall()
    {
        currentBall.transform.SetParent(null);
        ballRb.isKinematic = false;

        float throwStrength = Mathf.Lerp(minThrowForce, maxThrowForce, chargePower / maxPower);

        Vector3 dir = Camera.main.transform.TransformDirection(throwDirection).normalized;

        ballRb.AddForce(dir * throwStrength, ForceMode.Impulse);

        isHolding = false;

        if (powerSlider != null) powerSlider.value = 0;
        if (fillImage != null) fillImage.color = chargeGradient.Evaluate(0f);
    }

    public void CatchFail()
    {
        GameManager.instance.LoseLife();

        if (currentBall != null)
            Destroy(currentBall);

        Invoke(nameof(SpawnBall), 1f);
    }
    
    public void CatchSuccess()
    {
        if (currentBall != null)
            Destroy(currentBall);
    }

}
