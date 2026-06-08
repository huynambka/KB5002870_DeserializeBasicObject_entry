using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class BrokerTaskIdempotentSubmit : SqlExtendedEvent
{
	public SqlserverBrokerTaskIdempotentType TaskType { get; set; }

	public long TaskAddress { get; set; }

	public SqlserverBrokerTaskIdempotentState TaskStateOld { get; set; }

	public int ScheduledTasks { get; set; }

	public override string EventName => "sqlserver.broker_task_idempotent_submit";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			TaskType = (SqlserverBrokerTaskIdempotentType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			TaskAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			TaskStateOld = (SqlserverBrokerTaskIdempotentState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			ScheduledTasks = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
