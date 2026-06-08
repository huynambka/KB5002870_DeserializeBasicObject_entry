using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class GcSuspension : SqlDenaliExtendedEvent
{
	public SqlclrEventOpcode Opcode { get; set; }

	public override string EventName => "sqlclr.gc_suspension";

	public override void SetData(int id, string value)
	{
		if (id == 0)
		{
			Opcode = (SqlclrEventOpcode)Convert.ToInt32(value, CultureInfo.InvariantCulture);
		}
	}
}
