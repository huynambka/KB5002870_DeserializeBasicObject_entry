using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.80.0")]
internal class AddComplianceAttributeAliasToSettingsDB : SearchSettingsDatabaseAction
{
	private readonly string eDiscoveryAttributeFilterManagedProperty = "eDiscoveryAttributeFilter";

	public override string Description => "Add ComplianceAttribute as alias to managed property eDiscoveryAttributeFilter.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(23080964u, "Add ComplianceAttribute as alias to managed property eDiscoveryAttributeFilter.");
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty(eDiscoveryAttributeFilterManagedProperty);
	}
}
