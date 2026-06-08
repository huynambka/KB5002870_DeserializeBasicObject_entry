using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class BrokerTaskIdempotentInvokeEnd : SqlExtendedEvent
{
	public long HandlerAddress { get; set; }

	public SqlserverBrokerTaskIdempotentType TaskType { get; set; }

	public long TaskAddress { get; set; }

	public SqlserverBrokerTaskIdempotentState TaskStateOld { get; set; }

	public int ScheduledTasks { get; set; }

	public string TaskDescription { get; set; }

	public override string EventName => "sqlserver.broker_task_idempotent_invoke_end";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			HandlerAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			TaskType = (SqlserverBrokerTaskIdempotentType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			TaskAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			TaskStateOld = (SqlserverBrokerTaskIdempotentState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			ScheduledTasks = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			TaskDescription = value;
			break;
		}
	}
}
