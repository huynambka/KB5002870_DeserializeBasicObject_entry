using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class StackTrace : SqlDenaliExtendedEvent
{
	public SqlserverDumpOptions DumpOptions { get; set; }

	public SqlserverDumpBuckets BucketHint { get; set; }

	public string Message { get; set; }

	public override string EventName => "sqlserver.stack_trace";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			DumpOptions = (SqlserverDumpOptions)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			BucketHint = (SqlserverDumpBuckets)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			Message = value;
			break;
		}
	}
}
