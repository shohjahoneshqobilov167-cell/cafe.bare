// LocalSaveSystem.cs
//
// NIMA UCHUN KERAK:
// Agar o'yinchi internetsiz joyda o'ynasa (metro, samolyot), backend'ga
// ulanib bo'lmaydi. Bu holatda progress FAQAT telefonda saqlanadi,
// internet qaytganda serverga avtomatik yuboriladi. Shu bilan
// "internet yo'q - progress yo'qoldi" bagi butunlay oldini olinadi.

using UnityEngine;

public static class LocalSaveSystem
{
    private const string CoinsKey = "local_coins";
    private const string LevelKey = "local_level";
    private const string PendingSyncKey = "pending_sync"; // serverga hali yuborilmagan o'zgarish bormi

    public static void SaveLocal(int coins, int level)
    {
        PlayerPrefs.SetInt(CoinsKey, coins);
        PlayerPrefs.SetInt(LevelKey, level);
        PlayerPrefs.SetInt(PendingSyncKey, 1); // "serverga hali yuborilmagan" deb belgilaymiz
        PlayerPrefs.Save();
    }

    public static void MarkSynced()
    {
        PlayerPrefs.SetInt(PendingSyncKey, 0);
        PlayerPrefs.Save();
    }

    public static bool HasPendingSync()
    {
        return PlayerPrefs.GetInt(PendingSyncKey, 0) == 1;
    }

    public static int GetLocalCoins() => PlayerPrefs.GetInt(CoinsKey, 100);
    public static int GetLocalLevel() => PlayerPrefs.GetInt(LevelKey, 1);
}
