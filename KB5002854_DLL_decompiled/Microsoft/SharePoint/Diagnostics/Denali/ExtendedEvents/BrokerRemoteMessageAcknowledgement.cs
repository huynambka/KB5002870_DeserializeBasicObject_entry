using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class BrokerRemoteMessageAcknowledgement : SqlDenaliExtendedEvent
{
	public SqlserverBrokerAcknowledgementType AcknowledgementType { get; set; }

	public bool IsInitiator { get; set; }

	public int FragmentNumber { get; set; }

	public int AcknowledgementFragmentNumber { get; set; }

	public long MessageSequence { get; set; }

	public long AcknowlegmentMessageSequence { get; set; }

	public int Priority { get; set; }

	public bool IsHonorBrokerPriority { get; set; }

	public Guid ConversationId { get; set; }

	public override string EventName => "sqlserver.broker_remote_message_acknowledgement";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			AcknowledgementType = (SqlserverBrokerAcknowledgementType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			IsInitiator = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			FragmentNumber = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			AcknowledgementFragmentNumber = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			MessageSequence = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			AcknowlegmentMessageSequence = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			Priority = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			IsHonorBrokerPriority = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 8:
			ConversationId = Guid.Parse(value);
			break;
		}
	}
}
