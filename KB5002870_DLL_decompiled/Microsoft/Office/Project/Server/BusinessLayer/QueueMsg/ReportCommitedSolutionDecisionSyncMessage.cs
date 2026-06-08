using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ReportCommitedSolutionDecisionSyncMessage : ReportingBaseMessage
{
	public Guid OptimizerSolutionUID => m_itemUID;

	public ReportCommitedSolutionDecisionSyncMessage(Guid optimizerSolutionUid, bool isPartOfRefresh)
		: base(MessageAreaType.Epm, optimizerSolutionUid, isPartOfRefresh)
	{
	}

	public override string ToString()
	{
		return string.Format("Commited {0} Portfolio Selection Scenario Decision Changed (SolutionUID = {1})", "Optimizer", m_itemUID);
	}
}
