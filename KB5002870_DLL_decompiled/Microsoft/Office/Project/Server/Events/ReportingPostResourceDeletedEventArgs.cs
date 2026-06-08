using System;
using System.Globalization;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class ReportingPostResourceDeletedEventArgs : PostEventArgs
{
	private Guid m_resourceUid;

	public Guid ResourceUid => m_resourceUid;

	protected ReportingPostResourceDeletedEventArgs()
	{
	}

	public ReportingPostResourceDeletedEventArgs(Guid resourceUid)
	{
		m_resourceUid = resourceUid;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "Resource UID: '{0}'.", new object[1] { m_resourceUid });
	}
}
