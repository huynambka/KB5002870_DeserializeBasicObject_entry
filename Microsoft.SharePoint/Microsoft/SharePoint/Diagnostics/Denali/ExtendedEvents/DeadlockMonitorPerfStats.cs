using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028F7 RID: 10487
	internal sealed class DeadlockMonitorPerfStats : SqlDenaliExtendedEvent
	{
		// Token: 0x17007A46 RID: 31302
		// (get) Token: 0x06018F56 RID: 102230 RVA: 0x0092E939 File Offset: 0x0092CB39
		// (set) Token: 0x06018F57 RID: 102231 RVA: 0x0092E941 File Offset: 0x0092CB41
		public ulong CountCycles { get; set; }

		// Token: 0x17007A47 RID: 31303
		// (get) Token: 0x06018F58 RID: 102232 RVA: 0x0092E94A File Offset: 0x0092CB4A
		// (set) Token: 0x06018F59 RID: 102233 RVA: 0x0092E952 File Offset: 0x0092CB52
		public ulong PrevCycleStartTime { get; set; }

		// Token: 0x17007A48 RID: 31304
		// (get) Token: 0x06018F5A RID: 102234 RVA: 0x0092E95B File Offset: 0x0092CB5B
		// (set) Token: 0x06018F5B RID: 102235 RVA: 0x0092E963 File Offset: 0x0092CB63
		public ulong PrevCycleDurationMs { get; set; }

		// Token: 0x17007A49 RID: 31305
		// (get) Token: 0x06018F5C RID: 102236 RVA: 0x0092E96C File Offset: 0x0092CB6C
		// (set) Token: 0x06018F5D RID: 102237 RVA: 0x0092E974 File Offset: 0x0092CB74
		public ushort CurrCycleEndCause { get; set; }

		// Token: 0x17007A4A RID: 31306
		// (get) Token: 0x06018F5E RID: 102238 RVA: 0x0092E97D File Offset: 0x0092CB7D
		// (set) Token: 0x06018F5F RID: 102239 RVA: 0x0092E985 File Offset: 0x0092CB85
		public uint PrevCycleDeadlockParticipantCount { get; set; }

		// Token: 0x17007A4B RID: 31307
		// (get) Token: 0x06018F60 RID: 102240 RVA: 0x0092E98E File Offset: 0x0092CB8E
		// (set) Token: 0x06018F61 RID: 102241 RVA: 0x0092E996 File Offset: 0x0092CB96
		public ulong CountCyclesWithDeadlock { get; set; }

		// Token: 0x17007A4C RID: 31308
		// (get) Token: 0x06018F62 RID: 102242 RVA: 0x0092E99F File Offset: 0x0092CB9F
		// (set) Token: 0x06018F63 RID: 102243 RVA: 0x0092E9A7 File Offset: 0x0092CBA7
		public ulong CountCyclesWithDeadlockEndedNormally { get; set; }

		// Token: 0x17007A4D RID: 31309
		// (get) Token: 0x06018F64 RID: 102244 RVA: 0x0092E9B0 File Offset: 0x0092CBB0
		// (set) Token: 0x06018F65 RID: 102245 RVA: 0x0092E9B8 File Offset: 0x0092CBB8
		public ulong CountCyclesWithDeadlockFailedDeadlockResolutionPrep { get; set; }

		// Token: 0x17007A4E RID: 31310
		// (get) Token: 0x06018F66 RID: 102246 RVA: 0x0092E9C1 File Offset: 0x0092CBC1
		// (set) Token: 0x06018F67 RID: 102247 RVA: 0x0092E9C9 File Offset: 0x0092CBC9
		public ulong CountCyclesWithDeadlockOutOfMemory { get; set; }

		// Token: 0x17007A4F RID: 31311
		// (get) Token: 0x06018F68 RID: 102248 RVA: 0x0092E9D2 File Offset: 0x0092CBD2
		// (set) Token: 0x06018F69 RID: 102249 RVA: 0x0092E9DA File Offset: 0x0092CBDA
		public ulong CountCyclesWithDeadlockTimeout { get; set; }

		// Token: 0x17007A50 RID: 31312
		// (get) Token: 0x06018F6A RID: 102250 RVA: 0x0092E9E3 File Offset: 0x0092CBE3
		// (set) Token: 0x06018F6B RID: 102251 RVA: 0x0092E9EB File Offset: 0x0092CBEB
		public ulong AvgCycleDurationMs { get; set; }

		// Token: 0x17007A51 RID: 31313
		// (get) Token: 0x06018F6C RID: 102252 RVA: 0x0092E9F4 File Offset: 0x0092CBF4
		// (set) Token: 0x06018F6D RID: 102253 RVA: 0x0092E9FC File Offset: 0x0092CBFC
		public ulong MaxCycleDurationMs { get; set; }

		// Token: 0x17007A52 RID: 31314
		// (get) Token: 0x06018F6E RID: 102254 RVA: 0x0092EA05 File Offset: 0x0092CC05
		// (set) Token: 0x06018F6F RID: 102255 RVA: 0x0092EA0D File Offset: 0x0092CC0D
		public uint AvgDeadlockParticipantCount { get; set; }

		// Token: 0x17007A53 RID: 31315
		// (get) Token: 0x06018F70 RID: 102256 RVA: 0x0092EA16 File Offset: 0x0092CC16
		// (set) Token: 0x06018F71 RID: 102257 RVA: 0x0092EA1E File Offset: 0x0092CC1E
		public uint MaxDeadlockParticipantCount { get; set; }

		// Token: 0x17007A54 RID: 31316
		// (get) Token: 0x06018F72 RID: 102258 RVA: 0x0092EA27 File Offset: 0x0092CC27
		public override string EventName
		{
			get
			{
				return "sqlserver.deadlock_monitor_perf_stats";
			}
		}

		// Token: 0x06018F73 RID: 102259 RVA: 0x0092EA30 File Offset: 0x0092CC30
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.CountCycles = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.PrevCycleStartTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.PrevCycleDurationMs = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.CurrCycleEndCause = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.PrevCycleDeadlockParticipantCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.CountCyclesWithDeadlock = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.CountCyclesWithDeadlockEndedNormally = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.CountCyclesWithDeadlockFailedDeadlockResolutionPrep = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.CountCyclesWithDeadlockOutOfMemory = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 9:
				this.CountCyclesWithDeadlockTimeout = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 10:
				this.AvgCycleDurationMs = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 11:
				this.MaxCycleDurationMs = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 12:
				this.AvgDeadlockParticipantCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 13:
				this.MaxDeadlockParticipantCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
