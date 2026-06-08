namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.10.0")]
internal class ProvisionMasterPagePreviews : SPWebWssAction
{
	public override string Description => "Provision master page preview files.";

	public override void Upgrade()
	{
		SPWeb web = Web;
		base.Log.InfoTag(2458647u, "Provisioning seattle.preview file in site: {0}\r\nSite Url: {1}", web.Name, web.Url);
		SPUtility.ProvisionMasterPage(web, "seattle.preview", null, null, "seattle preview");
	}
}
