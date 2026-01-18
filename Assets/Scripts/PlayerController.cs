using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    private float defaultSpeed;
    private float actualSpeed;
    private float slowAmount = 0.5f;
    private bool isHikingShoeActive = false;
    private float hikingShoeTimer = 0f;

    public int coin = 0;
    public int burnedMoneyPoints = 0;

    private Rigidbody2D rb;
    private Vector2 movement;

    public Animator animator;

    public TMP_Text hikingShoeTimerText;

    public Animator playerAnim;

    private bool isRotate;

    [Header("save system")]
    public Data data;

    [Header("end texts")]
    public ChangeDynamicTextValue resultText;
    public ChangeDynamicTextValue maxResultText;

    [Header("Text settings")]
    public ChangeDynamicTextValue changeDynamicTextValueSpeed;
    public ChangeDynamicTextValue changeDynamicTextValueMoney;
    public ChangeDynamicTextValue changeDynamicTextValueBurned;
    public ChangeDynamicTextValue changeDynamicTextValueTime;

    [Header("EyeAnim")]
    public Animator eyeAnim;

    [Header("Mobile Controls")]
    private bool isMovingLeft = false;
    private bool isMovingRight = false;

    public void SetLeftMove(bool isLeft)
    {
        Debug.Log("bal " + (isLeft ? "beindul" : "leáll"));
        isMovingLeft = isLeft;
    }

    public void SetRightMove(bool isRight)
    {

        Debug.Log("jobb " + (isRight ? "beindul" : "leáll"));
        isMovingRight = isRight;
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        defaultSpeed = moveSpeed;
        UpdateCoinText();
        UpdateBurnedMoneyText();
        UpdateSpeedText(moveSpeed);
    }
    void Update()
    {
        if (isMovingLeft)
            movement.x = -1;
        else if (isMovingRight)
            movement.x = 1;
        else
            movement.x = Input.GetAxis("Horizontal");

        if (isHikingShoeActive)
        {
            hikingShoeTimer -= Time.deltaTime;
            changeDynamicTextValueTime.SetValue(Mathf.CeilToInt(hikingShoeTimer).ToString());

            if (hikingShoeTimer <= 0)
            {
                isHikingShoeActive = false;
                hikingShoeTimerText.text  = "";
                moveSpeed = actualSpeed;
                UpdateSpeedText(moveSpeed);
            }
        }
        if (movement.x > 0 && isRotate)
        {
            transform.localRotation *= Quaternion.Euler(0, 180, 0);
            isRotate = false;
        }
        else if (movement.x < 0 && !isRotate)
        {
            transform.localRotation *= Quaternion.Euler(0, 180, 0);
            isRotate = true;
        }
    }

    void FixedUpdate()
    {
        float xValue = Mathf.Abs(movement.x);
        playerAnim.SetFloat("speed", xValue);
        rb.velocity = new Vector2(movement.x * moveSpeed, rb.velocity.y);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("money"))
        {
            coin++;
            UpdateCoinText();
            if (!isHikingShoeActive)
            {
                moveSpeed -= slowAmount;
                UpdateSpeedText(moveSpeed);
                if (moveSpeed < 1f)
                {
                    moveSpeed = 0f;
                    UpdateSpeedText(moveSpeed);
                    Time.timeScale = 0f;
                    animator.Play("endAnim");
                    int finalMoney = coin - burnedMoneyPoints;

                    if (data.maxResultNumber < finalMoney)
                    {
                        data.maxResultNumber = finalMoney;
                    }
                    SaveSystem.SaveData(data);
                    string result = coin + "-" + burnedMoneyPoints + " = " + finalMoney;
                    resultText.SetValue(result);
                    maxResultText.SetValue(data.maxResultNumber.ToString());
                }
            }
            Destroy(collision.gameObject);
        }
        else if (collision.CompareTag("energyDrink"))
        {
            moveSpeed += 2f;
            UpdateSpeedText(moveSpeed);
            eyeAnim.Play("EyeBrowDown");
            Destroy(collision.gameObject);
        }
        else if (collision.CompareTag("goldWatch"))
        {
            moveSpeed -= 1f;
            UpdateSpeedText(moveSpeed);
            coin += 5;
            UpdateCoinText();
            eyeAnim.Play("EyeBrowDown");

            if (moveSpeed < 1f)
            {
                moveSpeed = 0f;
                UpdateSpeedText(moveSpeed);
                Time.timeScale = 0f;
                animator.Play("endAnim");
                int finalMoney = coin - burnedMoneyPoints;

                if (data.maxResultNumber < finalMoney)
                {
                    data.maxResultNumber = finalMoney;
                }
                SaveSystem.SaveData(data);
                string result = coin + "-" + burnedMoneyPoints + " = " + finalMoney;
                resultText.SetValue(result);
                maxResultText.SetValue(data.maxResultNumber.ToString());
            }


            Destroy(collision.gameObject);
        }
        else if (collision.CompareTag("hikingShoe"))
        {
            if (!isHikingShoeActive)
            {
                actualSpeed = moveSpeed;
                moveSpeed = defaultSpeed;
                UpdateSpeedText(moveSpeed);
            }
            hikingShoeTimer = 5f;
            changeDynamicTextValueTime.SetValue("5");

            isHikingShoeActive = true;
            eyeAnim.Play("EyeBrowDown");
            Destroy(collision.gameObject);
        }
    }

    public void AddBurnedMoneyPoints(int points)
    {
        burnedMoneyPoints += points;
        UpdateBurnedMoneyText();
    }

    void UpdateCoinText()
    {
        changeDynamicTextValueMoney.SetValue(coin.ToString());
    }

    void UpdateBurnedMoneyText()
    {
        changeDynamicTextValueBurned.SetValue(burnedMoneyPoints.ToString());
    }

    void UpdateSpeedText(float speed)
    {
        changeDynamicTextValueSpeed.SetValue(speed.ToString());
    }

    public bool IsHikingShoeActive()
    {
        return isHikingShoeActive;
    }
}
