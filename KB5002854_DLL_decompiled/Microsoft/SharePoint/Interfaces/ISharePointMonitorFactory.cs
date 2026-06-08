namespace Microsoft.SharePoint.Interfaces;

internal interface ISharePointMonitorFactory
{
	ISharePointMonitor CreateMonitor(string scenarioName, uint startTag, uint successTag, uint unexpectedFailureTag);
}
