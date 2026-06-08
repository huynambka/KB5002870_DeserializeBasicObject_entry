using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class PacketEnqueued : SqlDenaliExtendedEvent
{
	public uint SessionId { get; set; }

	public string TaskAddress { get; set; }

	public uint Result { get; set; }

	public string SourceIpAddress { get; set; }

	public override string EventName => "sqlserver.packet_enqueued";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			SessionId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			TaskAddress = value;
			break;
		case 2:
			Result = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			SourceIpAddress = value;
			break;
		}
	}
}
