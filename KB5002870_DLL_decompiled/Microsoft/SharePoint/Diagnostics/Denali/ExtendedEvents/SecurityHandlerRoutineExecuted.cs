using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class SecurityHandlerRoutineExecuted : SqlDenaliExtendedEvent
{
	public uint ErrorCode { get; set; }

	public override string EventName => "sqlos.security_handler_routine_executed";

	public override void SetData(int id, string value)
	{
		if (id == 0)
		{
			ErrorCode = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
		}
	}
}
