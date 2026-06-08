using System;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

[Serializable]
internal class CorrelationBlockedException : QueueException
{
	private JobTicket _jobTicket;

	public JobTicket FailedJob => _jobTicket;

	public CorrelationBlockedException()
	{
	}

	public CorrelationBlockedException(string message)
		: base(message)
	{
	}

	public CorrelationBlockedException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	public CorrelationBlockedException(string message, JobTicket failedJob)
		: base(message)
	{
		_jobTicket = failedJob;
	}
}
