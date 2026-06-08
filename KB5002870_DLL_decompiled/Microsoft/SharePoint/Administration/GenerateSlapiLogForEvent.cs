namespace Microsoft.SharePoint.Administration;

internal class GenerateSlapiLogForEvent
{
	public string Name;

	public void WriteLog(SPSimpleUsageEvent slapiEvent)
	{
		slapiEvent.WriteLog();
	}
}
