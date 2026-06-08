using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class IdleServerCallbackExecuted : SqlDenaliExtendedEvent
{
	public SqlosEventOpcode Opcode { get; set; }

	public SqlosWakeUpReason WakeUpReason { get; set; }

	public uint Interval { get; set; }

	public override string EventName => "sqlos.idle_server_callback_executed";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Opcode = (SqlosEventOpcode)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			WakeUpReason = (SqlosWakeUpReason)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			Interval = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
