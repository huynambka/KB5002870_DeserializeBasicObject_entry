using System;

namespace Microsoft.SharePoint.Comments.Migration
{
	// Token: 0x02001168 RID: 4456
	internal class CommentExportData
	{
		// Token: 0x17003589 RID: 13705
		// (get) Token: 0x0600B249 RID: 45641 RVA: 0x0047C9E0 File Offset: 0x0047ABE0
		// (set) Token: 0x0600B24A RID: 45642 RVA: 0x0047C9E8 File Offset: 0x0047ABE8
		internal int Id { get; set; }

		// Token: 0x1700358A RID: 13706
		// (get) Token: 0x0600B24B RID: 45643 RVA: 0x0047C9F1 File Offset: 0x0047ABF1
		// (set) Token: 0x0600B24C RID: 45644 RVA: 0x0047C9F9 File Offset: 0x0047ABF9
		internal int ParentId { get; set; }

		// Token: 0x1700358B RID: 13707
		// (get) Token: 0x0600B24D RID: 45645 RVA: 0x0047CA02 File Offset: 0x0047AC02
		// (set) Token: 0x0600B24E RID: 45646 RVA: 0x0047CA0A File Offset: 0x0047AC0A
		internal byte[] Text { get; set; }

		// Token: 0x1700358C RID: 13708
		// (get) Token: 0x0600B24F RID: 45647 RVA: 0x0047CA13 File Offset: 0x0047AC13
		// (set) Token: 0x0600B250 RID: 45648 RVA: 0x0047CA1B File Offset: 0x0047AC1B
		internal int UserId { get; set; }

		// Token: 0x1700358D RID: 13709
		// (get) Token: 0x0600B251 RID: 45649 RVA: 0x0047CA24 File Offset: 0x0047AC24
		// (set) Token: 0x0600B252 RID: 45650 RVA: 0x0047CA2C File Offset: 0x0047AC2C
		internal DateTime Created { get; set; }

		// Token: 0x1700358E RID: 13710
		// (get) Token: 0x0600B253 RID: 45651 RVA: 0x0047CA35 File Offset: 0x0047AC35
		// (set) Token: 0x0600B254 RID: 45652 RVA: 0x0047CA3D File Offset: 0x0047AC3D
		internal int UIVersion { get; set; }

		// Token: 0x1700358F RID: 13711
		// (get) Token: 0x0600B255 RID: 45653 RVA: 0x0047CA46 File Offset: 0x0047AC46
		// (set) Token: 0x0600B256 RID: 45654 RVA: 0x0047CA4E File Offset: 0x0047AC4E
		internal int? ModifiedBy { get; set; }

		// Token: 0x17003590 RID: 13712
		// (get) Token: 0x0600B257 RID: 45655 RVA: 0x0047CA57 File Offset: 0x0047AC57
		// (set) Token: 0x0600B258 RID: 45656 RVA: 0x0047CA5F File Offset: 0x0047AC5F
		internal DateTime? ModifiedDate { get; set; }

		// Token: 0x17003591 RID: 13713
		// (get) Token: 0x0600B259 RID: 45657 RVA: 0x0047CA68 File Offset: 0x0047AC68
		// (set) Token: 0x0600B25A RID: 45658 RVA: 0x0047CA70 File Offset: 0x0047AC70
		internal string Location { get; set; }
	}
}
