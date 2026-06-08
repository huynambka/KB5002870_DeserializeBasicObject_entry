using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class CrtSignalAbortCalled : SqlExtendedEvent
{
	public int Signal { get; set; }

	public override string EventName => "sqlos.crt_signal_abort_called";

	public override void SetData(int id, string value)
	{
		if (id == 0)
		{
			Signal = Convert.ToInt32(value, CultureInfo.InvariantCulture);
		}
	}
}
