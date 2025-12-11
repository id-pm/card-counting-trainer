public class CountingMethod
{
    private readonly float[] values = new float[13];
    public string history = "0";
    public string tableHistory = "";
    public float currentValue = 0;
    public string name;
    public string description;

    public void Calculating(int value)
    {
        --value;
        currentValue += values[value];
        tableHistory += (values[value] >= 0 ? "+" : "") + values[value];        
    }
    public void Discard()
    {
        history += tableHistory;
        tableHistory = "";
    }
    public CountingMethod(string name,float[] values, string description = "")
    {
        this.name = name;
        this.values = values;
        this.description = description;
    }
    public void GetZeroValue()
    {
        history = "0";
        tableHistory = "";
        currentValue = 0;
    }
}

