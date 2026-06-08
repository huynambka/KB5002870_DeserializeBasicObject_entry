using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class TableIndexRowCount : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ServerName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string DatabaseName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string TableName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string IndexName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long RowCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long InRowDataPages { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long InRowUsedPages { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long InRowReservedPages { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long LobUsedPages { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long LobReservedPages { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long RowOverflowUsedPages { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long RowOverflowReservedPages { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long TotalUsedPageCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long TotalReservedPageCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Compression { get; private set; }

	public TableIndexRowCount(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("ServerName", out var value))
		{
			ServerName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("DatabaseName", out value))
		{
			DatabaseName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("TableName", out value))
		{
			TableName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("IndexName", out value))
		{
			IndexName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("RowCount", out value) && value is long)
		{
			RowCount = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("InRowDataPages", out value) && value is long)
		{
			InRowDataPages = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("InRowUsedPages", out value) && value is long)
		{
			InRowUsedPages = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("InRowReservedPages", out value) && value is long)
		{
			InRowReservedPages = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("LobUsedPages", out value) && value is long)
		{
			LobUsedPages = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("LobReservedPages", out value) && value is long)
		{
			LobReservedPages = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("RowOverflowUsedPages", out value) && value is long)
		{
			RowOverflowUsedPages = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("RowOverflowReservedPages", out value) && value is long)
		{
			RowOverflowReservedPages = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("TotalUsedPageCount", out value) && value is long)
		{
			TotalUsedPageCount = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("TotalReservedPageCount", out value) && value is long)
		{
			TotalReservedPageCount = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("Compression", out value))
		{
			Compression = value as string;
		}
	}
}
