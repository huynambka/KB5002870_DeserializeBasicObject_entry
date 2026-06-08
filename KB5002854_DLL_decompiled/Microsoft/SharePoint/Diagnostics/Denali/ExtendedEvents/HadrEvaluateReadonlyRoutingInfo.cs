using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrEvaluateReadonlyRoutingInfo : SqlDenaliExtendedEvent
{
	public bool IsEmpty { get; set; }

	public bool IsPrimary { get; set; }

	public bool IsRoutingReplicaNotFound { get; set; }

	public ushort Port { get; set; }

	public string HostName { get; set; }

	public Guid AgDatabaseId { get; set; }

	public Guid AgPrimaryReplicaId { get; set; }

	public Guid AgId { get; set; }

	public override string EventName => "sqlserver.hadr_evaluate_readonly_routing_info";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			IsEmpty = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			IsPrimary = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			IsRoutingReplicaNotFound = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			Port = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			HostName = value;
			break;
		case 5:
			AgDatabaseId = Guid.Parse(value);
			break;
		case 6:
			AgPrimaryReplicaId = Guid.Parse(value);
			break;
		case 7:
			AgId = Guid.Parse(value);
			break;
		}
	}
}
