using System;

namespace Microsoft.SharePoint.Activities.Migration
{
	// Token: 0x02000229 RID: 553
	internal class ActivityExportQuery
	{
		// Token: 0x170006F8 RID: 1784
		// (get) Token: 0x06001D62 RID: 7522 RVA: 0x001C74FD File Offset: 0x001C56FD
		// (set) Token: 0x06001D63 RID: 7523 RVA: 0x001C7505 File Offset: 0x001C5705
		internal Guid DocId { get; set; }

		// Token: 0x170006F9 RID: 1785
		// (get) Token: 0x06001D64 RID: 7524 RVA: 0x001C750E File Offset: 0x001C570E
		// (set) Token: 0x06001D65 RID: 7525 RVA: 0x001C7516 File Offset: 0x001C5716
		internal int PageSize { get; set; }

		// Token: 0x170006FA RID: 1786
		// (get) Token: 0x06001D66 RID: 7526 RVA: 0x001C751F File Offset: 0x001C571F
		// (set) Token: 0x06001D67 RID: 7527 RVA: 0x001C7527 File Offset: 0x001C5727
		internal string SkipToken { get; set; }

		// Token: 0x06001D68 RID: 7528 RVA: 0x001C7530 File Offset: 0x001C5730
		internal ActivityExportQuery()
		{
			this.PageSize = 2000;
		}

		// Token: 0x04001404 RID: 5124
		private const int DefaultPageSize = 2000;
	}
}
