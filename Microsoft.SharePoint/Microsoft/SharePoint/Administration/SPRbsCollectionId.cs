using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000995 RID: 2453
	internal struct SPRbsCollectionId
	{
		// Token: 0x0600658B RID: 25995 RVA: 0x002FD0B9 File Offset: 0x002FB2B9
		internal SPRbsCollectionId(int id)
		{
			this.m_id = id;
		}

		// Token: 0x17001CCD RID: 7373
		// (get) Token: 0x0600658C RID: 25996 RVA: 0x002FD0C2 File Offset: 0x002FB2C2
		internal int Id
		{
			get
			{
				return this.m_id;
			}
		}

		// Token: 0x17001CCE RID: 7374
		// (get) Token: 0x0600658D RID: 25997 RVA: 0x002FD0CA File Offset: 0x002FB2CA
		internal static SPRbsCollectionId Invalid
		{
			get
			{
				return new SPRbsCollectionId(0);
			}
		}

		// Token: 0x17001CCF RID: 7375
		// (get) Token: 0x0600658E RID: 25998 RVA: 0x002FD0D2 File Offset: 0x002FB2D2
		internal bool Valid
		{
			get
			{
				return this.Id != 0;
			}
		}

		// Token: 0x04003C86 RID: 15494
		private int m_id;
	}
}
