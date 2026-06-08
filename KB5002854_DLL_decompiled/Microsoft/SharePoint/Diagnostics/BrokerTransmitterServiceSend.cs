using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class BrokerTransmitterServiceSend : SqlExtendedEvent
{
	public ulong ServiceId { get; set; }

	public ulong DestinationId { get; set; }

	public bool InitiatorFlag { get; set; }

	public ulong AsbId { get; set; }

	public uint DatabaseId { get; set; }

	public long MessageReferenceAddress { get; set; }

	public ulong MessageSequenceNumber { get; set; }

	public int MessageFragmentNumber { get; set; }

	public bool IsSequenced { get; set; }

	public Guid DialogId { get; set; }

	public Guid ConnectionId { get; set; }

	public string ToServiceName { get; set; }

	public string ToBrokerInstance { get; set; }

	public override string EventName => "sqlserver.broker_transmitter_service_send";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			ServiceId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			DestinationId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			InitiatorFlag = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			AsbId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			MessageReferenceAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			MessageSequenceNumber = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			MessageFragmentNumber = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 8:
			IsSequenced = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 9:
			DialogId = Guid.Parse(value);
			break;
		case 10:
			ConnectionId = Guid.Parse(value);
			break;
		case 11:
			ToServiceName = value;
			break;
		case 12:
			ToBrokerInstance = value;
			break;
		}
	}
}
