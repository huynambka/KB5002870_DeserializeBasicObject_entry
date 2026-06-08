using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrDumpLogProgress : SqlDenaliExtendedEvent
{
	public ulong LastShippedLogBlockId { get; set; }

	public uint LastShippedLogBlockSize { get; set; }

	public ulong SequenceNum { get; set; }

	public ulong TargetRedo { get; set; }

	public ulong RedoRate { get; set; }

	public ulong RedoQueueSize { get; set; }

	public ulong ScanGeneration { get; set; }

	public bool IsSendWatermark { get; set; }

	public string LastRedoneLsn { get; set; }

	public string HardenedLsn { get; set; }

	public string TruncationLsn { get; set; }

	public string EndOfLogLsn { get; set; }

	public Guid MessageLogId { get; set; }

	public override string EventName => "sqlserver.hadr_dump_log_progress";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			LastShippedLogBlockId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			LastShippedLogBlockSize = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			SequenceNum = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			TargetRedo = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			RedoRate = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			RedoQueueSize = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			ScanGeneration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			IsSendWatermark = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 8:
			LastRedoneLsn = value;
			break;
		case 9:
			HardenedLsn = value;
			break;
		case 10:
			TruncationLsn = value;
			break;
		case 11:
			EndOfLogLsn = value;
			break;
		case 12:
			MessageLogId = Guid.Parse(value);
			break;
		}
	}
}
