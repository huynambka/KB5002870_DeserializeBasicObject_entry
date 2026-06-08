using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002705 RID: 9989
	internal class SPSqlRowset
	{
		// Token: 0x0601811B RID: 98587 RVA: 0x00919D7B File Offset: 0x00917F7B
		internal SPSqlRowset(object[][] rowset)
		{
			this.m_data = rowset;
		}

		// Token: 0x0601811C RID: 98588 RVA: 0x00919D8A File Offset: 0x00917F8A
		public T GetValue<T>(int row, int column)
		{
			return (T)((object)this.m_data[row][column]);
		}

		// Token: 0x0601811D RID: 98589 RVA: 0x00919D9B File Offset: 0x00917F9B
		public object[] GetRow(int row)
		{
			return this.m_data[row];
		}

		// Token: 0x1700741E RID: 29726
		// (get) Token: 0x0601811E RID: 98590 RVA: 0x00919DA5 File Offset: 0x00917FA5
		public int RowCount
		{
			get
			{
				return this.m_data.Length;
			}
		}

		// Token: 0x0400F50B RID: 62731
		private object[][] m_data;
	}
}
