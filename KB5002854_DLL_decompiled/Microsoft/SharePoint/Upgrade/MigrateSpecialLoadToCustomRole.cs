namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.2.0")]
internal class MigrateSpecialLoadToCustomRole : SPServerAction
{
	public override string Description => "Migrate SPServer with SpecialLoad role to Custom role.";

	public override void Upgrade()
	{
	}
}
