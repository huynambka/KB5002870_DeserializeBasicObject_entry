namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.38.0")]
internal class AddFilePostProcessExtensionsAction1 : SPWebApplicationAction
{
	public override string Description => "Add video files to the supported file post processing extensions";

	public override void Upgrade()
	{
	}
}
