using TMPro;
using UnityEngine;

public class SaveSlotUI : MonoBehaviour
{
    public TMP_Text slotText;

    public int slotID;

    private void Start()
    {
        Refresh();
    }

    public void Refresh()
    {
        SaveData data =
            SaveManager.LoadSave(slotID);

        if (data == null)
        {
            slotText.text =
                "SLOT " +
                slotID +
                "\nEMPTY";
        }
        else
        {
            slotText.text =
                "SLOT " +
                slotID +
                "\n" +
                data.chapterName;
        }
    }
}