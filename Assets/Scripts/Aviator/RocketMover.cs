using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class RocketMover : MonoBehaviour
{
    public AviatorManager aviatorManager;
    GameObject destryEffect;
    public GameObject rocket;
    public float timeTodestry;
    bool hitDone;
    private Vector2 initialPosition; // Initial position of the rocket

    public Text distancetxt;

    public RectTransform vLine;
    public RectTransform hLine;
    public bool autoCashOut = false;
    public Image tail;

    /// <summary>
    /// 
    /// </summary>
    /// 
    float speed;

    void SpeedCalculate()
    {
        moveDuration = 0;
        // Calculate speed
        float distance = Mathf.Abs(targetPosition.position.x - 200f);
        float time = 15.0f; // Given time
        speed = distance / time;

        // Calculate time to move from x = 500 to x = 1790
        float newPosition = interpolatedPosition.x;
        float timeToMove = Mathf.Abs(targetPosition.position.x - newPosition) / speed;
        if (timeToMove > 15f)
            timeToMove = 0f;
        moveDuration = timeToMove;
      //  Debug.Log("Time to move from x = 500 to x = 1790: " + timeToMove + " seconds");
    }
   
    public Vector2 InterpolatePosition(float scaleFactor)
    {

        // Calculate the difference between finalPositionAt2_25x and initialPosition
        //Vector2 positionDifference = new Vector2(targetPosition.GetComponent<RectTransform>().position.x,
        //    411f) - new Vector2(200.7f, 42f);
        Vector2 positionDifference = new Vector2(targetPosition.GetComponent<RectTransform>().position.x,
            targetPosition.GetComponent<RectTransform>().position.y-364f) - new Vector2(200.7f, 42f);

        // Scale the difference based on the scaleFactor
        float scaleRatio = (scaleFactor - 1.0f) / (2.25f - 1.0f);
        Vector2 scaledDifference = positionDifference * scaleRatio;

        // Add the scaled difference to the initial position to get the interpolated position
        Vector2 interpolatedPosition = initialPosition + scaledDifference;

        //interpolatedPosition = new Vector2(interpolatedPosition.x + 195.2063f, interpolatedPosition.y + 40.8101f);
        // interpolatedPosition = new Vector2(interpolatedPosition.x , interpolatedPosition.y );
        if (interpolatedPosition.y >= 411f)
            interpolatedPosition.y = 411f;



        return interpolatedPosition;
    }
    float CalculateFillAmountForDuration(float duration)
    {
        // Calculate the fill amount proportionally based on the given duration
        float fillAmount = duration / 15;
        return fillAmount;
    }
    void ForLinePosition(float seconds)
    {
      //  Debug.Log("seconds " + seconds);
        seconds -= 11f;
       // Debug.Log("seconds2 " + seconds);

      
        Vector2 finalAnchoredPosition = new Vector2(0,-(seconds*35.65f));
        Vector2 finalAnchoredPositionx = new Vector2(-(seconds * 35.65f), 0);

        vLine.anchoredPosition = finalAnchoredPosition;
        hLine.anchoredPosition = finalAnchoredPositionx;
       // Debug.Log("Final anchored position after 10 seconds: " + finalAnchoredPosition);
    }

    public Transform targetPosition;
    public float moveDuration;
    Vector2 interpolatedPosition;
    public float flyAt = 9.31f;
    public bool flying = true;
    Vector2 rocketstartpos;

    private void OnDisable()
    {
        // Stop the ongoing DOTween animation
        DOTween.Kill(transform);
    }
    private void OnEnable()
    {
        transform.GetComponent<RectTransform>().anchoredPosition = new Vector2(200f, 42f);
        // DOTween.Kill(transform);
        // Record the initial position of the rocket
        initialPosition = transform.GetComponent<RectTransform>().position;
        initialPosition =new Vector2 (initialPosition.x, initialPosition.y-364f);
        Debug.Log("My pos "+initialPosition);
        if (flying)
        {
            if (flyAt >= 2.25f)
                interpolatedPosition = InterpolatePosition(2.25f);
            else
                interpolatedPosition = InterpolatePosition(flyAt);
            Debug.Log("InterpolatePosition " + interpolatedPosition);
           
            transform.GetComponent<RectTransform>().anchoredPosition = interpolatedPosition;
            SpeedCalculate();
            elapsedTime = 12 * (flyAt - 1);

            rocketHeight = flyAt;

            tail.fillAmount = CalculateFillAmountForDuration(elapsedTime);
            if (flyAt >= 1.90f)
                ForLinePosition(elapsedTime);

        }
        else
            moveDuration = 15f;

       

        transform.DOMove(targetPosition.position, moveDuration).SetEase(Ease.Linear);


        autoCashOut = false;
        //// Record the initial position of the rocket
        //initialPosition = transform.position;
        cashOutValue = 0f;

        destryEffect = Instantiate(aviatorManager.destryEffect, aviatorManager.Rocket.transform);
        destryEffect.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
        destryEffect.SetActive(false);

      
        hitDone = false;

        distancetxt.text = 0.ToString();
        if (!flying) 
        {
            rocketHeight = 0;
            elapsedTime = 0;
        }
    }
    float destroyat = 100;
    float fleeValue;
    bool isSetFlee=false;
    public void SetTimer(int time)
    {
        timeTodestry = time;
    }

    public void DestroyAT(float target)
    {
        destroyat = target;
    }

    public void SetFleeValue(float value,bool onFlee)
    {
        isSetFlee = onFlee;
        if(value<1)
        fleeValue = 1.0f;
        else
        fleeValue = value;
    }
    private float initialTime = 0;
    float rocketHeight = 0;
    float elapsedTime = 0;
  
    private void FixedUpdate()
    {
        if (rocketHeight >= 1.90f)
        {
            vLine.anchoredPosition -= new Vector2(0, 0.7f);
            hLine.anchoredPosition -= new Vector2(0.7f, 0);
        }

    }
    private void Update()
    {
        // Calculate the time elapsed since the rocket started moving
        elapsedTime += Time.deltaTime;
       
        // Calculate the height of the rocket using a linear equation (s = vt)
        rocketHeight = elapsedTime / 12;
        rocketHeight = 1 + rocketHeight;

      //  Debug.Log("T "+elapsedTime);
        // Update the UI or display the rocket height as needed
        distancetxt.text = rocketHeight.ToString("0.00") + "x";

        if(rocketHeight>=fleeValue&&!autoCashOut)
        {
            if (aviatorManager.isBetPlaced&&isSetFlee)
            {
                autoCashOut = true;
                AutoFleeCashOut();
            }
        }

        cashOutValue = rocketHeight;
        timeTodestry -= Time.deltaTime;
        
        if ((rocketHeight>=destroyat) && !hitDone)
        {
            string destryat = rocketHeight.ToString("0.00");

            float v = float.Parse(destryat);
            
            hitDone = true;
            SoundManager.instance.StopAviatorRocketSound();
            SoundManager.instance.PlayAviatorCrashSound();
            destryEffect.SetActive(true); timeTodestry = 0;
            destryEffect.transform.SetParent(destryEffect.transform.root);
            aviatorManager.Rocket.SetActive(false);
            Invoke(nameof(HideEffect), 1f);
            aviatorManager.cashOutBtn.SetActive(false);
            aviatorManager.UpdateGameAPI(v);
        }
        else
        {
          //  Debug.Log("T " + elapsedTime);
           // tail.fillAmount += (elapsedTime / 15.2f);
            tail.fillAmount += (Time.deltaTime / 15.2f);
        }
    }

    void HideEffect()
    {
        Destroy(destryEffect);
        DOTween.Kill(transform);
        Invoke(nameof(ShowIdel), 4f);
    }

    void ShowIdel()
    {
        transform.GetComponent<RectTransform>().anchoredPosition = new Vector2(200f,42f) ;
        flyAt = 0;
        flying = false;
        tail.fillAmount = 0f;
        elapsedTime = 0;
        rocketHeight = 0;
        aviatorManager.GetDBTime();
        aviatorManager.ShowIdleState();
        vLine.anchoredPosition = new Vector2(0, 10.9f);
        hLine.anchoredPosition = new Vector2(0, 0);
        aviatorManager.ClearBet();
        distancetxt.text = "1.00x";

    }

    float cashOutValue;
    public void ClickCashOut()
    {
        aviatorManager.CashOut(cashOutValue);
        aviatorManager.cashOutBtn.SetActive(false);
    }

    public void AutoFleeCashOut()
    {
        Debug.Log("AutoCashOut "+fleeValue);
        aviatorManager.CashOut(fleeValue);
        aviatorManager.cashOutBtn.SetActive(false);
    }

}

