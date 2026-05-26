namespace Ktadoj.SalesChart.Models;

public sealed class SalesPoint
{
    public SalesPoint() { }

    public SalesPoint(string label, int value)
    {
        Label = label;
        Value = value;
    }

    public string Label { get; set; } = "";
    public int Value { get; set; }
}
