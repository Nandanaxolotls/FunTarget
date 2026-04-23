using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RequestOTP : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject otpBtn;
    public GameObject timeBtn;
    public InputField phoneNumber;
    public OTPManager oTPManager;
   
    public void GetOTP()
    {
        SoundManager.instance.PlayClickSound();

        if (string.IsNullOrEmpty(phoneNumber.text))
        {
            ToastManager.instance.ShowError("Enter Phone Number",false);
            return;
        }
        OTPManager.startTimer = true;
        otpBtn.SetActive(false);
        timeBtn.SetActive(true);
        oTPManager.GetOtp(phoneNumber.text);
    }

   
    // Update is called once per frame
    private void Update()
    {
        if(OTPManager.startTimer)
        {
            otpBtn.SetActive(false);
            timeBtn.SetActive(true);
        }
        else
        {
            otpBtn.SetActive(true);
            timeBtn.SetActive(false);
        }
    }
}
