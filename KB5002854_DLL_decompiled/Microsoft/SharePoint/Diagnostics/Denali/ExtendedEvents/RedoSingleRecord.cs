using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class RedoSingleRecord : SqlDenaliExtendedEvent
{
	public uint DatabaseId { get; set; }

	public ulong LogBlockId { get; set; }

	public uint SlotId { get; set; }

	public uint LogOpId { get; set; }

	public string LogOpName { get; set; }

	public override string EventName => "sqlserver.redo_single_record";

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
			SlotId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			LogOpId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			LogOpName = value;
			break;
		}
	}
}
