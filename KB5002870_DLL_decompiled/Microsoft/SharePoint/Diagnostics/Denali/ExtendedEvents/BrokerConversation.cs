using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class BrokerConversation : SqlDenaliExtendedEvent
{
	public uint DatabaseId { get; set; }

	public SqlserverBrokerConversationAction ConversationAction { get; set; }

	public bool IsInitiator { get; set; }

	public SqlserverBrokerDialogState ConversationState { get; set; }

	public Guid ConversationId { get; set; }

	public Guid ConversationHandle { get; set; }

	public Guid ConversationGroupId { get; set; }

	public string InitiatorServiceName { get; set; }

	public string InitiatorBrokerName { get; set; }

	public string TargetServiceName { get; set; }

	public string TargetBrokerName { get; set; }

	public string ServiceContractName { get; set; }

	public string DatabaseName { get; set; }

	public override string EventName => "sqlserver.broker_conversation";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			ConversationAction = (SqlserverBrokerConversationAction)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			IsInitiator = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			ConversationState = (SqlserverBrokerDialogState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			ConversationId = Guid.Parse(value);
			break;
		case 5:
			ConversationHandle = Guid.Parse(value);
			break;
		case 6:
			ConversationGroupId = Guid.Parse(value);
			break;
		case 7:
			InitiatorServiceName = value;
			break;
		case 8:
			InitiatorBrokerName = value;
			break;
		case 9:
			TargetServiceName = value;
			break;
		case 10:
			TargetBrokerName = value;
			break;
		case 11:
			ServiceContractName = value;
			break;
		case 12:
			DatabaseName = value;
			break;
		}
	}
}
