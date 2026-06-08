using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class BrokerForwardedMessageSent : SqlDenaliExtendedEvent
{
	public bool IsInitiator { get; set; }

	public int FragmentNumber { get; set; }

	public long MessageSequence { get; set; }

	public byte RemainingHopCount { get; set; }

	public uint TimeToLiveSec { get; set; }

	public uint LiveTimeSec { get; set; }

	public Guid ConversationId { get; set; }

	public string MessageTypeName { get; set; }

	public string FromServiceName { get; set; }

	public string FromBrokerName { get; set; }

	public string ToServiceName { get; set; }

	public string ToBrokerName { get; set; }

	public string ServiceContractName { get; set; }

	public override string EventName => "sqlserver.broker_forwarded_message_sent";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			IsInitiator = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			FragmentNumber = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			MessageSequence = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			RemainingHopCount = Convert.ToByte(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			TimeToLiveSec = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			LiveTimeSec = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			ConversationId = Guid.Parse(value);
			break;
		case 7:
			MessageTypeName = value;
			break;
		case 8:
			FromServiceName = value;
			break;
		case 9:
			FromBrokerName = value;
			break;
		case 10:
			ToServiceName = value;
			break;
		case 11:
			ToBrokerName = value;
			break;
		case 12:
			ServiceContractName = value;
			break;
		}
	}
}
