using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02002723 RID: 10019
	internal class SqlSessionWithRange
	{
		// Token: 0x0601827D RID: 98941 RVA: 0x0091F2C3 File Offset: 0x0091D4C3
		public SqlSessionWithRange(SqlSession sqlSession, byte[] rangeStart, byte[] rangeEnd)
		{
			this.SqlSession = sqlSession;
			this.RangeStart = rangeStart;
			this.RangeEnd = rangeEnd;
		}

		// Token: 0x1700746B RID: 29803
		// (get) Token: 0x0601827E RID: 98942 RVA: 0x0091F2E0 File Offset: 0x0091D4E0
		// (set) Token: 0x0601827F RID: 98943 RVA: 0x0091F2E8 File Offset: 0x0091D4E8
		public SqlSession SqlSession { get; private set; }

		// Token: 0x1700746C RID: 29804
		// (get) Token: 0x06018280 RID: 98944 RVA: 0x0091F2F1 File Offset: 0x0091D4F1
		// (set) Token: 0x06018281 RID: 98945 RVA: 0x0091F2F9 File Offset: 0x0091D4F9
		public byte[] RangeStart { get; private set; }

		// Token: 0x1700746D RID: 29805
		// (get) Token: 0x06018282 RID: 98946 RVA: 0x0091F302 File Offset: 0x0091D502
		// (set) Token: 0x06018283 RID: 98947 RVA: 0x0091F30A File Offset: 0x0091D50A
		public byte[] RangeEnd { get; private set; }
	}
}
