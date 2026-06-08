using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003313 RID: 13075
	[TargetSchemaVersion("15.0.28.0")]
	internal class RenameV15MasterPages : SPWebWssAction
	{
		// Token: 0x17009EAF RID: 40623
		// (get) Token: 0x0601EB5A RID: 125786 RVA: 0x00A8C5D4 File Offset: 0x00A8A7D4
		public override string Description
		{
			get
			{
				return "Upgrade action that renames V15 master pages.";
			}
		}

		// Token: 0x0601EB5B RID: 125787 RVA: 0x00A8C5DC File Offset: 0x00A8A7DC
		public override void Upgrade()
		{
			SPList catalog = this.Web.GetCatalog(SPListTemplateType.MasterPageCatalog);
			if (catalog == null)
			{
				base.Log.WarningTag(2466695U, "Cannot find master page gallery. Masterpages will not be provisioned.");
				return;
			}
			base.Log.InfoTag(2458703U, "Attempting to add seattle.master");
			SPFile spfile = SPUtility.ProvisionMasterPage(this.Web, catalog, "seattle.master", null, null, "seattle");
			if (spfile != null)
			{
				spfile.Item["DefaultCssFile"] = "corev15app.css";
				spfile.Item.SystemUpdate();
			}
			base.Log.InfoTag(2458704U, "Attempting to add seattle.preview");
			SPUtility.ProvisionMasterPage(this.Web, catalog, "seattle.preview", null, null, "seattle preview");
			base.Log.InfoTag(2458705U, "Attempting to add oslo.master");
			SPFile spfile2 = SPUtility.ProvisionMasterPage(this.Web, catalog, "oslo.master", null, null, "oslo");
			if (spfile2 != null)
			{
				spfile2.Item["DefaultCssFile"] = "osloapp.css";
				spfile2.Item.SystemUpdate();
			}
			base.Log.InfoTag(2458706U, "Attempting to add oslo.preview");
			SPUtility.ProvisionMasterPage(this.Web, catalog, "oslo.preview", null, null, "oslo preview");
			base.Log.InfoTag(2458707U, "Updating web's master page options to use the new names");
			bool flag = false;
			string masterUrl = this.Web.MasterUrl;
			if (!string.IsNullOrEmpty(masterUrl))
			{
				if (masterUrl.EndsWith("/v15.master", StringComparison.OrdinalIgnoreCase))
				{
					this.Web.MasterUrl = masterUrl.Substring(0, masterUrl.Length - 10) + "seattle.master";
					flag = true;
				}
				if (masterUrl.EndsWith("/belltown.master", StringComparison.OrdinalIgnoreCase))
				{
					this.Web.MasterUrl = masterUrl.Substring(0, masterUrl.Length - 15) + "oslo.master";
					flag = true;
				}
				if (masterUrl.EndsWith("/overlay.master", StringComparison.OrdinalIgnoreCase))
				{
					this.Web.MasterUrl = masterUrl.Substring(0, masterUrl.Length - 14) + "seattle.master";
					flag = true;
				}
			}
			string customMasterUrl = this.Web.CustomMasterUrl;
			if (!string.IsNullOrEmpty(customMasterUrl))
			{
				if (customMasterUrl.EndsWith("/v15.master", StringComparison.OrdinalIgnoreCase))
				{
					this.Web.CustomMasterUrl = customMasterUrl.Substring(0, customMasterUrl.Length - 10) + "seattle.master";
					flag = true;
				}
				if (customMasterUrl.EndsWith("/belltown.master", StringComparison.OrdinalIgnoreCase))
				{
					this.Web.CustomMasterUrl = customMasterUrl.Substring(0, customMasterUrl.Length - 15) + "oslo.master";
					flag = true;
				}
				if (customMasterUrl.EndsWith("/overlay.master", StringComparison.OrdinalIgnoreCase))
				{
					this.Web.CustomMasterUrl = customMasterUrl.Substring(0, customMasterUrl.Length - 14) + "seattle.master";
					flag = true;
				}
			}
			if (flag)
			{
				this.Web.Update();
			}
		}
	}
}
