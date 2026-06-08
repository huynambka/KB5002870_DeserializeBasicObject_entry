using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.119.0")]
internal class AddPolicyAcl2Property : SearchAdminDatabaseAction
{
	private const string PolicyAcl2ManagedProperty = "policyacl2";

	public override string Description => "Add 'policyacl2' property to OOTB schema";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(21234705u, "Installing new OOTB property {0}.", new object[1] { "policyacl2" });
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.UpgradeManagedPropertyWithCheckForDuplicatePrimaryKey("policyacl2");
	}
}
