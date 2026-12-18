#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public static class SaveTools
{
    [MenuItem("Tools/Save/Delete Save Data")]
    public static void DeleteSave()
    {
        SaveSystem.Delete();
        Debug.Log("Save dihapus.");
    }

    [MenuItem("Tools/Save/Delete ALL PlayerPrefs")]
    public static void DeleteAll()
    {
        if (!EditorUtility.DisplayDialog("Hapus semua PlayerPrefs?",
            "Ini juga menghapus setting audio dan lainnya.", "Hapus", "Batal")) return;
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
    }
}
#endif
