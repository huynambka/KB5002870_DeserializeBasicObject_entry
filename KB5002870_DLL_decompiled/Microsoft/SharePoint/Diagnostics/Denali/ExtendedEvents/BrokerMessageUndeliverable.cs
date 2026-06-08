using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class BrokerMessageUndeliverable : SqlDenaliExtendedEvent
{
	public int ErrorNumber { get; set; }

	public int ErrorSeverity { get; set; }

	public int ErrorState { get; set; }

	public int AcknowledgementFragmentNumber { get; set; }

	public int MessageFragmentNumber { get; set; }

	public long AcknowledgementSequenceNumber { get; set; }

	public long MessageSequenceNumber { get; set; }

	public SqlserverBrokerMessageType SequencedMessage { get; set; }

	public bool IsInitiator { get; set; }

	public Guid ConversationId { get; set; }

	public string MessageDropReason { get; set; }

	public string MessageTypeName { get; set; }

	public string ServiceContractName { get; set; }

	public string FromServiceName { get; set; }

	public string FromBrokerName { get; set; }

	public string ToServiceName { get; set; }

	public string ToBrokerName { get; set; }

	public override string EventName => "sqlserver.broker_message_undeliverable";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			ErrorNumber = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			ErrorSeverity = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			ErrorState = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			AcknowledgementFragmentNumber = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			MessageFragmentNumber = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			AcknowledgementSequenceNumber = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			MessageSequenceNumber = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			SequencedMessage = (SqlserverBrokerMessageType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 8:
			IsInitiator = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 9:
			ConversationId = Guid.Parse(value);
			break;
		case 10:
			MessageDropReason = value;
			break;
		case 11:
			MessageTypeName = value;
			break;
		case 12:
			ServiceContractName = value;
			break;
		case 13:
			FromServiceName = value;
			break;
		case 14:
			FromBrokerName = value;
			break;
		case 15:
			ToServiceName = value;
			break;
		case 16:
			ToBrokerName = value;
			break;
		}
	}
}
