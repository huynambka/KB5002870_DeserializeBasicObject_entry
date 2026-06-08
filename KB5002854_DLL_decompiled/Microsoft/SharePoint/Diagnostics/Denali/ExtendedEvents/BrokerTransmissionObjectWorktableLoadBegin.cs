using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class BrokerTransmissionObjectWorktableLoadBegin : SqlDenaliExtendedEvent
{
	public ulong AsbId { get; set; }

	public uint DatabaseId { get; set; }

	public bool InitiatorFlag { get; set; }

	public ulong UniqueId { get; set; }

	public Guid DialogId { get; set; }

	public override string EventName => "sqlserver.broker_transmission_object_worktable_load_begin";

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
			UniqueId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			DialogId = Guid.Parse(value);
			break;
		}
	}
}
