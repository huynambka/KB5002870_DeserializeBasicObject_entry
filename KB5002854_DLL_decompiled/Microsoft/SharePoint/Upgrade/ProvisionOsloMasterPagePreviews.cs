namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.20.0")]
internal class ProvisionOsloMasterPagePreviews : SPWebWssAction
{
	public override string Description => "Provision oslo master page preview files.";

	public override void Upgrade()
	{
		base.Log.InfoTag(2458654u, "Provisioning oslo.preview file in site: {0}\r\nSite Url: {1}", Web.Name, Web.Url);
		SPUtility.ProvisionMasterPage(Web, "oslo.preview", null, null, "oslo preview");
	}
}
