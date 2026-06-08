namespace Microsoft.SharePoint.Interfaces;

internal class SharePointMonitorFactory : ISharePointMonitorFactory
{
	public ISharePointMonitor CreateMonitor(string scenarioName, uint startTag, uint successTag, uint unexpectedFailureTag)
	{
		return new SharePointMonitorAdapter(scenarioName, startTag, successTag, unexpectedFailureTag);
	}
}
