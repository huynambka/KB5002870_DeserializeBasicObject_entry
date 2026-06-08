using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrApplyLogBlock : SqlDenaliExtendedEvent
{
	public ulong LogBlockId { get; set; }

	public uint LogBlockSize { get; set; }

	public ulong LogBlockAcknowledgmentSequence { get; set; }

	public ushort Mode { get; set; }

	public Guid DatabaseReplicaId { get; set; }

	public override string EventName => "sqlserver.hadr_apply_log_block";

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
			LogBlockAcknowledgmentSequence = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			Mode = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			DatabaseReplicaId = Guid.Parse(value);
			break;
		}
	}
}
