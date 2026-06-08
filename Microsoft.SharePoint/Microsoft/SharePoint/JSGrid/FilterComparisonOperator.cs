using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.JSGrid
{
	// Token: 0x02001C19 RID: 7193
	public class FilterComparisonOperator
	{
		// Token: 0x06011D5D RID: 73053 RVA: 0x006E4B54 File Offset: 0x006E2D54
		public FilterComparisonOperator(string id, FilterComparisonOperator.SingleValueComparer svc, FilterComparisonOperator.MultiValueComparer mvc)
		{
			this.ID = id;
			this.SingleValueCompare = svc;
			this.MultiValueCompare = mvc;
		}

		// Token: 0x170056F7 RID: 22263
		// (get) Token: 0x06011D5E RID: 73054 RVA: 0x006E4B71 File Offset: 0x006E2D71
		// (set) Token: 0x06011D5F RID: 73055 RVA: 0x006E4B79 File Offset: 0x006E2D79
		public string ID { get; private set; }

		// Token: 0x170056F8 RID: 22264
		// (get) Token: 0x06011D60 RID: 73056 RVA: 0x006E4B82 File Offset: 0x006E2D82
		// (set) Token: 0x06011D61 RID: 73057 RVA: 0x006E4B8A File Offset: 0x006E2D8A
		public FilterComparisonOperator.SingleValueComparer SingleValueCompare { get; private set; }

		// Token: 0x170056F9 RID: 22265
		// (get) Token: 0x06011D62 RID: 73058 RVA: 0x006E4B93 File Offset: 0x006E2D93
		// (set) Token: 0x06011D63 RID: 73059 RVA: 0x006E4B9B File Offset: 0x006E2D9B
		public FilterComparisonOperator.MultiValueComparer MultiValueCompare { get; private set; }

		// Token: 0x02001C1A RID: 7194
		// (Invoke) Token: 0x06011D65 RID: 73061
		public delegate bool SingleValueComparer(object dataValue1, object dataValue2, IFilterExpressionUtility utility);

		// Token: 0x02001C1B RID: 7195
		// (Invoke) Token: 0x06011D69 RID: 73065
		public delegate bool MultiValueComparer(IEnumerable<object> dataValue1, IEnumerable<object> dataValue2, IFilterExpressionUtility utility);
	}
}
