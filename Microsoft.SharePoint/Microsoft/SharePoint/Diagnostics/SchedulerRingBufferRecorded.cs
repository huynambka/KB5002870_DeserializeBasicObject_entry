using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002AEF RID: 10991
	internal sealed class SchedulerRingBufferRecorded : SqlExtendedEvent
	{
		// Token: 0x17008551 RID: 34129
		// (get) Token: 0x0601A725 RID: 108325 RVA: 0x009480D1 File Offset: 0x009462D1
		// (set) Token: 0x0601A726 RID: 108326 RVA: 0x009480D9 File Offset: 0x009462D9
		public uint Id { get; set; }

		// Token: 0x17008552 RID: 34130
		// (get) Token: 0x0601A727 RID: 108327 RVA: 0x009480E2 File Offset: 0x009462E2
		// (set) Token: 0x0601A728 RID: 108328 RVA: 0x009480EA File Offset: 0x009462EA
		public ulong Timestamp { get; set; }

		// Token: 0x17008553 RID: 34131
		// (get) Token: 0x0601A729 RID: 108329 RVA: 0x009480F3 File Offset: 0x009462F3
		// (set) Token: 0x0601A72A RID: 108330 RVA: 0x009480FB File Offset: 0x009462FB
		public long SchedulerAddress { get; set; }

		// Token: 0x17008554 RID: 34132
		// (get) Token: 0x0601A72B RID: 108331 RVA: 0x00948104 File Offset: 0x00946304
		// (set) Token: 0x0601A72C RID: 108332 RVA: 0x0094810C File Offset: 0x0094630C
		public ulong Ticks { get; set; }

		// Token: 0x17008555 RID: 34133
		// (get) Token: 0x0601A72D RID: 108333 RVA: 0x00948115 File Offset: 0x00946315
		// (set) Token: 0x0601A72E RID: 108334 RVA: 0x0094811D File Offset: 0x0094631D
		public long SourceWorker { get; set; }

		// Token: 0x17008556 RID: 34134
		// (get) Token: 0x0601A72F RID: 108335 RVA: 0x00948126 File Offset: 0x00946326
		// (set) Token: 0x0601A730 RID: 108336 RVA: 0x0094812E File Offset: 0x0094632E
		public long TargetWorker { get; set; }

		// Token: 0x17008557 RID: 34135
		// (get) Token: 0x0601A731 RID: 108337 RVA: 0x00948137 File Offset: 0x00946337
		// (set) Token: 0x0601A732 RID: 108338 RVA: 0x0094813F File Offset: 0x0094633F
		public ulong WorkerSignalTime { get; set; }

		// Token: 0x17008558 RID: 34136
		// (get) Token: 0x0601A733 RID: 108339 RVA: 0x00948148 File Offset: 0x00946348
		// (set) Token: 0x0601A734 RID: 108340 RVA: 0x00948150 File Offset: 0x00946350
		public uint DiskIoCompleted { get; set; }

		// Token: 0x17008559 RID: 34137
		// (get) Token: 0x0601A735 RID: 108341 RVA: 0x00948159 File Offset: 0x00946359
		// (set) Token: 0x0601A736 RID: 108342 RVA: 0x00948161 File Offset: 0x00946361
		public uint TimerExpired { get; set; }

		// Token: 0x1700855A RID: 34138
		// (get) Token: 0x0601A737 RID: 108343 RVA: 0x0094816A File Offset: 0x0094636A
		// (set) Token: 0x0601A738 RID: 108344 RVA: 0x00948172 File Offset: 0x00946372
		public string Action { get; set; }

		// Token: 0x1700855B RID: 34139
		// (get) Token: 0x0601A739 RID: 108345 RVA: 0x0094817B File Offset: 0x0094637B
		// (set) Token: 0x0601A73A RID: 108346 RVA: 0x00948183 File Offset: 0x00946383
		public long[] CallStack { get; set; }

		// Token: 0x1700855C RID: 34140
		// (get) Token: 0x0601A73B RID: 108347 RVA: 0x0094818C File Offset: 0x0094638C
		public override string EventName
		{
			get
			{
				return "sqlos.scheduler_ring_buffer_recorded";
			}
		}

		// Token: 0x0601A73C RID: 108348 RVA: 0x00948194 File Offset: 0x00946394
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
				this.SchedulerAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.Ticks = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.SourceWorker = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.TargetWorker = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.WorkerSignalTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.DiskIoCompleted = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.TimerExpired = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 9:
				this.Action = value;
				return;
			case 10:
				this.CallStack = SqlExtendedEvent.ConvertStringInt64Array(value);
				return;
			default:
				return;
			}
		}
	}
}
