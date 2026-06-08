using System;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal static class ProjectDalExtentions
{
	public static Guid GetPendingJobId(this PDPQueueJobDataSet pdpQueueJobDS)
	{
		if (pdpQueueJobDS.QueueJobInfo.Count > 0 && !pdpQueueJobDS.QueueJobInfo[0].IsQUEUE_JOB_UIDNull())
		{
			return pdpQueueJobDS.QueueJobInfo[0].QUEUE_JOB_UID;
		}
		return Guid.Empty;
	}
}
