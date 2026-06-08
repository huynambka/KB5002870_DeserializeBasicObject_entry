using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002859 RID: 10329
	internal sealed class SchedulerMonitorDeadlockRingBufferRecorded : SqlDenaliExtendedEvent
	{
		// Token: 0x170076B4 RID: 30388
		// (get) Token: 0x06018794 RID: 100244 RVA: 0x00926549 File Offset: 0x00924749
		// (set) Token: 0x06018795 RID: 100245 RVA: 0x00926551 File Offset: 0x00924751
		public uint Id { get; set; }

		// Token: 0x170076B5 RID: 30389
		// (get) Token: 0x06018796 RID: 100246 RVA: 0x0092655A File Offset: 0x0092475A
		// (set) Token: 0x06018797 RID: 100247 RVA: 0x00926562 File Offset: 0x00924762
		public ulong Timestamp { get; set; }

		// Token: 0x170076B6 RID: 30390
		// (get) Token: 0x06018798 RID: 100248 RVA: 0x0092656B File Offset: 0x0092476B
		// (set) Token: 0x06018799 RID: 100249 RVA: 0x00926573 File Offset: 0x00924773
		public SqlosEventOpcode Opcode { get; set; }

		// Token: 0x170076B7 RID: 30391
		// (get) Token: 0x0601879A RID: 100250 RVA: 0x0092657C File Offset: 0x0092477C
		// (set) Token: 0x0601879B RID: 100251 RVA: 0x00926584 File Offset: 0x00924784
		public ushort NodeId { get; set; }

		// Token: 0x170076B8 RID: 30392
		// (get) Token: 0x0601879C RID: 100252 RVA: 0x0092658D File Offset: 0x0092478D
		// (set) Token: 0x0601879D RID: 100253 RVA: 0x00926595 File Offset: 0x00924795
		public uint ProcessUtilization { get; set; }

		// Token: 0x170076B9 RID: 30393
		// (get) Token: 0x0601879E RID: 100254 RVA: 0x0092659E File Offset: 0x0092479E
		// (set) Token: 0x0601879F RID: 100255 RVA: 0x009265A6 File Offset: 0x009247A6
		public uint SystemIdle { get; set; }

		// Token: 0x170076BA RID: 30394
		// (get) Token: 0x060187A0 RID: 100256 RVA: 0x009265AF File Offset: 0x009247AF
		// (set) Token: 0x060187A1 RID: 100257 RVA: 0x009265B7 File Offset: 0x009247B7
		public ulong UserModeTime { get; set; }

		// Token: 0x170076BB RID: 30395
		// (get) Token: 0x060187A2 RID: 100258 RVA: 0x009265C0 File Offset: 0x009247C0
		// (set) Token: 0x060187A3 RID: 100259 RVA: 0x009265C8 File Offset: 0x009247C8
		public ulong KernelModeTime { get; set; }

		// Token: 0x170076BC RID: 30396
		// (get) Token: 0x060187A4 RID: 100260 RVA: 0x009265D1 File Offset: 0x009247D1
		// (set) Token: 0x060187A5 RID: 100261 RVA: 0x009265D9 File Offset: 0x009247D9
		public uint PageFaults { get; set; }

		// Token: 0x170076BD RID: 30397
		// (get) Token: 0x060187A6 RID: 100262 RVA: 0x009265E2 File Offset: 0x009247E2
		// (set) Token: 0x060187A7 RID: 100263 RVA: 0x009265EA File Offset: 0x009247EA
		public ulong WorkingSetDelta { get; set; }

		// Token: 0x170076BE RID: 30398
		// (get) Token: 0x060187A8 RID: 100264 RVA: 0x009265F3 File Offset: 0x009247F3
		// (set) Token: 0x060187A9 RID: 100265 RVA: 0x009265FB File Offset: 0x009247FB
		public uint MemoryUtilization { get; set; }

		// Token: 0x170076BF RID: 30399
		// (get) Token: 0x060187AA RID: 100266 RVA: 0x00926604 File Offset: 0x00924804
		// (set) Token: 0x060187AB RID: 100267 RVA: 0x0092660C File Offset: 0x0092480C
		public long[] CallStack { get; set; }

		// Token: 0x170076C0 RID: 30400
		// (get) Token: 0x060187AC RID: 100268 RVA: 0x00926615 File Offset: 0x00924815
		public override string EventName
		{
			get
			{
				return "sqlos.scheduler_monitor_deadlock_ring_buffer_recorded";
			}
		}

		// Token: 0x060187AD RID: 100269 RVA: 0x0092661C File Offset: 0x0092481C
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
