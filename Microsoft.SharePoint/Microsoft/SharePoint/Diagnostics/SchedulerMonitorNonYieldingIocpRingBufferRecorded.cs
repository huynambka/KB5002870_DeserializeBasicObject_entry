using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002AE9 RID: 10985
	internal sealed class SchedulerMonitorNonYieldingIocpRingBufferRecorded : SqlExtendedEvent
	{
		// Token: 0x17008501 RID: 34049
		// (get) Token: 0x0601A67F RID: 108159 RVA: 0x009474C0 File Offset: 0x009456C0
		// (set) Token: 0x0601A680 RID: 108160 RVA: 0x009474C8 File Offset: 0x009456C8
		public uint Id { get; set; }

		// Token: 0x17008502 RID: 34050
		// (get) Token: 0x0601A681 RID: 108161 RVA: 0x009474D1 File Offset: 0x009456D1
		// (set) Token: 0x0601A682 RID: 108162 RVA: 0x009474D9 File Offset: 0x009456D9
		public ulong Timestamp { get; set; }

		// Token: 0x17008503 RID: 34051
		// (get) Token: 0x0601A683 RID: 108163 RVA: 0x009474E2 File Offset: 0x009456E2
		// (set) Token: 0x0601A684 RID: 108164 RVA: 0x009474EA File Offset: 0x009456EA
		public SqlosEventOpcode Opcode { get; set; }

		// Token: 0x17008504 RID: 34052
		// (get) Token: 0x0601A685 RID: 108165 RVA: 0x009474F3 File Offset: 0x009456F3
		// (set) Token: 0x0601A686 RID: 108166 RVA: 0x009474FB File Offset: 0x009456FB
		public ushort NodeId { get; set; }

		// Token: 0x17008505 RID: 34053
		// (get) Token: 0x0601A687 RID: 108167 RVA: 0x00947504 File Offset: 0x00945704
		// (set) Token: 0x0601A688 RID: 108168 RVA: 0x0094750C File Offset: 0x0094570C
		public long Worker { get; set; }

		// Token: 0x17008506 RID: 34054
		// (get) Token: 0x0601A689 RID: 108169 RVA: 0x00947515 File Offset: 0x00945715
		// (set) Token: 0x0601A68A RID: 108170 RVA: 0x0094751D File Offset: 0x0094571D
		public ulong Yields { get; set; }

		// Token: 0x17008507 RID: 34055
		// (get) Token: 0x0601A68B RID: 108171 RVA: 0x00947526 File Offset: 0x00945726
		// (set) Token: 0x0601A68C RID: 108172 RVA: 0x0094752E File Offset: 0x0094572E
		public uint WorkerUtilization { get; set; }

		// Token: 0x17008508 RID: 34056
		// (get) Token: 0x0601A68D RID: 108173 RVA: 0x00947537 File Offset: 0x00945737
		// (set) Token: 0x0601A68E RID: 108174 RVA: 0x0094753F File Offset: 0x0094573F
		public uint ProcessUtilization { get; set; }

		// Token: 0x17008509 RID: 34057
		// (get) Token: 0x0601A68F RID: 108175 RVA: 0x00947548 File Offset: 0x00945748
		// (set) Token: 0x0601A690 RID: 108176 RVA: 0x00947550 File Offset: 0x00945750
		public uint SystemIdle { get; set; }

		// Token: 0x1700850A RID: 34058
		// (get) Token: 0x0601A691 RID: 108177 RVA: 0x00947559 File Offset: 0x00945759
		// (set) Token: 0x0601A692 RID: 108178 RVA: 0x00947561 File Offset: 0x00945761
		public ulong UserModeTime { get; set; }

		// Token: 0x1700850B RID: 34059
		// (get) Token: 0x0601A693 RID: 108179 RVA: 0x0094756A File Offset: 0x0094576A
		// (set) Token: 0x0601A694 RID: 108180 RVA: 0x00947572 File Offset: 0x00945772
		public ulong KernelModeTime { get; set; }

		// Token: 0x1700850C RID: 34060
		// (get) Token: 0x0601A695 RID: 108181 RVA: 0x0094757B File Offset: 0x0094577B
		// (set) Token: 0x0601A696 RID: 108182 RVA: 0x00947583 File Offset: 0x00945783
		public uint PageFaults { get; set; }

		// Token: 0x1700850D RID: 34061
		// (get) Token: 0x0601A697 RID: 108183 RVA: 0x0094758C File Offset: 0x0094578C
		// (set) Token: 0x0601A698 RID: 108184 RVA: 0x00947594 File Offset: 0x00945794
		public ulong WorkingSetDelta { get; set; }

		// Token: 0x1700850E RID: 34062
		// (get) Token: 0x0601A699 RID: 108185 RVA: 0x0094759D File Offset: 0x0094579D
		// (set) Token: 0x0601A69A RID: 108186 RVA: 0x009475A5 File Offset: 0x009457A5
		public uint MemoryUtilization { get; set; }

		// Token: 0x1700850F RID: 34063
		// (get) Token: 0x0601A69B RID: 108187 RVA: 0x009475AE File Offset: 0x009457AE
		// (set) Token: 0x0601A69C RID: 108188 RVA: 0x009475B6 File Offset: 0x009457B6
		public long[] CallStack { get; set; }

		// Token: 0x17008510 RID: 34064
		// (get) Token: 0x0601A69D RID: 108189 RVA: 0x009475BF File Offset: 0x009457BF
		public override string EventName
		{
			get
			{
				return "sqlos.scheduler_monitor_non_yielding_iocp_ring_buffer_recorded";
			}
		}

		// Token: 0x0601A69E RID: 108190 RVA: 0x009475C8 File Offset: 0x009457C8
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
				this.Worker = Convert.ToInt64(value, CultureInfo.InvariantCulture);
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
