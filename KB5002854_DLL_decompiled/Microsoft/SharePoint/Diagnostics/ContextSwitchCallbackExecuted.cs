using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class ContextSwitchCallbackExecuted : SqlExtendedEvent
{
	public SqlosEventOpcode Opcode { get; set; }

	public long TaskAddress { get; set; }

	public SqlosTaskTransition Transition { get; set; }

	public override string EventName => "sqlos.context_switch_callback_executed";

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
		case 2:
			Transition = (SqlosTaskTransition)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
