using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class BrokerMessageClassify : SqlDenaliExtendedEvent
{
	public int DelayedErrorNumber { get; set; }

	public SqlserverBrokerMessageSource MessageSource { get; set; }

	public bool IsInitiator { get; set; }

	public SqlserverBrokerRouteType RouteType { get; set; }

	public Guid ConversationId { get; set; }

	public string DelayedError { get; set; }

	public string NextHopBrokerInstance { get; set; }

	public string NextHopAddress { get; set; }

	public string ToBrokerInstance { get; set; }

	public string ToServiceName { get; set; }

	public override string EventName => "sqlserver.broker_message_classify";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			DelayedErrorNumber = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			MessageSource = (SqlserverBrokerMessageSource)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			IsInitiator = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			RouteType = (SqlserverBrokerRouteType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			ConversationId = Guid.Parse(value);
			break;
		case 5:
			DelayedError = value;
			break;
		case 6:
			NextHopBrokerInstance = value;
			break;
		case 7:
			NextHopAddress = value;
			break;
		case 8:
			ToBrokerInstance = value;
			break;
		case 9:
			ToServiceName = value;
			break;
		}
	}
}
