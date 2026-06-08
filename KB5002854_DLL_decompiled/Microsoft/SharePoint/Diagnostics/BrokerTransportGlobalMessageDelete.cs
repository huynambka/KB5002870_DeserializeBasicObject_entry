using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class BrokerTransportGlobalMessageDelete : SqlExtendedEvent
{
	public uint PendingMessages { get; set; }

	public override string EventName => "sqlserver.broker_transport_global_message_delete";

	public override void SetData(int id, string value)
	{
		if (id == 0)
		{
			PendingMessages = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
		}
	}
}
