using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrCaptureVlfheader : SqlDenaliExtendedEvent
{
	public ulong LogBlockId { get; set; }

	public ushort FileId { get; set; }

	public Guid AvailabilityGroupId { get; set; }

	public Guid AvailabilityReplicaId { get; set; }

	public Guid DatabaseReplicaId { get; set; }

	public override string EventName => "sqlserver.hadr_capture_vlfheader";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			LogBlockId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			FileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			AvailabilityGroupId = Guid.Parse(value);
			break;
		case 3:
			AvailabilityReplicaId = Guid.Parse(value);
			break;
		case 4:
			DatabaseReplicaId = Guid.Parse(value);
			break;
		}
	}
}
