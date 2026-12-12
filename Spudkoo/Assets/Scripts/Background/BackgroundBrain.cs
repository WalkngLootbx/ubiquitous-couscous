using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System;
using JetBrains.Annotations;
using System.IO.Enumeration;
using Newtonsoft.Json;
using System.IO;
public class BackgroundBrain : MonoBehaviour
{

    //* --------- Singleton --------- */
    public static BackgroundBrain Instance;
    private const String FileName = "backgrounds.json";
    private static String SavePath => Path.Combine(Application.persistentDataPath, FileName);
    public BackgroundSaveData saveData = new BackgroundSaveData();
    [Header("UI References")]
    [SerializeField] private Image backgroundImage;
    public List<BackgroundData> backgrounddata=new();
    public BackgroundCard cardprefab;
    public Transform cardContent;
    private void Awake()
    {
        Instance = this;
        InitializeBackgroundCards();
    }

    public void LoadBackground(BackgroundData bgd)
    {
        backgroundImage.sprite = bgd.BackgroundSprite; 
    }

    public void Save()
    {
        try
        {
            string tempPath = SavePath + ".tmp";
            File.WriteAllText(tempPath, JsonConvert.SerializeObject(saveData, Formatting.Indented));
            if (File.Exists(SavePath)) File.Delete(SavePath);
            File.Move(tempPath, SavePath);
        }
        catch
        {

        }
    }

    private void Load()
    {
        if (!File.Exists(SavePath)) return;
        try
        {
            saveData = JsonConvert.DeserializeObject<BackgroundSaveData>(File.ReadAllText(SavePath)) ?? new BackgroundSaveData();
        }
        catch
        {
            saveData = new BackgroundSaveData();
        }
    }

    private void InitializeBackgroundCards()
    {
        foreach (BackgroundData bd in backgrounddata)
        {
            BackgroundCard bc = Instantiate(cardprefab, cardContent);
            bc.Initialize(bd);
            bc.OnBackgroundCardClicked += OnBackgroundCardPressed;
        }
    }
    public void OnBackgroundCardPressed(BackgroundData bc)
        {
            saveData.unlockedData[bc.ID] = true;
        }
    [Serializable]
    public class BackgroundSaveData
    {
        public Dictionary<int , bool > unlockedData = new Dictionary<int , bool >();
    }
}
