using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002AEC RID: 10988
	internal sealed class SchedulerMonitorStalledDispatcherRingBufferRecorded : SqlExtendedEvent
	{
		// Token: 0x17008533 RID: 34099
		// (get) Token: 0x0601A6E6 RID: 108262 RVA: 0x00947C4C File Offset: 0x00945E4C
		// (set) Token: 0x0601A6E7 RID: 108263 RVA: 0x00947C54 File Offset: 0x00945E54
		public uint Id { get; set; }

		// Token: 0x17008534 RID: 34100
		// (get) Token: 0x0601A6E8 RID: 108264 RVA: 0x00947C5D File Offset: 0x00945E5D
		// (set) Token: 0x0601A6E9 RID: 108265 RVA: 0x00947C65 File Offset: 0x00945E65
		public ulong Timestamp { get; set; }

		// Token: 0x17008535 RID: 34101
		// (get) Token: 0x0601A6EA RID: 108266 RVA: 0x00947C6E File Offset: 0x00945E6E
		// (set) Token: 0x0601A6EB RID: 108267 RVA: 0x00947C76 File Offset: 0x00945E76
		public SqlosEventOpcode Opcode { get; set; }

		// Token: 0x17008536 RID: 34102
		// (get) Token: 0x0601A6EC RID: 108268 RVA: 0x00947C7F File Offset: 0x00945E7F
		// (set) Token: 0x0601A6ED RID: 108269 RVA: 0x00947C87 File Offset: 0x00945E87
		public ushort NodeId { get; set; }

		// Token: 0x17008537 RID: 34103
		// (get) Token: 0x0601A6EE RID: 108270 RVA: 0x00947C90 File Offset: 0x00945E90
		// (set) Token: 0x0601A6EF RID: 108271 RVA: 0x00947C98 File Offset: 0x00945E98
		public long Worker { get; set; }

		// Token: 0x17008538 RID: 34104
		// (get) Token: 0x0601A6F0 RID: 108272 RVA: 0x00947CA1 File Offset: 0x00945EA1
		// (set) Token: 0x0601A6F1 RID: 108273 RVA: 0x00947CA9 File Offset: 0x00945EA9
		public ulong Yields { get; set; }

		// Token: 0x17008539 RID: 34105
		// (get) Token: 0x0601A6F2 RID: 108274 RVA: 0x00947CB2 File Offset: 0x00945EB2
		// (set) Token: 0x0601A6F3 RID: 108275 RVA: 0x00947CBA File Offset: 0x00945EBA
		public uint WorkerUtilization { get; set; }

		// Token: 0x1700853A RID: 34106
		// (get) Token: 0x0601A6F4 RID: 108276 RVA: 0x00947CC3 File Offset: 0x00945EC3
		// (set) Token: 0x0601A6F5 RID: 108277 RVA: 0x00947CCB File Offset: 0x00945ECB
		public uint ProcessUtilization { get; set; }

		// Token: 0x1700853B RID: 34107
		// (get) Token: 0x0601A6F6 RID: 108278 RVA: 0x00947CD4 File Offset: 0x00945ED4
		// (set) Token: 0x0601A6F7 RID: 108279 RVA: 0x00947CDC File Offset: 0x00945EDC
		public uint SystemIdle { get; set; }

		// Token: 0x1700853C RID: 34108
		// (get) Token: 0x0601A6F8 RID: 108280 RVA: 0x00947CE5 File Offset: 0x00945EE5
		// (set) Token: 0x0601A6F9 RID: 108281 RVA: 0x00947CED File Offset: 0x00945EED
		public ulong UserModeTime { get; set; }

		// Token: 0x1700853D RID: 34109
		// (get) Token: 0x0601A6FA RID: 108282 RVA: 0x00947CF6 File Offset: 0x00945EF6
		// (set) Token: 0x0601A6FB RID: 108283 RVA: 0x00947CFE File Offset: 0x00945EFE
		public ulong KernelModeTime { get; set; }

		// Token: 0x1700853E RID: 34110
		// (get) Token: 0x0601A6FC RID: 108284 RVA: 0x00947D07 File Offset: 0x00945F07
		// (set) Token: 0x0601A6FD RID: 108285 RVA: 0x00947D0F File Offset: 0x00945F0F
		public uint PageFaults { get; set; }

		// Token: 0x1700853F RID: 34111
		// (get) Token: 0x0601A6FE RID: 108286 RVA: 0x00947D18 File Offset: 0x00945F18
		// (set) Token: 0x0601A6FF RID: 108287 RVA: 0x00947D20 File Offset: 0x00945F20
		public ulong WorkingSetDelta { get; set; }

		// Token: 0x17008540 RID: 34112
		// (get) Token: 0x0601A700 RID: 108288 RVA: 0x00947D29 File Offset: 0x00945F29
		// (set) Token: 0x0601A701 RID: 108289 RVA: 0x00947D31 File Offset: 0x00945F31
		public uint MemoryUtilization { get; set; }

		// Token: 0x17008541 RID: 34113
		// (get) Token: 0x0601A702 RID: 108290 RVA: 0x00947D3A File Offset: 0x00945F3A
		// (set) Token: 0x0601A703 RID: 108291 RVA: 0x00947D42 File Offset: 0x00945F42
		public long[] CallStack { get; set; }

		// Token: 0x17008542 RID: 34114
		// (get) Token: 0x0601A704 RID: 108292 RVA: 0x00947D4B File Offset: 0x00945F4B
		public override string EventName
		{
			get
			{
				return "sqlos.scheduler_monitor_stalled_dispatcher_ring_buffer_recorded";
			}
		}

		// Token: 0x0601A705 RID: 108293 RVA: 0x00947D54 File Offset: 0x00945F54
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
