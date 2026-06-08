using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class CdcSession : SqlDenaliExtendedEvent
{
	public uint SessionId { get; set; }

	public long Duration { get; set; }

	public int ErrorCount { get; set; }

	public long TranCount { get; set; }

	public long LogRecordCount { get; set; }

	public long SchemaChangeCount { get; set; }

	public long CommandCount { get; set; }

	public long Latency { get; set; }

	public long EmptyScanCount { get; set; }

	public int FailedSessionsCount { get; set; }

	public DateTime StartTime { get; set; }

	public DateTime EndTime { get; set; }

	public DateTime LastCommitTime { get; set; }

	public DateTime LastCommitCdcTime { get; set; }

	public string StartLsn { get; set; }

	public string CurrentLsn { get; set; }

	public string EndLsn { get; set; }

	public string LastCommitLsn { get; set; }

	public string FirstBeginCdcLsn { get; set; }

	public string LastCommitCdcLsn { get; set; }

	public override string EventName => "sqlserver.cdc_session";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			SessionId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			Duration = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			ErrorCount = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			TranCount = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			LogRecordCount = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			SchemaChangeCount = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			CommandCount = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			Latency = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 8:
			EmptyScanCount = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 9:
			FailedSessionsCount = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 10:
			StartTime = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
			break;
		case 11:
			EndTime = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
			break;
		case 12:
			LastCommitTime = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
			break;
		case 13:
			LastCommitCdcTime = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
			break;
		case 14:
			StartLsn = value;
			break;
		case 15:
			CurrentLsn = value;
			break;
		case 16:
			EndLsn = value;
			break;
		case 17:
			LastCommitLsn = value;
			break;
		case 18:
			FirstBeginCdcLsn = value;
			break;
		case 19:
			LastCommitCdcLsn = value;
			break;
		}
	}
}
