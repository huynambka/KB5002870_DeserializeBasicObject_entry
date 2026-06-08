using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200285B RID: 10331
	internal sealed class SchedulerMonitorNonYieldingRingBufferRecorded : SqlDenaliExtendedEvent
	{
		// Token: 0x170076D1 RID: 30417
		// (get) Token: 0x060187D0 RID: 100304 RVA: 0x0092699C File Offset: 0x00924B9C
		// (set) Token: 0x060187D1 RID: 100305 RVA: 0x009269A4 File Offset: 0x00924BA4
		public uint Id { get; set; }

		// Token: 0x170076D2 RID: 30418
		// (get) Token: 0x060187D2 RID: 100306 RVA: 0x009269AD File Offset: 0x00924BAD
		// (set) Token: 0x060187D3 RID: 100307 RVA: 0x009269B5 File Offset: 0x00924BB5
		public ulong Timestamp { get; set; }

		// Token: 0x170076D3 RID: 30419
		// (get) Token: 0x060187D4 RID: 100308 RVA: 0x009269BE File Offset: 0x00924BBE
		// (set) Token: 0x060187D5 RID: 100309 RVA: 0x009269C6 File Offset: 0x00924BC6
		public SqlosEventOpcode Opcode { get; set; }

		// Token: 0x170076D4 RID: 30420
		// (get) Token: 0x060187D6 RID: 100310 RVA: 0x009269CF File Offset: 0x00924BCF
		// (set) Token: 0x060187D7 RID: 100311 RVA: 0x009269D7 File Offset: 0x00924BD7
		public ushort NodeId { get; set; }

		// Token: 0x170076D5 RID: 30421
		// (get) Token: 0x060187D8 RID: 100312 RVA: 0x009269E0 File Offset: 0x00924BE0
		// (set) Token: 0x060187D9 RID: 100313 RVA: 0x009269E8 File Offset: 0x00924BE8
		public uint Scheduler { get; set; }

		// Token: 0x170076D6 RID: 30422
		// (get) Token: 0x060187DA RID: 100314 RVA: 0x009269F1 File Offset: 0x00924BF1
		// (set) Token: 0x060187DB RID: 100315 RVA: 0x009269F9 File Offset: 0x00924BF9
		public string Worker { get; set; }

		// Token: 0x170076D7 RID: 30423
		// (get) Token: 0x060187DC RID: 100316 RVA: 0x00926A02 File Offset: 0x00924C02
		// (set) Token: 0x060187DD RID: 100317 RVA: 0x00926A0A File Offset: 0x00924C0A
		public ulong Yields { get; set; }

		// Token: 0x170076D8 RID: 30424
		// (get) Token: 0x060187DE RID: 100318 RVA: 0x00926A13 File Offset: 0x00924C13
		// (set) Token: 0x060187DF RID: 100319 RVA: 0x00926A1B File Offset: 0x00924C1B
		public uint WorkerUtilization { get; set; }

		// Token: 0x170076D9 RID: 30425
		// (get) Token: 0x060187E0 RID: 100320 RVA: 0x00926A24 File Offset: 0x00924C24
		// (set) Token: 0x060187E1 RID: 100321 RVA: 0x00926A2C File Offset: 0x00924C2C
		public uint ProcessUtilization { get; set; }

		// Token: 0x170076DA RID: 30426
		// (get) Token: 0x060187E2 RID: 100322 RVA: 0x00926A35 File Offset: 0x00924C35
		// (set) Token: 0x060187E3 RID: 100323 RVA: 0x00926A3D File Offset: 0x00924C3D
		public uint SystemIdle { get; set; }

		// Token: 0x170076DB RID: 30427
		// (get) Token: 0x060187E4 RID: 100324 RVA: 0x00926A46 File Offset: 0x00924C46
		// (set) Token: 0x060187E5 RID: 100325 RVA: 0x00926A4E File Offset: 0x00924C4E
		public ulong UserModeTime { get; set; }

		// Token: 0x170076DC RID: 30428
		// (get) Token: 0x060187E6 RID: 100326 RVA: 0x00926A57 File Offset: 0x00924C57
		// (set) Token: 0x060187E7 RID: 100327 RVA: 0x00926A5F File Offset: 0x00924C5F
		public ulong KernelModeTime { get; set; }

		// Token: 0x170076DD RID: 30429
		// (get) Token: 0x060187E8 RID: 100328 RVA: 0x00926A68 File Offset: 0x00924C68
		// (set) Token: 0x060187E9 RID: 100329 RVA: 0x00926A70 File Offset: 0x00924C70
		public uint PageFaults { get; set; }

		// Token: 0x170076DE RID: 30430
		// (get) Token: 0x060187EA RID: 100330 RVA: 0x00926A79 File Offset: 0x00924C79
		// (set) Token: 0x060187EB RID: 100331 RVA: 0x00926A81 File Offset: 0x00924C81
		public ulong WorkingSetDelta { get; set; }

		// Token: 0x170076DF RID: 30431
		// (get) Token: 0x060187EC RID: 100332 RVA: 0x00926A8A File Offset: 0x00924C8A
		// (set) Token: 0x060187ED RID: 100333 RVA: 0x00926A92 File Offset: 0x00924C92
		public uint MemoryUtilization { get; set; }

		// Token: 0x170076E0 RID: 30432
		// (get) Token: 0x060187EE RID: 100334 RVA: 0x00926A9B File Offset: 0x00924C9B
		// (set) Token: 0x060187EF RID: 100335 RVA: 0x00926AA3 File Offset: 0x00924CA3
		public long[] CallStack { get; set; }

		// Token: 0x170076E1 RID: 30433
		// (get) Token: 0x060187F0 RID: 100336 RVA: 0x00926AAC File Offset: 0x00924CAC
		public override string EventName
		{
			get
			{
				return "sqlos.scheduler_monitor_non_yielding_ring_buffer_recorded";
			}
		}

		// Token: 0x060187F1 RID: 100337 RVA: 0x00926AB4 File Offset: 0x00924CB4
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
				this.Worker = value;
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
