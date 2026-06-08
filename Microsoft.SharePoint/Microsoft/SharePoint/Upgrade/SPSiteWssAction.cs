using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200323B RID: 12859
	internal abstract class SPSiteWssAction : SPAction
	{
		// Token: 0x17009DC6 RID: 40390
		// (get) Token: 0x0601E8CA RID: 125130 RVA: 0x00A8527B File Offset: 0x00A8347B
		protected SPSite Site
		{
			get
			{
				return base.UpgradableObject as SPSite;
			}
		}

		// Token: 0x0601E8CB RID: 125131 RVA: 0x00A85288 File Offset: 0x00A83488
		public override void Commit()
		{
		}

		// Token: 0x0601E8CC RID: 125132 RVA: 0x00A8528A File Offset: 0x00A8348A
		public override void Rollback()
		{
		}
	}
}
