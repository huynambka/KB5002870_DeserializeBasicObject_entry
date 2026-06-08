using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class SecurityErrorRingBufferRecorded : SqlDenaliExtendedEvent
{
	public uint Id { get; set; }

	public ulong Timestamp { get; set; }

	public short SessionId { get; set; }

	public uint ErrorCode { get; set; }

	public string ApiName { get; set; }

	public string CallingApiName { get; set; }

	public long[] CallStack { get; set; }

	public override string EventName => "sqlserver.security_error_ring_buffer_recorded";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Id = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			Timestamp = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			SessionId = Convert.ToInt16(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			ErrorCode = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			ApiName = value;
			break;
		case 5:
			CallingApiName = value;
			break;
		case 6:
			CallStack = SqlExtendedEvent.ConvertStringInt64Array(value);
			break;
		}
	}
}
