using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x0200012D RID: 301
	internal class SiteSubscriptionPropertyUsageLog : BaseSlapiEvent
	{
		// Token: 0x17000547 RID: 1351
		// (get) Token: 0x06000EFE RID: 3838 RVA: 0x000942D4 File Offset: 0x000924D4
		// (set) Token: 0x06000EFF RID: 3839 RVA: 0x000942DC File Offset: 0x000924DC
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long UserId { get; private set; }

		// Token: 0x17000548 RID: 1352
		// (get) Token: 0x06000F00 RID: 3840 RVA: 0x000942E5 File Offset: 0x000924E5
		// (set) Token: 0x06000F01 RID: 3841 RVA: 0x000942ED File Offset: 0x000924ED
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string PropertyName { get; private set; }

		// Token: 0x17000549 RID: 1353
		// (get) Token: 0x06000F02 RID: 3842 RVA: 0x000942F6 File Offset: 0x000924F6
		// (set) Token: 0x06000F03 RID: 3843 RVA: 0x000942FE File Offset: 0x000924FE
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.HashAndEncrypt)]
		public string PropertyOldValue { get; private set; }

		// Token: 0x1700054A RID: 1354
		// (get) Token: 0x06000F04 RID: 3844 RVA: 0x00094307 File Offset: 0x00092507
		// (set) Token: 0x06000F05 RID: 3845 RVA: 0x0009430F File Offset: 0x0009250F
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.HashAndEncrypt)]
		public string PropertyNewValue { get; private set; }

		// Token: 0x1700054B RID: 1355
		// (get) Token: 0x06000F06 RID: 3846 RVA: 0x00094318 File Offset: 0x00092518
		// (set) Token: 0x06000F07 RID: 3847 RVA: 0x00094320 File Offset: 0x00092520
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ProcessName { get; private set; }

		// Token: 0x1700054C RID: 1356
		// (get) Token: 0x06000F08 RID: 3848 RVA: 0x00094329 File Offset: 0x00092529
		// (set) Token: 0x06000F09 RID: 3849 RVA: 0x00094331 File Offset: 0x00092531
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long ProcessId { get; private set; }

		// Token: 0x1700054D RID: 1357
		// (get) Token: 0x06000F0A RID: 3850 RVA: 0x0009433A File Offset: 0x0009253A
		// (set) Token: 0x06000F0B RID: 3851 RVA: 0x00094342 File Offset: 0x00092542
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int OperationType { get; private set; }

		// Token: 0x1700054E RID: 1358
		// (get) Token: 0x06000F0C RID: 3852 RVA: 0x0009434B File Offset: 0x0009254B
		// (set) Token: 0x06000F0D RID: 3853 RVA: 0x00094353 File Offset: 0x00092553
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int TargetStore { get; private set; }

		// Token: 0x06000F0E RID: 3854 RVA: 0x0009435C File Offset: 0x0009255C
		public SiteSubscriptionPropertyUsageLog(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("UserId", out obj) && obj is long)
			{
				this.UserId = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("PropertyName", out obj))
			{
				this.PropertyName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("PropertyOldValue", out obj))
			{
				this.PropertyOldValue = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("PropertyNewValue", out obj))
			{
				this.PropertyNewValue = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("ProcessName", out obj))
			{
				this.ProcessName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("ProcessId", out obj) && obj is long)
			{
				this.ProcessId = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("OperationType", out obj) && obj is int)
			{
				this.OperationType = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("TargetStore", out obj) && obj is int)
			{
				this.TargetStore = (int)obj;
			}
		}
	}
}
