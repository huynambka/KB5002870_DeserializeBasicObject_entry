using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class BrokerConversationGroup : SqlDenaliExtendedEvent
{
	public SqlserverBrokerConversationGroupAction ConversationGroupAction { get; set; }

	public Guid ConversationGroupId { get; set; }

	public override string EventName => "sqlserver.broker_conversation_group";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			ConversationGroupAction = (SqlserverBrokerConversationGroupAction)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			ConversationGroupId = Guid.Parse(value);
			break;
		}
	}
}
