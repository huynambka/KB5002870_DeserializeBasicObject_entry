namespace Microsoft.SharePoint.SoapServer;

public interface IAlerts
{
	AlertInfo GetAlerts();

	DeleteFailure[] DeleteAlerts(string[] IDs);
}
