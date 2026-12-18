using UnityEngine;
using System.Collections.Generic;

public static class SaveSystem
{
    private const string HAS_SAVE = "HasSave";
    private const string SPAWN_ID = "SpawnId";
    private const string FLAGS = "CollectedFlags";

    public static bool ContinueRequested;

    public static bool HasSave() => PlayerPrefs.GetInt(HAS_SAVE, 0) == 1;

    public static void Save(string spawnId, IEnumerable<string> flagIds)
    {
        PlayerPrefs.SetInt(HAS_SAVE, 1);
        PlayerPrefs.SetString(SPAWN_ID, spawnId);
        PlayerPrefs.SetString(FLAGS, string.Join(",", flagIds));
        PlayerPrefs.Save();
    }

    public static string LoadSpawnId() => PlayerPrefs.GetString(SPAWN_ID, "");

    public static HashSet<string> LoadFlags()
    {
        string raw = PlayerPrefs.GetString(FLAGS, "");
        if (string.IsNullOrEmpty(raw)) return new HashSet<string>();
        return new HashSet<string>(raw.Split(','));
    }

    public static void Delete()
    {
        PlayerPrefs.DeleteKey(HAS_SAVE);
        PlayerPrefs.DeleteKey(SPAWN_ID);
        PlayerPrefs.DeleteKey(FLAGS);
        PlayerPrefs.Save();
    }
}
