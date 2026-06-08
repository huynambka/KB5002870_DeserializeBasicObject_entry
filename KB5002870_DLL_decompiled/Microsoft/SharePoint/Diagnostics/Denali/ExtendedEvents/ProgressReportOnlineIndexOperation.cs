using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class ProgressReportOnlineIndexOperation : SqlDenaliExtendedEvent
{
	public SqlserverOnlineIndexBuildStage BuildStage { get; set; }

	public uint DatabaseId { get; set; }

	public int ObjectId { get; set; }

	public uint IndexId { get; set; }

	public ulong Duration { get; set; }

	public ulong RowsInserted { get; set; }

	public ulong ParallelProcessThreadId { get; set; }

	public string IndexName { get; set; }

	public string ObjectName { get; set; }

	public string DatabaseName { get; set; }

	public override string EventName => "sqlserver.progress_report_online_index_operation";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			BuildStage = (SqlserverOnlineIndexBuildStage)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			ObjectId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			IndexId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			RowsInserted = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			ParallelProcessThreadId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			IndexName = value;
			break;
		case 8:
			ObjectName = value;
			break;
		case 9:
			DatabaseName = value;
			break;
		}
	}
}
