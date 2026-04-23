using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Networking;

public class ServerRequestHelper
{
    
    public  event Action<string,GameObject> OnRequestComplete; // Event to notify when request is complete
    private MonoBehaviour monoBehaviour;

   
    public void RemoveAllListeners()
    {
        // Remove all listeners from the event
        if (OnRequestComplete != null)
        {
            foreach (Action<string, GameObject> subscriber in OnRequestComplete.GetInvocationList())
            {
                OnRequestComplete -= subscriber;
                Debug.Log("Remove  "+subscriber);
            }
        }
    }
        public void SendRequestToServer(WWWForm form, string apiUrl,MonoBehaviour mono,GameObject obj)
    {
        Debug.Log("sendRequest called");
        monoBehaviour = mono;
        if (monoBehaviour != null&&monoBehaviour.isActiveAndEnabled)
        {
            monoBehaviour.StartCoroutine(WaitForInternetThenPost(apiUrl, form,obj));
        }
        else
        {
           // Debug.LogError("MonoBehaviour instance not set!");
        }
    }

    IEnumerator WaitForInternetThenPost(string apiURL, WWWForm form, GameObject GO)
    {
        while (Application.internetReachability == NetworkReachability.NotReachable)
            yield return new WaitForSeconds(0.5f);

        yield return PostServerRequest(apiURL, form, GO);
    }




    private IEnumerator PostServerRequest(string apiURL, WWWForm form,GameObject GO)
    {
        Debug.Log("post request called");

        using (UnityWebRequest request = UnityWebRequest.Post(apiURL, form))
        {
            request.certificateHandler = new BypassCertificateHandler();
            Debug.Log("post request called");

            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.ConnectionError ||
                request.result == UnityWebRequest.Result.ProtocolError)
            {
                Debug.Log("post request called");

                // Debug.LogError("Error: "+" Api "+apiURL + request.error);
                OnRequestComplete?.Invoke("Error: " + request.error,GO);
                Debug.Log("post request called");

            }
            else
            {
                string response = request.downloadHandler.text;
               // Debug.Log("Request successful! Response: " + response);
                OnRequestComplete?.Invoke(response,GO);
            }
        }
    }
}
