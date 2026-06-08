using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class SpawnCreateWssSiteMessage
{
	private JobTicket _jobTicket;

	public JobTicket MsgJobTicket => _jobTicket;

	public SpawnCreateWssSiteMessage(JobTicket jobTicket)
	{
		_jobTicket = jobTicket;
	}
}
