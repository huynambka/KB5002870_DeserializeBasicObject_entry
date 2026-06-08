using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032F1 RID: 13041
	internal abstract class SPSiteMapDatabaseAction : SPDatabaseWssAction
	{
		// Token: 0x17009E8A RID: 40586
		// (get) Token: 0x0601EAFD RID: 125693 RVA: 0x00A8B7C8 File Offset: 0x00A899C8
		protected SPSiteMapDatabase SiteMapDatabase
		{
			get
			{
				return base.UpgradableObject as SPSiteMapDatabase;
			}
		}
	}
}
