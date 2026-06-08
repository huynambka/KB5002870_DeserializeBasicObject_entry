using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

internal static class SearchApiFactory
{
	internal static SearchApi CreateSearchApi(SPServer server)
	{
		if (SearchConfigWizardSearchApi.InSearchConfigWizardHttpContext)
		{
			return SearchConfigWizardSearchApi.CreateSearchConfigWizardSearchApi(server);
		}
		return SearchApi.CreateSearchApi(server);
	}

	internal static SearchApi CreateSearchApi(SPServer server, SearchServiceApplication application)
	{
		if (SearchConfigWizardSearchApi.InSearchConfigWizardHttpContext)
		{
			return SearchConfigWizardSearchApi.CreateSearchConfigWizardSearchApi(server, application);
		}
		return SearchApi.CreateSearchApi(server, application);
	}

	internal static SearchApi CreateSearchApi(SearchServiceApplication application)
	{
		if (SearchConfigWizardSearchApi.InSearchConfigWizardHttpContext)
		{
			return SearchConfigWizardSearchApi.CreateSearchConfigWizardSearchApi(application);
		}
		return SearchApi.CreateSearchApi(application);
	}

	internal static SearchApi CreateSearchApi(string applicationName)
	{
		if (SearchConfigWizardSearchApi.InSearchConfigWizardHttpContext)
		{
			return SearchConfigWizardSearchApi.CreateSearchConfigWizardSearchApi(applicationName);
		}
		return SearchApi.CreateSearchApi(applicationName);
	}

	internal static SearchApi CreateSearchApi(string applicationName, string databaseConnectionString)
	{
		if (SearchConfigWizardSearchApi.InSearchConfigWizardHttpContext)
		{
			return SearchConfigWizardSearchApi.CreateSearchConfigWizardSearchApi(applicationName, databaseConnectionString);
		}
		return SearchApi.CreateSearchApi(applicationName, databaseConnectionString);
	}

	internal static SearchApi CreateSearchApi(string applicationName, string databaseConnectionString, bool native)
	{
		if (SearchConfigWizardSearchApi.InSearchConfigWizardHttpContext)
		{
			return SearchConfigWizardSearchApi.CreateSearchConfigWizardSearchApi(applicationName, databaseConnectionString, native);
		}
		return SearchApi.CreateSearchApi(applicationName, databaseConnectionString, native);
	}
}
