using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class UcsConnectionRecvIo : SqlDenaliExtendedEvent
{
	public UcsConnectionRecvOperation Operation { get; set; }

	public string ControlBlockAddress { get; set; }

	public UcsEndpointType EndpointType { get; set; }

	public uint ReceivesPosted { get; set; }

	public uint BytesReceived { get; set; }

	public uint BytesRemaining { get; set; }

	public uint ErrorCode { get; set; }

	public Guid ConnectionId { get; set; }

	public string ErrorMessage { get; set; }

	public string Address { get; set; }

	public override string EventName => "ucs.ucs_connection_recv_io";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Operation = (UcsConnectionRecvOperation)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			ControlBlockAddress = value;
			break;
		case 2:
			EndpointType = (UcsEndpointType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			ReceivesPosted = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			BytesReceived = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			BytesRemaining = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			ErrorCode = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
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
