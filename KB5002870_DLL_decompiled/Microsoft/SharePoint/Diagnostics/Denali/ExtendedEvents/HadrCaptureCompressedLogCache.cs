using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrCaptureCompressedLogCache : SqlDenaliExtendedEvent
{
	public uint DatabaseId { get; set; }

	public uint Hits { get; set; }

	public uint Misses { get; set; }

	public uint InsertMisses { get; set; }

	public override string EventName => "sqlserver.hadr_capture_compressed_log_cache";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			Hits = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			Misses = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			InsertMisses = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
