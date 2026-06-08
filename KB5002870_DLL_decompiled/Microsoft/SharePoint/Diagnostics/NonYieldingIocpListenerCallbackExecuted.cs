using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class NonYieldingIocpListenerCallbackExecuted : SqlExtendedEvent
{
	public SqlosEventOpcode Opcode { get; set; }

	public long TaskAddress { get; set; }

	public override string EventName => "sqlos.non_yielding_iocp_listener_callback_executed";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Opcode = (SqlosEventOpcode)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			TaskAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
