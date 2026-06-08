using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class GroupCommitValueChanged : SqlDenaliExtendedEvent
{
	public uint WaitersPerFlush { get; set; }

	public ulong DurationMs { get; set; }

	public uint Waiters { get; set; }

	public uint FlushesPerSec { get; set; }

	public uint NextSampleDurationMs { get; set; }

	public uint NextSampleIndex { get; set; }

	public override string EventName => "sqlserver.group_commit_value_changed";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			WaitersPerFlush = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			DurationMs = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			Waiters = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			FlushesPerSec = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			NextSampleDurationMs = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			NextSampleIndex = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
