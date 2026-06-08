using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000D3 RID: 211
	internal class ProjectDiagnosticTimephasedError : BaseSlapiEvent
	{
		// Token: 0x17000177 RID: 375
		// (get) Token: 0x06000704 RID: 1796 RVA: 0x00086C58 File Offset: 0x00084E58
		// (set) Token: 0x06000705 RID: 1797 RVA: 0x00086C60 File Offset: 0x00084E60
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid SiteId { get; private set; }

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x06000706 RID: 1798 RVA: 0x00086C69 File Offset: 0x00084E69
		// (set) Token: 0x06000707 RID: 1799 RVA: 0x00086C71 File Offset: 0x00084E71
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.Hash)]
		public string SiteUrl { get; private set; }

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x06000708 RID: 1800 RVA: 0x00086C7A File Offset: 0x00084E7A
		// (set) Token: 0x06000709 RID: 1801 RVA: 0x00086C82 File Offset: 0x00084E82
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid SiteSubscriptionId2 { get; private set; }

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x0600070A RID: 1802 RVA: 0x00086C8B File Offset: 0x00084E8B
		// (set) Token: 0x0600070B RID: 1803 RVA: 0x00086C93 File Offset: 0x00084E93
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Store { get; private set; }

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x0600070C RID: 1804 RVA: 0x00086C9C File Offset: 0x00084E9C
		// (set) Token: 0x0600070D RID: 1805 RVA: 0x00086CA4 File Offset: 0x00084EA4
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid ProjectUid { get; private set; }

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x0600070E RID: 1806 RVA: 0x00086CAD File Offset: 0x00084EAD
		// (set) Token: 0x0600070F RID: 1807 RVA: 0x00086CB5 File Offset: 0x00084EB5
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ObjectType { get; private set; }

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x06000710 RID: 1808 RVA: 0x00086CBE File Offset: 0x00084EBE
		// (set) Token: 0x06000711 RID: 1809 RVA: 0x00086CC6 File Offset: 0x00084EC6
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid ObjectUid { get; private set; }

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x06000712 RID: 1810 RVA: 0x00086CCF File Offset: 0x00084ECF
		// (set) Token: 0x06000713 RID: 1811 RVA: 0x00086CD7 File Offset: 0x00084ED7
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string SubObjectType { get; private set; }

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x06000714 RID: 1812 RVA: 0x00086CE0 File Offset: 0x00084EE0
		// (set) Token: 0x06000715 RID: 1813 RVA: 0x00086CE8 File Offset: 0x00084EE8
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid SubObjectUid { get; private set; }

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x06000716 RID: 1814 RVA: 0x00086CF1 File Offset: 0x00084EF1
		// (set) Token: 0x06000717 RID: 1815 RVA: 0x00086CF9 File Offset: 0x00084EF9
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public DateTime SegmentStart { get; private set; }

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x06000718 RID: 1816 RVA: 0x00086D02 File Offset: 0x00084F02
		// (set) Token: 0x06000719 RID: 1817 RVA: 0x00086D0A File Offset: 0x00084F0A
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ErrorTagAsString { get; private set; }

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x0600071A RID: 1818 RVA: 0x00086D13 File Offset: 0x00084F13
		// (set) Token: 0x0600071B RID: 1819 RVA: 0x00086D1B File Offset: 0x00084F1B
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long ErrorTag { get; private set; }

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x0600071C RID: 1820 RVA: 0x00086D24 File Offset: 0x00084F24
		// (set) Token: 0x0600071D RID: 1821 RVA: 0x00086D2C File Offset: 0x00084F2C
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ErrorText { get; private set; }

		// Token: 0x0600071E RID: 1822 RVA: 0x00086D38 File Offset: 0x00084F38
		public ProjectDiagnosticTimephasedError(SPLogEventUsageEntry entry)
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
			if (entry.CustomProperties.TryGetValue("Store", out obj))
			{
				this.Store = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("ProjectUid", out obj) && obj is Guid)
			{
				this.ProjectUid = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("ObjectType", out obj))
			{
				this.ObjectType = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("ObjectUid", out obj) && obj is Guid)
			{
				this.ObjectUid = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("SubObjectType", out obj))
			{
				this.SubObjectType = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("SubObjectUid", out obj) && obj is Guid)
			{
				this.SubObjectUid = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("SegmentStart", out obj) && obj is DateTime)
			{
				this.SegmentStart = (DateTime)obj;
			}
			if (entry.CustomProperties.TryGetValue("ErrorTagAsString", out obj))
			{
				this.ErrorTagAsString = obj as string;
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
