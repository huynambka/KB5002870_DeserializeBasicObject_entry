using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class FiletableNsoOperation : SqlDenaliExtendedEvent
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

	public FilestreamFiletableNsoOperationType OperationType { get; set; }

	public uint DatabaseId { get; set; }

	public uint TableId { get; set; }

	public Guid ConnectionId { get; set; }

	public string DatabaseDirectoryName { get; set; }

	public string TableDirectoryName { get; set; }

	public override string EventName => "filestream.filetable_nso_operation";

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
			OperationType = (FilestreamFiletableNsoOperationType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 10:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 11:
			TableId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 12:
			ConnectionId = Guid.Parse(value);
			break;
		case 13:
			DatabaseDirectoryName = value;
			break;
		case 14:
			TableDirectoryName = value;
			break;
		}
	}
}
