using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class BrokerDialogStateChange : SqlExtendedEvent
{
	public int DatabaseId { get; set; }

	public SqlserverBrokerDialogState State { get; set; }

	public bool IsInitiator { get; set; }

	public string InitiatorServiceName { get; set; }

	public string TargetServiceName { get; set; }

	public string InitiatorBrokerInstance { get; set; }

	public string TargetBrokerInstance { get; set; }

	public string ContractName { get; set; }

	public Guid DialogId { get; set; }

	public Guid DialogHandle { get; set; }

	public override string EventName => "sqlserver.broker_dialog_state_change";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			DatabaseId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			State = (SqlserverBrokerDialogState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			IsInitiator = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			InitiatorServiceName = value;
			break;
		case 4:
			TargetServiceName = value;
			break;
		case 5:
			InitiatorBrokerInstance = value;
			break;
		case 6:
			TargetBrokerInstance = value;
			break;
		case 7:
			ContractName = value;
			break;
		case 8:
			DialogId = Guid.Parse(value);
			break;
		case 9:
			DialogHandle = Guid.Parse(value);
			break;
		}
	}
}
