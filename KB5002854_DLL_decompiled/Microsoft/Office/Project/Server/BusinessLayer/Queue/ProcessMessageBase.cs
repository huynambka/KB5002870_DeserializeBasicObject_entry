using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Errors;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

internal class ProcessMessageBase : IProcessMessage
{
	public virtual void HandleMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		PSError pSError = new PSError();
		pSError.SendTraceTag(1647342186u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] noop HandleMessage {0} type = {1} priority = {2}", messageGroup.GroupId, messageGroup.MessageType, messageGroup.Priority);
		mContext.ReturnValue = QueueProcReturnType.Success;
	}

	public virtual void BeginMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		PSError pSError = new PSError();
		pSError.SendTraceTag(1647342187u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] noop BeginMessageGroup {0} type = {1} priority = {2}", messageGroup.GroupId, messageGroup.MessageType, messageGroup.Priority);
	}

	public virtual void EndMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext, bool complete)
	{
		PSError pSError = new PSError();
		pSError.SendTraceTag(1647342188u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] noop EndMessageGroup {0} type = {1} priority = {2}", messageGroup.GroupId, messageGroup.MessageType, messageGroup.Priority);
	}
}
