using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003259 RID: 12889
	internal abstract class SPWebServiceAction : SPAction
	{
		// Token: 0x17009DEF RID: 40431
		// (get) Token: 0x0601E939 RID: 125241 RVA: 0x00A871B4 File Offset: 0x00A853B4
		public SPWebService WebService
		{
			get
			{
				return base.UpgradableObject as SPWebService;
			}
		}

		// Token: 0x0601E93A RID: 125242 RVA: 0x00A871CE File Offset: 0x00A853CE
		public override void Commit()
		{
		}

		// Token: 0x0601E93B RID: 125243 RVA: 0x00A871D0 File Offset: 0x00A853D0
		public override void Rollback()
		{
		}
	}
}
