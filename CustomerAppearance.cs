// CustomerAppearance.cs
//
// NIMA UCHUN KERAK:
// Har bir mijozni qo'lda alohida 3D model qilib yasash juda ko'p vaqt oladi.
// Buning o'rniga, bitta "skeleton" (tana tuzilishi) ustiga turli
// kiyim/soch/rang qismlarini tasodifiy birlashtirib, yuzlab noyob
// ko'rinishdagi mijozlar hosil qilamiz.
//
// UNITY SOZLAMASI:
// 1. Mijoz prefab'ida bo'sh child obyektlar yarating: "HairSlot", "OutfitSlot", "SkinRenderer"
// 2. Har biriga shu skriptdagi mos massivlarni Inspector orqali bog'lang
//    (soch modellari ro'yxati, kiyim modellari ro'yxati, teri ranglari ro'yxati)

using UnityEngine;

public class CustomerAppearance : MonoBehaviour
{
    [Header("Almashtiriladigan qismlar")]
    [SerializeField] private Transform hairSlot;
    [SerializeField] private Transform outfitSlot;
    [SerializeField] private SkinnedMeshRenderer skinRenderer;

    [Header("Mumkin bo'lgan variantlar (Inspector'da to'ldiriladi)")]
    [SerializeField] private GameObject[] hairOptions;
    [SerializeField] private GameObject[] outfitOptions;
    [SerializeField] private Color[] outfitColorOptions;
    [SerializeField] private Color[] skinColorOptions;

    [Header("Shaxsiyat (harakat va animatsiya uslubiga ta'sir qiladi)")]
    [SerializeField] private CustomerPersonality personality;

    /// <summary>
    /// Chaqirilganda, mijozga tasodifiy (lekin izchil) ko'rinish beradi.
    /// ObjectPool orqali qayta ishlatilganda ham, har safar yangi ko'rinish oladi.
    /// </summary>
    public void RandomizeAppearance()
    {
        // Eski qismlarni tozalash
        foreach (Transform child in hairSlot) Destroy(child.gameObject);
        foreach (Transform child in outfitSlot) Destroy(child.gameObject);

        // Tasodifiy soch tanlash va joylashtirish
        if (hairOptions.Length > 0)
        {
            GameObject hair = Instantiate(hairOptions[Random.Range(0, hairOptions.Length)], hairSlot);
            hair.transform.localPosition = Vector3.zero;
        }

        // Tasodifiy kiyim tanlash va joylashtirish
        if (outfitOptions.Length > 0)
        {
            GameObject outfit = Instantiate(outfitOptions[Random.Range(0, outfitOptions.Length)], outfitSlot);
            outfit.transform.localPosition = Vector3.zero;

            // Kiyimga tasodifiy rang berish (materialning "_Color" xususiyatini o'zgartirish)
            if (outfitColorOptions.Length > 0)
            {
                Renderer outfitRenderer = outfit.GetComponentInChildren<Renderer>();
                if (outfitRenderer != null)
                {
                    Color randomColor = outfitColorOptions[Random.Range(0, outfitColorOptions.Length)];
                    outfitRenderer.material.color = randomColor;
                }
            }
        }

        // Tasodifiy teri rangi
        if (skinRenderer != null && skinColorOptions.Length > 0)
        {
            skinRenderer.material.color = skinColorOptions[Random.Range(0, skinColorOptions.Length)];
        }

        // Tasodifiy shaxsiyat tanlash (bu Animator parametrlariga ta'sir qiladi)
        personality = (CustomerPersonality)Random.Range(0, System.Enum.GetValues(typeof(CustomerPersonality)).Length);
        ApplyPersonalityToAnimator();
    }

    private void ApplyPersonalityToAnimator()
    {
        Animator animator = GetComponent<Animator>();
        if (animator == null) return;

        // Har bir shaxsiyat turi uchun animatsiya tezligi/uslubi turlicha bo'ladi.
        // Masalan shoshqaloq mijoz tezroq yuradi, sabrli mijoz sekinroq.
        switch (personality)
        {
            case CustomerPersonality.Impatient:
                animator.SetFloat("WalkSpeedMultiplier", 1.4f);
                animator.SetFloat("PatienceMultiplier", 0.6f);
                break;
            case CustomerPersonality.Relaxed:
                animator.SetFloat("WalkSpeedMultiplier", 0.8f);
                animator.SetFloat("PatienceMultiplier", 1.5f);
                break;
            case CustomerPersonality.Cheerful:
                animator.SetFloat("WalkSpeedMultiplier", 1.1f);
                animator.SetFloat("PatienceMultiplier", 1.1f);
                break;
            default:
                animator.SetFloat("WalkSpeedMultiplier", 1.0f);
                animator.SetFloat("PatienceMultiplier", 1.0f);
                break;
        }
    }

    public CustomerPersonality GetPersonality() => personality;
}

/// <summary>
/// Mijoz shaxsiyat turlari — kelajakda kengaytirish mumkin
/// (masalan Fussy = tanqidchi, ma'lum taomlardan norozi bo'lishi mumkin).
/// </summary>
public enum CustomerPersonality
{
    Normal,
    Impatient,   // shoshqaloq — tez ketib qolishi mumkin
    Relaxed,     // sabrli — uzoq kutadi
    Cheerful     // quvnoq — ko'proq choy-pul (tip) beradi
}
