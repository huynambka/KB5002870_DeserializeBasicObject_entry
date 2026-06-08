using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B80 RID: 11136
	internal sealed class DeadlockMonitorPerfStats : SqlExtendedEvent
	{
		// Token: 0x17008820 RID: 34848
		// (get) Token: 0x0601AD54 RID: 109908 RVA: 0x0094E931 File Offset: 0x0094CB31
		// (set) Token: 0x0601AD55 RID: 109909 RVA: 0x0094E939 File Offset: 0x0094CB39
		public ulong CountCycles { get; set; }

		// Token: 0x17008821 RID: 34849
		// (get) Token: 0x0601AD56 RID: 109910 RVA: 0x0094E942 File Offset: 0x0094CB42
		// (set) Token: 0x0601AD57 RID: 109911 RVA: 0x0094E94A File Offset: 0x0094CB4A
		public ulong PrevCycleStartTime { get; set; }

		// Token: 0x17008822 RID: 34850
		// (get) Token: 0x0601AD58 RID: 109912 RVA: 0x0094E953 File Offset: 0x0094CB53
		// (set) Token: 0x0601AD59 RID: 109913 RVA: 0x0094E95B File Offset: 0x0094CB5B
		public ulong PrevCycleDuration { get; set; }

		// Token: 0x17008823 RID: 34851
		// (get) Token: 0x0601AD5A RID: 109914 RVA: 0x0094E964 File Offset: 0x0094CB64
		// (set) Token: 0x0601AD5B RID: 109915 RVA: 0x0094E96C File Offset: 0x0094CB6C
		public ushort CurrCycleEndCause { get; set; }

		// Token: 0x17008824 RID: 34852
		// (get) Token: 0x0601AD5C RID: 109916 RVA: 0x0094E975 File Offset: 0x0094CB75
		// (set) Token: 0x0601AD5D RID: 109917 RVA: 0x0094E97D File Offset: 0x0094CB7D
		public uint PrevCycleDeadlockParticipantCount { get; set; }

		// Token: 0x17008825 RID: 34853
		// (get) Token: 0x0601AD5E RID: 109918 RVA: 0x0094E986 File Offset: 0x0094CB86
		// (set) Token: 0x0601AD5F RID: 109919 RVA: 0x0094E98E File Offset: 0x0094CB8E
		public ulong CountCyclesWithDeadlock { get; set; }

		// Token: 0x17008826 RID: 34854
		// (get) Token: 0x0601AD60 RID: 109920 RVA: 0x0094E997 File Offset: 0x0094CB97
		// (set) Token: 0x0601AD61 RID: 109921 RVA: 0x0094E99F File Offset: 0x0094CB9F
		public ulong CountCyclesWithDeadlockEndedNormally { get; set; }

		// Token: 0x17008827 RID: 34855
		// (get) Token: 0x0601AD62 RID: 109922 RVA: 0x0094E9A8 File Offset: 0x0094CBA8
		// (set) Token: 0x0601AD63 RID: 109923 RVA: 0x0094E9B0 File Offset: 0x0094CBB0
		public ulong CountCyclesWithDeadlockFailedDeadlockResolutionPrep { get; set; }

		// Token: 0x17008828 RID: 34856
		// (get) Token: 0x0601AD64 RID: 109924 RVA: 0x0094E9B9 File Offset: 0x0094CBB9
		// (set) Token: 0x0601AD65 RID: 109925 RVA: 0x0094E9C1 File Offset: 0x0094CBC1
		public ulong CountCyclesWithDeadlockOutOfMemory { get; set; }

		// Token: 0x17008829 RID: 34857
		// (get) Token: 0x0601AD66 RID: 109926 RVA: 0x0094E9CA File Offset: 0x0094CBCA
		// (set) Token: 0x0601AD67 RID: 109927 RVA: 0x0094E9D2 File Offset: 0x0094CBD2
		public ulong CountCyclesWithDeadlockTimeout { get; set; }

		// Token: 0x1700882A RID: 34858
		// (get) Token: 0x0601AD68 RID: 109928 RVA: 0x0094E9DB File Offset: 0x0094CBDB
		// (set) Token: 0x0601AD69 RID: 109929 RVA: 0x0094E9E3 File Offset: 0x0094CBE3
		public ulong AvgCycleDuration { get; set; }

		// Token: 0x1700882B RID: 34859
		// (get) Token: 0x0601AD6A RID: 109930 RVA: 0x0094E9EC File Offset: 0x0094CBEC
		// (set) Token: 0x0601AD6B RID: 109931 RVA: 0x0094E9F4 File Offset: 0x0094CBF4
		public ulong MaxCycleDuration { get; set; }

		// Token: 0x1700882C RID: 34860
		// (get) Token: 0x0601AD6C RID: 109932 RVA: 0x0094E9FD File Offset: 0x0094CBFD
		// (set) Token: 0x0601AD6D RID: 109933 RVA: 0x0094EA05 File Offset: 0x0094CC05
		public uint AvgDeadlockParticipantCount { get; set; }

		// Token: 0x1700882D RID: 34861
		// (get) Token: 0x0601AD6E RID: 109934 RVA: 0x0094EA0E File Offset: 0x0094CC0E
		// (set) Token: 0x0601AD6F RID: 109935 RVA: 0x0094EA16 File Offset: 0x0094CC16
		public uint MaxDeadlockParticipantCount { get; set; }

		// Token: 0x1700882E RID: 34862
		// (get) Token: 0x0601AD70 RID: 109936 RVA: 0x0094EA1F File Offset: 0x0094CC1F
		public override string EventName
		{
			get
			{
				return "sqlserver.deadlock_monitor_perf_stats";
			}
		}

		// Token: 0x0601AD71 RID: 109937 RVA: 0x0094EA28 File Offset: 0x0094CC28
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
				this.PrevCycleDuration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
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
				this.AvgCycleDuration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 11:
				this.MaxCycleDuration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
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
