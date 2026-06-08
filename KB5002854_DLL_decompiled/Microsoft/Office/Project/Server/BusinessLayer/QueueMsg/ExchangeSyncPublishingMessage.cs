using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ExchangeSyncPublishingMessage
{
	private JobTicket _jobTicket;

	public JobTicket MsgJobTicket => _jobTicket;

	internal ExchangeSyncPublishingMessage(JobTicket jobTicket)
	{
		_jobTicket = jobTicket;
	}
}
