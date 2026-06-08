using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000D2 RID: 210
	internal class ProjectDiagnosticAssert : BaseSlapiEvent
	{
		// Token: 0x17000170 RID: 368
		// (get) Token: 0x060006F5 RID: 1781 RVA: 0x00086AC4 File Offset: 0x00084CC4
		// (set) Token: 0x060006F6 RID: 1782 RVA: 0x00086ACC File Offset: 0x00084CCC
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid SiteId { get; private set; }

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x060006F7 RID: 1783 RVA: 0x00086AD5 File Offset: 0x00084CD5
		// (set) Token: 0x060006F8 RID: 1784 RVA: 0x00086ADD File Offset: 0x00084CDD
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.Hash)]
		public string SiteUrl { get; private set; }

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x060006F9 RID: 1785 RVA: 0x00086AE6 File Offset: 0x00084CE6
		// (set) Token: 0x060006FA RID: 1786 RVA: 0x00086AEE File Offset: 0x00084CEE
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid SiteSubscriptionId2 { get; private set; }

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x060006FB RID: 1787 RVA: 0x00086AF7 File Offset: 0x00084CF7
		// (set) Token: 0x060006FC RID: 1788 RVA: 0x00086AFF File Offset: 0x00084CFF
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid ProjectUid { get; private set; }

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x060006FD RID: 1789 RVA: 0x00086B08 File Offset: 0x00084D08
		// (set) Token: 0x060006FE RID: 1790 RVA: 0x00086B10 File Offset: 0x00084D10
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid AssignmentUid { get; private set; }

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x060006FF RID: 1791 RVA: 0x00086B19 File Offset: 0x00084D19
		// (set) Token: 0x06000700 RID: 1792 RVA: 0x00086B21 File Offset: 0x00084D21
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long ErrorTag { get; private set; }

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x06000701 RID: 1793 RVA: 0x00086B2A File Offset: 0x00084D2A
		// (set) Token: 0x06000702 RID: 1794 RVA: 0x00086B32 File Offset: 0x00084D32
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ErrorText { get; private set; }

		// Token: 0x06000703 RID: 1795 RVA: 0x00086B3C File Offset: 0x00084D3C
		public ProjectDiagnosticAssert(SPLogEventUsageEntry entry)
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
			if (entry.CustomProperties.TryGetValue("SiteSubscriptionId2", out obj) && obj is Guid)
			{
				this.SiteSubscriptionId2 = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("ProjectUid", out obj) && obj is Guid)
			{
				this.ProjectUid = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("AssignmentUid", out obj) && obj is Guid)
			{
				this.AssignmentUid = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("ErrorTag", out obj) && obj is long)
			{
				this.ErrorTag = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("ErrorText", out obj))
			{
				this.ErrorText = obj as string;
			}
		}
	}
}
