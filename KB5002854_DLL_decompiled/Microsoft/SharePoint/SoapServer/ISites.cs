namespace Microsoft.SharePoint.SoapServer;

public interface ISites
{
	string GetSite(string siteUrl);

	uint GetSiteTemplates(uint LCID, out TemplateCollection TemplateList);

	string GetUpdatedFormDigest();

	FormDigestInformation GetUpdatedFormDigestInformation(string url);

	bool[] IsScriptSafeUrl(string[] urls);

	bool[] IsScriptSafeUrlUsingCustomizedDomain(string[] urls);

	int ExportWeb(string jobName, string webUrl, string dataPath, bool includeSubwebs, bool includeUserSecurity, bool overWrite, int cabSize);

	int ImportWeb(string jobName, string webUrl, string[] dataFiles, string logPath, bool includeUserSecurity, bool overWrite);

	string ExportSolution(string solutionFileName, string title, string description, bool fullReuseExportMode, bool includeWebContent);

	string ExportWorkflowTemplate(string solutionFileName, string title, string description, string workflowTemplateName, string destinationListUrl);

	SoapXmlElement CreateWeb(string url, string title, string description, string templateName, uint language, uint locale, uint collationLocale, bool uniquePermissions, bool anonymous, bool presence);

	void DeleteWeb(string url);
}
