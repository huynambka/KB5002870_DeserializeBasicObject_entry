using System;
using Microsoft.SharePoint.Deployment;

namespace Microsoft.SharePoint
{
	// Token: 0x02001669 RID: 5737
	[Serializable]
	public class SPCopyMigrationParameters : SPMigrationParameters
	{
		// Token: 0x17004725 RID: 18213
		// (get) Token: 0x0600E8E7 RID: 59623 RVA: 0x005B2014 File Offset: 0x005B0214
		// (set) Token: 0x0600E8E8 RID: 59624 RVA: 0x005B201C File Offset: 0x005B021C
		public Uri[] ExportObjectUris { get; set; }

		// Token: 0x17004726 RID: 18214
		// (get) Token: 0x0600E8E9 RID: 59625 RVA: 0x005B2025 File Offset: 0x005B0225
		// (set) Token: 0x0600E8EA RID: 59626 RVA: 0x005B202D File Offset: 0x005B022D
		public SPIncludeVersions IncludeVersions { get; set; }

		// Token: 0x17004727 RID: 18215
		// (get) Token: 0x0600E8EB RID: 59627 RVA: 0x005B2036 File Offset: 0x005B0236
		// (set) Token: 0x0600E8EC RID: 59628 RVA: 0x005B203E File Offset: 0x005B023E
		public Uri DestinationUri { get; set; }

		// Token: 0x17004728 RID: 18216
		// (get) Token: 0x0600E8ED RID: 59629 RVA: 0x005B2047 File Offset: 0x005B0247
		// (set) Token: 0x0600E8EE RID: 59630 RVA: 0x005B204F File Offset: 0x005B024F
		public int SourceSiteUserId { get; set; }

		// Token: 0x17004729 RID: 18217
		// (get) Token: 0x0600E8EF RID: 59631 RVA: 0x005B2058 File Offset: 0x005B0258
		// (set) Token: 0x0600E8F0 RID: 59632 RVA: 0x005B2060 File Offset: 0x005B0260
		public int TargetSiteUserId { get; set; }

		// Token: 0x1700472A RID: 18218
		// (get) Token: 0x0600E8F1 RID: 59633 RVA: 0x005B2069 File Offset: 0x005B0269
		// (set) Token: 0x0600E8F2 RID: 59634 RVA: 0x005B2071 File Offset: 0x005B0271
		public bool IsMoveCleanupRequest { get; set; }

		// Token: 0x1700472B RID: 18219
		// (get) Token: 0x0600E8F3 RID: 59635 RVA: 0x005B207A File Offset: 0x005B027A
		// (set) Token: 0x0600E8F4 RID: 59636 RVA: 0x005B2082 File Offset: 0x005B0282
		public SPMigrationNameConflictBehavior NameConflictBehavior { get; set; }
	}
}
