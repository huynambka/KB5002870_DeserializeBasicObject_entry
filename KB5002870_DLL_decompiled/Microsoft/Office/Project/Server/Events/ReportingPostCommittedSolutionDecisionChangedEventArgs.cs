using System;
using System.Globalization;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class ReportingPostCommittedSolutionDecisionChangedEventArgs : PostEventArgs
{
	private Guid m_optimizerSolutionGuid;

	public Guid OptimizerSolutionGuid => m_optimizerSolutionGuid;

	protected ReportingPostCommittedSolutionDecisionChangedEventArgs()
	{
	}

	public ReportingPostCommittedSolutionDecisionChangedEventArgs(Guid optimizerSolutionGuid)
	{
		m_optimizerSolutionGuid = optimizerSolutionGuid;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "Optimizer Solution UID: '{0}'", new object[1] { m_optimizerSolutionGuid });
	}
}
