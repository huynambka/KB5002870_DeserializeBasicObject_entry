using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrCaptureLogBlock : SqlDenaliExtendedEvent
{
	public ulong LogBlockId { get; set; }

	public uint LogBlockSize { get; set; }

	public ulong LogBlockSequence { get; set; }

	public ulong LogBlockAcknowledgmentSequence { get; set; }

	public uint QueueSize { get; set; }

	public ushort Mode { get; set; }

	public Guid AvailabilityGroupId { get; set; }

	public Guid AvailabilityReplicaId { get; set; }

	public Guid DatabaseReplicaId { get; set; }

	public override string EventName => "sqlserver.hadr_capture_log_block";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			LogBlockId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			LogBlockSize = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			LogBlockSequence = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			LogBlockAcknowledgmentSequence = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			QueueSize = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			Mode = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			AvailabilityGroupId = Guid.Parse(value);
			break;
		case 7:
			AvailabilityReplicaId = Guid.Parse(value);
			break;
		case 8:
			DatabaseReplicaId = Guid.Parse(value);
			break;
		}
	}
}
