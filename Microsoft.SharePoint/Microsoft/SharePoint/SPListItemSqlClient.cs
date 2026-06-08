using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint
{
	// Token: 0x0200151E RID: 5406
	[ClassInterface(ClassInterfaceType.None)]
	internal class SPListItemSqlClient : SPSqlClient, IListItemSqlClient, ISqlClient
	{
		// Token: 0x0600DD2A RID: 56618 RVA: 0x00571C1B File Offset: 0x0056FE1B
		public SPListItemSqlClient(uint uiRowLimit)
		{
			this.m_uiRowLimit = uiRowLimit;
			this.m_bChunkResults = false;
		}

		// Token: 0x170043FF RID: 17407
		// (get) Token: 0x0600DD2B RID: 56619 RVA: 0x00571C3C File Offset: 0x0056FE3C
		internal SPListItemRowset Rowset
		{
			get
			{
				if (this.m_rowset == null)
				{
					this.m_rowset = (SPListItemRowset)base.AdvanceRowset();
				}
				return this.m_rowset;
			}
		}

		// Token: 0x0600DD2C RID: 56620 RVA: 0x00571C5D File Offset: 0x0056FE5D
		protected override SPRowset CreateNewRowset()
		{
			return new SPListItemRowset(this.m_uiRowLimit);
		}

		// Token: 0x0600DD2D RID: 56621 RVA: 0x00571C6A File Offset: 0x0056FE6A
		public override void Reset()
		{
			this.m_rowset = null;
			base.Reset();
		}

		// Token: 0x0600DD2E RID: 56622 RVA: 0x00571C79 File Offset: 0x0056FE79
		public void AddProjectedColumn(uint colIndex)
		{
			this.Rowset.ProjectedColumns.Add((int)colIndex);
		}

		// Token: 0x0600DD2F RID: 56623 RVA: 0x00571C8C File Offset: 0x0056FE8C
		public void AddLookupColumn(uint colIndex)
		{
			this.Rowset.LookupColumns.Add((int)colIndex);
		}

		// Token: 0x0600DD30 RID: 56624 RVA: 0x00571C9F File Offset: 0x0056FE9F
		public void AddUrlColumn(uint colIndex)
		{
			this.Rowset.UrlColumns.Add((int)colIndex);
		}

		// Token: 0x04008B55 RID: 35669
		private uint m_uiRowLimit = 2147483647U;

		// Token: 0x04008B56 RID: 35670
		private SPListItemRowset m_rowset;
	}
}
