using UnityEngine;
using System.IO;

public class SaveManager
{
    public static void CreateNewSave(int slotID)
    {
        SaveData data = new SaveData();

        data.slotID = slotID;
        data.sceneName = "VillageScene";
        data.playTime = 0;
        data.chapterName = "Chapter 1";

        string json =
            JsonUtility.ToJson(data, true);

        File.WriteAllText(
            Application.persistentDataPath +
            "/Slot" +
            slotID +
            ".json",
            json);

        Debug.Log("Save Created");
    }
    public static SaveData LoadSave(int slotID)
    {
        string path =
            Application.persistentDataPath +
            "/Slot" +
            slotID +
            ".json";

        if (File.Exists(path))
        {
            string json =
                File.ReadAllText(path);

            return JsonUtility.FromJson<SaveData>(json);
        }

        return null;
    }
}