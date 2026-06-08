using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class FulltextQueryRecompile : SqlDenaliExtendedEvent
{
	public uint DatabaseId { get; set; }

	public uint TableId { get; set; }

	public ulong ObjectId { get; set; }

	public SqlserverFulltextRecompileReason RecompileReason { get; set; }

	public override string EventName => "sqlserver.fulltext_query_recompile";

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
			ObjectId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			RecompileReason = (SqlserverFulltextRecompileReason)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
