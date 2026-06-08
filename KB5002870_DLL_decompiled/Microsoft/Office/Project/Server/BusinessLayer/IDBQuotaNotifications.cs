namespace Microsoft.Office.Project.Server.BusinessLayer;

internal interface IDBQuotaNotifications
{
	string ProjectSiteUrl { get; }

	bool TryGetContactEmails(out string[] emails);

	void SendHtmlNotification(string subject, string body, string[] emailAddresses);
}
