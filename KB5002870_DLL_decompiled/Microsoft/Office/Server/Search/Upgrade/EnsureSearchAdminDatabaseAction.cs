using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("14.0.1.0")]
internal sealed class EnsureSearchAdminDatabaseAction : EnsureSearchDatabaseActionBase
{
	public override void Upgrade()
	{
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		if ((SPPersistedObject)(object)base.SearchApplication.SearchAdminDatabase != (SPPersistedObject)null)
		{
			((SPAction)this).Log.DebugTag(2474260u, "Search Admin Database is already assigned for search service application '{0}'.", new object[1] { ((SPPersistedObject)base.SearchApplication).Name });
			return;
		}
		SearchServiceApplication searchApplication = base.SearchApplication;
		SPDatabaseParameters databaseParameters = GetDatabaseParameters("Admin");
		((SPAction)this).Log.DebugTag(2474261u, "Registering admin database for search services application '{0}'.", new object[1] { ((SPPersistedObject)searchApplication).Name });
		SearchAdminDatabase searchAdminDatabase = SearchAdminDatabase.CreateInstance(((SPPersistedObject)searchApplication).Farm, databaseParameters, (SPDatabaseValidation)0);
		if (!((SPDatabase)searchAdminDatabase).IsEmpty())
		{
			string text = string.Format(CultureInfo.InvariantCulture, "The search administration database '{0}' on server '{1}' contains user-defined schema.  Databases must be empty before they can be used.  Delete all of the tables, stored procedures and other objects or use a different database.", new object[2]
			{
				((SPPersistedObject)searchAdminDatabase).Name,
				((SPPersistedObject)((SPDatabase)searchAdminDatabase).Server).Name
			});
			((SPAction)this).Log.ErrorTag(2474262u, text);
			throw new SPUpgradeException(text);
		}
		((SPAction)this).Log.DebugTag(2474263u, "Search admin database was registered.");
		((SPPersistedUpgradableObject)searchAdminDatabase).NeedsUpgrade = true;
		((SPPersistedObject)searchAdminDatabase).Update();
		((SPAction)this).Log.DebugTag(2474264u, "Search admin database was tagged.");
		searchAdminDatabase.GrantDatabaseRole(((SPWindowsService)SearchService.Service).ProcessIdentity.Username, "db_owner");
		searchAdminDatabase.GrantDatabaseRole(((SPWindowsService)SPFarm.Local.TimerService).ProcessIdentity.Username, "db_owner");
		searchApplication.SearchAdminDatabase = searchAdminDatabase;
		((SPPersistedObject)searchApplication).Update();
		((SPPersistedObject)searchAdminDatabase).Status = (SPObjectStatus)0;
		((SPPersistedObject)searchAdminDatabase).Update();
	}
}
