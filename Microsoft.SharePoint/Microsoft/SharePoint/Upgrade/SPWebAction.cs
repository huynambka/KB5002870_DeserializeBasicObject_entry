using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200323A RID: 12858
	public abstract class SPWebAction : SPAction
	{
		// Token: 0x17009DC5 RID: 40389
		// (get) Token: 0x0601E8C6 RID: 125126 RVA: 0x00A85262 File Offset: 0x00A83462
		protected virtual SPWeb Web
		{
			get
			{
				return base.UpgradableObject as SPWeb;
			}
		}

		// Token: 0x0601E8C7 RID: 125127 RVA: 0x00A8526F File Offset: 0x00A8346F
		public override void Commit()
		{
		}

		// Token: 0x0601E8C8 RID: 125128 RVA: 0x00A85271 File Offset: 0x00A83471
		public override void Rollback()
		{
		}
	}
}
