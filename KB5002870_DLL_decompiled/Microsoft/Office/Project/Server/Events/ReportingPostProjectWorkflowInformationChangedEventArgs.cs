using System;
using System.Globalization;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class ReportingPostProjectWorkflowInformationChangedEventArgs : PostEventArgs
{
	private Guid m_projectGuid;

	private Guid m_crtStageUid;

	private Guid m_newEptUid;

	public Guid ProjectGuid => m_projectGuid;

	public Guid ProjectCurrentWorkflowStageGuid => m_crtStageUid;

	public Guid NewEnterpriseProjectTypeGuid => m_newEptUid;

	protected ReportingPostProjectWorkflowInformationChangedEventArgs()
	{
	}

	public ReportingPostProjectWorkflowInformationChangedEventArgs(Guid projectGuid, Guid crtStageUid, Guid newEptUid)
	{
		m_projectGuid = projectGuid;
		m_crtStageUid = crtStageUid;
		m_newEptUid = newEptUid;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "Project UID: '{0}'. Current Stage UID: '{1}'. New Enterprise Project Type UID: '{2}'", new object[3] { m_projectGuid, m_crtStageUid, m_newEptUid });
	}
}
