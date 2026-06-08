using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class SpawnRDSMessage
{
	private JobTicket _jobTicket;

	private ReportingProjectPublishType _projectPublishType;

	public JobTicket MsgJobTicket => _jobTicket;

	public ReportingProjectPublishType ProjectPublishType => _projectPublishType;

	public SpawnRDSMessage(JobTicket jobTicket, ReportingProjectPublishType projectPublishType)
	{
		_jobTicket = jobTicket;
		_projectPublishType = projectPublishType;
	}
}
