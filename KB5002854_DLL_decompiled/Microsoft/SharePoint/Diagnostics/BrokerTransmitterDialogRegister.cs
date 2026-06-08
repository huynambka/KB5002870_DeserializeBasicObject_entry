using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class BrokerTransmitterDialogRegister : SqlExtendedEvent
{
	public long SessionAddress { get; set; }

	public ulong ServiceId { get; set; }

	public bool InitiatorFlag { get; set; }

	public int Result { get; set; }

	public Guid DialogId { get; set; }

	public override string EventName => "sqlserver.broker_transmitter_dialog_register";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			SessionAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			ServiceId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			InitiatorFlag = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			Result = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			DialogId = Guid.Parse(value);
			break;
		}
	}
}
