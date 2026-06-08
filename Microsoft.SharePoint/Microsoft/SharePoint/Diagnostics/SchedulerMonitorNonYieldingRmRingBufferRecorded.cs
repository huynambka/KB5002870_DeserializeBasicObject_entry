using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002AEB RID: 10987
	internal sealed class SchedulerMonitorNonYieldingRmRingBufferRecorded : SqlExtendedEvent
	{
		// Token: 0x17008522 RID: 34082
		// (get) Token: 0x0601A6C3 RID: 108227 RVA: 0x009479BC File Offset: 0x00945BBC
		// (set) Token: 0x0601A6C4 RID: 108228 RVA: 0x009479C4 File Offset: 0x00945BC4
		public uint Id { get; set; }

		// Token: 0x17008523 RID: 34083
		// (get) Token: 0x0601A6C5 RID: 108229 RVA: 0x009479CD File Offset: 0x00945BCD
		// (set) Token: 0x0601A6C6 RID: 108230 RVA: 0x009479D5 File Offset: 0x00945BD5
		public ulong Timestamp { get; set; }

		// Token: 0x17008524 RID: 34084
		// (get) Token: 0x0601A6C7 RID: 108231 RVA: 0x009479DE File Offset: 0x00945BDE
		// (set) Token: 0x0601A6C8 RID: 108232 RVA: 0x009479E6 File Offset: 0x00945BE6
		public SqlosEventOpcode Opcode { get; set; }

		// Token: 0x17008525 RID: 34085
		// (get) Token: 0x0601A6C9 RID: 108233 RVA: 0x009479EF File Offset: 0x00945BEF
		// (set) Token: 0x0601A6CA RID: 108234 RVA: 0x009479F7 File Offset: 0x00945BF7
		public ushort NodeId { get; set; }

		// Token: 0x17008526 RID: 34086
		// (get) Token: 0x0601A6CB RID: 108235 RVA: 0x00947A00 File Offset: 0x00945C00
		// (set) Token: 0x0601A6CC RID: 108236 RVA: 0x00947A08 File Offset: 0x00945C08
		public long Worker { get; set; }

		// Token: 0x17008527 RID: 34087
		// (get) Token: 0x0601A6CD RID: 108237 RVA: 0x00947A11 File Offset: 0x00945C11
		// (set) Token: 0x0601A6CE RID: 108238 RVA: 0x00947A19 File Offset: 0x00945C19
		public ulong Yields { get; set; }

		// Token: 0x17008528 RID: 34088
		// (get) Token: 0x0601A6CF RID: 108239 RVA: 0x00947A22 File Offset: 0x00945C22
		// (set) Token: 0x0601A6D0 RID: 108240 RVA: 0x00947A2A File Offset: 0x00945C2A
		public uint WorkerUtilization { get; set; }

		// Token: 0x17008529 RID: 34089
		// (get) Token: 0x0601A6D1 RID: 108241 RVA: 0x00947A33 File Offset: 0x00945C33
		// (set) Token: 0x0601A6D2 RID: 108242 RVA: 0x00947A3B File Offset: 0x00945C3B
		public uint ProcessUtilization { get; set; }

		// Token: 0x1700852A RID: 34090
		// (get) Token: 0x0601A6D3 RID: 108243 RVA: 0x00947A44 File Offset: 0x00945C44
		// (set) Token: 0x0601A6D4 RID: 108244 RVA: 0x00947A4C File Offset: 0x00945C4C
		public uint SystemIdle { get; set; }

		// Token: 0x1700852B RID: 34091
		// (get) Token: 0x0601A6D5 RID: 108245 RVA: 0x00947A55 File Offset: 0x00945C55
		// (set) Token: 0x0601A6D6 RID: 108246 RVA: 0x00947A5D File Offset: 0x00945C5D
		public ulong UserModeTime { get; set; }

		// Token: 0x1700852C RID: 34092
		// (get) Token: 0x0601A6D7 RID: 108247 RVA: 0x00947A66 File Offset: 0x00945C66
		// (set) Token: 0x0601A6D8 RID: 108248 RVA: 0x00947A6E File Offset: 0x00945C6E
		public ulong KernelModeTime { get; set; }

		// Token: 0x1700852D RID: 34093
		// (get) Token: 0x0601A6D9 RID: 108249 RVA: 0x00947A77 File Offset: 0x00945C77
		// (set) Token: 0x0601A6DA RID: 108250 RVA: 0x00947A7F File Offset: 0x00945C7F
		public uint PageFaults { get; set; }

		// Token: 0x1700852E RID: 34094
		// (get) Token: 0x0601A6DB RID: 108251 RVA: 0x00947A88 File Offset: 0x00945C88
		// (set) Token: 0x0601A6DC RID: 108252 RVA: 0x00947A90 File Offset: 0x00945C90
		public ulong WorkingSetDelta { get; set; }

		// Token: 0x1700852F RID: 34095
		// (get) Token: 0x0601A6DD RID: 108253 RVA: 0x00947A99 File Offset: 0x00945C99
		// (set) Token: 0x0601A6DE RID: 108254 RVA: 0x00947AA1 File Offset: 0x00945CA1
		public uint MemoryUtilization { get; set; }

		// Token: 0x17008530 RID: 34096
		// (get) Token: 0x0601A6DF RID: 108255 RVA: 0x00947AAA File Offset: 0x00945CAA
		// (set) Token: 0x0601A6E0 RID: 108256 RVA: 0x00947AB2 File Offset: 0x00945CB2
		public long MemoryAllocated { get; set; }

		// Token: 0x17008531 RID: 34097
		// (get) Token: 0x0601A6E1 RID: 108257 RVA: 0x00947ABB File Offset: 0x00945CBB
		// (set) Token: 0x0601A6E2 RID: 108258 RVA: 0x00947AC3 File Offset: 0x00945CC3
		public long[] CallStack { get; set; }

		// Token: 0x17008532 RID: 34098
		// (get) Token: 0x0601A6E3 RID: 108259 RVA: 0x00947ACC File Offset: 0x00945CCC
		public override string EventName
		{
			get
			{
				return "sqlos.scheduler_monitor_non_yielding_rm_ring_buffer_recorded";
			}
		}

		// Token: 0x0601A6E4 RID: 108260 RVA: 0x00947AD4 File Offset: 0x00945CD4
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
