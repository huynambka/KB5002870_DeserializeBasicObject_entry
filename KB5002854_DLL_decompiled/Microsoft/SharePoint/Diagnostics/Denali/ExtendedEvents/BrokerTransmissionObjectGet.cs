using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class BrokerTransmissionObjectGet : SqlDenaliExtendedEvent
{
	public ulong AsbId { get; set; }

	public uint DatabaseId { get; set; }

	public bool InitiatorFlag { get; set; }

	public ulong UniqueId { get; set; }

	public bool IsFromWorktable { get; set; }

	public bool IsNewObject { get; set; }

	public bool IsGetOnly { get; set; }

	public bool ExceptionOccurred { get; set; }

	public Guid DialogId { get; set; }

	public override string EventName => "sqlserver.broker_transmission_object_get";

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
			IsFromWorktable = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			IsNewObject = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			IsGetOnly = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			ExceptionOccurred = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 8:
			DialogId = Guid.Parse(value);
			break;
		}
	}
}
