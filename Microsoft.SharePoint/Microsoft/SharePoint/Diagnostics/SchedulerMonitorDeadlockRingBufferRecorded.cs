using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002AE8 RID: 10984
	internal sealed class SchedulerMonitorDeadlockRingBufferRecorded : SqlExtendedEvent
	{
		// Token: 0x170084F4 RID: 34036
		// (get) Token: 0x0601A664 RID: 108132 RVA: 0x009472CD File Offset: 0x009454CD
		// (set) Token: 0x0601A665 RID: 108133 RVA: 0x009472D5 File Offset: 0x009454D5
		public uint Id { get; set; }

		// Token: 0x170084F5 RID: 34037
		// (get) Token: 0x0601A666 RID: 108134 RVA: 0x009472DE File Offset: 0x009454DE
		// (set) Token: 0x0601A667 RID: 108135 RVA: 0x009472E6 File Offset: 0x009454E6
		public ulong Timestamp { get; set; }

		// Token: 0x170084F6 RID: 34038
		// (get) Token: 0x0601A668 RID: 108136 RVA: 0x009472EF File Offset: 0x009454EF
		// (set) Token: 0x0601A669 RID: 108137 RVA: 0x009472F7 File Offset: 0x009454F7
		public SqlosEventOpcode Opcode { get; set; }

		// Token: 0x170084F7 RID: 34039
		// (get) Token: 0x0601A66A RID: 108138 RVA: 0x00947300 File Offset: 0x00945500
		// (set) Token: 0x0601A66B RID: 108139 RVA: 0x00947308 File Offset: 0x00945508
		public ushort NodeId { get; set; }

		// Token: 0x170084F8 RID: 34040
		// (get) Token: 0x0601A66C RID: 108140 RVA: 0x00947311 File Offset: 0x00945511
		// (set) Token: 0x0601A66D RID: 108141 RVA: 0x00947319 File Offset: 0x00945519
		public uint ProcessUtilization { get; set; }

		// Token: 0x170084F9 RID: 34041
		// (get) Token: 0x0601A66E RID: 108142 RVA: 0x00947322 File Offset: 0x00945522
		// (set) Token: 0x0601A66F RID: 108143 RVA: 0x0094732A File Offset: 0x0094552A
		public uint SystemIdle { get; set; }

		// Token: 0x170084FA RID: 34042
		// (get) Token: 0x0601A670 RID: 108144 RVA: 0x00947333 File Offset: 0x00945533
		// (set) Token: 0x0601A671 RID: 108145 RVA: 0x0094733B File Offset: 0x0094553B
		public ulong UserModeTime { get; set; }

		// Token: 0x170084FB RID: 34043
		// (get) Token: 0x0601A672 RID: 108146 RVA: 0x00947344 File Offset: 0x00945544
		// (set) Token: 0x0601A673 RID: 108147 RVA: 0x0094734C File Offset: 0x0094554C
		public ulong KernelModeTime { get; set; }

		// Token: 0x170084FC RID: 34044
		// (get) Token: 0x0601A674 RID: 108148 RVA: 0x00947355 File Offset: 0x00945555
		// (set) Token: 0x0601A675 RID: 108149 RVA: 0x0094735D File Offset: 0x0094555D
		public uint PageFaults { get; set; }

		// Token: 0x170084FD RID: 34045
		// (get) Token: 0x0601A676 RID: 108150 RVA: 0x00947366 File Offset: 0x00945566
		// (set) Token: 0x0601A677 RID: 108151 RVA: 0x0094736E File Offset: 0x0094556E
		public ulong WorkingSetDelta { get; set; }

		// Token: 0x170084FE RID: 34046
		// (get) Token: 0x0601A678 RID: 108152 RVA: 0x00947377 File Offset: 0x00945577
		// (set) Token: 0x0601A679 RID: 108153 RVA: 0x0094737F File Offset: 0x0094557F
		public uint MemoryUtilization { get; set; }

		// Token: 0x170084FF RID: 34047
		// (get) Token: 0x0601A67A RID: 108154 RVA: 0x00947388 File Offset: 0x00945588
		// (set) Token: 0x0601A67B RID: 108155 RVA: 0x00947390 File Offset: 0x00945590
		public long[] CallStack { get; set; }

		// Token: 0x17008500 RID: 34048
		// (get) Token: 0x0601A67C RID: 108156 RVA: 0x00947399 File Offset: 0x00945599
		public override string EventName
		{
			get
			{
				return "sqlos.scheduler_monitor_deadlock_ring_buffer_recorded";
			}
		}

		// Token: 0x0601A67D RID: 108157 RVA: 0x009473A0 File Offset: 0x009455A0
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
				this.Opcode = (SqlosEventOpcode)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.NodeId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.ProcessUtilization = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.SystemIdle = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.UserModeTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.KernelModeTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.PageFaults = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 9:
				this.WorkingSetDelta = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 10:
				this.MemoryUtilization = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 11:
				this.CallStack = SqlExtendedEvent.ConvertStringInt64Array(value);
				return;
			default:
				return;
			}
		}
	}
}
