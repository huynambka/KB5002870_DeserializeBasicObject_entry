using System;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[ActionBaseType(typeof(SearchSettingsDatabaseAction))]
[BackwardsCompatibleAdminComponentSchemaVersion("16.0.0.0")]
[BackwardsCompatibleCrawlComponentSchemaVersion("16.0.0.0")]
[BackwardsCompatibleQueryComponentSchemaVersion("16.0.0.0")]
[BackwardsCompatibleSchemaVersion("16.0.0.0")]
[Guid("62030EBA-9AF3-4252-A008-707F4049D0C4")]
[TargetSchemaVersion("16.0.106.0")]
[TargetUpgradableObject(typeof(SearchSettingsDatabase))]
internal class SearchSettingsDatabaseSequence : SearchDatabaseSequence
{
	internal const string EnableClassificationContextInAdminDB = "16.0.57.0";

	private static readonly TimeSpan TimeoutTillTimerJobStartsRunning = TimeSpan.FromMinutes(4.0);

	private static readonly TimeSpan TimeoutTillTimerJobCompletes = TimeSpan.FromMinutes(60.0);

	internal override DatabaseManager DatabaseManager => new ApplicationSearchSettingsDatabaseManager(base.SqlSession);

	internal override string SearchDatabaseVersionIdString => "SearchSettingsDatabaseVersionId";

	protected override SearchServiceApplication GetSearchApp()
	{
		((SPDelegate)this).Log.DebugTag(5793536u, string.Format(CultureInfo.InvariantCulture, "Find the parent search application of this database {0}.", new object[1] { base.SearchDatabase.FullName }));
		SearchService service = SearchService.GetService(((SPPersistedObject)base.SearchDatabase).Farm);
		foreach (SPServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)service.SearchApplications)
		{
			SearchServiceApplication searchServiceApplication = item as SearchServiceApplication;
			if (!((SPPersistedObject)(object)searchServiceApplication == (SPPersistedObject)null) && (SPPersistedObject)(object)base.SearchDatabase == (SPPersistedObject)(object)searchServiceApplication.SearchSettingsDatabase)
			{
				((SPDelegate)this).Log.DebugTag(5793537u, string.Format(CultureInfo.InvariantCulture, "Found parent search application '{0}' for SearchDatabase.", new object[1] { ((SPPersistedObject)searchServiceApplication).Name }));
				return searchServiceApplication;
			}
		}
		((SPDelegate)this).Log.DebugTag(5793538u, "There's no parent search application.");
		return null;
	}

	public override void PreUpgrade()
	{
		((SPDelegate)this).Log.DebugTag(5793539u, string.Format(CultureInfo.InvariantCulture, "Executing pre-upgrade on SearchSettings database '{0}'", new object[1] { base.SearchDatabase.FullName }));
		((SPActionSequence)this).PreUpgrade();
	}
}
