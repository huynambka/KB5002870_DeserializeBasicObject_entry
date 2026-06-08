using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class BrokerTransportProcessBoxcar : SqlExtendedEvent
{
	public long BoxcarAddress { get; set; }

	public int MessageCount { get; set; }

	public uint BoxcarSize { get; set; }

	public bool InlineSend { get; set; }

	public override string EventName => "sqlserver.broker_transport_process_boxcar";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			BoxcarAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			MessageCount = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			BoxcarSize = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			InlineSend = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
