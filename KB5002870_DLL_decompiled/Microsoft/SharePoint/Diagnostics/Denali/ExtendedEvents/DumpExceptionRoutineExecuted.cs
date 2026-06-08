using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class DumpExceptionRoutineExecuted : SqlDenaliExtendedEvent
{
	public uint ExceptionCode { get; set; }

	public string ExceptionAddress { get; set; }

	public override string EventName => "sqlos.dump_exception_routine_executed";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			ExceptionCode = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			ExceptionAddress = value;
			break;
		}
	}
}
