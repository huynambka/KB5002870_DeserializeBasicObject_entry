using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200285C RID: 10332
	internal sealed class SchedulerMonitorNonYieldingRmRingBufferRecorded : SqlDenaliExtendedEvent
	{
		// Token: 0x170076E2 RID: 30434
		// (get) Token: 0x060187F3 RID: 100339 RVA: 0x00926C22 File Offset: 0x00924E22
		// (set) Token: 0x060187F4 RID: 100340 RVA: 0x00926C2A File Offset: 0x00924E2A
		public uint Id { get; set; }

		// Token: 0x170076E3 RID: 30435
		// (get) Token: 0x060187F5 RID: 100341 RVA: 0x00926C33 File Offset: 0x00924E33
		// (set) Token: 0x060187F6 RID: 100342 RVA: 0x00926C3B File Offset: 0x00924E3B
		public ulong Timestamp { get; set; }

		// Token: 0x170076E4 RID: 30436
		// (get) Token: 0x060187F7 RID: 100343 RVA: 0x00926C44 File Offset: 0x00924E44
		// (set) Token: 0x060187F8 RID: 100344 RVA: 0x00926C4C File Offset: 0x00924E4C
		public SqlosEventOpcode Opcode { get; set; }

		// Token: 0x170076E5 RID: 30437
		// (get) Token: 0x060187F9 RID: 100345 RVA: 0x00926C55 File Offset: 0x00924E55
		// (set) Token: 0x060187FA RID: 100346 RVA: 0x00926C5D File Offset: 0x00924E5D
		public ushort NodeId { get; set; }

		// Token: 0x170076E6 RID: 30438
		// (get) Token: 0x060187FB RID: 100347 RVA: 0x00926C66 File Offset: 0x00924E66
		// (set) Token: 0x060187FC RID: 100348 RVA: 0x00926C6E File Offset: 0x00924E6E
		public string Worker { get; set; }

		// Token: 0x170076E7 RID: 30439
		// (get) Token: 0x060187FD RID: 100349 RVA: 0x00926C77 File Offset: 0x00924E77
		// (set) Token: 0x060187FE RID: 100350 RVA: 0x00926C7F File Offset: 0x00924E7F
		public ulong Yields { get; set; }

		// Token: 0x170076E8 RID: 30440
		// (get) Token: 0x060187FF RID: 100351 RVA: 0x00926C88 File Offset: 0x00924E88
		// (set) Token: 0x06018800 RID: 100352 RVA: 0x00926C90 File Offset: 0x00924E90
		public uint WorkerUtilization { get; set; }

		// Token: 0x170076E9 RID: 30441
		// (get) Token: 0x06018801 RID: 100353 RVA: 0x00926C99 File Offset: 0x00924E99
		// (set) Token: 0x06018802 RID: 100354 RVA: 0x00926CA1 File Offset: 0x00924EA1
		public uint ProcessUtilization { get; set; }

		// Token: 0x170076EA RID: 30442
		// (get) Token: 0x06018803 RID: 100355 RVA: 0x00926CAA File Offset: 0x00924EAA
		// (set) Token: 0x06018804 RID: 100356 RVA: 0x00926CB2 File Offset: 0x00924EB2
		public uint SystemIdle { get; set; }

		// Token: 0x170076EB RID: 30443
		// (get) Token: 0x06018805 RID: 100357 RVA: 0x00926CBB File Offset: 0x00924EBB
		// (set) Token: 0x06018806 RID: 100358 RVA: 0x00926CC3 File Offset: 0x00924EC3
		public ulong UserModeTime { get; set; }

		// Token: 0x170076EC RID: 30444
		// (get) Token: 0x06018807 RID: 100359 RVA: 0x00926CCC File Offset: 0x00924ECC
		// (set) Token: 0x06018808 RID: 100360 RVA: 0x00926CD4 File Offset: 0x00924ED4
		public ulong KernelModeTime { get; set; }

		// Token: 0x170076ED RID: 30445
		// (get) Token: 0x06018809 RID: 100361 RVA: 0x00926CDD File Offset: 0x00924EDD
		// (set) Token: 0x0601880A RID: 100362 RVA: 0x00926CE5 File Offset: 0x00924EE5
		public uint PageFaults { get; set; }

		// Token: 0x170076EE RID: 30446
		// (get) Token: 0x0601880B RID: 100363 RVA: 0x00926CEE File Offset: 0x00924EEE
		// (set) Token: 0x0601880C RID: 100364 RVA: 0x00926CF6 File Offset: 0x00924EF6
		public ulong WorkingSetDelta { get; set; }

		// Token: 0x170076EF RID: 30447
		// (get) Token: 0x0601880D RID: 100365 RVA: 0x00926CFF File Offset: 0x00924EFF
		// (set) Token: 0x0601880E RID: 100366 RVA: 0x00926D07 File Offset: 0x00924F07
		public uint MemoryUtilization { get; set; }

		// Token: 0x170076F0 RID: 30448
		// (get) Token: 0x0601880F RID: 100367 RVA: 0x00926D10 File Offset: 0x00924F10
		// (set) Token: 0x06018810 RID: 100368 RVA: 0x00926D18 File Offset: 0x00924F18
		public long MemoryAllocated { get; set; }

		// Token: 0x170076F1 RID: 30449
		// (get) Token: 0x06018811 RID: 100369 RVA: 0x00926D21 File Offset: 0x00924F21
		// (set) Token: 0x06018812 RID: 100370 RVA: 0x00926D29 File Offset: 0x00924F29
		public long[] CallStack { get; set; }

		// Token: 0x170076F2 RID: 30450
		// (get) Token: 0x06018813 RID: 100371 RVA: 0x00926D32 File Offset: 0x00924F32
		public override string EventName
		{
			get
			{
				return "sqlos.scheduler_monitor_non_yielding_rm_ring_buffer_recorded";
			}
		}

		// Token: 0x06018814 RID: 100372 RVA: 0x00926D3C File Offset: 0x00924F3C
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
				this.MemoryAllocated = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 15:
				this.CallStack = SqlExtendedEvent.ConvertStringInt64Array(value);
				return;
			default:
				return;
			}
		}
	}
}
