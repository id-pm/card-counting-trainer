using TMPro;
using UnityEngine;

public class UICounter : MonoBehaviour
{
    [SerializeField] int MaxValue;
    [SerializeField] int MinValue;
    [SerializeField] int StartValue;
    [SerializeField] TextMeshProUGUI text;
    public static int Value;

    public void Click(bool isUp)
    {
        if(isUp && Value + 1 <= MaxValue)
        {
            Value++;
            text.text = Value.ToString();
        }else if(!isUp && Value - 1 >= MinValue)
        {
            Value--;
            text.text = Value.ToString();
        }
    }
}
