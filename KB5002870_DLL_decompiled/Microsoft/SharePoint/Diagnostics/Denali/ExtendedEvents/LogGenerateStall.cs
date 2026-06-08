using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class LogGenerateStall : SqlDenaliExtendedEvent
{
	public uint DatabaseId { get; set; }

	public uint PendingWrites { get; set; }

	public uint PendingBytes { get; set; }

	public override string EventName => "sqlserver.log_generate_stall";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			PendingWrites = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			PendingBytes = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
