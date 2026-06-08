using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.117.0")]
internal class UpgradeIsAllDayPropertyToQueryableInAdminDB : SearchAdminDatabaseAction
{
	private const string managedPropertyName = "IsAllDayEvent";

	public override string Description => "Upgrade IsAllDayEvent managed property to make it queryable.";

	public override void Upgrade()
	{
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		((SPAction)this).Log.DebugTag(20992472u, string.Format(CultureInfo.InvariantCulture, "Upgrade IsAllDayEvent managed property '{0}' to make it queryable in database '{1}'.", new object[2]
		{
			"IsAllDayEvent",
			base.DatabaseSequence.SearchDatabase.FullName
		}));
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("IsAllDayEvent");
	}
}
