using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class DeadlockMonitorPerfStats : SqlExtendedEvent
{
	public ulong CountCycles { get; set; }

	public ulong PrevCycleStartTime { get; set; }

	public ulong PrevCycleDuration { get; set; }

	public ushort CurrCycleEndCause { get; set; }

	public uint PrevCycleDeadlockParticipantCount { get; set; }

	public ulong CountCyclesWithDeadlock { get; set; }

	public ulong CountCyclesWithDeadlockEndedNormally { get; set; }

	public ulong CountCyclesWithDeadlockFailedDeadlockResolutionPrep { get; set; }

	public ulong CountCyclesWithDeadlockOutOfMemory { get; set; }

	public ulong CountCyclesWithDeadlockTimeout { get; set; }

	public ulong AvgCycleDuration { get; set; }

	public ulong MaxCycleDuration { get; set; }

	public uint AvgDeadlockParticipantCount { get; set; }

	public uint MaxDeadlockParticipantCount { get; set; }

	public override string EventName => "sqlserver.deadlock_monitor_perf_stats";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			CountCycles = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			PrevCycleStartTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			PrevCycleDuration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			CurrCycleEndCause = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			PrevCycleDeadlockParticipantCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			CountCyclesWithDeadlock = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			CountCyclesWithDeadlockEndedNormally = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			CountCyclesWithDeadlockFailedDeadlockResolutionPrep = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 8:
			CountCyclesWithDeadlockOutOfMemory = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 9:
			CountCyclesWithDeadlockTimeout = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 10:
			AvgCycleDuration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 11:
			MaxCycleDuration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 12:
			AvgDeadlockParticipantCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 13:
			MaxDeadlockParticipantCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
