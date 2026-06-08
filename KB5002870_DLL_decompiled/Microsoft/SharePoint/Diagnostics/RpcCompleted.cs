using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class RpcCompleted : SqlExtendedEvent
{
	public ulong Cpu { get; set; }

	public long Duration { get; set; }

	public ulong Reads { get; set; }

	public ulong Writes { get; set; }

	public override string EventName => "sqlserver.rpc_completed";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Cpu = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			Duration = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			Reads = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			Writes = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
