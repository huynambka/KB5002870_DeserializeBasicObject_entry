using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class BrokerTransmissionLazyflusherProcessingEnd : SqlExtendedEvent
{
	public uint ObjectsFlushed { get; set; }

	public uint SleepTime { get; set; }

	public override string EventName => "sqlserver.broker_transmission_lazyflusher_processing_end";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			ObjectsFlushed = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			SleepTime = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
