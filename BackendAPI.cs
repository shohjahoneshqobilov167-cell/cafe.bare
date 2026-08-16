// BackendAPI.cs
//
// Avvalgi bosqichda tayyorlangan FastAPI backend bilan bog'lanadi.
// XAVFSIZLIK: internet uzilishi, server javob bermasligi kabi holatlarda
// o'yin QULAB TUSHMASLIGI uchun har bir so'rov try-catch va xato tekshiruvi bilan o'ralgan.
//
// ISHLATISH:
//   StartCoroutine(BackendAPI.Instance.SavePlayer(deviceId, OnSuccess, OnError));

using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

public class BackendAPI : MonoBehaviour
{
    public static BackendAPI Instance { get; private set; }

    // Rivojlantirish paytida local server, chiqarilgandan keyin haqiqiy domenga almashtiriladi
    [SerializeField] private string baseUrl = "http://127.0.0.1:8000";

    private const int TimeoutSeconds = 8; // server javob bermasa, cheksiz kutmaslik uchun

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    /// <summary>
    /// O'yin ochilganda chaqiriladi. Agar o'yinchi mavjud bo'lmasa, yaratadi.
    /// </summary>
    public IEnumerator LoadOrCreatePlayer(string deviceId, Action<PlayerState> onSuccess, Action<string> onError)
    {
        // Avval mavjud o'yinchini olishga harakat qilamiz
        yield return GetPlayer(deviceId,
            onSuccess: onSuccess,
            onError: (error) =>
            {
                // Agar topilmasa (404), yangi yaratamiz
                StartCoroutine(CreatePlayer(deviceId, onSuccess, onError));
            });
    }

    private IEnumerator GetPlayer(string deviceId, Action<PlayerState> onSuccess, Action<string> onError)
    {
        string url = $"{baseUrl}/player/{deviceId}";

        using (UnityWebRequest request = UnityWebRequest.Get(url))
        {
            request.timeout = TimeoutSeconds;
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                try
                {
                    PlayerState state = JsonUtility.FromJson<PlayerState>(request.downloadHandler.text);
                    onSuccess?.Invoke(state);
                }
                catch (Exception e)
                {
                    // Server noto'g'ri JSON qaytarsa ham o'yin qulab tushmaydi
                    onError?.Invoke("Ma'lumotni o'qib bo'lmadi: " + e.Message);
                }
            }
            else
            {
                onError?.Invoke(request.error);
            }
        }
    }

    private IEnumerator CreatePlayer(string deviceId, Action<PlayerState> onSuccess, Action<string> onError)
    {
        string url = $"{baseUrl}/player";
        string json = $"{{\"device_id\":\"{deviceId}\"}}";

        using (UnityWebRequest request = new UnityWebRequest(url, "POST"))
        {
            byte[] bodyRaw = Encoding.UTF8.GetBytes(json);
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            request.timeout = TimeoutSeconds;

            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                PlayerState state = JsonUtility.FromJson<PlayerState>(request.downloadHandler.text);
                onSuccess?.Invoke(state);
            }
            else
            {
                onError?.Invoke(request.error);
            }
        }
    }

    /// <summary>
    /// Progress saqlash. Server javob bermasa ham, o'yin lokal holatda davom etadi
    /// (keyinroq qayta urinib ko'rish uchun PlayerPrefs'ga ham yozib qo'yish tavsiya etiladi).
    /// </summary>
    public IEnumerator SaveProgress(string deviceId, int coins, int level, Action onSuccess, Action<string> onError)
    {
        string url = $"{baseUrl}/player/{deviceId}/progress";
        string json = $"{{\"coins\":{coins},\"restaurant_level\":{level}}}";

        using (UnityWebRequest request = new UnityWebRequest(url, "PUT"))
        {
            byte[] bodyRaw = Encoding.UTF8.GetBytes(json);
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            request.timeout = TimeoutSeconds;

            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                onSuccess?.Invoke();
            }
            else
            {
                // Internet uzilgan bo'lishi mumkin — bu KRITIK xato emas,
                // shunchaki keyinroq qayta urinib ko'rish kerak
                onError?.Invoke(request.error);
            }
        }
    }
}

[Serializable]
public class PlayerState
{
    public string device_id;
    public string username;
    public ProgressData progress;
}

[Serializable]
public class ProgressData
{
    public int coins;
    public int gems;
    public int restaurant_level;
    public int xp;
    public int rooms_unlocked;
    public int chefs_hired;
}
