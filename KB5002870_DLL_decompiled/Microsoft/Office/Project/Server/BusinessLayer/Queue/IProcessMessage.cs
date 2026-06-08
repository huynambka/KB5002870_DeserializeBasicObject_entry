using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

internal interface IProcessMessage
{
	void HandleMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext);

	void BeginMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext);

	void EndMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext, bool complete);
}
