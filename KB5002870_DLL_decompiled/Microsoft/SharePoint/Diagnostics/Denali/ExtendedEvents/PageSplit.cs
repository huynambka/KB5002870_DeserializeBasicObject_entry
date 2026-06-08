using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class PageSplit : SqlDenaliExtendedEvent
{
	public ushort FileId { get; set; }

	public uint PageId { get; set; }

	public uint DatabaseId { get; set; }

	public ulong RowsetId { get; set; }

	public SqlserverPageSplitOperationState SplitOperation { get; set; }

	public ushort NewPageFileId { get; set; }

	public uint NewPagePageId { get; set; }

	public override string EventName => "sqlserver.page_split";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			FileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			PageId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			RowsetId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			SplitOperation = (SqlserverPageSplitOperationState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			NewPageFileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			NewPagePageId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
