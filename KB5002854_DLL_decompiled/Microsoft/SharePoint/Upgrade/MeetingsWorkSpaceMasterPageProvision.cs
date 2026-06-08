namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.22.0")]
internal class MeetingsWorkSpaceMasterPageProvision : SPWebWssAction
{
	public override string Description => "Upgrade actions that must act on all meetings workspace webs to provision the new master page.";

	public override void Upgrade()
	{
		if (Web.WebTemplateId == 2)
		{
			base.Log.InfoTag(2458655u, "Provisioning MWSV15 master page in site: {0}\r\nSite Url: {1}", Web.Name, Web.Url);
			SPUtility.ProvisionMasterPage(Web, "mwsdefaultv15.master", string.Empty, string.Empty, "MWS V15");
			Web.ExecuteVisualUpgrade();
		}
	}
}
