namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.3.0")]
internal class VisualUpgradeAction15 : SPWebWssAction
{
	internal const int MySiteHostWebTemplate = 54;

	internal const int MySitePersonalWebTemplate = 21;

	public override string Description => "Provision new master pages for O15 onto all webs and perform Visual Upgrade.";

	public override void Upgrade()
	{
		base.Log.InfoTag(2458638u, "Modifying UIVersion field choices on the master page gallery in site: {0}\r\nSite Url: {1}", Web.Name, Web.Url);
		UpdateMPLibUIVersionField(Web);
		base.Log.InfoTag(2458639u, "Provisioning seattle master page in site: {0}\r\nSite Url: {1}", Web.Name, Web.Url);
		ProvisionV15MasterPage(Web);
		base.Log.InfoTag(2458640u, "Updating masterpage in site: {0}\r\nSite Url: {1}", Web.Name, Web.Url);
		try
		{
			if (Web.WebTemplateId == 54 || Web.WebTemplateId == 21)
			{
				base.Log.InfoTag(2458641u, "Skipping updating masterpage in site: {0}\r\nSite Url: {1}.\r\nMySiteHost and MySitePersonalSite sites have their own master page upgrade action.", Web.Name, Web.Url);
			}
			else
			{
				Web.ExecuteVisualUpgrade();
			}
		}
		catch (SPException)
		{
			base.Log.WarningTag(2458642u, "Visual Upgrade failed on site: {0}\r\nSite Url: {1}", Web.Name, Web.Url);
		}
	}

	private void UpdateMPLibUIVersionField(SPWeb web)
	{
		SPList catalog = web.GetCatalog(SPListTemplateType.MasterPageCatalog);
		if (catalog != null)
		{
			if (catalog.Fields.TryGetFieldByStaticName("UIVersion") is SPFieldMultiChoice sPFieldMultiChoice)
			{
				try
				{
					if (!sPFieldMultiChoice.Choices.Contains("15"))
					{
						sPFieldMultiChoice.Choices.Add("15");
					}
					sPFieldMultiChoice.DefaultValue = "15";
					sPFieldMultiChoice.Update(pushChangesToLists: true);
					return;
				}
				catch (SPException exception)
				{
					base.Log.ErrorTag(2458643u, "Unable to modify master page gallery UIVersion field. Error updating field.", exception);
					return;
				}
			}
			base.Log.ErrorTag(2458644u, "Unable to modify master page gallery UIVersion field. Could not find field.");
		}
		else
		{
			base.Log.ErrorTag(2458645u, "Unable to modify master page gallery UIVersion field. Could not find master page gallery.");
		}
	}

	private void ProvisionV15MasterPage(SPWeb web)
	{
		SPUtility.ProvisionMasterPage(web, "seattle.master", null, null, "seattle");
	}
}
