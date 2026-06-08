using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class BrokerTransmitterDialogReclassify : SqlExtendedEvent
{
	public long SessionAddress { get; set; }

	public bool InitiatorFlag { get; set; }

	public ulong ServiceId { get; set; }

	public string ToServiceName { get; set; }

	public string ToBrokerInstance { get; set; }

	public Guid DialogId { get; set; }

	public override string EventName => "sqlserver.broker_transmitter_dialog_reclassify";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			SessionAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			InitiatorFlag = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			ServiceId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			ToServiceName = value;
			break;
		case 4:
			ToBrokerInstance = value;
			break;
		case 5:
			DialogId = Guid.Parse(value);
			break;
		}
	}
}
