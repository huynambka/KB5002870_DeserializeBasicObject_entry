using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("14.0.2.0")]
internal sealed class EnsureSearchGathererDatabaseAction : EnsureSearchDatabaseActionBase
{
	public override void Upgrade()
	{
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		if (SearchServiceApplicationSequence.GetCrawlStoreDatabases(base.SearchApplication).Count > 0)
		{
			((SPAction)this).Log.DebugTag(2474265u, "Search Crawl Store Database(s) is/are already assigned for search service application '{0}'.", new object[1] { ((SPPersistedObject)base.SearchApplication).Name });
			return;
		}
		SearchServiceApplication searchApplication = base.SearchApplication;
		SPDatabaseParameters databaseParameters = GetDatabaseParameters("Gatherer");
		((SPAction)this).Log.DebugTag(2474266u, "Registering crawl store database for search services application '{0}'.", new object[1] { ((SPPersistedObject)searchApplication).Name });
		SearchGathererDatabase searchGathererDatabase = SearchGathererDatabase.CreateInstance(((SPPersistedObject)searchApplication).Farm, databaseParameters, (SPDatabaseValidation)0);
		if (!((SPDatabase)searchGathererDatabase).IsEmpty())
		{
			string text = string.Format(CultureInfo.InvariantCulture, "The search crawl database '{0}' on server '{1}' contains user-defined schema.  Databases must be empty before they can be used.  Delete all of the tables, stored procedures and other objects or use a different database.", new object[2]
			{
				((SPPersistedObject)searchGathererDatabase).Name,
				((SPPersistedObject)((SPDatabase)searchGathererDatabase).Server).Name
			});
			((SPAction)this).Log.ErrorTag(2474267u, text);
			throw new SPUpgradeException(text);
		}
		((SPAction)this).Log.DebugTag(2474268u, "Search crawl store database was registered.");
		((SPPersistedUpgradableObject)searchGathererDatabase).NeedsUpgrade = true;
		((SPPersistedObject)searchGathererDatabase).Update();
		((SPAction)this).Log.DebugTag(2474269u, "Search gatherer database was tagged.");
		searchGathererDatabase.GrantDatabaseRole(((SPWindowsService)SearchService.Service).ProcessIdentity.Username, "db_owner");
		searchGathererDatabase.GrantDatabaseRole(((SPWindowsService)SPFarm.Local.TimerService).ProcessIdentity.Username, "db_owner");
		searchApplication.UpgradedCrawlStoreDatabase = searchGathererDatabase;
		((SPPersistedObject)searchApplication).Update();
		((SPPersistedObject)searchGathererDatabase).Status = (SPObjectStatus)0;
		((SPPersistedObject)searchGathererDatabase).Update();
	}
}
