using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200285E RID: 10334
	internal sealed class SchedulerMonitorSystemHealthRingBufferRecorded : SqlDenaliExtendedEvent
	{
		// Token: 0x17007703 RID: 30467
		// (get) Token: 0x06018837 RID: 100407 RVA: 0x00927108 File Offset: 0x00925308
		// (set) Token: 0x06018838 RID: 100408 RVA: 0x00927110 File Offset: 0x00925310
		public uint Id { get; set; }

		// Token: 0x17007704 RID: 30468
		// (get) Token: 0x06018839 RID: 100409 RVA: 0x00927119 File Offset: 0x00925319
		// (set) Token: 0x0601883A RID: 100410 RVA: 0x00927121 File Offset: 0x00925321
		public ulong Timestamp { get; set; }

		// Token: 0x17007705 RID: 30469
		// (get) Token: 0x0601883B RID: 100411 RVA: 0x0092712A File Offset: 0x0092532A
		// (set) Token: 0x0601883C RID: 100412 RVA: 0x00927132 File Offset: 0x00925332
		public uint ProcessUtilization { get; set; }

		// Token: 0x17007706 RID: 30470
		// (get) Token: 0x0601883D RID: 100413 RVA: 0x0092713B File Offset: 0x0092533B
		// (set) Token: 0x0601883E RID: 100414 RVA: 0x00927143 File Offset: 0x00925343
		public uint SystemIdle { get; set; }

		// Token: 0x17007707 RID: 30471
		// (get) Token: 0x0601883F RID: 100415 RVA: 0x0092714C File Offset: 0x0092534C
		// (set) Token: 0x06018840 RID: 100416 RVA: 0x00927154 File Offset: 0x00925354
		public ulong UserModeTime { get; set; }

		// Token: 0x17007708 RID: 30472
		// (get) Token: 0x06018841 RID: 100417 RVA: 0x0092715D File Offset: 0x0092535D
		// (set) Token: 0x06018842 RID: 100418 RVA: 0x00927165 File Offset: 0x00925365
		public ulong KernelModeTime { get; set; }

		// Token: 0x17007709 RID: 30473
		// (get) Token: 0x06018843 RID: 100419 RVA: 0x0092716E File Offset: 0x0092536E
		// (set) Token: 0x06018844 RID: 100420 RVA: 0x00927176 File Offset: 0x00925376
		public uint PageFaults { get; set; }

		// Token: 0x1700770A RID: 30474
		// (get) Token: 0x06018845 RID: 100421 RVA: 0x0092717F File Offset: 0x0092537F
		// (set) Token: 0x06018846 RID: 100422 RVA: 0x00927187 File Offset: 0x00925387
		public ulong WorkingSetDelta { get; set; }

		// Token: 0x1700770B RID: 30475
		// (get) Token: 0x06018847 RID: 100423 RVA: 0x00927190 File Offset: 0x00925390
		// (set) Token: 0x06018848 RID: 100424 RVA: 0x00927198 File Offset: 0x00925398
		public uint MemoryUtilization { get; set; }

		// Token: 0x1700770C RID: 30476
		// (get) Token: 0x06018849 RID: 100425 RVA: 0x009271A1 File Offset: 0x009253A1
		// (set) Token: 0x0601884A RID: 100426 RVA: 0x009271A9 File Offset: 0x009253A9
		public long[] CallStack { get; set; }

		// Token: 0x1700770D RID: 30477
		// (get) Token: 0x0601884B RID: 100427 RVA: 0x009271B2 File Offset: 0x009253B2
		public override string EventName
		{
			get
			{
				return "sqlos.scheduler_monitor_system_health_ring_buffer_recorded";
			}
		}

		// Token: 0x0601884C RID: 100428 RVA: 0x009271BC File Offset: 0x009253BC
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Id = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Timestamp = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.ProcessUtilization = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.SystemIdle = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.UserModeTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.KernelModeTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.PageFaults = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.WorkingSetDelta = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.MemoryUtilization = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 9:
				this.CallStack = SqlExtendedEvent.ConvertStringInt64Array(value);
				return;
			default:
				return;
			}
		}
	}
}
