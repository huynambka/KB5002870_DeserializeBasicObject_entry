namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class GenerateSlapiLogForEvent
{
	public string Name;

	public void WriteLog(SPSimpleUsageEvent slapiEvent)
	{
		slapiEvent.WriteLog();
	}
}
