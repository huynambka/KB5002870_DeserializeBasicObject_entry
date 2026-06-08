using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class ProcessKilled : SqlExtendedEvent
{
	public uint ExitCode { get; set; }

	public override string EventName => "sqlos.process_killed";

	public override void SetData(int id, string value)
	{
		if (id == 0)
		{
			ExitCode = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
		}
	}
}
