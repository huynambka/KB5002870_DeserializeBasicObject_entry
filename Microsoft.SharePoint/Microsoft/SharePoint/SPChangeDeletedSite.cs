using System;
using System.Collections;

namespace Microsoft.SharePoint
{
	// Token: 0x020012CD RID: 4813
	public sealed class SPChangeDeletedSite : SPChange
	{
		// Token: 0x0600BE44 RID: 48708 RVA: 0x004D0B96 File Offset: 0x004CED96
		internal SPChangeDeletedSite(SPChangeCollection changes, ArrayList rows, int rowIndex)
			: base(changes, rows, rowIndex)
		{
		}

		// Token: 0x170038F7 RID: 14583
		// (get) Token: 0x0600BE45 RID: 48709 RVA: 0x004D0BA4 File Offset: 0x004CEDA4
		public Guid? SiteSubscriptionId
		{
			get
			{
				if (base.ChangeType != SPChangeType.Delete)
				{
					return null;
				}
				if (this.m_row[(int)((UIntPtr)7)] == null || this.m_row[(int)((UIntPtr)7)] is DBNull)
				{
					return null;
				}
				return new Guid?((Guid)this.m_row[(int)((UIntPtr)7)]);
			}
		}
	}
}
