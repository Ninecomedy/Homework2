using UnityEngine;

public class PlayerPrefData : MonoBehaviour
{
    public string playerName = "Unknown";
    public int highScore = 0;
    public float Volume = 0.5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public void Start()
    {
        
    }
    public void SaveDataPlayer()
    {
        PlayerPrefs.SetString("PlayerName", playerName);
        PlayerPrefs.SetInt("HighScore", highScore);
        PlayerPrefs.SetFloat("Volume", Volume);

        PlayerPrefs.Save();
        Debug.Log("Player data saved.");
    }

    // Update is called once per frame
    public void LoadDataPlayer()
    {
        if (PlayerPrefs.HasKey("PlayerName"))
        {
            playerName = PlayerPrefs.GetString("PlayerName","No Name");

            highScore = PlayerPrefs.GetInt("HighScore", 0);

            Volume = PlayerPrefs.GetFloat("Volume", 0.5f);
            Debug.Log($"Player data loaded!");
        }
        else
        {
            Debug.Log("No player data found.");
        }

    }
    public void ResetData()
    {
        PlayerPrefs.DeleteAll();
        Debug.Log("Player data reset!");
    }

    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.J))
        {
            SaveDataPlayer();
        }
        if (Input.GetKeyDown(KeyCode.K))
        {
            LoadDataPlayer();
        }
        if (Input.GetKeyDown(KeyCode.L))
        {
            ResetData();
        }
    }
}
