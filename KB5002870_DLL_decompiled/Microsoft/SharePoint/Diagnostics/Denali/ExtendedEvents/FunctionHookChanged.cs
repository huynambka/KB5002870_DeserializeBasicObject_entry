using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class FunctionHookChanged : SqlDenaliExtendedEvent
{
	public uint UnhookCount { get; set; }

	public SqlosFunctionHookAction Action { get; set; }

	public string DllName { get; set; }

	public string FunctionName { get; set; }

	public override string EventName => "sqlos.function_hook_changed";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			UnhookCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			Action = (SqlosFunctionHookAction)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			DllName = value;
			break;
		case 3:
			FunctionName = value;
			break;
		}
	}
}
