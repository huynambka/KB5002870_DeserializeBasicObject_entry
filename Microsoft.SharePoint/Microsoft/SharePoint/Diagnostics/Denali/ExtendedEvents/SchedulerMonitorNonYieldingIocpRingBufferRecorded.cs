using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200285A RID: 10330
	internal sealed class SchedulerMonitorNonYieldingIocpRingBufferRecorded : SqlDenaliExtendedEvent
	{
		// Token: 0x170076C1 RID: 30401
		// (get) Token: 0x060187AF RID: 100271 RVA: 0x0092673C File Offset: 0x0092493C
		// (set) Token: 0x060187B0 RID: 100272 RVA: 0x00926744 File Offset: 0x00924944
		public uint Id { get; set; }

		// Token: 0x170076C2 RID: 30402
		// (get) Token: 0x060187B1 RID: 100273 RVA: 0x0092674D File Offset: 0x0092494D
		// (set) Token: 0x060187B2 RID: 100274 RVA: 0x00926755 File Offset: 0x00924955
		public ulong Timestamp { get; set; }

		// Token: 0x170076C3 RID: 30403
		// (get) Token: 0x060187B3 RID: 100275 RVA: 0x0092675E File Offset: 0x0092495E
		// (set) Token: 0x060187B4 RID: 100276 RVA: 0x00926766 File Offset: 0x00924966
		public SqlosEventOpcode Opcode { get; set; }

		// Token: 0x170076C4 RID: 30404
		// (get) Token: 0x060187B5 RID: 100277 RVA: 0x0092676F File Offset: 0x0092496F
		// (set) Token: 0x060187B6 RID: 100278 RVA: 0x00926777 File Offset: 0x00924977
		public ushort NodeId { get; set; }

		// Token: 0x170076C5 RID: 30405
		// (get) Token: 0x060187B7 RID: 100279 RVA: 0x00926780 File Offset: 0x00924980
		// (set) Token: 0x060187B8 RID: 100280 RVA: 0x00926788 File Offset: 0x00924988
		public string Worker { get; set; }

		// Token: 0x170076C6 RID: 30406
		// (get) Token: 0x060187B9 RID: 100281 RVA: 0x00926791 File Offset: 0x00924991
		// (set) Token: 0x060187BA RID: 100282 RVA: 0x00926799 File Offset: 0x00924999
		public ulong Yields { get; set; }

		// Token: 0x170076C7 RID: 30407
		// (get) Token: 0x060187BB RID: 100283 RVA: 0x009267A2 File Offset: 0x009249A2
		// (set) Token: 0x060187BC RID: 100284 RVA: 0x009267AA File Offset: 0x009249AA
		public uint WorkerUtilization { get; set; }

		// Token: 0x170076C8 RID: 30408
		// (get) Token: 0x060187BD RID: 100285 RVA: 0x009267B3 File Offset: 0x009249B3
		// (set) Token: 0x060187BE RID: 100286 RVA: 0x009267BB File Offset: 0x009249BB
		public uint ProcessUtilization { get; set; }

		// Token: 0x170076C9 RID: 30409
		// (get) Token: 0x060187BF RID: 100287 RVA: 0x009267C4 File Offset: 0x009249C4
		// (set) Token: 0x060187C0 RID: 100288 RVA: 0x009267CC File Offset: 0x009249CC
		public uint SystemIdle { get; set; }

		// Token: 0x170076CA RID: 30410
		// (get) Token: 0x060187C1 RID: 100289 RVA: 0x009267D5 File Offset: 0x009249D5
		// (set) Token: 0x060187C2 RID: 100290 RVA: 0x009267DD File Offset: 0x009249DD
		public ulong UserModeTime { get; set; }

		// Token: 0x170076CB RID: 30411
		// (get) Token: 0x060187C3 RID: 100291 RVA: 0x009267E6 File Offset: 0x009249E6
		// (set) Token: 0x060187C4 RID: 100292 RVA: 0x009267EE File Offset: 0x009249EE
		public ulong KernelModeTime { get; set; }

		// Token: 0x170076CC RID: 30412
		// (get) Token: 0x060187C5 RID: 100293 RVA: 0x009267F7 File Offset: 0x009249F7
		// (set) Token: 0x060187C6 RID: 100294 RVA: 0x009267FF File Offset: 0x009249FF
		public uint PageFaults { get; set; }

		// Token: 0x170076CD RID: 30413
		// (get) Token: 0x060187C7 RID: 100295 RVA: 0x00926808 File Offset: 0x00924A08
		// (set) Token: 0x060187C8 RID: 100296 RVA: 0x00926810 File Offset: 0x00924A10
		public ulong WorkingSetDelta { get; set; }

		// Token: 0x170076CE RID: 30414
		// (get) Token: 0x060187C9 RID: 100297 RVA: 0x00926819 File Offset: 0x00924A19
		// (set) Token: 0x060187CA RID: 100298 RVA: 0x00926821 File Offset: 0x00924A21
		public uint MemoryUtilization { get; set; }

		// Token: 0x170076CF RID: 30415
		// (get) Token: 0x060187CB RID: 100299 RVA: 0x0092682A File Offset: 0x00924A2A
		// (set) Token: 0x060187CC RID: 100300 RVA: 0x00926832 File Offset: 0x00924A32
		public long[] CallStack { get; set; }

		// Token: 0x170076D0 RID: 30416
		// (get) Token: 0x060187CD RID: 100301 RVA: 0x0092683B File Offset: 0x00924A3B
		public override string EventName
		{
			get
			{
				return "sqlos.scheduler_monitor_non_yielding_iocp_ring_buffer_recorded";
			}
		}

		// Token: 0x060187CE RID: 100302 RVA: 0x00926844 File Offset: 0x00924A44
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
