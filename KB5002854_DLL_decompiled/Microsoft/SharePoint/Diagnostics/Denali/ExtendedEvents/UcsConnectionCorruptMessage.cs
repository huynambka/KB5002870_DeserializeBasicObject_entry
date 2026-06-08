using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class UcsConnectionCorruptMessage : SqlDenaliExtendedEvent
{
	public int MessageClass { get; set; }

	public int MessageProtocol { get; set; }

	public int MessageSize { get; set; }

	public int EncryptedOffset { get; set; }

	public UcsEndpointType EndpointType { get; set; }

	public Guid ConnectionId { get; set; }

	public string Address { get; set; }

	public string MessageCorruption { get; set; }

	public override string EventName => "ucs.ucs_connection_corrupt_message";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			MessageClass = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			MessageProtocol = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			MessageSize = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			EncryptedOffset = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			EndpointType = (UcsEndpointType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			ConnectionId = Guid.Parse(value);
			break;
		case 6:
			Address = value;
			break;
		case 7:
			MessageCorruption = value;
			break;
		}
	}
}
