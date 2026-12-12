
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class StartMenuController : MonoBehaviour
{
    public TMP_InputField NameInputField;

    public void StartGame()
    {
        Debug.Log("Start button clicked!");

        string enteredName = NameInputField.text;

        if (string.IsNullOrWhiteSpace(enteredName))
        {
            enteredName = "Player";
        }

        PlayerData.playerName = enteredName;

        SceneManager.LoadScene("main");
    }
}
