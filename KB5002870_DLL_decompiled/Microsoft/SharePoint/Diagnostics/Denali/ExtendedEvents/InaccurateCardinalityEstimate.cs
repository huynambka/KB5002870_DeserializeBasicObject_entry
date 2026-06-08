using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class InaccurateCardinalityEstimate : SqlDenaliExtendedEvent
{
	public uint NodeId { get; set; }

	public uint ThreadId { get; set; }

	public ulong EstimatedRows { get; set; }

	public ulong ActualRows { get; set; }

	public uint FireCount { get; set; }

	public override string EventName => "sqlserver.inaccurate_cardinality_estimate";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			NodeId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			ThreadId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			EstimatedRows = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			ActualRows = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			FireCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
