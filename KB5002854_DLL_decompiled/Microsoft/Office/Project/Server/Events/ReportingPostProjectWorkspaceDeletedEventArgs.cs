using System;
using System.Globalization;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class ReportingPostProjectWorkspaceDeletedEventArgs : PostEventArgs
{
	private Guid m_projectGuid;

	public Guid ProjectGuid => m_projectGuid;

	protected ReportingPostProjectWorkspaceDeletedEventArgs()
	{
	}

	public ReportingPostProjectWorkspaceDeletedEventArgs(Guid projectGuid)
	{
		m_projectGuid = projectGuid;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "Project UID: '{0}'", new object[1] { m_projectGuid });
	}
}
