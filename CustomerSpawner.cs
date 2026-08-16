// CustomerSpawner.cs
//
// Vazifasi: vaqti-vaqti bilan yangi mijoz "hosil qiladi" (aslida ObjectPool'dan oladi),
// unga tasodifiy ko'rinish beradi, va stol bo'shagach havuzga qaytaradi.
// Bu skript ObjectPool.cs va CustomerAppearance.cs bilan birga ishlaydi.

using System.Collections;
using UnityEngine;

public class CustomerSpawner : MonoBehaviour
{
    [Header("Sozlamalar")]
    [SerializeField] private GameObject customerPrefab;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private Transform[] tablePositions;
    [SerializeField] private float minSpawnInterval = 4f;
    [SerializeField] private float maxSpawnInterval = 10f;
    [SerializeField] private int maxConcurrentCustomers = 8;

    private int currentCustomerCount = 0;

    private void Start()
    {
        // O'yin boshlanganda darhol 8-10 ta obyektni oldindan tayyorlab qo'yamiz.
        // Shu bilan o'yin davomida Instantiate() umuman chaqirilmaydi — LAG bo'lmaydi.
        ObjectPool.Instance.Prewarm(customerPrefab, maxConcurrentCustomers + 2);

        StartCoroutine(SpawnLoop());
    }

    private IEnumerator SpawnLoop()
    {
        while (true)
        {
            float waitTime = Random.Range(minSpawnInterval, maxSpawnInterval);
            yield return new WaitForSeconds(waitTime);

            if (currentCustomerCount < maxConcurrentCustomers)
            {
                SpawnCustomer();
            }
        }
    }

    private void SpawnCustomer()
    {
        Transform freeTable = GetFreeTable();
        if (freeTable == null) return; // bo'sh stol yo'q, bu safar o'tkazib yuboramiz

        GameObject customer = ObjectPool.Instance.Get(customerPrefab, spawnPoint.position, spawnPoint.rotation);

        CustomerAppearance appearance = customer.GetComponent<CustomerAppearance>();
        if (appearance != null)
        {
            appearance.RandomizeAppearance();
        }

        CustomerBehavior behavior = customer.GetComponent<CustomerBehavior>();
        if (behavior != null)
        {
            behavior.Initialize(freeTable, () => OnCustomerFinished(customer));
        }

        currentCustomerCount++;
    }

    private void OnCustomerFinished(GameObject customer)
    {
        ObjectPool.Instance.Return(customerPrefab, customer);
        currentCustomerCount--;
    }

    private Transform GetFreeTable()
    {
        foreach (Transform table in tablePositions)
        {
            TableStatus status = table.GetComponent<TableStatus>();
            if (status != null && !status.IsOccupied)
            {
                return table;
            }
        }
        return null;
    }
}
