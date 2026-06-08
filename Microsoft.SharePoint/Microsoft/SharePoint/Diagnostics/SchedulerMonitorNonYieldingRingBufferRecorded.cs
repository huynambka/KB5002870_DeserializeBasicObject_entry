using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002AEA RID: 10986
	internal sealed class SchedulerMonitorNonYieldingRingBufferRecorded : SqlExtendedEvent
	{
		// Token: 0x17008511 RID: 34065
		// (get) Token: 0x0601A6A0 RID: 108192 RVA: 0x0094772A File Offset: 0x0094592A
		// (set) Token: 0x0601A6A1 RID: 108193 RVA: 0x00947732 File Offset: 0x00945932
		public uint Id { get; set; }

		// Token: 0x17008512 RID: 34066
		// (get) Token: 0x0601A6A2 RID: 108194 RVA: 0x0094773B File Offset: 0x0094593B
		// (set) Token: 0x0601A6A3 RID: 108195 RVA: 0x00947743 File Offset: 0x00945943
		public ulong Timestamp { get; set; }

		// Token: 0x17008513 RID: 34067
		// (get) Token: 0x0601A6A4 RID: 108196 RVA: 0x0094774C File Offset: 0x0094594C
		// (set) Token: 0x0601A6A5 RID: 108197 RVA: 0x00947754 File Offset: 0x00945954
		public SqlosEventOpcode Opcode { get; set; }

		// Token: 0x17008514 RID: 34068
		// (get) Token: 0x0601A6A6 RID: 108198 RVA: 0x0094775D File Offset: 0x0094595D
		// (set) Token: 0x0601A6A7 RID: 108199 RVA: 0x00947765 File Offset: 0x00945965
		public ushort NodeId { get; set; }

		// Token: 0x17008515 RID: 34069
		// (get) Token: 0x0601A6A8 RID: 108200 RVA: 0x0094776E File Offset: 0x0094596E
		// (set) Token: 0x0601A6A9 RID: 108201 RVA: 0x00947776 File Offset: 0x00945976
		public uint Scheduler { get; set; }

		// Token: 0x17008516 RID: 34070
		// (get) Token: 0x0601A6AA RID: 108202 RVA: 0x0094777F File Offset: 0x0094597F
		// (set) Token: 0x0601A6AB RID: 108203 RVA: 0x00947787 File Offset: 0x00945987
		public long Worker { get; set; }

		// Token: 0x17008517 RID: 34071
		// (get) Token: 0x0601A6AC RID: 108204 RVA: 0x00947790 File Offset: 0x00945990
		// (set) Token: 0x0601A6AD RID: 108205 RVA: 0x00947798 File Offset: 0x00945998
		public ulong Yields { get; set; }

		// Token: 0x17008518 RID: 34072
		// (get) Token: 0x0601A6AE RID: 108206 RVA: 0x009477A1 File Offset: 0x009459A1
		// (set) Token: 0x0601A6AF RID: 108207 RVA: 0x009477A9 File Offset: 0x009459A9
		public uint WorkerUtilization { get; set; }

		// Token: 0x17008519 RID: 34073
		// (get) Token: 0x0601A6B0 RID: 108208 RVA: 0x009477B2 File Offset: 0x009459B2
		// (set) Token: 0x0601A6B1 RID: 108209 RVA: 0x009477BA File Offset: 0x009459BA
		public uint ProcessUtilization { get; set; }

		// Token: 0x1700851A RID: 34074
		// (get) Token: 0x0601A6B2 RID: 108210 RVA: 0x009477C3 File Offset: 0x009459C3
		// (set) Token: 0x0601A6B3 RID: 108211 RVA: 0x009477CB File Offset: 0x009459CB
		public uint SystemIdle { get; set; }

		// Token: 0x1700851B RID: 34075
		// (get) Token: 0x0601A6B4 RID: 108212 RVA: 0x009477D4 File Offset: 0x009459D4
		// (set) Token: 0x0601A6B5 RID: 108213 RVA: 0x009477DC File Offset: 0x009459DC
		public ulong UserModeTime { get; set; }

		// Token: 0x1700851C RID: 34076
		// (get) Token: 0x0601A6B6 RID: 108214 RVA: 0x009477E5 File Offset: 0x009459E5
		// (set) Token: 0x0601A6B7 RID: 108215 RVA: 0x009477ED File Offset: 0x009459ED
		public ulong KernelModeTime { get; set; }

		// Token: 0x1700851D RID: 34077
		// (get) Token: 0x0601A6B8 RID: 108216 RVA: 0x009477F6 File Offset: 0x009459F6
		// (set) Token: 0x0601A6B9 RID: 108217 RVA: 0x009477FE File Offset: 0x009459FE
		public uint PageFaults { get; set; }

		// Token: 0x1700851E RID: 34078
		// (get) Token: 0x0601A6BA RID: 108218 RVA: 0x00947807 File Offset: 0x00945A07
		// (set) Token: 0x0601A6BB RID: 108219 RVA: 0x0094780F File Offset: 0x00945A0F
		public ulong WorkingSetDelta { get; set; }

		// Token: 0x1700851F RID: 34079
		// (get) Token: 0x0601A6BC RID: 108220 RVA: 0x00947818 File Offset: 0x00945A18
		// (set) Token: 0x0601A6BD RID: 108221 RVA: 0x00947820 File Offset: 0x00945A20
		public uint MemoryUtilization { get; set; }

		// Token: 0x17008520 RID: 34080
		// (get) Token: 0x0601A6BE RID: 108222 RVA: 0x00947829 File Offset: 0x00945A29
		// (set) Token: 0x0601A6BF RID: 108223 RVA: 0x00947831 File Offset: 0x00945A31
		public long[] CallStack { get; set; }

		// Token: 0x17008521 RID: 34081
		// (get) Token: 0x0601A6C0 RID: 108224 RVA: 0x0094783A File Offset: 0x00945A3A
		public override string EventName
		{
			get
			{
				return "sqlos.scheduler_monitor_non_yielding_ring_buffer_recorded";
			}
		}

		// Token: 0x0601A6C1 RID: 108225 RVA: 0x00947844 File Offset: 0x00945A44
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
				this.Scheduler = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.Worker = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.Yields = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.WorkerUtilization = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.ProcessUtilization = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 9:
				this.SystemIdle = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 10:
				this.UserModeTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 11:
				this.KernelModeTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 12:
				this.PageFaults = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 13:
				this.WorkingSetDelta = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 14:
				this.MemoryUtilization = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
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
