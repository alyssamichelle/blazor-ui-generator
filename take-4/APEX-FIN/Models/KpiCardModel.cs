namespace APEX_FIN.Models;

public class KpiCardModel
{
    public string Title { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string Delta { get; set; } = string.Empty;
    public bool Positive { get; set; }
    public decimal[] SparklineData { get; set; } = Array.Empty<decimal>();
}
