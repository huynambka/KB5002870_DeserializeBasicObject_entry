using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint
{
	// Token: 0x020016F5 RID: 5877
	internal class IndexableFieldInfo
	{
		// Token: 0x0600F02E RID: 61486 RVA: 0x005E20EB File Offset: 0x005E02EB
		internal IndexableFieldInfo(HashSet<SPField> whereFields, SPField orderByField)
		{
			this.WhereFields = whereFields;
			this.OrderByField = orderByField;
		}

		// Token: 0x1700499A RID: 18842
		// (get) Token: 0x0600F02F RID: 61487 RVA: 0x005E2101 File Offset: 0x005E0301
		// (set) Token: 0x0600F030 RID: 61488 RVA: 0x005E2109 File Offset: 0x005E0309
		internal HashSet<SPField> WhereFields { get; set; }

		// Token: 0x1700499B RID: 18843
		// (get) Token: 0x0600F031 RID: 61489 RVA: 0x005E2112 File Offset: 0x005E0312
		// (set) Token: 0x0600F032 RID: 61490 RVA: 0x005E211A File Offset: 0x005E031A
		internal SPField OrderByField { get; set; }
	}
}
