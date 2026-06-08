using System;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class WorkflowPhaseData
{
	public readonly Guid PhaseUid;

	public readonly string Name;

	public readonly string Description;

	internal static WorkflowPhaseData GetInstance(Guid phaseUid, string name, string description)
	{
		return new WorkflowPhaseData(phaseUid, name, description);
	}

	protected WorkflowPhaseData(Guid phaseUid, string name, string description)
	{
		PhaseUid = phaseUid;
		Name = name;
		Description = description;
	}
}
