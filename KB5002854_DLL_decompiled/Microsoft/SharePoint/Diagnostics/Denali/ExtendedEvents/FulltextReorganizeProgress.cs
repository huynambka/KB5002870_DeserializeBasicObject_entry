using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class FulltextReorganizeProgress : SqlDenaliExtendedEvent
{
	public uint DatabaseId { get; set; }

	public uint TableId { get; set; }

	public uint PercentComplete { get; set; }

	public override string EventName => "sqlserver.fulltext_reorganize_progress";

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
			PercentComplete = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
