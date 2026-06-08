using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Analytics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class AnalyticsServiceAdministration
{
	private SearchServiceApplication app;

	public AnalyticsServiceAdministration(SearchServiceApplication app)
	{
		if ((SPPersistedObject)(object)app == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("app");
		}
		this.app = app;
	}

	public void Provision()
	{
		try
		{
			AnalyticsEventTypeDefinitionCollection.EnsureOOBEventTypeDefinitionsCurrent(app);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(19235336u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Unexpected, "AnalyticsServiceAdministration.Provision: Unexpected error while calling EnsureOOBEventTypeDefinitionsCurrent: {0}", ex.ToString());
		}
		AnalyticsAdministration.ProvisionRawEventStore(app);
		AnalyticsAdministration.InstallUsageDefinitions();
		AnalyticsEventStoreRetentionJobDefinition.EnsureInstantiated(app.SearchService);
	}

	public static void ProvisionServiceInstance(SearchServiceApplication app)
	{
		try
		{
			AnalyticsAdministration.AddSSAAppPoolAccountToWorkerProcessGroup(app);
			AnalyticsAdministration.ProvisionAnalyticsShare(app);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1394573u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Unexpected, "AnalyticsServiceAdministration.ProvisionServiceInstance: Unexpected error: {0}", ex.ToString());
			throw;
		}
	}

	public static void UnProvisionStaleFileShares(SPServiceApplicationCollection apps)
	{
		try
		{
			AnalyticsAdministration.UnProvisionStaleFileShares(apps);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2174985u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Monitorable, "AnalyticsServiceAdministration.UnProvisionStaleFileShares failed. Will try again later: {0}", ex);
		}
	}
}
