using System;

namespace Microsoft.SharePoint.Activities.Migration
{
	// Token: 0x0200022B RID: 555
	internal class ActivityPeopleExportImportData
	{
		// Token: 0x170006FD RID: 1789
		// (get) Token: 0x06001D6E RID: 7534 RVA: 0x001C757B File Offset: 0x001C577B
		// (set) Token: 0x06001D6F RID: 7535 RVA: 0x001C7583 File Offset: 0x001C5783
		public DateTime ActivityTime { get; set; }

		// Token: 0x170006FE RID: 1790
		// (get) Token: 0x06001D70 RID: 7536 RVA: 0x001C758C File Offset: 0x001C578C
		// (set) Token: 0x06001D71 RID: 7537 RVA: 0x001C7594 File Offset: 0x001C5794
		public long ActivityId { get; set; }

		// Token: 0x170006FF RID: 1791
		// (get) Token: 0x06001D72 RID: 7538 RVA: 0x001C759D File Offset: 0x001C579D
		// (set) Token: 0x06001D73 RID: 7539 RVA: 0x001C75A5 File Offset: 0x001C57A5
		public int PeopleType { get; set; }

		// Token: 0x17000700 RID: 1792
		// (get) Token: 0x06001D74 RID: 7540 RVA: 0x001C75AE File Offset: 0x001C57AE
		// (set) Token: 0x06001D75 RID: 7541 RVA: 0x001C75B6 File Offset: 0x001C57B6
		public int IdType { get; set; }

		// Token: 0x17000701 RID: 1793
		// (get) Token: 0x06001D76 RID: 7542 RVA: 0x001C75BF File Offset: 0x001C57BF
		// (set) Token: 0x06001D77 RID: 7543 RVA: 0x001C75C7 File Offset: 0x001C57C7
		public int UserId { get; set; }

		// Token: 0x17000702 RID: 1794
		// (get) Token: 0x06001D78 RID: 7544 RVA: 0x001C75D0 File Offset: 0x001C57D0
		// (set) Token: 0x06001D79 RID: 7545 RVA: 0x001C75D8 File Offset: 0x001C57D8
		public string IdText { get; set; }
	}
}
