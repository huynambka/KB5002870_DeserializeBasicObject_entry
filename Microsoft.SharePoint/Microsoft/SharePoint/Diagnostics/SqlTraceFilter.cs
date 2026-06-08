using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x020019D7 RID: 6615
	internal class SqlTraceFilter
	{
		// Token: 0x06010AB5 RID: 68277 RVA: 0x006652F0 File Offset: 0x006634F0
		private static List<SqlTraceFilter> InitEmptyFilters()
		{
			return new List<SqlTraceFilter>();
		}

		// Token: 0x06010AB6 RID: 68278 RVA: 0x006652F7 File Offset: 0x006634F7
		public SqlTraceFilter(SqlTraceColumns column, string comparisonOperator, object value)
		{
			this.ColumnId = column;
			this.ComparisonOperator = SqlTraceHelper.ParseComparisonOperator(comparisonOperator);
			this.Value = value;
			this.LogicalOperator = 0;
		}

		// Token: 0x170052B1 RID: 21169
		// (get) Token: 0x06010AB7 RID: 68279 RVA: 0x00665320 File Offset: 0x00663520
		// (set) Token: 0x06010AB8 RID: 68280 RVA: 0x00665328 File Offset: 0x00663528
		public SqlTraceColumns ColumnId { get; set; }

		// Token: 0x170052B2 RID: 21170
		// (get) Token: 0x06010AB9 RID: 68281 RVA: 0x00665331 File Offset: 0x00663531
		// (set) Token: 0x06010ABA RID: 68282 RVA: 0x00665339 File Offset: 0x00663539
		public int LogicalOperator { get; set; }

		// Token: 0x170052B3 RID: 21171
		// (get) Token: 0x06010ABB RID: 68283 RVA: 0x00665342 File Offset: 0x00663542
		// (set) Token: 0x06010ABC RID: 68284 RVA: 0x0066534A File Offset: 0x0066354A
		public int ComparisonOperator { get; set; }

		// Token: 0x170052B4 RID: 21172
		// (get) Token: 0x06010ABD RID: 68285 RVA: 0x00665353 File Offset: 0x00663553
		// (set) Token: 0x06010ABE RID: 68286 RVA: 0x0066535B File Offset: 0x0066355B
		public object Value { get; set; }

		// Token: 0x0400AA85 RID: 43653
		internal static List<SqlTraceFilter> None = SqlTraceFilter.InitEmptyFilters();
	}
}
