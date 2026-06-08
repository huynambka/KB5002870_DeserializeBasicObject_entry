using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrTransportDumpMessage : SqlDenaliExtendedEvent
{
	public SqlserverHadrLogMessageType Operation { get; set; }

	public SqlserverHadrLogMessageReason OperationReason { get; set; }

	public ulong SequenceNumber { get; set; }

	public ulong AcknowledgmentNumber { get; set; }

	public SqlserverHadrMessageType MessageType { get; set; }

	public Guid MessageLogId { get; set; }

	public Guid AvailabilityGroupId { get; set; }

	public Guid LocalAvailabilityReplicaId { get; set; }

	public Guid TargetAvailabilityReplicaId { get; set; }

	public Guid ConnectionSessionId { get; set; }

	public Guid DatabaseReplicaId { get; set; }

	public override string EventName => "sqlserver.hadr_transport_dump_message";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Operation = (SqlserverHadrLogMessageType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			OperationReason = (SqlserverHadrLogMessageReason)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			SequenceNumber = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			AcknowledgmentNumber = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			MessageType = (SqlserverHadrMessageType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			MessageLogId = Guid.Parse(value);
			break;
		case 6:
			AvailabilityGroupId = Guid.Parse(value);
			break;
		case 7:
			LocalAvailabilityReplicaId = Guid.Parse(value);
			break;
		case 8:
			TargetAvailabilityReplicaId = Guid.Parse(value);
			break;
		case 9:
			ConnectionSessionId = Guid.Parse(value);
			break;
		case 10:
			DatabaseReplicaId = Guid.Parse(value);
			break;
		}
	}
}
