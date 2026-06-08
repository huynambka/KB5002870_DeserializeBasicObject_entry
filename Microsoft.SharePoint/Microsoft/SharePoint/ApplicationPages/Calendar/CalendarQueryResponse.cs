using System;

namespace Microsoft.SharePoint.ApplicationPages.Calendar
{
	// Token: 0x02000D72 RID: 3442
	public struct CalendarQueryResponse
	{
		// Token: 0x17002C95 RID: 11413
		// (get) Token: 0x06009470 RID: 38000 RVA: 0x003FB3E0 File Offset: 0x003F95E0
		// (set) Token: 0x06009471 RID: 38001 RVA: 0x003FB3E8 File Offset: 0x003F95E8
		public int Options { get; set; }

		// Token: 0x17002C96 RID: 11414
		// (get) Token: 0x06009472 RID: 38002 RVA: 0x003FB3F1 File Offset: 0x003F95F1
		// (set) Token: 0x06009473 RID: 38003 RVA: 0x003FB3F9 File Offset: 0x003F95F9
		public string Table { get; set; }

		// Token: 0x17002C97 RID: 11415
		// (get) Token: 0x06009474 RID: 38004 RVA: 0x003FB402 File Offset: 0x003F9602
		// (set) Token: 0x06009475 RID: 38005 RVA: 0x003FB40A File Offset: 0x003F960A
		public string DatePicker { get; set; }

		// Token: 0x17002C98 RID: 11416
		// (get) Token: 0x06009476 RID: 38006 RVA: 0x003FB413 File Offset: 0x003F9613
		// (set) Token: 0x06009477 RID: 38007 RVA: 0x003FB41B File Offset: 0x003F961B
		public string[] Dates { get; set; }

		// Token: 0x17002C99 RID: 11417
		// (get) Token: 0x06009478 RID: 38008 RVA: 0x003FB424 File Offset: 0x003F9624
		// (set) Token: 0x06009479 RID: 38009 RVA: 0x003FB42C File Offset: 0x003F962C
		public int[] RangeJDay { get; set; }

		// Token: 0x17002C9A RID: 11418
		// (get) Token: 0x0600947A RID: 38010 RVA: 0x003FB435 File Offset: 0x003F9635
		// (set) Token: 0x0600947B RID: 38011 RVA: 0x003FB43D File Offset: 0x003F963D
		public string[] Navs { get; set; }

		// Token: 0x17002C9B RID: 11419
		// (get) Token: 0x0600947C RID: 38012 RVA: 0x003FB446 File Offset: 0x003F9646
		// (set) Token: 0x0600947D RID: 38013 RVA: 0x003FB44E File Offset: 0x003F964E
		public CalendarItemsData Items { get; set; }
	}
}
