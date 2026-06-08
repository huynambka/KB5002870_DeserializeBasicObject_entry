using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class ExTerminatorCalled : SqlDenaliExtendedEvent
{
	public bool IsStackUnwind { get; set; }

	public override string EventName => "sqlos.ex_terminator_called";

	public override void SetData(int id, string value)
	{
		if (id == 0)
		{
			IsStackUnwind = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
		}
	}
}
