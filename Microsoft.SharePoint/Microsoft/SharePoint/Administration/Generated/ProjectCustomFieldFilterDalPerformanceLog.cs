using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000D8 RID: 216
	internal class ProjectCustomFieldFilterDalPerformanceLog : BaseSlapiEvent
	{
		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x0600077B RID: 1915 RVA: 0x000878C0 File Offset: 0x00085AC0
		// (set) Token: 0x0600077C RID: 1916 RVA: 0x000878C8 File Offset: 0x00085AC8
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid SiteId { get; private set; }

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x0600077D RID: 1917 RVA: 0x000878D1 File Offset: 0x00085AD1
		// (set) Token: 0x0600077E RID: 1918 RVA: 0x000878D9 File Offset: 0x00085AD9
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string SiteUrl { get; private set; }

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x0600077F RID: 1919 RVA: 0x000878E2 File Offset: 0x00085AE2
		// (set) Token: 0x06000780 RID: 1920 RVA: 0x000878EA File Offset: 0x00085AEA
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int LocalCFsDisplayedCount { get; private set; }

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x06000781 RID: 1921 RVA: 0x000878F3 File Offset: 0x00085AF3
		// (set) Token: 0x06000782 RID: 1922 RVA: 0x000878FB File Offset: 0x00085AFB
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int EnterpriseCFSDisplayedCount { get; private set; }

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x06000783 RID: 1923 RVA: 0x00087904 File Offset: 0x00085B04
		// (set) Token: 0x06000784 RID: 1924 RVA: 0x0008790C File Offset: 0x00085B0C
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public DateTime CFSQLQueryStart { get; private set; }

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x06000785 RID: 1925 RVA: 0x00087915 File Offset: 0x00085B15
		// (set) Token: 0x06000786 RID: 1926 RVA: 0x0008791D File Offset: 0x00085B1D
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public DateTime CFSQLQueryEnd { get; private set; }

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x06000787 RID: 1927 RVA: 0x00087926 File Offset: 0x00085B26
		// (set) Token: 0x06000788 RID: 1928 RVA: 0x0008792E File Offset: 0x00085B2E
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool CFSQLQueryFailed { get; private set; }

		// Token: 0x06000789 RID: 1929 RVA: 0x00087938 File Offset: 0x00085B38
		public ProjectCustomFieldFilterDalPerformanceLog(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("SiteId", out obj) && obj is Guid)
			{
				this.SiteId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("SiteUrl", out obj))
			{
				this.SiteUrl = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("LocalCFsDisplayedCount", out obj) && obj is int)
			{
				this.LocalCFsDisplayedCount = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("EnterpriseCFSDisplayedCount", out obj) && obj is int)
			{
				this.EnterpriseCFSDisplayedCount = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("CFSQLQueryStart", out obj) && obj is DateTime)
			{
				this.CFSQLQueryStart = (DateTime)obj;
			}
			if (entry.CustomProperties.TryGetValue("CFSQLQueryEnd", out obj) && obj is DateTime)
			{
				this.CFSQLQueryEnd = (DateTime)obj;
			}
			if (entry.CustomProperties.TryGetValue("CFSQLQueryFailed", out obj) && obj is bool)
			{
				this.CFSQLQueryFailed = (bool)obj;
			}
		}
	}
}
