using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrUndoOfRedoLogScan : SqlDenaliExtendedEvent
{
	public ulong LogRemaining { get; set; }

	public ulong TotalLog { get; set; }

	public override string EventName => "sqlserver.hadr_undo_of_redo_log_scan";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			LogRemaining = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			TotalLog = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
