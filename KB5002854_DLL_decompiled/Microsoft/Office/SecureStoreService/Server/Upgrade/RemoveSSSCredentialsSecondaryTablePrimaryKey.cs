using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.SecureStoreService.Server.Upgrade;

[TargetSchemaVersion("15.0.2.0")]
internal sealed class RemoveSSSCredentialsSecondaryTablePrimaryKey : SecureStoreDatabaseAction
{
	public override string Description => "Remove primary key index for SSSCredentials_Secondary";

	public override void Upgrade()
	{
		((SPDatabaseAction)this).DropConstraint("SSSCredentials_Secondary", "SSSCredentials_Secondary_PK");
	}
}
