using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class LogBlockMove : SqlDenaliExtendedEvent
{
	public uint DatabaseId { get; set; }

	public ulong LogBlockId { get; set; }

	public ushort OldWeight { get; set; }

	public ushort NewWeight { get; set; }

	public byte NewPosition { get; set; }

	public override string EventName => "sqlserver.log_block_move";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			LogBlockId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			OldWeight = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			NewWeight = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			NewPosition = Convert.ToByte(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
