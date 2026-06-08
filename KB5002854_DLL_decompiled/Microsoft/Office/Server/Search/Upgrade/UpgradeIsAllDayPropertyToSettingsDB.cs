using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.69.0")]
internal class UpgradeIsAllDayPropertyToSettingsDB : SearchSettingsDatabaseAction
{
	private const string managedPropertyName = "IsAllDayEvent";

	public override string Description => "Upgrade IsAllDayEvent managed property to make it queryable.";

	public override void Upgrade()
	{
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		((SPAction)this).Log.DebugTag(20992474u, string.Format(CultureInfo.InvariantCulture, "Upgrading IsAllDayEvent managed property"));
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("IsAllDayEvent");
	}
}
