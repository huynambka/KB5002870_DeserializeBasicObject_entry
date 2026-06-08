using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200285D RID: 10333
	internal sealed class SchedulerMonitorStalledDispatcherRingBufferRecorded : SqlDenaliExtendedEvent
	{
		// Token: 0x170076F3 RID: 30451
		// (get) Token: 0x06018816 RID: 100374 RVA: 0x00926EAA File Offset: 0x009250AA
		// (set) Token: 0x06018817 RID: 100375 RVA: 0x00926EB2 File Offset: 0x009250B2
		public uint Id { get; set; }

		// Token: 0x170076F4 RID: 30452
		// (get) Token: 0x06018818 RID: 100376 RVA: 0x00926EBB File Offset: 0x009250BB
		// (set) Token: 0x06018819 RID: 100377 RVA: 0x00926EC3 File Offset: 0x009250C3
		public ulong Timestamp { get; set; }

		// Token: 0x170076F5 RID: 30453
		// (get) Token: 0x0601881A RID: 100378 RVA: 0x00926ECC File Offset: 0x009250CC
		// (set) Token: 0x0601881B RID: 100379 RVA: 0x00926ED4 File Offset: 0x009250D4
		public SqlosEventOpcode Opcode { get; set; }

		// Token: 0x170076F6 RID: 30454
		// (get) Token: 0x0601881C RID: 100380 RVA: 0x00926EDD File Offset: 0x009250DD
		// (set) Token: 0x0601881D RID: 100381 RVA: 0x00926EE5 File Offset: 0x009250E5
		public ushort NodeId { get; set; }

		// Token: 0x170076F7 RID: 30455
		// (get) Token: 0x0601881E RID: 100382 RVA: 0x00926EEE File Offset: 0x009250EE
		// (set) Token: 0x0601881F RID: 100383 RVA: 0x00926EF6 File Offset: 0x009250F6
		public string Worker { get; set; }

		// Token: 0x170076F8 RID: 30456
		// (get) Token: 0x06018820 RID: 100384 RVA: 0x00926EFF File Offset: 0x009250FF
		// (set) Token: 0x06018821 RID: 100385 RVA: 0x00926F07 File Offset: 0x00925107
		public ulong Yields { get; set; }

		// Token: 0x170076F9 RID: 30457
		// (get) Token: 0x06018822 RID: 100386 RVA: 0x00926F10 File Offset: 0x00925110
		// (set) Token: 0x06018823 RID: 100387 RVA: 0x00926F18 File Offset: 0x00925118
		public uint WorkerUtilization { get; set; }

		// Token: 0x170076FA RID: 30458
		// (get) Token: 0x06018824 RID: 100388 RVA: 0x00926F21 File Offset: 0x00925121
		// (set) Token: 0x06018825 RID: 100389 RVA: 0x00926F29 File Offset: 0x00925129
		public uint ProcessUtilization { get; set; }

		// Token: 0x170076FB RID: 30459
		// (get) Token: 0x06018826 RID: 100390 RVA: 0x00926F32 File Offset: 0x00925132
		// (set) Token: 0x06018827 RID: 100391 RVA: 0x00926F3A File Offset: 0x0092513A
		public uint SystemIdle { get; set; }

		// Token: 0x170076FC RID: 30460
		// (get) Token: 0x06018828 RID: 100392 RVA: 0x00926F43 File Offset: 0x00925143
		// (set) Token: 0x06018829 RID: 100393 RVA: 0x00926F4B File Offset: 0x0092514B
		public ulong UserModeTime { get; set; }

		// Token: 0x170076FD RID: 30461
		// (get) Token: 0x0601882A RID: 100394 RVA: 0x00926F54 File Offset: 0x00925154
		// (set) Token: 0x0601882B RID: 100395 RVA: 0x00926F5C File Offset: 0x0092515C
		public ulong KernelModeTime { get; set; }

		// Token: 0x170076FE RID: 30462
		// (get) Token: 0x0601882C RID: 100396 RVA: 0x00926F65 File Offset: 0x00925165
		// (set) Token: 0x0601882D RID: 100397 RVA: 0x00926F6D File Offset: 0x0092516D
		public uint PageFaults { get; set; }

		// Token: 0x170076FF RID: 30463
		// (get) Token: 0x0601882E RID: 100398 RVA: 0x00926F76 File Offset: 0x00925176
		// (set) Token: 0x0601882F RID: 100399 RVA: 0x00926F7E File Offset: 0x0092517E
		public ulong WorkingSetDelta { get; set; }

		// Token: 0x17007700 RID: 30464
		// (get) Token: 0x06018830 RID: 100400 RVA: 0x00926F87 File Offset: 0x00925187
		// (set) Token: 0x06018831 RID: 100401 RVA: 0x00926F8F File Offset: 0x0092518F
		public uint MemoryUtilization { get; set; }

		// Token: 0x17007701 RID: 30465
		// (get) Token: 0x06018832 RID: 100402 RVA: 0x00926F98 File Offset: 0x00925198
		// (set) Token: 0x06018833 RID: 100403 RVA: 0x00926FA0 File Offset: 0x009251A0
		public long[] CallStack { get; set; }

		// Token: 0x17007702 RID: 30466
		// (get) Token: 0x06018834 RID: 100404 RVA: 0x00926FA9 File Offset: 0x009251A9
		public override string EventName
		{
			get
			{
				return "sqlos.scheduler_monitor_stalled_dispatcher_ring_buffer_recorded";
			}
		}

		// Token: 0x06018835 RID: 100405 RVA: 0x00926FB0 File Offset: 0x009251B0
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
				this.Worker = value;
				return;
			case 5:
				this.Yields = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.WorkerUtilization = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.ProcessUtilization = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.SystemIdle = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 9:
				this.UserModeTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 10:
				this.KernelModeTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 11:
				this.PageFaults = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 12:
				this.WorkingSetDelta = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 13:
				this.MemoryUtilization = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 14:
				this.CallStack = SqlExtendedEvent.ConvertStringInt64Array(value);
				return;
			default:
				return;
			}
		}
	}
}
