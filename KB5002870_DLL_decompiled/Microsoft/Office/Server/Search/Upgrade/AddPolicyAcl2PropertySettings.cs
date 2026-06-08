using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.71.0")]
internal class AddPolicyAcl2PropertySettings : SearchSettingsDatabaseAction
{
	private const string PolicyAcl2ManagedProperty = "policyacl2";

	public override string Description => "Add 'policyacl2' property to OOTB schema";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(21234706u, "Installing new OOTB property {0}.", new object[1] { "policyacl2" });
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("policyacl2");
	}
}
