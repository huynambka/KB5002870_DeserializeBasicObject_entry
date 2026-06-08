using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class BrokerForwardedMessageDropped : SqlDenaliExtendedEvent
{
	public int ErrorNumber { get; set; }

	public int ErrorSeverity { get; set; }

	public int ErrorState { get; set; }

	public bool IsInitiator { get; set; }

	public long MessageSequence { get; set; }

	public int FragmentNumber { get; set; }

	public byte RemainingHopCount { get; set; }

	public uint TimeToLiveSec { get; set; }

	public uint LiveTimeSec { get; set; }

	public Guid ConversationId { get; set; }

	public string DroppedReason { get; set; }

	public string FromServiceName { get; set; }

	public string FromBrokerName { get; set; }

	public string ToServiceName { get; set; }

	public string ToBrokerName { get; set; }

	public string MessageTypeName { get; set; }

	public string ServiceContractName { get; set; }

	public override string EventName => "sqlserver.broker_forwarded_message_dropped";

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
			IsInitiator = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			MessageSequence = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			FragmentNumber = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			RemainingHopCount = Convert.ToByte(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			TimeToLiveSec = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 8:
			LiveTimeSec = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 9:
			ConversationId = Guid.Parse(value);
			break;
		case 10:
			DroppedReason = value;
			break;
		case 11:
			FromServiceName = value;
			break;
		case 12:
			FromBrokerName = value;
			break;
		case 13:
			ToServiceName = value;
			break;
		case 14:
			ToBrokerName = value;
			break;
		case 15:
			MessageTypeName = value;
			break;
		case 16:
			ServiceContractName = value;
			break;
		}
	}
}
