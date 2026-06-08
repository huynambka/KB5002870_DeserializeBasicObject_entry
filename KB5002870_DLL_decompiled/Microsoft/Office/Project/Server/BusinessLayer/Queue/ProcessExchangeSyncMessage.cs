using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

[QueueMsgProcessor(QueueConstants.QueueMsgType.ExchangeSyncTasks, QueueConstants.QueueID.ProjectQ)]
internal class ProcessExchangeSyncMessage : ProcessMessageBase
{
	private IPlatformContext _context;

	public ProcessExchangeSyncMessage(IPlatformContext context)
	{
		_context = context;
	}

	public override void HandleMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		_context.Error.SendTraceTag(1647732847u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.Verbose, "Starting Exchange Sync local clear");
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		mContext.ReturnValue = QueueProcReturnType.Success;
	}
}
