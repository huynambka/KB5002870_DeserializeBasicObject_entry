using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003245 RID: 12869
	[TargetSchemaVersion("15.0.29.0")]
	internal class RetitleAppInstallationPropertiesCatalog : SPSiteWssAction
	{
		// Token: 0x17009DD0 RID: 40400
		// (get) Token: 0x0601E8E9 RID: 125161 RVA: 0x00A85D6F File Offset: 0x00A83F6F
		public override string Description
		{
			get
			{
				return "Updates the App Installation Properties Catalog to have a non-empty title.";
			}
		}

		// Token: 0x0601E8EA RID: 125162 RVA: 0x00A85D78 File Offset: 0x00A83F78
		public override void Upgrade()
		{
			SPSite site = base.Site;
			SPList catalog = site.GetCatalog(SPListTemplateType.AppDataCatalog);
			SPWeb rootWeb = site.RootWeb;
			using (new ThreadCultureScope(rootWeb))
			{
				catalog.Title = "appdata";
			}
			catalog.Update();
		}
	}
}
