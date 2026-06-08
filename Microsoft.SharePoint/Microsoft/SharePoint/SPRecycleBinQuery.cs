using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020015E0 RID: 5600
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPRecycleBinQuery
	{
		// Token: 0x170045C2 RID: 17858
		// (get) Token: 0x0600E460 RID: 58464 RVA: 0x0059D16A File Offset: 0x0059B36A
		// (set) Token: 0x0600E461 RID: 58465 RVA: 0x0059D172 File Offset: 0x0059B372
		public SPRecycleBinItemCollectionPosition ItemCollectionPosition
		{
			get
			{
				return this.m_itemCollectionPosition;
			}
			set
			{
				this.m_itemCollectionPosition = value;
			}
		}

		// Token: 0x170045C3 RID: 17859
		// (get) Token: 0x0600E462 RID: 58466 RVA: 0x0059D17B File Offset: 0x0059B37B
		// (set) Token: 0x0600E463 RID: 58467 RVA: 0x0059D183 File Offset: 0x0059B383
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

		// Token: 0x170045C4 RID: 17860
		// (get) Token: 0x0600E464 RID: 58468 RVA: 0x0059D18C File Offset: 0x0059B38C
		// (set) Token: 0x0600E465 RID: 58469 RVA: 0x0059D194 File Offset: 0x0059B394
		public bool IsAscending
		{
			get
			{
				return this.m_ascending;
			}
			set
			{
				this.m_ascending = value;
			}
		}

		// Token: 0x170045C5 RID: 17861
		// (get) Token: 0x0600E466 RID: 58470 RVA: 0x0059D19D File Offset: 0x0059B39D
		// (set) Token: 0x0600E467 RID: 58471 RVA: 0x0059D1A5 File Offset: 0x0059B3A5
		public int RowLimit
		{
			get
			{
				return this.m_rowLimit;
			}
			set
			{
				if (value <= 0)
				{
					throw new ArgumentException("value");
				}
				this.m_rowLimit = value;
			}
		}

		// Token: 0x170045C6 RID: 17862
		// (get) Token: 0x0600E468 RID: 58472 RVA: 0x0059D1BD File Offset: 0x0059B3BD
		// (set) Token: 0x0600E469 RID: 58473 RVA: 0x0059D1C5 File Offset: 0x0059B3C5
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

		// Token: 0x170045C7 RID: 17863
		// (get) Token: 0x0600E46A RID: 58474 RVA: 0x0059D1CE File Offset: 0x0059B3CE
		// (set) Token: 0x0600E46B RID: 58475 RVA: 0x0059D1D6 File Offset: 0x0059B3D6
		internal bool ShowOnlyMyItems
		{
			get
			{
				return this.m_bShowOnlyMyItems;
			}
			set
			{
				this.m_bShowOnlyMyItems = value;
			}
		}

		// Token: 0x0600E46C RID: 58476 RVA: 0x0059D1E0 File Offset: 0x0059B3E0
		internal static SPRecycleBinQuery FromRecycleBinQueryInformation(SPRecycleBinQueryInformation queryInfo)
		{
			if (queryInfo == null)
			{
				return null;
			}
			SPRecycleBinQuery sprecycleBinQuery = new SPRecycleBinQuery();
			if (string.IsNullOrEmpty(queryInfo.PagingInfo))
			{
				sprecycleBinQuery.ItemCollectionPosition = SPRecycleBinItemCollectionPosition.FirstPage;
			}
			else
			{
				sprecycleBinQuery.ItemCollectionPosition = new SPRecycleBinItemCollectionPosition(queryInfo.PagingInfo);
			}
			sprecycleBinQuery.OrderBy = queryInfo.OrderBy;
			sprecycleBinQuery.RowLimit = queryInfo.RowLimit;
			sprecycleBinQuery.ItemState = queryInfo.ItemState;
			sprecycleBinQuery.IsAscending = queryInfo.IsAscending;
			sprecycleBinQuery.ShowOnlyMyItems = queryInfo.ShowOnlyMyItems;
			return sprecycleBinQuery;
		}

		// Token: 0x04008FD0 RID: 36816
		private SPRecycleBinItemCollectionPosition m_itemCollectionPosition = SPRecycleBinItemCollectionPosition.FirstPage;

		// Token: 0x04008FD1 RID: 36817
		private SPRecycleBinOrderBy m_orderBy;

		// Token: 0x04008FD2 RID: 36818
		private bool m_ascending = true;

		// Token: 0x04008FD3 RID: 36819
		private int m_rowLimit = 50;

		// Token: 0x04008FD4 RID: 36820
		private SPRecycleBinItemState m_itemState = SPRecycleBinItemState.FirstStageRecycleBin;

		// Token: 0x04008FD5 RID: 36821
		private bool m_bShowOnlyMyItems = true;
	}
}
