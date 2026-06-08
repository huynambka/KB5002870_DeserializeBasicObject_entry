using System;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[ActionBaseType(typeof(SearchAnalyticsReportingDatabaseAction))]
[BackwardsCompatibleAdminComponentSchemaVersion("15.0.3.0")]
[BackwardsCompatibleCrawlComponentSchemaVersion("15.0.3.0")]
[BackwardsCompatibleQueryComponentSchemaVersion("15.0.3.0")]
[BackwardsCompatibleSchemaVersion("15.0.3.0")]
[Guid("D5613972-5F12-49BD-967B-CD7B7BAE0770")]
[TargetSchemaVersion("15.0.6.0")]
[TargetUpgradableObject(typeof(SearchAnalyticsReportingDatabase))]
internal class SearchAnalyticsReportingDatabaseSequence : SearchDatabaseSequence
{
	private static readonly TimeSpan TimeoutTillTimerJobStartsRunning = TimeSpan.FromMinutes(4.0);

	private static readonly TimeSpan TimeoutTillTimerJobCompletes = TimeSpan.FromMinutes(60.0);

	internal override DatabaseManager DatabaseManager => new ApplicationAnalyticsReportingDatabaseManager(base.SqlSession);

	internal override string SearchDatabaseVersionIdString => "SearchAnalyticsReportingDatabaseVersionId";

	protected override SearchServiceApplication GetSearchApp()
	{
		((SPDelegate)this).Log.DebugTag(2474513u, string.Format(CultureInfo.InvariantCulture, "Find the parent search application of this database {0}.", new object[1] { base.SearchDatabase.FullName }));
		SearchService service = SearchService.GetService(((SPPersistedObject)base.SearchDatabase).Farm);
		foreach (SPServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)service.SearchApplications)
		{
			SearchServiceApplication searchServiceApplication = item as SearchServiceApplication;
			if ((SPPersistedObject)(object)searchServiceApplication == (SPPersistedObject)null)
			{
				continue;
			}
			foreach (SearchAnalyticsReportingDatabase analyticsReportingDatabase in SearchServiceApplicationSequence.GetAnalyticsReportingDatabases(searchServiceApplication))
			{
				if (((SPPersistedObject)analyticsReportingDatabase).Id == ((SPPersistedObject)base.SearchDatabase).Id)
				{
					((SPDelegate)this).Log.DebugTag(2474514u, string.Format(CultureInfo.InvariantCulture, "Found parent search application '{0}' for SearchDatabase.", new object[1] { ((SPPersistedObject)searchServiceApplication).Name }));
					return searchServiceApplication;
				}
			}
		}
		((SPDelegate)this).Log.DebugTag(2474515u, "There's no parent search application.");
		return null;
	}

	public override void PreUpgrade()
	{
		((SPDelegate)this).Log.DebugTag(2474516u, string.Format(CultureInfo.InvariantCulture, "Executing pre-upgrade on search Analytics Reporting database '{0}'", new object[1] { base.SearchDatabase.FullName }));
		((SPActionSequence)this).PreUpgrade();
	}
}
