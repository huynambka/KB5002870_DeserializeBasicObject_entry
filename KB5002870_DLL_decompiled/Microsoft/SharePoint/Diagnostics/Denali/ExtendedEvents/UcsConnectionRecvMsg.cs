using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class UcsConnectionRecvMsg : SqlDenaliExtendedEvent
{
	public UcsConnectionRecvOperation Operation { get; set; }

	public int MessageClass { get; set; }

	public int MessageProtocol { get; set; }

	public int MessageSize { get; set; }

	public int EncryptedOffset { get; set; }

	public uint GlobalPendingMessages { get; set; }

	public uint ConnectionPendingMessages { get; set; }

	public UcsEndpointType EndpointType { get; set; }

	public Guid ConnectionId { get; set; }

	public string Address { get; set; }

	public override string EventName => "ucs.ucs_connection_recv_msg";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Operation = (UcsConnectionRecvOperation)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			MessageClass = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			MessageProtocol = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			MessageSize = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			EncryptedOffset = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			GlobalPendingMessages = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			ConnectionPendingMessages = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			EndpointType = (UcsEndpointType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 8:
			ConnectionId = Guid.Parse(value);
			break;
		case 9:
			Address = value;
			break;
		}
	}
}
