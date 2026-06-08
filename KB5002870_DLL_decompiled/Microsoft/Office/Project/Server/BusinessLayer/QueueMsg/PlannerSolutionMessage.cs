using System;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class PlannerSolutionMessage
{
	private PlannerSolutionDataSet _plannerSolutionDataSet;

	private Guid _solutionUid;

	private bool _isTemporary;

	public PlannerSolutionDataSet plannerSolutionDataSet => _plannerSolutionDataSet;

	public Guid solutionUid => _solutionUid;

	public bool isTemporary => _isTemporary;

	public PlannerSolutionMessage(Guid solutionUid)
	{
		_solutionUid = solutionUid;
	}

	public PlannerSolutionMessage(PlannerSolutionDataSet plannerSolutionDataSet, bool isTemporary)
	{
		_plannerSolutionDataSet = plannerSolutionDataSet;
		_isTemporary = isTemporary;
	}
}
