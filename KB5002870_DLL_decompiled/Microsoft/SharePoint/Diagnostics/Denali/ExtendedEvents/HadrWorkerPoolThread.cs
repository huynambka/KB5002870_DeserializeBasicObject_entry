using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrWorkerPoolThread : SqlDenaliExtendedEvent
{
	public uint ThreadId { get; set; }

	public uint Status { get; set; }

	public SqlserverHadrThreadPoolTaskState Action { get; set; }

	public override string EventName => "sqlserver.hadr_worker_pool_thread";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			ThreadId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			Status = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			Action = (SqlserverHadrThreadPoolTaskState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
