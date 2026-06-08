using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class NonYieldingIocpListenerCallbackExecuted : SqlDenaliExtendedEvent
{
	public SqlosEventOpcode Opcode { get; set; }

	public string TaskAddress { get; set; }

	public override string EventName => "sqlos.non_yielding_iocp_listener_callback_executed";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Opcode = (SqlosEventOpcode)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			TaskAddress = value;
			break;
		}
	}
}
