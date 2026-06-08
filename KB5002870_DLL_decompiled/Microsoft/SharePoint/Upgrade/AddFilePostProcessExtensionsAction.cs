namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.31.0")]
internal class AddFilePostProcessExtensionsAction : SPWebApplicationAction
{
	public override string Description => "Add office docx and pptx to the supported file post processing extensions";

	public override void Upgrade()
	{
	}
}
