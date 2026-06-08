namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.40.0")]
internal class UpdateAllowPoundPercentInPath : SPWebApplicationAction
{
	public override string Description => "Updates the value to allow # and % characters in file and folder names.";

	public override void Upgrade()
	{
	}
}
