using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003244 RID: 12868
	[TargetSchemaVersion("15.0.28.0")]
	internal class EnsureAppInstallationPropertiesCatalog : SPSiteWssAction
	{
		// Token: 0x17009DCF RID: 40399
		// (get) Token: 0x0601E8E6 RID: 125158 RVA: 0x00A85D16 File Offset: 0x00A83F16
		public override string Description
		{
			get
			{
				return "Adds the App Installation Properties Catalog to the Root Web.";
			}
		}

		// Token: 0x0601E8E7 RID: 125159 RVA: 0x00A85D20 File Offset: 0x00A83F20
		public override void Upgrade()
		{
			SPSite site = base.Site;
			SPWeb rootWeb = site.RootWeb;
			if (rootWeb == null)
			{
				base.Log.InfoTag(2458571U, "No root web existed.");
			}
			site.Request.AddOnProvision(rootWeb.Url, 0, 7, false);
		}
	}
}
