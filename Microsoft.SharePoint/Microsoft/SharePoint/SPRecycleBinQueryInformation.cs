using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020015E1 RID: 5601
	[ClientCallableType(Name = "RecycleBinQueryInformation", ServerTypeId = "{d525b376-6849-48db-b9d3-7a58f1b00bdf}", ValueObject = true)]
	internal class SPRecycleBinQueryInformation
	{
		// Token: 0x170045C8 RID: 17864
		// (get) Token: 0x0600E46E RID: 58478 RVA: 0x0059D290 File Offset: 0x0059B490
		// (set) Token: 0x0600E46F RID: 58479 RVA: 0x0059D298 File Offset: 0x0059B498
		[ClientCallable]
		public string PagingInfo
		{
			get
			{
				return this.m_pagingInfo;
			}
			set
			{
				this.m_pagingInfo = value;
			}
		}

		// Token: 0x170045C9 RID: 17865
		// (get) Token: 0x0600E470 RID: 58480 RVA: 0x0059D2A1 File Offset: 0x0059B4A1
		// (set) Token: 0x0600E471 RID: 58481 RVA: 0x0059D2A9 File Offset: 0x0059B4A9
		[ClientCallable]
		public int RowLimit
		{
			get
			{
				return this.m_rowLimit;
			}
			set
			{
				this.m_rowLimit = value;
			}
		}

		// Token: 0x170045CA RID: 17866
		// (get) Token: 0x0600E472 RID: 58482 RVA: 0x0059D2B2 File Offset: 0x0059B4B2
		// (set) Token: 0x0600E473 RID: 58483 RVA: 0x0059D2BA File Offset: 0x0059B4BA
		[ClientCallable]
		public bool IsAscending
		{
			get
			{
				return this.m_isAscending;
			}
			set
			{
				this.m_isAscending = value;
			}
		}

		// Token: 0x170045CB RID: 17867
		// (get) Token: 0x0600E474 RID: 58484 RVA: 0x0059D2C3 File Offset: 0x0059B4C3
		// (set) Token: 0x0600E475 RID: 58485 RVA: 0x0059D2CB File Offset: 0x0059B4CB
		[ClientCallable]
		public SPRecycleBinOrderBy OrderBy
		{
			get
			{
				return this.m_orderBy;
			}
			set
			{
				this.m_orderBy = value;
			}
		}

		// Token: 0x170045CC RID: 17868
		// (get) Token: 0x0600E476 RID: 58486 RVA: 0x0059D2D4 File Offset: 0x0059B4D4
		// (set) Token: 0x0600E477 RID: 58487 RVA: 0x0059D2DC File Offset: 0x0059B4DC
		[ClientCallable]
		public SPRecycleBinItemState ItemState
		{
			get
			{
				return this.m_itemState;
			}
			set
			{
				this.m_itemState = value;
			}
		}

		// Token: 0x170045CD RID: 17869
		// (get) Token: 0x0600E478 RID: 58488 RVA: 0x0059D2E5 File Offset: 0x0059B4E5
		// (set) Token: 0x0600E479 RID: 58489 RVA: 0x0059D2ED File Offset: 0x0059B4ED
		[ClientCallable]
		public bool ShowOnlyMyItems
		{
			get
			{
				return this.m_showOnlyMyItems;
			}
			set
			{
				this.m_showOnlyMyItems = value;
			}
		}

		// Token: 0x0600E47A RID: 58490 RVA: 0x0059D2F6 File Offset: 0x0059B4F6
		internal SPRecycleBinQueryInformation()
		{
			this.m_pagingInfo = null;
			this.m_orderBy = SPRecycleBinOrderBy.Min;
			this.m_rowLimit = 50;
			this.m_itemState = SPRecycleBinItemState.FirstStageRecycleBin;
			this.m_isAscending = true;
			this.m_showOnlyMyItems = true;
		}

		// Token: 0x04008FD6 RID: 36822
		private string m_pagingInfo;

		// Token: 0x04008FD7 RID: 36823
		private int m_rowLimit;

		// Token: 0x04008FD8 RID: 36824
		private bool m_isAscending;

		// Token: 0x04008FD9 RID: 36825
		private SPRecycleBinOrderBy m_orderBy;

		// Token: 0x04008FDA RID: 36826
		private SPRecycleBinItemState m_itemState;

		// Token: 0x04008FDB RID: 36827
		private bool m_showOnlyMyItems;
	}
}
