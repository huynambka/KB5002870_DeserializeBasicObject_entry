using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031EC RID: 12780
	internal abstract class SPIisWebSiteWssAction : SPAction
	{
		// Token: 0x17009D68 RID: 40296
		// (get) Token: 0x0601E782 RID: 124802 RVA: 0x00A7DA64 File Offset: 0x00A7BC64
		protected SPIisWebSite IisWebSite
		{
			get
			{
				return base.UpgradableObject as SPIisWebSite;
			}
		}

		// Token: 0x17009D69 RID: 40297
		// (get) Token: 0x0601E783 RID: 124803 RVA: 0x00A7DA71 File Offset: 0x00A7BC71
		protected SPWebApplication WebApplication
		{
			get
			{
				return (base.SPSequence as SPIisWebSiteSequence).WebApplication;
			}
		}

		// Token: 0x0601E784 RID: 124804 RVA: 0x00A7DA83 File Offset: 0x00A7BC83
		public override void Commit()
		{
		}

		// Token: 0x0601E785 RID: 124805 RVA: 0x00A7DA85 File Offset: 0x00A7BC85
		public override void Rollback()
		{
		}
	}
}
