using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class BrokerTransmissionObjectWorktableLoadEnd : SqlDenaliExtendedEvent
{
	public ulong AsbId { get; set; }

	public uint DatabaseId { get; set; }

	public bool InitiatorFlag { get; set; }

	public SqlserverBrokerTransmissionObjectWorktableLoadResult Result { get; set; }

	public ulong UniqueId { get; set; }

	public Guid DialogId { get; set; }

	public override string EventName => "sqlserver.broker_transmission_object_worktable_load_end";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			AsbId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			InitiatorFlag = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			Result = (SqlserverBrokerTransmissionObjectWorktableLoadResult)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			UniqueId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			DialogId = Guid.Parse(value);
			break;
		}
	}
}
