using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint
{
	// Token: 0x0200151C RID: 5404
	internal class SPListItemRowset : SPRowset
	{
		// Token: 0x0600DCD5 RID: 56533 RVA: 0x0056F023 File Offset: 0x0056D223
		public SPListItemRowset(uint uiRowLimit)
		{
			this.m_uiRowLimit = uiRowLimit;
		}

		// Token: 0x170043F8 RID: 17400
		// (get) Token: 0x0600DCD6 RID: 56534 RVA: 0x0056F03D File Offset: 0x0056D23D
		public override uint ColumnCount
		{
			get
			{
				if (this.m_projectedColumns != null)
				{
					return (uint)this.m_projectedColumns.Count;
				}
				return (uint)this.ColumnNames.Length;
			}
		}

		// Token: 0x170043F9 RID: 17401
		// (get) Token: 0x0600DCD7 RID: 56535 RVA: 0x0056F05B File Offset: 0x0056D25B
		public override uint RowCount
		{
			get
			{
				if (this.m_uiRowLimit < 2147483647U && this.Rows.Count >= (int)this.m_uiRowLimit)
				{
					return this.m_uiRowLimit;
				}
				return (uint)this.Rows.Count;
			}
		}

		// Token: 0x170043FA RID: 17402
		// (get) Token: 0x0600DCD8 RID: 56536 RVA: 0x0056F08F File Offset: 0x0056D28F
		public List<int> ProjectedColumns
		{
			get
			{
				if (this.m_projectedColumns == null)
				{
					this.m_projectedColumns = new List<int>();
				}
				return this.m_projectedColumns;
			}
		}

		// Token: 0x170043FB RID: 17403
		// (get) Token: 0x0600DCD9 RID: 56537 RVA: 0x0056F0AA File Offset: 0x0056D2AA
		public List<int> LookupColumns
		{
			get
			{
				if (this.m_lookupColumns == null)
				{
					this.m_lookupColumns = new List<int>();
				}
				return this.m_lookupColumns;
			}
		}

		// Token: 0x170043FC RID: 17404
		// (get) Token: 0x0600DCDA RID: 56538 RVA: 0x0056F0C5 File Offset: 0x0056D2C5
		public List<int> UrlColumns
		{
			get
			{
				if (this.m_urlColumns == null)
				{
					this.m_urlColumns = new List<int>();
				}
				return this.m_urlColumns;
			}
		}

		// Token: 0x170043FD RID: 17405
		public object this[int rowIndex, int colIndex]
		{
			get
			{
				int num;
				if (this.m_projectedColumns != null)
				{
					num = this.m_projectedColumns[colIndex];
				}
				else
				{
					num = colIndex;
				}
				return this.Rows[rowIndex][num];
			}
		}

		// Token: 0x170043FE RID: 17406
		// (get) Token: 0x0600DCDC RID: 56540 RVA: 0x0056F114 File Offset: 0x0056D314
		public string PagingInfo
		{
			get
			{
				string text = "";
				if (this.m_uiRowLimit != 2147483647U && (long)this.Rows.Count > (long)((ulong)this.m_uiRowLimit))
				{
					for (int i = 0; i < this.ColumnNames.Length; i++)
					{
						if (this.ColumnNames[i] == "tp_ID")
						{
							text = "Paged=TRUE&p_ID=" + this.Rows[(int)(this.m_uiRowLimit - 1U)][i].ToString();
							break;
						}
					}
				}
				return text;
			}
		}

		// Token: 0x04008B40 RID: 35648
		public uint m_uiRowLimit = 2147483647U;

		// Token: 0x04008B41 RID: 35649
		public List<int> m_projectedColumns;

		// Token: 0x04008B42 RID: 35650
		public List<int> m_lookupColumns;

		// Token: 0x04008B43 RID: 35651
		public List<int> m_urlColumns;
	}
}
