namespace Ktadoj.Web.Client.Models;

public sealed class SalesDataItem
{
    public SalesDataItem() { }

    public SalesDataItem(string label, int value)
    {
        Label = label;
        Value = value;
    }

    public string Label { get; set; } = "";
    public int Value { get; set; }
}
