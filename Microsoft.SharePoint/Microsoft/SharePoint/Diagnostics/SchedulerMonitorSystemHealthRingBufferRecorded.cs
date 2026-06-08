using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002AED RID: 10989
	internal sealed class SchedulerMonitorSystemHealthRingBufferRecorded : SqlExtendedEvent
	{
		// Token: 0x17008543 RID: 34115
		// (get) Token: 0x0601A707 RID: 108295 RVA: 0x00947EB6 File Offset: 0x009460B6
		// (set) Token: 0x0601A708 RID: 108296 RVA: 0x00947EBE File Offset: 0x009460BE
		public uint Id { get; set; }

		// Token: 0x17008544 RID: 34116
		// (get) Token: 0x0601A709 RID: 108297 RVA: 0x00947EC7 File Offset: 0x009460C7
		// (set) Token: 0x0601A70A RID: 108298 RVA: 0x00947ECF File Offset: 0x009460CF
		public ulong Timestamp { get; set; }

		// Token: 0x17008545 RID: 34117
		// (get) Token: 0x0601A70B RID: 108299 RVA: 0x00947ED8 File Offset: 0x009460D8
		// (set) Token: 0x0601A70C RID: 108300 RVA: 0x00947EE0 File Offset: 0x009460E0
		public uint ProcessUtilization { get; set; }

		// Token: 0x17008546 RID: 34118
		// (get) Token: 0x0601A70D RID: 108301 RVA: 0x00947EE9 File Offset: 0x009460E9
		// (set) Token: 0x0601A70E RID: 108302 RVA: 0x00947EF1 File Offset: 0x009460F1
		public uint SystemIdle { get; set; }

		// Token: 0x17008547 RID: 34119
		// (get) Token: 0x0601A70F RID: 108303 RVA: 0x00947EFA File Offset: 0x009460FA
		// (set) Token: 0x0601A710 RID: 108304 RVA: 0x00947F02 File Offset: 0x00946102
		public ulong UserModeTime { get; set; }

		// Token: 0x17008548 RID: 34120
		// (get) Token: 0x0601A711 RID: 108305 RVA: 0x00947F0B File Offset: 0x0094610B
		// (set) Token: 0x0601A712 RID: 108306 RVA: 0x00947F13 File Offset: 0x00946113
		public ulong KernelModeTime { get; set; }

		// Token: 0x17008549 RID: 34121
		// (get) Token: 0x0601A713 RID: 108307 RVA: 0x00947F1C File Offset: 0x0094611C
		// (set) Token: 0x0601A714 RID: 108308 RVA: 0x00947F24 File Offset: 0x00946124
		public uint PageFaults { get; set; }

		// Token: 0x1700854A RID: 34122
		// (get) Token: 0x0601A715 RID: 108309 RVA: 0x00947F2D File Offset: 0x0094612D
		// (set) Token: 0x0601A716 RID: 108310 RVA: 0x00947F35 File Offset: 0x00946135
		public ulong WorkingSetDelta { get; set; }

		// Token: 0x1700854B RID: 34123
		// (get) Token: 0x0601A717 RID: 108311 RVA: 0x00947F3E File Offset: 0x0094613E
		// (set) Token: 0x0601A718 RID: 108312 RVA: 0x00947F46 File Offset: 0x00946146
		public uint MemoryUtilization { get; set; }

		// Token: 0x1700854C RID: 34124
		// (get) Token: 0x0601A719 RID: 108313 RVA: 0x00947F4F File Offset: 0x0094614F
		// (set) Token: 0x0601A71A RID: 108314 RVA: 0x00947F57 File Offset: 0x00946157
		public long[] CallStack { get; set; }

		// Token: 0x1700854D RID: 34125
		// (get) Token: 0x0601A71B RID: 108315 RVA: 0x00947F60 File Offset: 0x00946160
		public override string EventName
		{
			get
			{
				return "sqlos.scheduler_monitor_system_health_ring_buffer_recorded";
			}
		}

		// Token: 0x0601A71C RID: 108316 RVA: 0x00947F68 File Offset: 0x00946168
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
