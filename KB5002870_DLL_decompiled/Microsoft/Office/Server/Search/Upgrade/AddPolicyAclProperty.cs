using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.90.0")]
internal class AddPolicyAclProperty : SearchAdminDatabaseAction
{
	private const string PolicyAclManagedProperty = "policyacl";

	public override string Description => "Add 'policyacl' property to OOTB schema";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(17622352u, "Installing new OOTB property {0}.", new object[1] { "policyacl" });
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("policyacl");
	}
}
