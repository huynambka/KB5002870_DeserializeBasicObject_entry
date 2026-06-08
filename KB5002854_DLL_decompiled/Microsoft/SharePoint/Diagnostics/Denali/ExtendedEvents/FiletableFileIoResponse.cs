using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class FiletableFileIoResponse : SqlDenaliExtendedEvent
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

	public FilestreamFiletableNsoCpCommand CommandType { get; set; }

	public uint NsoHeaderRevision { get; set; }

	public ulong NsoHeaderCommunicationToken { get; set; }

	public uint NsoHeaderInstance { get; set; }

	public uint NsoHeaderUnmarshalHeaderOnly { get; set; }

	public int IostatusblockStatus { get; set; }

	public ulong IostatusblockInformation { get; set; }

	public bool SatisfiedRequest { get; set; }

	public byte[] ResponseData { get; set; }

	public string ResponseString { get; set; }

	public override string EventName => "filestream.filetable_file_io_response";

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
			CommandType = (FilestreamFiletableNsoCpCommand)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 10:
			NsoHeaderRevision = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 11:
			NsoHeaderCommunicationToken = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 12:
			NsoHeaderInstance = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 13:
			NsoHeaderUnmarshalHeaderOnly = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 14:
			IostatusblockStatus = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 15:
			IostatusblockInformation = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 16:
			SatisfiedRequest = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 17:
			ResponseData = SqlExtendedEvent.ConvertStringToByteArray(value);
			break;
		case 18:
			ResponseString = value;
			break;
		}
	}
}
