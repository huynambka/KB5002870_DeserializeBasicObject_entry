using System;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.28.0")]
internal class RenameV15MasterPages : SPWebWssAction
{
	public override string Description => "Upgrade action that renames V15 master pages.";

	public override void Upgrade()
	{
		SPList catalog = Web.GetCatalog(SPListTemplateType.MasterPageCatalog);
		if (catalog == null)
		{
			base.Log.WarningTag(2466695u, "Cannot find master page gallery. Masterpages will not be provisioned.");
			return;
		}
		base.Log.InfoTag(2458703u, "Attempting to add seattle.master");
		SPFile sPFile = SPUtility.ProvisionMasterPage(Web, catalog, "seattle.master", null, null, "seattle");
		if (sPFile != null)
		{
			sPFile.Item["DefaultCssFile"] = "corev15app.css";
			sPFile.Item.SystemUpdate();
		}
		base.Log.InfoTag(2458704u, "Attempting to add seattle.preview");
		SPUtility.ProvisionMasterPage(Web, catalog, "seattle.preview", null, null, "seattle preview");
		base.Log.InfoTag(2458705u, "Attempting to add oslo.master");
		SPFile sPFile2 = SPUtility.ProvisionMasterPage(Web, catalog, "oslo.master", null, null, "oslo");
		if (sPFile2 != null)
		{
			sPFile2.Item["DefaultCssFile"] = "osloapp.css";
			sPFile2.Item.SystemUpdate();
		}
		base.Log.InfoTag(2458706u, "Attempting to add oslo.preview");
		SPUtility.ProvisionMasterPage(Web, catalog, "oslo.preview", null, null, "oslo preview");
		base.Log.InfoTag(2458707u, "Updating web's master page options to use the new names");
		bool flag = false;
		string masterUrl = Web.MasterUrl;
		if (!string.IsNullOrEmpty(masterUrl))
		{
			if (masterUrl.EndsWith("/v15.master", StringComparison.OrdinalIgnoreCase))
			{
				Web.MasterUrl = masterUrl.Substring(0, masterUrl.Length - 10) + "seattle.master";
				flag = true;
			}
			if (masterUrl.EndsWith("/belltown.master", StringComparison.OrdinalIgnoreCase))
			{
				Web.MasterUrl = masterUrl.Substring(0, masterUrl.Length - 15) + "oslo.master";
				flag = true;
			}
			if (masterUrl.EndsWith("/overlay.master", StringComparison.OrdinalIgnoreCase))
			{
				Web.MasterUrl = masterUrl.Substring(0, masterUrl.Length - 14) + "seattle.master";
				flag = true;
			}
		}
		string customMasterUrl = Web.CustomMasterUrl;
		if (!string.IsNullOrEmpty(customMasterUrl))
		{
			if (customMasterUrl.EndsWith("/v15.master", StringComparison.OrdinalIgnoreCase))
			{
				Web.CustomMasterUrl = customMasterUrl.Substring(0, customMasterUrl.Length - 10) + "seattle.master";
				flag = true;
			}
			if (customMasterUrl.EndsWith("/belltown.master", StringComparison.OrdinalIgnoreCase))
			{
				Web.CustomMasterUrl = customMasterUrl.Substring(0, customMasterUrl.Length - 15) + "oslo.master";
				flag = true;
			}
			if (customMasterUrl.EndsWith("/overlay.master", StringComparison.OrdinalIgnoreCase))
			{
				Web.CustomMasterUrl = customMasterUrl.Substring(0, customMasterUrl.Length - 14) + "seattle.master";
				flag = true;
			}
		}
		if (flag)
		{
			Web.Update();
		}
	}
}
