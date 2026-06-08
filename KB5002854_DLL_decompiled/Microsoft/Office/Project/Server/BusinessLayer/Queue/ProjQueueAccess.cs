using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

internal class ProjQueueAccess : BaseQueueAccess
{
	internal ProjQueueAccess(IPlatformContext context)
		: base(context, QueueConstants.QueueID.ProjectQ, "MSP_ProjQ_")
	{
	}

	internal ProjQueueAccess(IPlatformContext context, int sqlRetryLimit, int sqlRetryInterval, int queueTimeout)
		: base(context, QueueConstants.QueueID.ProjectQ, "MSP_ProjQ_", sqlRetryLimit, sqlRetryInterval, queueTimeout)
	{
	}
}
