using System.Reflection;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.LowLevelPhysics;
using Utilities.Extensions;
using System;
public class BackgroundCard : MonoBehaviour
{
    public Image BackgroundImage;
    public Image lockedImage;
    public TMP_Text BackgroundText;
    public TMP_Text CostText;
    public BackgroundData backgroundData;
    public event Action<BackgroundData> OnBackgroundCardClicked;
    private void Start()
    {
        //In the future this will be called from a background menu manager or something like that
        //Initialize(backgroundData);
    }



    public void Initialize(BackgroundData bd)
    {
        backgroundData = bd;
        
        BackgroundImage.sprite = bd.BackgroundSprite;
        BackgroundText.text = bd.BackgroundName;
        CostText.text = bd.Cost + " Budds";
        if(BackgroundBrain.Instance.saveData.unlockedData[backgroundData.ID] == true)
        {
            lockedImage.gameObject.SetActive(false);
        }
        else
        {
            lockedImage.gameObject.SetActive(true);
        }
    }

    public void LoadBackground()
    {
        BackgroundBrain.Instance.LoadBackground(backgroundData);
    }

    public void OnBackgroundCardClick()
    {
        if (BackgroundBrain.Instance.saveData.unlockedData[backgroundData.ID] == true)
        { 
            LoadBackground();
        }
        else
        {
            if(MoneyManager.Singleton.Budds >= backgroundData.Cost)
            {
                OnBackgroundCardClicked.Invoke(backgroundData);
                MoneyManager.Singleton.RemoveBudds(backgroundData.Cost);
                backgroundData.Unlocked = true;
                lockedImage.gameObject.SetActive(false);
                Debug.Log("Background Purchased!");
            }
        }
    }

    
}
