using System;
using System.Data.SqlClient;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020026FD RID: 9981
	internal class SPChunkedDataReaderResult
	{
		// Token: 0x06018086 RID: 98438 RVA: 0x009176BC File Offset: 0x009158BC
		public SPChunkedDataReaderResult()
		{
			this.m_nRow = -1;
			this.m_nRowCount = 0;
			this.m_nColumnCount = 0;
		}

		// Token: 0x1700740C RID: 29708
		// (get) Token: 0x06018087 RID: 98439 RVA: 0x009176D9 File Offset: 0x009158D9
		public int FieldCount
		{
			get
			{
				return this.m_nColumnCount;
			}
		}

		// Token: 0x1700740D RID: 29709
		// (get) Token: 0x06018088 RID: 98440 RVA: 0x009176E1 File Offset: 0x009158E1
		public bool HasRows
		{
			get
			{
				return this.m_nRowCount > 0;
			}
		}

		// Token: 0x1700740E RID: 29710
		public object this[int i]
		{
			get
			{
				return this.m_array[i, this.m_nRow];
			}
		}

		// Token: 0x0601808A RID: 98442 RVA: 0x00917700 File Offset: 0x00915900
		public void InitFromReader(SqlDataReader reader)
		{
			this.m_nColumnCount = reader.FieldCount;
			this.m_array = new SPChunked2DObjectArray(this.m_nColumnCount, 64);
			while (reader.Read())
			{
				if (this.m_nRowCount >= this.m_array.Dimension1Length)
				{
					this.m_array.Resize(this.m_nRowCount + 1);
				}
				for (int i = 0; i < this.m_nColumnCount; i++)
				{
					this.m_array[i, this.m_nRowCount] = reader.GetValue(i);
				}
				this.m_nRowCount++;
			}
		}

		// Token: 0x0601808B RID: 98443 RVA: 0x00917794 File Offset: 0x00915994
		public bool Read()
		{
			if (this.m_nRow < this.m_nRowCount)
			{
				this.m_nRow++;
			}
			return this.m_nRow < this.m_nRowCount;
		}

		// Token: 0x0601808C RID: 98444 RVA: 0x009177C0 File Offset: 0x009159C0
		public object GetValue(int i)
		{
			return this[i];
		}

		// Token: 0x0601808D RID: 98445 RVA: 0x009177C9 File Offset: 0x009159C9
		public bool IsDBNull(int i)
		{
			return DBNull.Value.Equals(this.GetValue(i));
		}

		// Token: 0x0601808E RID: 98446 RVA: 0x009177DC File Offset: 0x009159DC
		public void Close()
		{
			this.m_array = null;
		}

		// Token: 0x0601808F RID: 98447 RVA: 0x009177E5 File Offset: 0x009159E5
		public void Dispose()
		{
			this.m_array = null;
		}

		// Token: 0x0400F4ED RID: 62701
		private const int c_defaultRows = 64;

		// Token: 0x0400F4EE RID: 62702
		private SPChunked2DObjectArray m_array;

		// Token: 0x0400F4EF RID: 62703
		private int m_nRow;

		// Token: 0x0400F4F0 RID: 62704
		private int m_nRowCount;

		// Token: 0x0400F4F1 RID: 62705
		private int m_nColumnCount;
	}
}
