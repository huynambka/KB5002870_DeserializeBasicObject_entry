using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030EF RID: 12527
	internal abstract class SPConfigurationDatabaseAction2 : SPDatabaseWssAction
	{
		// Token: 0x17009BA0 RID: 39840
		// (get) Token: 0x0601E470 RID: 124016 RVA: 0x00A78934 File Offset: 0x00A76B34
		protected SPConfigurationDatabase ConfigurationDatabase
		{
			get
			{
				return base.UpgradableObject as SPConfigurationDatabase;
			}
		}
	}
}
