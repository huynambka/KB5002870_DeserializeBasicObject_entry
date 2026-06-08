namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.15.0")]
internal class ProvisionOsloMasterPage : SPWebWssAction
{
	public override string Description => "Provision Oslo master page for O15 onto all webs.";

	public override void Upgrade()
	{
		base.Log.InfoTag(2458650u, "Provisioning Oslo master page in site: {0}\r\nSite Url: {1}", Web.Name, Web.Url);
		SPUtility.ProvisionMasterPage(Web, "oslo.master", null, null, "oslo");
	}
}
