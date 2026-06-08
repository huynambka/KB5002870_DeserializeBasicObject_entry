using System;
using System.Globalization;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class ReportingPostWorkflowPhaseChangedEventArgs : PostEventArgs
{
	private Guid m_phaseGuid;

	public Guid PhaseGuid => m_phaseGuid;

	protected ReportingPostWorkflowPhaseChangedEventArgs()
	{
	}

	public ReportingPostWorkflowPhaseChangedEventArgs(Guid phaseGuid)
	{
		m_phaseGuid = phaseGuid;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "Phase UID: '{0}'", new object[1] { m_phaseGuid });
	}
}
