using System;
using Microsoft.SharePoint.AppManagement;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030B7 RID: 12471
	internal abstract class AppManagementServiceDatabaseAction : SPDatabaseWssAction
	{
		// Token: 0x17009B62 RID: 39778
		// (get) Token: 0x0601E3C4 RID: 123844 RVA: 0x00A779CF File Offset: 0x00A75BCF
		protected AppManagementServiceDatabase AppManagementServiceDatabase
		{
			get
			{
				return base.UpgradableObject as AppManagementServiceDatabase;
			}
		}
	}
}
