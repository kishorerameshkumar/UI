using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public GameObject mainMenuPanel;
    public GameObject slotSelectionPanel;

    public void OpenNewGame()
    {
        mainMenuPanel.SetActive(false);
        slotSelectionPanel.SetActive(true);
    }

    public void BackToMainMenu()
    {
        slotSelectionPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

    public void SelectSlot(int slotID)
    {
        SaveManager.CreateNewSave(slotID);

        SceneManager.LoadScene("VillageScene");
    }

    public void QuitGame()
    {
        Application.Quit();

        Debug.Log("Quit");
    }
    public void ContinueGame(int slotID)
    {
        SaveData data =
            SaveManager.LoadSave(slotID);

        if (data != null)
        {
            SceneManager.LoadScene(data.sceneName);
        }
    }

}