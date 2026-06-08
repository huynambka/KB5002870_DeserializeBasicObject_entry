using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class CpuConfigChanged : SqlExtendedEvent
{
	public ulong OldCpuMask { get; set; }

	public ulong NewCpuMask { get; set; }

	public ushort CpuGroup { get; set; }

	public override string EventName => "sqlos.cpu_config_changed";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			OldCpuMask = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			NewCpuMask = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			CpuGroup = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
