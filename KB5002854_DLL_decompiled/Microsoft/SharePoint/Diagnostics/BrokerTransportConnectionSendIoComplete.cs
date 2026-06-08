using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class BrokerTransportConnectionSendIoComplete : SqlExtendedEvent
{
	public long BoxcarAddress { get; set; }

	public bool LeavingFlowControl { get; set; }

	public bool LetReadyBoxcarGo { get; set; }

	public bool LetReadyBoxcarSit { get; set; }

	public bool InlineSend { get; set; }

	public bool InCleanupTask { get; set; }

	public string Error { get; set; }

	public Guid ConnectionId { get; set; }

	public override string EventName => "sqlserver.broker_transport_connection_send_io_complete";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			BoxcarAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			LeavingFlowControl = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			LetReadyBoxcarGo = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			LetReadyBoxcarSit = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			InlineSend = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			InCleanupTask = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			Error = value;
			break;
		case 7:
			ConnectionId = Guid.Parse(value);
			break;
		}
	}
}
