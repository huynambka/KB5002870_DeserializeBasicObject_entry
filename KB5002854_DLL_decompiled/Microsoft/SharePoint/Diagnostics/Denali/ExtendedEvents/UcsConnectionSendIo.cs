using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class UcsConnectionSendIo : SqlDenaliExtendedEvent
{
	public UcsConnectionSendOperation Operation { get; set; }

	public string BoxcarAddress { get; set; }

	public uint BytesSent { get; set; }

	public int MessageCount { get; set; }

	public bool ZeroCopy { get; set; }

	public uint ErrorCode { get; set; }

	public UcsEndpointType EndpointType { get; set; }

	public Guid ConnectionId { get; set; }

	public string ErrorMessage { get; set; }

	public string Address { get; set; }

	public override string EventName => "ucs.ucs_connection_send_io";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Operation = (UcsConnectionSendOperation)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			BoxcarAddress = value;
			break;
		case 2:
			BytesSent = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			MessageCount = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			ZeroCopy = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			ErrorCode = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			EndpointType = (UcsEndpointType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			ConnectionId = Guid.Parse(value);
			break;
		case 8:
			ErrorMessage = value;
			break;
		case 9:
			Address = value;
			break;
		}
	}
}
