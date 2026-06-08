using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000D4 RID: 212
	internal class ProjectDiagnosticTimephased : BaseSlapiEvent
	{
		// Token: 0x17000184 RID: 388
		// (get) Token: 0x0600071F RID: 1823 RVA: 0x00086F24 File Offset: 0x00085124
		// (set) Token: 0x06000720 RID: 1824 RVA: 0x00086F2C File Offset: 0x0008512C
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid SiteId { get; private set; }

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06000721 RID: 1825 RVA: 0x00086F35 File Offset: 0x00085135
		// (set) Token: 0x06000722 RID: 1826 RVA: 0x00086F3D File Offset: 0x0008513D
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.Hash)]
		public string SiteUrl { get; private set; }

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x06000723 RID: 1827 RVA: 0x00086F46 File Offset: 0x00085146
		// (set) Token: 0x06000724 RID: 1828 RVA: 0x00086F4E File Offset: 0x0008514E
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid SiteSubscriptionId2 { get; private set; }

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x06000725 RID: 1829 RVA: 0x00086F57 File Offset: 0x00085157
		// (set) Token: 0x06000726 RID: 1830 RVA: 0x00086F5F File Offset: 0x0008515F
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid ProjectUid { get; private set; }

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x06000727 RID: 1831 RVA: 0x00086F68 File Offset: 0x00085168
		// (set) Token: 0x06000728 RID: 1832 RVA: 0x00086F70 File Offset: 0x00085170
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid AssignmentUid { get; private set; }

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x06000729 RID: 1833 RVA: 0x00086F79 File Offset: 0x00085179
		// (set) Token: 0x0600072A RID: 1834 RVA: 0x00086F81 File Offset: 0x00085181
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string SourceComparison { get; private set; }

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x0600072B RID: 1835 RVA: 0x00086F8A File Offset: 0x0008518A
		// (set) Token: 0x0600072C RID: 1836 RVA: 0x00086F92 File Offset: 0x00085192
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string WorkField { get; private set; }

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x0600072D RID: 1837 RVA: 0x00086F9B File Offset: 0x0008519B
		// (set) Token: 0x0600072E RID: 1838 RVA: 0x00086FA3 File Offset: 0x000851A3
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public DateTime Date { get; private set; }

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x0600072F RID: 1839 RVA: 0x00086FAC File Offset: 0x000851AC
		// (set) Token: 0x06000730 RID: 1840 RVA: 0x00086FB4 File Offset: 0x000851B4
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Result { get; private set; }

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x06000731 RID: 1841 RVA: 0x00086FBD File Offset: 0x000851BD
		// (set) Token: 0x06000732 RID: 1842 RVA: 0x00086FC5 File Offset: 0x000851C5
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public double Value1 { get; private set; }

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x06000733 RID: 1843 RVA: 0x00086FCE File Offset: 0x000851CE
		// (set) Token: 0x06000734 RID: 1844 RVA: 0x00086FD6 File Offset: 0x000851D6
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public double Value2 { get; private set; }

		// Token: 0x06000735 RID: 1845 RVA: 0x00086FE0 File Offset: 0x000851E0
		public ProjectDiagnosticTimephased(SPLogEventUsageEntry entry)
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
			if (entry.CustomProperties.TryGetValue("SourceComparison", out obj))
			{
				this.SourceComparison = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("WorkField", out obj))
			{
				this.WorkField = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Date", out obj) && obj is DateTime)
			{
				this.Date = (DateTime)obj;
			}
			if (entry.CustomProperties.TryGetValue("Result", out obj))
			{
				this.Result = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Value1", out obj) && obj is double)
			{
				this.Value1 = (double)obj;
			}
			if (entry.CustomProperties.TryGetValue("Value2", out obj) && obj is double)
			{
				this.Value2 = (double)obj;
			}
		}
	}
}
