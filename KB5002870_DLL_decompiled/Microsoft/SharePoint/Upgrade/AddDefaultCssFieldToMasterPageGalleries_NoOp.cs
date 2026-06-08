namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.27.0")]
internal class AddDefaultCssFieldToMasterPageGalleries_NoOp : SPSiteWssAction
{
	public override string Description => "Add CustomCssFile field to masterpage galleries in all webs.";

	public override void Upgrade()
	{
	}
}
