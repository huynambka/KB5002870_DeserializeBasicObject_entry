using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class OptimizerSolutionDeleteMessage
{
	private Guid _solutionUid;

	public Guid solutionUid => _solutionUid;

	public OptimizerSolutionDeleteMessage(Guid solutionUid)
	{
		_solutionUid = solutionUid;
	}
}
