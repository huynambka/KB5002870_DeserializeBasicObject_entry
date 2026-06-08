using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020026FE RID: 9982
	internal class SPChunkedDataReader
	{
		// Token: 0x06018090 RID: 98448 RVA: 0x009177EE File Offset: 0x009159EE
		public SPChunkedDataReader()
		{
			this.m_results = new List<SPChunkedDataReaderResult>();
			this.m_iResult = 0;
		}

		// Token: 0x06018091 RID: 98449 RVA: 0x00917808 File Offset: 0x00915A08
		public void InitFromReader(SqlDataReader reader)
		{
			do
			{
				SPChunkedDataReaderResult spchunkedDataReaderResult = new SPChunkedDataReaderResult();
				spchunkedDataReaderResult.InitFromReader(reader);
				this.m_results.Add(spchunkedDataReaderResult);
			}
			while (reader.NextResult());
		}

		// Token: 0x1700740F RID: 29711
		// (get) Token: 0x06018092 RID: 98450 RVA: 0x00917836 File Offset: 0x00915A36
		private SPChunkedDataReaderResult Result
		{
			get
			{
				return this.m_results[this.m_iResult];
			}
		}

		// Token: 0x17007410 RID: 29712
		// (get) Token: 0x06018093 RID: 98451 RVA: 0x00917849 File Offset: 0x00915A49
		public int FieldCount
		{
			get
			{
				return this.Result.FieldCount;
			}
		}

		// Token: 0x17007411 RID: 29713
		// (get) Token: 0x06018094 RID: 98452 RVA: 0x00917858 File Offset: 0x00915A58
		public bool HasRows
		{
			get
			{
				foreach (SPChunkedDataReaderResult spchunkedDataReaderResult in this.m_results)
				{
					if (spchunkedDataReaderResult.HasRows)
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x06018095 RID: 98453 RVA: 0x009178B4 File Offset: 0x00915AB4
		public bool Read()
		{
			return this.Result.Read();
		}

		// Token: 0x17007412 RID: 29714
		public object this[int i]
		{
			get
			{
				return this.Result[i];
			}
		}

		// Token: 0x06018097 RID: 98455 RVA: 0x009178CF File Offset: 0x00915ACF
		public object GetValue(int i)
		{
			return this[i];
		}

		// Token: 0x06018098 RID: 98456 RVA: 0x009178D8 File Offset: 0x00915AD8
		public void Close()
		{
			foreach (SPChunkedDataReaderResult spchunkedDataReaderResult in this.m_results)
			{
				spchunkedDataReaderResult.Close();
			}
		}

		// Token: 0x06018099 RID: 98457 RVA: 0x0091792C File Offset: 0x00915B2C
		public void Dispose()
		{
			this.Close();
		}

		// Token: 0x0601809A RID: 98458 RVA: 0x00917934 File Offset: 0x00915B34
		public bool NextResult()
		{
			if (this.m_iResult < this.m_results.Count)
			{
				this.m_iResult++;
			}
			return this.m_iResult < this.m_results.Count;
		}

		// Token: 0x0400F4F2 RID: 62706
		private List<SPChunkedDataReaderResult> m_results;

		// Token: 0x0400F4F3 RID: 62707
		private int m_iResult;
	}
}
