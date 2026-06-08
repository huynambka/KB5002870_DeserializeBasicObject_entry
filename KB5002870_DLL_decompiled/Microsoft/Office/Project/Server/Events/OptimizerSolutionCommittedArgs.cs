using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class OptimizerSolutionCommittedArgs : PostEventArgs
{
	private Guid _solutionUid;

	public Guid SolutionUid => _solutionUid;

	protected OptimizerSolutionCommittedArgs()
	{
	}

	public OptimizerSolutionCommittedArgs(Guid solutionUid)
	{
		_solutionUid = solutionUid;
	}
}
