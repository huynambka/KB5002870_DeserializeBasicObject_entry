using System;
using System.Globalization;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class ReportingPostWorkflowStageChangedEventArgs : PostEventArgs
{
	private Guid m_stageGuid;

	public Guid StageGuid => m_stageGuid;

	protected ReportingPostWorkflowStageChangedEventArgs()
	{
	}

	public ReportingPostWorkflowStageChangedEventArgs(Guid stageGuid)
	{
		m_stageGuid = stageGuid;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "Stage UID: '{0}'", new object[1] { m_stageGuid });
	}
}
