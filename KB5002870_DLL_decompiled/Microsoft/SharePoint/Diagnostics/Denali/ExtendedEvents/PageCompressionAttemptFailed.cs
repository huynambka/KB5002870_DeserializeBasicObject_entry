using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class PageCompressionAttemptFailed : SqlDenaliExtendedEvent
{
	public uint DatabaseId { get; set; }

	public ushort FileId { get; set; }

	public uint PageId { get; set; }

	public ulong RowsetId { get; set; }

	public SqlserverPageCompressionFailureReason FailureReason { get; set; }

	public override string EventName => "sqlserver.page_compression_attempt_failed";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			FileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			PageId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			RowsetId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			FailureReason = (SqlserverPageCompressionFailureReason)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
