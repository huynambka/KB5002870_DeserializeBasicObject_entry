namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.29.0")]
internal class SetNewMaxFileSize15G : SPWebApplicationAction
{
	public override string Description => "Set the new (15GB) maximum file size value.";

	public override void Upgrade()
	{
	}
}
