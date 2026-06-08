using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class SpawnDeleteWssSiteMessage
{
	private JobTicket _jobTicket;

	public JobTicket MsgJobTicket => _jobTicket;

	public SpawnDeleteWssSiteMessage(JobTicket jobTicket)
	{
		_jobTicket = jobTicket;
	}
}
