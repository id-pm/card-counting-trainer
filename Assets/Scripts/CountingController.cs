using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CountingController : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI stringCounting;
    [SerializeField] TextMeshProUGUI totalCount;
    [SerializeField] TextMeshProUGUI tableCountCard;
    [SerializeField] TextMeshProUGUI line;
    [SerializeField] ScrollRect  scroll;
    private static CountingController cc;
    public static int tableScore = 0,tableScoreMax = 0, AcesCount = 0, countCardOnTable = 0;
    private static List<CountingMethod> methods = new();
    // Start is called before the first frame update
    void Start()
    {
        line.enabled = false;
        cc = GameController.GetSingleTone(cc, this);
        methods = GetMethods();
        List<string> names = new();
        foreach (CountingMethod m in methods)
            names.Add(m.name);
        GameController.UpdateMethodsList(names);
    }
    private List<CountingMethod> GetMethods()
    {
        return new()
        {
            new CountingMethod("Hi-Lo",new float[] { -1f, 1f, 1f, 1f, 1f, 1f, 0f, 0f, 0f, -1f, -1f, -1f, -1f },
            "Провер очка"),
            new CountingMethod("Omega II",new float[] { 0f, 1f, 1f, 2f, 2f, 2f, 1f, 0f, -1f, -2f, -2f, -2f, -2f },
            ""),
            new CountingMethod("Hi-Opt I",new float[] { 0, 0, 1, 1, 1, 1, 0, 0, 0, -1, -1, -1, -1 },
            ""),
            new CountingMethod("Hi-Opt II",new float[] { 0, 1, 1, 2, 2, 1, 1, 0, 0, -2, -2, -2, -2 },
            ""),
            new CountingMethod("Wong Halves",new float[] { -1, .5f, 1, 1, 1.5f, 1, .5f, -.5f, 0, -1, -1, -1, -1 },
            ""),
            new CountingMethod("Wong Halves X2",new float[] { -2, 1, 2, 2, 3, 2, 1, -1, 0, -2, -2, -2, -2 },
            ""),
            new CountingMethod("Red7",new float[] { -1, 1, 1, 1, 1, 1, 1, 0, 0, -1, -1, -1, -1 },
            ""),
            new CountingMethod("Knock-Out",new float[] { -1, 1, 1, 1, 1, 1, 1, 0, 0, -1, -1, -1, -1},
            ""),
            new CountingMethod("Zen Count",new float[] { -1, 1, 1, 2, 2, 2, 1, 0, 0, -2, -2, -2, -2 },
            ""),
        };
    }
    public static string GetDescription(int index)
    {
        return methods[index].description;
    }
    public void UpdateCountingMethod(int value)
    {
        if (methods.Count == 0) 
            methods = GetMethods();
        GameController.CurrentMethodIndex = value;
        stringCounting.text = methods[value].history + $" <color=#ff0000>{methods[value].tableHistory}</color>";
        totalCount.text = methods[value].currentValue.ToString();
        scroll.horizontalNormalizedPosition = 1.4f;
    }
    public static void DiscardInAllMethods()
    {
        foreach (CountingMethod method in methods)
            method.Discard();
        tableScore = 0;
        cc.tableCountCard.text = "0";
        cc.stringCounting.text = methods[GameController.CurrentMethodIndex].history;
    }
    public static void GetZeroValue()
    {
        foreach (CountingMethod method in methods)
            method.GetZeroValue();
        cc.totalCount.text = "0";
        DiscardInAllMethods();
    }
    public static void Counting(CardItem card)
    {
        int value = card.Value;
        int m = GameController.CurrentMethodIndex;
        Debug.Log("Proverka " + value);
        cc.CountTable(value);
        for (int i = 0; i < methods.Count; i++)
        {
            if (methods[i].name == "Red7")
                if(card.Suit >= 2 && card.Value == 7)
                {
                    methods[i].Calculating(value + 1);
                    continue;
                }
            methods[i].Calculating(value);
        }
        //cc.count += cc.gg(value);
        cc.stringCounting.text = methods[m].history + $" <color=#ff0000>{methods[m].tableHistory}</color>";
        cc.totalCount.text = methods[m].currentValue.ToString();
        cc.scroll.horizontalNormalizedPosition = 1.4f;
    }
    public static void ZeroTable()
    {
        AcesCount = 0;
        tableScore = 0;
        tableScoreMax = 0;
        countCardOnTable = 0;
    }
    public void CountTable(int value)
    {
        countCardOnTable++;
        if (value == 1) AcesCount++;
        if (value > 10)
        {
            tableScore += 10;
        }
        else
            tableScore += value;

        if(AcesCount > 0)
        {
            tableScoreMax = tableScore;
            for (int i = 0;i < AcesCount; i++)
            {
                if(!(tableScoreMax + 10 > 21))
                    tableScoreMax += 10;
            }
            if(tableScoreMax != tableScore && tableScoreMax != 21 && tableScore != 21)
            {
                line.enabled = true;
                cc.tableCountCard.text = $"<align=left>{tableScore}</align>\r\n<align=right>{tableScoreMax}</align>";
            }
            else
            {
                line.enabled = false;
                cc.tableCountCard.text = tableScore.ToString();
            }
        }
        else
        {
            line.enabled = false;
            cc.tableCountCard.text = tableScore.ToString();
        }
        if((tableScore == 21 || tableScoreMax == 21) && countCardOnTable == 2)
        {
            Audio.PlaySound(5);
            StartCoroutine(Ulose());
        }
        else if (tableScore >= 21)
        {
            StartCoroutine(Ulose());
        }
    }
    public IEnumerator Ulose()
    {
        SwipeHandlerOnUI.GetOffButton();
        Handheld.Vibrate();
        Handheld.Vibrate();
        yield return new WaitForSeconds(1f);
        SwipeHandlerOnUI.PutTheCards();
    }
}
