using Curiologix;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using UnityEngine.Networking;


public class testMyapi : MonoBehaviour
{
    public FunTTimeManager timeManager;
    private void OnEnable()
    {
      FunTTimeManager.onTimeStart+= GetResultNumber;
      FunTTimeManager.onTimeStart+= GetCurrentPeriodId;
    }
    private void OnDisable()
    {
        FunTTimeManager.onTimeStart -= GetResultNumber;
        FunTTimeManager.onTimeStart -= GetCurrentPeriodId;
    }
    public void GetResultNumber()
    {
        Debug.Log("Server number Inoke");
        // ServerRequestHelper serverRequestHelper = new ServerRequestHelper();
        // serverRequestHelper.OnRequestComplete += ServerRequestHelper_forResultNumber;
        WWWForm form = new WWWForm();
        StartCoroutine(PostServerRequestNumber(GameAPIs.funTargetTimerApi, form));
        // serverRequestHelper.SendRequestToServer(form, GameAPIs.funTargetFinalresultApi, this, null);

    }
    private IEnumerator PostServerRequestNumber(string apiURL, WWWForm form)
    {
        using (UnityWebRequest request = UnityWebRequest.Post(apiURL, form))
        {
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.ConnectionError ||
                request.result == UnityWebRequest.Result.ProtocolError)
            {
                Debug.LogError("Error: " + request.error);
                // OnRequestComplete?.Invoke("Error: " + request.error, GO);
            }
            else
            {
                Debug.Log("Server no error Inoke");
                string jsonData = request.downloadHandler.text;
                jsonData = jsonData.Replace("\"", "");
                System.DateTime dateTime = System.DateTime.ParseExact(jsonData, "HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);

                // Extract seconds from DateTime and store in a float variable
                float seconds = dateTime.Second;
                float t = 60f - seconds;
                timeManager.StartTimer(t);

                Debug.Log("Seconds: " + seconds);
            }
        }
    }

    #region Get Period ID
    public void GetCurrentPeriodId()
    {
        StartCoroutine(PostServerRequestPeriodId(GameAPIs.funTargetPeriodIdApi));
    }
    private IEnumerator PostServerRequestPeriodId(string apiURL)
    {
        using (UnityWebRequest request = UnityWebRequest.Get(apiURL))
        {
            request.certificateHandler = new BypassCertificateHandler();

            yield return request.SendWebRequest();
            Debug.Log("Server number Inoke");
            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Error: " + request.error);
                // OnRequestComplete?.Invoke("Error: " + request.error, GO);
            }
            else
            {
                string jsonData = request.downloadHandler.text;
                Debug.Log("=== PERIOD ID RAW JSON: " + jsonData); // ? ADD
                GetPeriodId data = JsonUtility.FromJson<GetPeriodId>(jsonData);
                int n = int.Parse(data.period_id);
                Debug.Log("=== PERIOD ID SET TO: " + n); // ? ADD
                timeManager.periodId = n;

            }
        }
    }
    #endregion
    [System.Serializable]
    public class GetPeriodId
    {
        public string status;
        public string period_id;
    }
}
