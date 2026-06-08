using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class WorkerStateCallbackExecuted : SqlExtendedEvent
{
	public SqlosEventOpcode Opcode { get; set; }

	public long WorkerAddress { get; set; }

	public SqlosWorkerCallbackType CallbackType { get; set; }

	public override string EventName => "sqlos.worker_state_callback_executed";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Opcode = (SqlosEventOpcode)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			WorkerAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			CallbackType = (SqlosWorkerCallbackType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
