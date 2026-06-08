using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class FiletableNsoKill : SqlDenaliExtendedEvent
{
	public uint CorrelationProcessId { get; set; }

	public uint CorrelationThreadId { get; set; }

	public uint CorrelationHandleId { get; set; }

	public uint CorrelationIrpId { get; set; }

	public uint CorrelationRequestId { get; set; }

	public uint FileContext { get; set; }

	public ulong Duration { get; set; }

	public DateTime StartTimestamp { get; set; }

	public DateTime EndTimestamp { get; set; }

	public uint DatabaseId { get; set; }

	public uint TableId { get; set; }

	public uint HandleId { get; set; }

	public bool Killed { get; set; }

	public override string EventName => "filestream.filetable_nso_kill";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			CorrelationProcessId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			CorrelationThreadId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			CorrelationHandleId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			CorrelationIrpId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			CorrelationRequestId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			FileContext = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			StartTimestamp = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
			break;
		case 8:
			EndTimestamp = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
			break;
		case 9:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 10:
			TableId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 11:
			HandleId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 12:
			Killed = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
