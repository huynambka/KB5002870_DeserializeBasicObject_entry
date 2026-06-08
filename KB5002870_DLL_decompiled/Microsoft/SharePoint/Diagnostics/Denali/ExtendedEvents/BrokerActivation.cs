using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class BrokerActivation : SqlDenaliExtendedEvent
{
	public SqlserverBrokerActivationState ActivationState { get; set; }

	public int ActiveTaskCount { get; set; }

	public ulong CpuTime { get; set; }

	public ulong Duration { get; set; }

	public int QueueId { get; set; }

	public ulong PhysicalReads { get; set; }

	public ulong LogicalReads { get; set; }

	public ulong Writes { get; set; }

	public string ActivationMessage { get; set; }

	public override string EventName => "sqlserver.broker_activation";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			ActivationState = (SqlserverBrokerActivationState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			ActiveTaskCount = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			CpuTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			QueueId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			PhysicalReads = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			LogicalReads = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			Writes = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 8:
			ActivationMessage = value;
			break;
		}
	}
}
