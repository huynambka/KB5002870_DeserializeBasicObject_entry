using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003277 RID: 12919
	internal abstract class SPWebApplicationAction : SPAction
	{
		// Token: 0x17009E0D RID: 40461
		// (get) Token: 0x0601E995 RID: 125333 RVA: 0x00A87CD0 File Offset: 0x00A85ED0
		public SPWebApplication WssWebApplication
		{
			get
			{
				if (this.m_webApp == null)
				{
					this.m_webApp = base.UpgradableObject as SPWebApplication;
				}
				return this.m_webApp;
			}
		}

		// Token: 0x0601E996 RID: 125334 RVA: 0x00A87CF7 File Offset: 0x00A85EF7
		public override void Commit()
		{
		}

		// Token: 0x0601E997 RID: 125335 RVA: 0x00A87CF9 File Offset: 0x00A85EF9
		public override void Rollback()
		{
		}

		// Token: 0x0401938C RID: 103308
		private SPWebApplication m_webApp;
	}
}
