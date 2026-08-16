// ObjectPool.cs
//
// NIMA UCHUN KERAK:
// Har safar yangi mijoz yoki taom paydo bo'lganda Instantiate() chaqirish
// (yangi obyekt yaratish) qimmat operatsiya va telefonlarda LAG'ga sabab bo'ladi.
// Buning o'rniga, obyektlarni oldindan yaratib, "dam olish" holatiga o'tkazamiz,
// kerak bo'lganda qayta ishlatamiz. Bu eng katta FPS tejash usuli.
//
// QANDAY ISHLATISH (misol):
//   ObjectPool.Instance.Get(customerPrefab, spawnPosition, spawnRotation);
//   ObjectPool.Instance.Return(customerPrefab, customerInstance);

using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour
{
    public static ObjectPool Instance { get; private set; }

    // Har bir prefab turi uchun alohida "havuz" (pool) saqlanadi
    private Dictionary<GameObject, Queue<GameObject>> pools = new Dictionary<GameObject, Queue<GameObject>>();

    // Har bir prefab uchun ota-obyekt (Hierarchy'da tartibli ko'rinishi uchun)
    private Dictionary<GameObject, Transform> poolParents = new Dictionary<GameObject, Transform>();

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
    /// Oldindan N ta obyekt tayyorlab qo'yadi (masalan o'yin boshlanishida
    /// 10 ta mijoz obyektini oldindan yaratib, "o'chirib" qo'yish).
    /// </summary>
    public void Prewarm(GameObject prefab, int count)
    {
        if (!pools.ContainsKey(prefab))
        {
            pools[prefab] = new Queue<GameObject>();
            GameObject parent = new GameObject(prefab.name + "_Pool");
            parent.transform.SetParent(transform);
            poolParents[prefab] = parent.transform;
        }

        for (int i = 0; i < count; i++)
        {
            GameObject obj = Instantiate(prefab, poolParents[prefab]);
            obj.SetActive(false);
            pools[prefab].Enqueue(obj);
        }
    }

    /// <summary>
    /// Havuzdan tayyor obyekt oladi. Agar havuz bo'sh bo'lsa, yangisini yaratadi
    /// (shunda o'yin hech qachon "obyekt yetishmadi" deb qotib qolmaydi).
    /// </summary>
    public GameObject Get(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        if (!pools.ContainsKey(prefab))
        {
            Prewarm(prefab, 1);
        }

        GameObject obj;
        if (pools[prefab].Count > 0)
        {
            obj = pools[prefab].Dequeue();
        }
        else
        {
            // Havuz tugagan bo'lsa, yangi obyekt yaratamiz (kamdan-kam holat)
            obj = Instantiate(prefab, poolParents[prefab]);
        }

        obj.transform.position = position;
        obj.transform.rotation = rotation;
        obj.SetActive(true);
        return obj;
    }

    /// <summary>
    /// Ishlatilgan obyektni yo'q qilmasdan, havuzga qaytaradi
    /// (keyingi safar qayta ishlatish uchun).
    /// </summary>
    public void Return(GameObject prefab, GameObject instance)
    {
        instance.SetActive(false);

        if (!pools.ContainsKey(prefab))
        {
            pools[prefab] = new Queue<GameObject>();
        }

        pools[prefab].Enqueue(instance);
    }
}
