using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class PerfEnsureListItemData : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool UseManagedPipe { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int RowCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int ColumnCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ListInternalName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ViewName { get; private set; }

	public PerfEnsureListItemData(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("UseManagedPipe", out var value) && value is bool)
		{
			UseManagedPipe = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("RowCount", out value) && value is int)
		{
			RowCount = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("ColumnCount", out value) && value is int)
		{
			ColumnCount = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("ListInternalName", out value))
		{
			ListInternalName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("ViewName", out value))
		{
			ViewName = value as string;
		}
	}
}
