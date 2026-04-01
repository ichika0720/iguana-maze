using UnityEngine;
using UnityEngine.Networking;
using System.Collections;

public class ScoreSender : MonoBehaviour
{
    public IEnumerator SendScore(string playerName, int score, float time, int bugCount)
    {
        string url = "https://parseapi.back4app.com/classes/GameScore";

        var json = JsonUtility.ToJson(new
        {
            playerName = playerName,
            score = score,
            time = time,
            bugCount = bugCount
        });

        var request = new UnityWebRequest(url, "POST");
        byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(json);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");
        request.SetRequestHeader("X-Parse-Application-Id", "loprB3pnqemCLxQaLkiiBKlmehO8lOufLngg01qr");
        request.SetRequestHeader("X-Parse-REST-API-Key", "iGNuaJm5n4oW6eHgemPceN8QroIqpa2IVmx13itR");

        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("Send Failed: " + request.error);
        }
        else
        {
            Debug.Log("Send Success: " + request.downloadHandler.text);
        }
    }
}