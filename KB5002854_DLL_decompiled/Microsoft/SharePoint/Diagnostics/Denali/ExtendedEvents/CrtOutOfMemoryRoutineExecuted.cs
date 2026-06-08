using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class CrtOutOfMemoryRoutineExecuted : SqlDenaliExtendedEvent
{
	public ulong Size { get; set; }

	public override string EventName => "sqlos.crt_out_of_memory_routine_executed";

	public override void SetData(int id, string value)
	{
		if (id == 0)
		{
			Size = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
		}
	}
}
