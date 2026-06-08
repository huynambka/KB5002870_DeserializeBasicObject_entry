using System;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[ActionBaseType(typeof(SearchLinksDatabaseAction))]
[BackwardsCompatibleAdminComponentSchemaVersion("15.0.21.0")]
[BackwardsCompatibleCrawlComponentSchemaVersion("15.0.21.0")]
[BackwardsCompatibleQueryComponentSchemaVersion("15.0.21.0")]
[BackwardsCompatibleSchemaVersion("15.0.21.0")]
[Guid("94408489-B9C3-4e64-A435-FC595FDE91CD")]
[TargetSchemaVersion("15.0.23.0")]
[TargetUpgradableObject(typeof(SearchLinksDatabase))]
internal class SearchLinksDatabaseSequence : SearchDatabaseSequence
{
	private static readonly TimeSpan TimeoutTillTimerJobStartsRunning = TimeSpan.FromMinutes(4.0);

	private static readonly TimeSpan TimeoutTillTimerJobCompletes = TimeSpan.FromMinutes(60.0);

	public bool IsPropertyStoreDatabase => false;

	internal override DatabaseManager DatabaseManager => new ApplicationLinksDatabaseManager(base.SqlSession);

	internal override string SearchDatabaseVersionIdString => "SearchLinksDatabaseVersionId";

	protected override SearchServiceApplication GetSearchApp()
	{
		((SPDelegate)this).Log.DebugTag(2474565u, string.Format(CultureInfo.InvariantCulture, "Find the parent search application of this database {0}.", new object[1] { base.SearchDatabase.FullName }));
		SearchService service = SearchService.GetService(((SPPersistedObject)base.SearchDatabase).Farm);
		foreach (SPServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)service.SearchApplications)
		{
			SearchServiceApplication searchServiceApplication = item as SearchServiceApplication;
			if ((SPPersistedObject)(object)searchServiceApplication == (SPPersistedObject)null)
			{
				continue;
			}
			foreach (SearchLinksDatabase linksDatabase in SearchServiceApplicationSequence.GetLinksDatabases(searchServiceApplication))
			{
				if (((SPPersistedObject)linksDatabase).Id == ((SPPersistedObject)base.SearchDatabase).Id)
				{
					((SPDelegate)this).Log.DebugTag(2474566u, string.Format(CultureInfo.InvariantCulture, "Found parent search application '{0}' for SearchDatabase.", new object[1] { ((SPPersistedObject)searchServiceApplication).Name }));
					return searchServiceApplication;
				}
			}
		}
		((SPDelegate)this).Log.DebugTag(2474567u, "There's no parent search application.");
		return null;
	}

	public override void PreUpgrade()
	{
		((SPDelegate)this).Log.DebugTag(2474568u, string.Format(CultureInfo.InvariantCulture, "Executing pre-upgrade on search Links database '{0}'", new object[1] { base.SearchDatabase.FullName }));
		((SPActionSequence)this).PreUpgrade();
	}
}
