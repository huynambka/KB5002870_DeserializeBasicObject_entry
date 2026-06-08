using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class LogreaderApplyFilterProc : SqlDenaliExtendedEvent
{
	public uint DatabaseId { get; set; }

	public uint FilterProcId { get; set; }

	public bool UseRow { get; set; }

	public string CurrentLsn { get; set; }

	public override string EventName => "sqlserver.logreader_apply_filter_proc";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			FilterProcId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			UseRow = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			CurrentLsn = value;
			break;
		}
	}
}
