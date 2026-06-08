using System;
using System.Net;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.ContentProcessing.Util;
using Microsoft.Office.Server.Search.ContentPush;

namespace Microsoft.Office.Server.Search.Analytics.AzureClient;

public class AzureConfiguration
{
	public string Endpoint { get; private set; }

	public ICredentials Credentials { get; private set; }

	public string ContentFarm { get; private set; }

	public string ServiceTenant { get; set; }

	public static AzureConfiguration CreateFromSsaProperties(SearchServiceApplication ssa)
	{
		AzureConfiguration azureConfiguration = new AzureConfiguration();
		if (string.IsNullOrEmpty(ssa.ScsAnalyticsEndpoint))
		{
			string property = GetProperty(ssa, "SearchContentService_Endpoint");
			azureConfiguration.Endpoint = ScsAzureEndpoint.CreateAnalyticsEndpoint(property);
		}
		else
		{
			azureConfiguration.Endpoint = ssa.ScsAnalyticsEndpoint;
		}
		azureConfiguration.ContentFarm = GetProperty(ssa, "SearchContentService_ContentFarmId");
		azureConfiguration.ServiceTenant = GetProperty(ssa, "SearchContentService_ServiceTenant");
		azureConfiguration.Credentials = GetCredentials(azureConfiguration.ServiceTenant);
		ULS.SendTraceTag(23962967u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)50, "Analytics Azure API configuration: Endpoint={0}, ContentFarm={1}, ServiceTenant={2}", new object[3] { azureConfiguration.Endpoint, azureConfiguration.ContentFarm, azureConfiguration.ServiceTenant });
		return azureConfiguration;
	}

	private static string GetProperty(SearchServiceApplication ssa, string key)
	{
		string stringProperty = SsaUtil.GetStringProperty(ssa, key, "");
		if (string.IsNullOrWhiteSpace(stringProperty))
		{
			string message = "Could not find SSA property " + key;
			throw new ArgumentException(message);
		}
		return stringProperty;
	}

	private static ICredentials GetCredentials(string spoServiceTenantId)
	{
		return SearchContentServiceClientHelper.GetCredentials(null, spoServiceTenantId);
	}
}
