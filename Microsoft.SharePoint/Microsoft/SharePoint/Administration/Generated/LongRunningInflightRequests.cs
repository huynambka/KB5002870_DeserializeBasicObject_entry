using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x02000121 RID: 289
	internal class LongRunningInflightRequests : BaseSlapiEvent
	{
		// Token: 0x170004B4 RID: 1204
		// (get) Token: 0x06000DCC RID: 3532 RVA: 0x0009224C File Offset: 0x0009044C
		// (set) Token: 0x06000DCD RID: 3533 RVA: 0x00092254 File Offset: 0x00090454
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string AppPool { get; private set; }

		// Token: 0x170004B5 RID: 1205
		// (get) Token: 0x06000DCE RID: 3534 RVA: 0x0009225D File Offset: 0x0009045D
		// (set) Token: 0x06000DCF RID: 3535 RVA: 0x00092265 File Offset: 0x00090465
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long TimeElapsed { get; private set; }

		// Token: 0x170004B6 RID: 1206
		// (get) Token: 0x06000DD0 RID: 3536 RVA: 0x0009226E File Offset: 0x0009046E
		// (set) Token: 0x06000DD1 RID: 3537 RVA: 0x00092276 File Offset: 0x00090476
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Host { get; private set; }

		// Token: 0x170004B7 RID: 1207
		// (get) Token: 0x06000DD2 RID: 3538 RVA: 0x0009227F File Offset: 0x0009047F
		// (set) Token: 0x06000DD3 RID: 3539 RVA: 0x00092287 File Offset: 0x00090487
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.Hash)]
		public string Url { get; private set; }

		// Token: 0x170004B8 RID: 1208
		// (get) Token: 0x06000DD4 RID: 3540 RVA: 0x00092290 File Offset: 0x00090490
		// (set) Token: 0x06000DD5 RID: 3541 RVA: 0x00092298 File Offset: 0x00090498
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Verb { get; private set; }

		// Token: 0x170004B9 RID: 1209
		// (get) Token: 0x06000DD6 RID: 3542 RVA: 0x000922A1 File Offset: 0x000904A1
		// (set) Token: 0x06000DD7 RID: 3543 RVA: 0x000922A9 File Offset: 0x000904A9
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid RequestCorrelationId { get; private set; }

		// Token: 0x170004BA RID: 1210
		// (get) Token: 0x06000DD8 RID: 3544 RVA: 0x000922B2 File Offset: 0x000904B2
		// (set) Token: 0x06000DD9 RID: 3545 RVA: 0x000922BA File Offset: 0x000904BA
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long Duration { get; private set; }

		// Token: 0x170004BB RID: 1211
		// (get) Token: 0x06000DDA RID: 3546 RVA: 0x000922C3 File Offset: 0x000904C3
		// (set) Token: 0x06000DDB RID: 3547 RVA: 0x000922CB File Offset: 0x000904CB
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long CPUDuration { get; private set; }

		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x06000DDC RID: 3548 RVA: 0x000922D4 File Offset: 0x000904D4
		// (set) Token: 0x06000DDD RID: 3549 RVA: 0x000922DC File Offset: 0x000904DC
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long IISLatency { get; private set; }

		// Token: 0x170004BD RID: 1213
		// (get) Token: 0x06000DDE RID: 3550 RVA: 0x000922E5 File Offset: 0x000904E5
		// (set) Token: 0x06000DDF RID: 3551 RVA: 0x000922ED File Offset: 0x000904ED
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long ManagedMemoryBytes { get; private set; }

		// Token: 0x170004BE RID: 1214
		// (get) Token: 0x06000DE0 RID: 3552 RVA: 0x000922F6 File Offset: 0x000904F6
		// (set) Token: 0x06000DE1 RID: 3553 RVA: 0x000922FE File Offset: 0x000904FE
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long LOH { get; private set; }

		// Token: 0x170004BF RID: 1215
		// (get) Token: 0x06000DE2 RID: 3554 RVA: 0x00092307 File Offset: 0x00090507
		// (set) Token: 0x06000DE3 RID: 3555 RVA: 0x0009230F File Offset: 0x0009050F
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int QueryCount { get; private set; }

		// Token: 0x170004C0 RID: 1216
		// (get) Token: 0x06000DE4 RID: 3556 RVA: 0x00092318 File Offset: 0x00090518
		// (set) Token: 0x06000DE5 RID: 3557 RVA: 0x00092320 File Offset: 0x00090520
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long QueryDurationSum { get; private set; }

		// Token: 0x170004C1 RID: 1217
		// (get) Token: 0x06000DE6 RID: 3558 RVA: 0x00092329 File Offset: 0x00090529
		// (set) Token: 0x06000DE7 RID: 3559 RVA: 0x00092331 File Offset: 0x00090531
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int ServiceCallCount { get; private set; }

		// Token: 0x170004C2 RID: 1218
		// (get) Token: 0x06000DE8 RID: 3560 RVA: 0x0009233A File Offset: 0x0009053A
		// (set) Token: 0x06000DE9 RID: 3561 RVA: 0x00092342 File Offset: 0x00090542
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long ServiceCallDurationSum { get; private set; }

		// Token: 0x170004C3 RID: 1219
		// (get) Token: 0x06000DEA RID: 3562 RVA: 0x0009234B File Offset: 0x0009054B
		// (set) Token: 0x06000DEB RID: 3563 RVA: 0x00092353 File Offset: 0x00090553
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string IISModule { get; private set; }

		// Token: 0x170004C4 RID: 1220
		// (get) Token: 0x06000DEC RID: 3564 RVA: 0x0009235C File Offset: 0x0009055C
		// (set) Token: 0x06000DED RID: 3565 RVA: 0x00092364 File Offset: 0x00090564
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long TimeInModule { get; private set; }

		// Token: 0x170004C5 RID: 1221
		// (get) Token: 0x06000DEE RID: 3566 RVA: 0x0009236D File Offset: 0x0009056D
		// (set) Token: 0x06000DEF RID: 3567 RVA: 0x00092375 File Offset: 0x00090575
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string RequestId { get; private set; }

		// Token: 0x170004C6 RID: 1222
		// (get) Token: 0x06000DF0 RID: 3568 RVA: 0x0009237E File Offset: 0x0009057E
		// (set) Token: 0x06000DF1 RID: 3569 RVA: 0x00092386 File Offset: 0x00090586
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public DateTime RequestStartTimeUTC { get; private set; }

		// Token: 0x170004C7 RID: 1223
		// (get) Token: 0x06000DF2 RID: 3570 RVA: 0x0009238F File Offset: 0x0009058F
		// (set) Token: 0x06000DF3 RID: 3571 RVA: 0x00092397 File Offset: 0x00090597
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public DateTime CBLogTimeUTC { get; private set; }

		// Token: 0x06000DF4 RID: 3572 RVA: 0x000923A0 File Offset: 0x000905A0
		public LongRunningInflightRequests(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("AppPool", out obj))
			{
				this.AppPool = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("TimeElapsed", out obj) && obj is long)
			{
				this.TimeElapsed = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("Host", out obj))
			{
				this.Host = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Url", out obj))
			{
				this.Url = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Verb", out obj))
			{
				this.Verb = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("RequestCorrelationId", out obj) && obj is Guid)
			{
				this.RequestCorrelationId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("Duration", out obj) && obj is long)
			{
				this.Duration = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("CPUDuration", out obj) && obj is long)
			{
				this.CPUDuration = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("IISLatency", out obj) && obj is long)
			{
				this.IISLatency = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("ManagedMemoryBytes", out obj) && obj is long)
			{
				this.ManagedMemoryBytes = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("LOH", out obj) && obj is long)
			{
				this.LOH = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("QueryCount", out obj) && obj is int)
			{
				this.QueryCount = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("QueryDurationSum", out obj) && obj is long)
			{
				this.QueryDurationSum = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("ServiceCallCount", out obj) && obj is int)
			{
				this.ServiceCallCount = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("ServiceCallDurationSum", out obj) && obj is long)
			{
				this.ServiceCallDurationSum = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("IISModule", out obj))
			{
				this.IISModule = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("TimeInModule", out obj) && obj is long)
			{
				this.TimeInModule = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("RequestId", out obj))
			{
				this.RequestId = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("RequestStartTimeUTC", out obj) && obj is DateTime)
			{
				this.RequestStartTimeUTC = (DateTime)obj;
			}
			if (entry.CustomProperties.TryGetValue("CBLogTimeUTC", out obj) && obj is DateTime)
			{
				this.CBLogTimeUTC = (DateTime)obj;
			}
		}
	}
}
