namespace APEX_FIN.Services;

public class DashboardUiState
{
    public string ActiveInsight { get; private set; } = "Monitoring UK payment flow and settlement health.";
    public string ActiveContext { get; private set; } = "Overview";

    public event Action? Changed;

    public void SetInsight(string insight)
    {
        ActiveInsight = insight;
        Changed?.Invoke();
    }

    public void SetContext(string context)
    {
        ActiveContext = context;
        Changed?.Invoke();
    }
}
