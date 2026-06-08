using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class RecoverySimpleLogTruncate : SqlDenaliExtendedEvent
{
	public uint DatabaseId { get; set; }

	public ushort FileId { get; set; }

	public uint PageId { get; set; }

	public override string EventName => "sqlserver.recovery_simple_log_truncate";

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
		}
	}
}
