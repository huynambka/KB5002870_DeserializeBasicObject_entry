using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class CdcError : SqlDenaliExtendedEvent
{
	public uint SessionId { get; set; }

	public int PhaseNumber { get; set; }

	public int ErrorNumber { get; set; }

	public int ErrorSeverity { get; set; }

	public int ErrorState { get; set; }

	public DateTime EntryTime { get; set; }

	public string ErrorMessage { get; set; }

	public string StartLsn { get; set; }

	public string BeginLsn { get; set; }

	public string SequenceValue { get; set; }

	public override string EventName => "sqlserver.cdc_error";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			SessionId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			PhaseNumber = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			ErrorNumber = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			ErrorSeverity = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			ErrorState = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			EntryTime = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			ErrorMessage = value;
			break;
		case 7:
			StartLsn = value;
			break;
		case 8:
			BeginLsn = value;
			break;
		case 9:
			SequenceValue = value;
			break;
		}
	}
}
