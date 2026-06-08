namespace Microsoft.SharePoint.Utilities;

internal interface IMonitorInfoManager
{
	SPSystemPerformanceMonitorCollection GenerateMonitors();
}
