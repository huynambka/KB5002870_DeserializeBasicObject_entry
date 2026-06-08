using System;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[ActionBaseType(typeof(SearchGathererDatabaseAction))]
[BackwardsCompatibleAdminComponentSchemaVersion("15.0.7.0")]
[BackwardsCompatibleCrawlComponentSchemaVersion("15.0.7.0")]
[BackwardsCompatibleQueryComponentSchemaVersion("15.0.7.0")]
[BackwardsCompatibleSchemaVersion("15.0.7.0")]
[Guid("54B868C8-365D-4936-84DF-D6928E872713")]
[TargetSchemaVersion("16.0.18.0")]
[TargetUpgradableObject(typeof(SearchGathererDatabase))]
internal class SearchGathererDatabaseSequence : SearchDatabaseSequence
{
	private static readonly TimeSpan TimeoutTillTimerJobStartsRunning = TimeSpan.FromMinutes(4.0);

	private static readonly TimeSpan TimeoutTillTimerJobCompletes = TimeSpan.FromMinutes(60.0);

	public bool IsPropertyStoreDatabase => false;

	internal override DatabaseManager DatabaseManager => new ApplicationGathererDatabaseManager(base.SqlSession);

	internal override string SearchDatabaseVersionIdString => "SearchGathererDatabaseVersionId";

	protected override SearchServiceApplication GetSearchApp()
	{
		((SPDelegate)this).Log.DebugTag(2474561u, string.Format(CultureInfo.InvariantCulture, "Find the parent search application of this database {0}.", new object[1] { base.SearchDatabase.FullName }));
		SearchService service = SearchService.GetService(((SPPersistedObject)base.SearchDatabase).Farm);
		foreach (SPServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)service.SearchApplications)
		{
			SearchServiceApplication searchServiceApplication = item as SearchServiceApplication;
			if ((SPPersistedObject)(object)searchServiceApplication == (SPPersistedObject)null)
			{
				continue;
			}
			foreach (SearchGathererDatabase crawlStoreDatabase in SearchServiceApplicationSequence.GetCrawlStoreDatabases(searchServiceApplication))
			{
				if (((SPPersistedObject)crawlStoreDatabase).Id == ((SPPersistedObject)base.SearchDatabase).Id)
				{
					((SPDelegate)this).Log.DebugTag(2474562u, string.Format(CultureInfo.InvariantCulture, "Found parent search application '{0}' for SearchDatabase.", new object[1] { ((SPPersistedObject)searchServiceApplication).Name }));
					return searchServiceApplication;
				}
			}
		}
		((SPDelegate)this).Log.DebugTag(2474563u, "There's no parent search application.");
		return null;
	}

	public override void PreUpgrade()
	{
		((SPDelegate)this).Log.DebugTag(2474564u, string.Format(CultureInfo.InvariantCulture, "Executing pre-upgrade on search gatherer database '{0}'", new object[1] { base.SearchDatabase.FullName }));
		((SPActionSequence)this).PreUpgrade();
	}
}
