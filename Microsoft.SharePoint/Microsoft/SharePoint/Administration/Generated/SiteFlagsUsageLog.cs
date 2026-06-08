using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x0200012E RID: 302
	internal class SiteFlagsUsageLog : BaseSlapiEvent
	{
		// Token: 0x1700054F RID: 1359
		// (get) Token: 0x06000F0F RID: 3855 RVA: 0x00094490 File Offset: 0x00092690
		// (set) Token: 0x06000F10 RID: 3856 RVA: 0x00094498 File Offset: 0x00092698
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long UserId { get; private set; }

		// Token: 0x17000550 RID: 1360
		// (get) Token: 0x06000F11 RID: 3857 RVA: 0x000944A1 File Offset: 0x000926A1
		// (set) Token: 0x06000F12 RID: 3858 RVA: 0x000944A9 File Offset: 0x000926A9
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid SiteId { get; private set; }

		// Token: 0x17000551 RID: 1361
		// (get) Token: 0x06000F13 RID: 3859 RVA: 0x000944B2 File Offset: 0x000926B2
		// (set) Token: 0x06000F14 RID: 3860 RVA: 0x000944BA File Offset: 0x000926BA
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.Hash)]
		public string SiteUrl { get; private set; }

		// Token: 0x17000552 RID: 1362
		// (get) Token: 0x06000F15 RID: 3861 RVA: 0x000944C3 File Offset: 0x000926C3
		// (set) Token: 0x06000F16 RID: 3862 RVA: 0x000944CB File Offset: 0x000926CB
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string PropertyName { get; private set; }

		// Token: 0x17000553 RID: 1363
		// (get) Token: 0x06000F17 RID: 3863 RVA: 0x000944D4 File Offset: 0x000926D4
		// (set) Token: 0x06000F18 RID: 3864 RVA: 0x000944DC File Offset: 0x000926DC
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long PropertyOldValue { get; private set; }

		// Token: 0x17000554 RID: 1364
		// (get) Token: 0x06000F19 RID: 3865 RVA: 0x000944E5 File Offset: 0x000926E5
		// (set) Token: 0x06000F1A RID: 3866 RVA: 0x000944ED File Offset: 0x000926ED
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long PropertyNewValue { get; private set; }

		// Token: 0x17000555 RID: 1365
		// (get) Token: 0x06000F1B RID: 3867 RVA: 0x000944F6 File Offset: 0x000926F6
		// (set) Token: 0x06000F1C RID: 3868 RVA: 0x000944FE File Offset: 0x000926FE
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ProcessName { get; private set; }

		// Token: 0x17000556 RID: 1366
		// (get) Token: 0x06000F1D RID: 3869 RVA: 0x00094507 File Offset: 0x00092707
		// (set) Token: 0x06000F1E RID: 3870 RVA: 0x0009450F File Offset: 0x0009270F
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long ProcessId { get; private set; }

		// Token: 0x06000F1F RID: 3871 RVA: 0x00094518 File Offset: 0x00092718
		public SiteFlagsUsageLog(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("UserId", out obj) && obj is long)
			{
				this.UserId = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("SiteId", out obj) && obj is Guid)
			{
				this.SiteId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("SiteUrl", out obj))
			{
				this.SiteUrl = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("PropertyName", out obj))
			{
				this.PropertyName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("PropertyOldValue", out obj) && obj is long)
			{
				this.PropertyOldValue = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("PropertyNewValue", out obj) && obj is long)
			{
				this.PropertyNewValue = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("ProcessName", out obj))
			{
				this.ProcessName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("ProcessId", out obj) && obj is long)
			{
				this.ProcessId = (long)obj;
			}
		}
	}
}
