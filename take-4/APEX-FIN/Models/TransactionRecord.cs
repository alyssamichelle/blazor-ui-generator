namespace APEX_FIN.Models;

public class TransactionRecord
{
    public string TransactionId { get; set; } = string.Empty;
    public string Merchant { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "GBP";
    public string Status { get; set; } = string.Empty;
    public string PaymentRail { get; set; } = string.Empty;
    public int RiskScore { get; set; }
    public DateTime Timestamp { get; set; }
    public string AiFlag { get; set; } = string.Empty;
}
