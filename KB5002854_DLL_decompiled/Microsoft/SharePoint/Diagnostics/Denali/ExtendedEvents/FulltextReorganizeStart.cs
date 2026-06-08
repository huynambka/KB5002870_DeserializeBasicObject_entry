using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class FulltextReorganizeStart : SqlDenaliExtendedEvent
{
	public uint DatabaseId { get; set; }

	public uint TableId { get; set; }

	public ulong TotalFragmentsSize { get; set; }

	public ulong FragmentsCount { get; set; }

	public uint DegreeOfParallelism { get; set; }

	public uint DestinationPartitionCount { get; set; }

	public uint DestinationFragmentId { get; set; }

	public override string EventName => "sqlserver.fulltext_reorganize_start";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			TableId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			TotalFragmentsSize = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			FragmentsCount = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			DegreeOfParallelism = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			DestinationPartitionCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			DestinationFragmentId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
