using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200324C RID: 12876
	[TargetSchemaVersion("15.0.36.0")]
	internal class EnsureAppFilesCatalog : SPSiteWssAction
	{
		// Token: 0x17009DD7 RID: 40407
		// (get) Token: 0x0601E8FF RID: 125183 RVA: 0x00A865E4 File Offset: 0x00A847E4
		public override string Description
		{
			get
			{
				return "Adds the App Files Catalog to the Root Web.";
			}
		}

		// Token: 0x0601E900 RID: 125184 RVA: 0x00A865EC File Offset: 0x00A847EC
		public override void Upgrade()
		{
			SPSite site = base.Site;
			SPWeb rootWeb = site.RootWeb;
			if (rootWeb != null && rootWeb.GetCatalog(SPListTemplateType.AppFilesCatalog) == null)
			{
				site.Request.AddOnProvision(rootWeb.Url, 0, 8, false);
			}
		}
	}
}
