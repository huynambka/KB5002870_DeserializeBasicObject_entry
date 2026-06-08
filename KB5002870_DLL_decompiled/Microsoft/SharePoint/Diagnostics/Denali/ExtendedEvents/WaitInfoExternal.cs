using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class WaitInfoExternal : SqlDenaliExtendedEvent
{
	public SqlosWaitTypes WaitType { get; set; }

	public SqlosEventOpcode Opcode { get; set; }

	public ulong Duration { get; set; }

	public override string EventName => "sqlos.wait_info_external";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			WaitType = (SqlosWaitTypes)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			Opcode = (SqlosEventOpcode)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
