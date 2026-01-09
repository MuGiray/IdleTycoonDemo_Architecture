using UnityEngine;
using System.IO;

/// <summary>
/// Oyunun kalıcı verilerini (Persistence) yöneten sınıf.
/// Verileri JSON formatına çevirip cihazın güvenli klasörüne yazar.
/// </summary>
public class SaveManager : MonoBehaviour
{
    [Header("Dependencies")]
    [SerializeField] private ResourceData _goldData;
    [SerializeField] private Generator _goldMine; 

    private string _saveFilePath;

    private void Awake()
    {
        // PersistentDataPath: Her işletim sisteminde (Win, Android, iOS) güvenli yazılabilir klasör.
        _saveFilePath = Application.persistentDataPath + "/savegame.json";
        Debug.Log($"Save Path: {_saveFilePath}");
    }

    private void Start()
    {
        LoadGame();
    }

    private void OnApplicationQuit() => SaveGame();
    private void OnApplicationPause(bool pauseStatus) { if (pauseStatus) SaveGame(); }

    public void SaveGame()
    {
        SaveData data = new SaveData();
        
        // Verileri topla
        data.GoldAmount = _goldData.CurrentAmount;
        data.MineLevel = _goldMine.CurrentLevel;

        // JSON'a çevir ve yaz
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(_saveFilePath, json);
        
        Debug.Log("Game Saved!");
    }

    public void LoadGame()
    {
        if (File.Exists(_saveFilePath))
        {
            string json = File.ReadAllText(_saveFilePath);
            SaveData data = JsonUtility.FromJson<SaveData>(json);

            // Verileri dağıt
            _goldData.SetAmount(data.GoldAmount);
            
            if (_goldMine != null)
            {
                _goldMine.LoadGeneratorState(data.MineLevel);
            }
            
            Debug.Log("Game Loaded!");
        }
        else
        {
            // İlk kez açılıyorsa sıfırla
            _goldData.ResetData();
        }
    }
    
    [ContextMenu("Delete Save")]
    public void DeleteSave()
    {
        if (File.Exists(_saveFilePath))
        {
            File.Delete(_saveFilePath);
            _goldData.ResetData();
            Debug.Log("Save Deleted.");
        }
    }
}