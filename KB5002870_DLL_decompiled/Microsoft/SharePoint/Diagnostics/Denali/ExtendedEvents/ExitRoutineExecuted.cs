using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class ExitRoutineExecuted : SqlDenaliExtendedEvent
{
	public uint ExitCode { get; set; }

	public override string EventName => "sqlos.exit_routine_executed";

	public override void SetData(int id, string value)
	{
		if (id == 0)
		{
			ExitCode = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
		}
	}
}
