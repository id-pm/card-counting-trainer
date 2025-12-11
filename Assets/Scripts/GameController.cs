using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameController : MonoBehaviour
{
    public static int CurrentMethodIndex = 0;
    [SerializeField] Toggle[] toggles;
    [SerializeField] TMP_Dropdown[] dropdowns;
    [SerializeField] Slider MusicValue;
    [SerializeField] TMP_Dropdown DropMethods;
    private static GameController gc;
    private static int PrevValueCountDecks;
    
    private void Start()
    {
        gc = GetSingleTone(gc, this);
        LoadingSettings();
        MusicValue.onValueChanged.AddListener(Audio.ChangeVolume);
    }
    public static void UpdateMethodsList(List<string> methods)
    {
        gc.DropMethods.ClearOptions();
        List<TMP_Dropdown.OptionData> options = new();
        foreach (string method in methods)
        {
            options.Add(new TMP_Dropdown.OptionData(method));
        }
        gc.DropMethods.AddOptions(options);
        //gc.Description.text = CountingController.GetDescription(gc.DropMethods.value);
    }
    public static T GetSingleTone<T>(T check, T main) where T : MonoBehaviour
    {
        if (check == null)
        {
            return main;
        }
        else
        {
            Destroy(check);
            Debug.LogError("T");
            Debug.Break();
            return null;
        }
    }
    public static void SaveSettings()
    {
        Debug.Log("Save");
        foreach (Toggle t in gc.toggles)
            PlayerPrefs.SetInt(t.name, t.isOn ? 1 : 0);
        foreach (TMP_Dropdown t in gc.dropdowns)
        {
            PlayerPrefs.SetInt(t.name, t.value);
        }
        PlayerPrefs.SetFloat(gc.MusicValue.name, gc.MusicValue.value);
        PlayerPrefs.SetInt("CurrentMethodIndex", CurrentMethodIndex);
        if(PrevValueCountDecks != UICounter.Value)
        {
            PlayerPrefs.SetInt("CountCards", UICounter.Value);
            PrevValueCountDecks = UICounter.Value;
            DeckControll.GenerateDeck();
            CountingController.GetZeroValue();
        }
    }
    public static void LoadingSettings()
    {
        Debug.Log("Loading");
        if (PlayerPrefs.HasKey("CurrentMethodIndex"))
            CurrentMethodIndex = PlayerPrefs.GetInt("CurrentMethodIndex");
        foreach (Toggle t in gc.toggles)
        {
            if (PlayerPrefs.HasKey(t.name))
                t.isOn = PlayerPrefs.GetInt(t.name) == 1;
        }
            
        foreach (TMP_Dropdown t in gc.dropdowns)
        {
            if (PlayerPrefs.HasKey(t.name))
            {
                t.value = PlayerPrefs.GetInt(t.name);
                Debug.Log($"{t.name} = {t.value}");
            }
               
        }
        if (PlayerPrefs.HasKey(gc.MusicValue.name))
        {
            gc.MusicValue.value = PlayerPrefs.GetFloat(gc.MusicValue.name);
        }
        if (PlayerPrefs.HasKey("CountCards"))
            UICounter.Value = PlayerPrefs.GetInt("CountCards");
        if(UICounter.Value < 1) UICounter.Value = 1;
        PrevValueCountDecks = UICounter.Value;
        
    }
    //public static void MoveToTarget(Transform gameObject, Vector3 newPosition)
    //{

    //}

    //public IEnumerator IMoveToTarget(Transform transform)
    //{
    //    Vector3 localTargetPosition = GetPosition();
    //    while (transform != null && Vector3.Distance(transform.localPosition, localTargetPosition) > 0.01f)
    //    {
    //        try
    //        {
    //            transform.localPosition = Vector3.Lerp(transform.localPosition, localTargetPosition, moveSpeed * Time.deltaTime);
    //        }
    //        catch { }

    //        yield return null;
    //    }
    //    if (transform != null)
    //    {
    //        transform.localPosition = localTargetPosition;
    //    }
    //}
}
