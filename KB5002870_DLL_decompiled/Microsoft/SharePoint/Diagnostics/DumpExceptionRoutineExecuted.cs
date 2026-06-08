using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class DumpExceptionRoutineExecuted : SqlExtendedEvent
{
	public uint ExceptionCode { get; set; }

	public long ExceptionAddress { get; set; }

	public override string EventName => "sqlos.dump_exception_routine_executed";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			ExceptionCode = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			ExceptionAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
