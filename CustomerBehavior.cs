// CustomerBehavior.cs
//
// Mijozning "hayot sikli": stolga boradi -> o'tiradi -> buyurtma kutadi ->
// ovqatlanadi -> to'laydi -> ketadi. Xato yuz berganda ham (masalan
// o'yin fon rejimidan qaytganda) qotib qolmasligi uchun timeout himoyasi bor.

using System;
using System.Collections;
using UnityEngine;

public class CustomerBehavior : MonoBehaviour
{
    private Transform assignedTable;
    private Action onFinishedCallback;
    private Coroutine lifecycleCoroutine;

    [SerializeField] private float baseWaitTolerance = 30f; // soniya

    public void Initialize(Transform table, Action onFinished)
    {
        assignedTable = table;
        onFinishedCallback = onFinished;

        TableStatus tableStatus = table.GetComponent<TableStatus>();
        tableStatus?.SetOccupied(true);

        // Eski coroutine ishlab turgan bo'lsa (pool'dan qayta ishlatilganda), to'xtatamiz
        if (lifecycleCoroutine != null) StopCoroutine(lifecycleCoroutine);
        lifecycleCoroutine = StartCoroutine(Lifecycle());
    }

    private IEnumerator Lifecycle()
    {
        // 1. Stolga yurish
        yield return MoveTo(assignedTable.position);

        // 2. Buyurtma kutish (shaxsiyatga qarab sabr darajasi turlicha)
        CustomerAppearance appearance = GetComponent<CustomerAppearance>();
        float patienceMultiplier = 1f;
        if (appearance != null)
        {
            Animator animator = GetComponent<Animator>();
            if (animator != null)
                patienceMultiplier = animator.GetFloat("PatienceMultiplier");
        }

        float waitTime = baseWaitTolerance * patienceMultiplier;

        // XAVFSIZLIK: agar biror sabab bilan buyurtma cheksiz kutilsa,
        // timeout orqali baribir tugaydi — bu "abadiy qotib qolgan mijoz" bagini oldini oladi
        yield return new WaitForSeconds(Mathf.Min(waitTime, 60f));

        // 3. Ovqatlanish animatsiyasi (soddalashtirilgan)
        yield return new WaitForSeconds(3f);

        // 4. Stoldan bo'shatish va ketish
        TableStatus tableStatus = assignedTable.GetComponent<TableStatus>();
        tableStatus?.SetOccupied(false);

        yield return MoveTo(transform.position + Vector3.forward * 5f); // chiqish yo'nalishi

        onFinishedCallback?.Invoke();
    }

    private IEnumerator MoveTo(Vector3 targetPosition)
    {
        float speed = 2f;
        while (Vector3.Distance(transform.position, targetPosition) > 0.1f)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);
            yield return null;
        }
    }

    private void OnDisable()
    {
        // Obyekt ObjectPool'ga qaytarilganda barcha coroutine'lar to'xtaydi —
        // bu "background'da ishlab yotgan eski logika" bagini oldini oladi
        if (lifecycleCoroutine != null)
        {
            StopCoroutine(lifecycleCoroutine);
            lifecycleCoroutine = null;
        }
    }
}
