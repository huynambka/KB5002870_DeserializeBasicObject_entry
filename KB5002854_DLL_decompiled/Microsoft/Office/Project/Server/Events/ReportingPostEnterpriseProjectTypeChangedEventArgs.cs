using System;
using System.Globalization;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class ReportingPostEnterpriseProjectTypeChangedEventArgs : PostEventArgs
{
	private Guid m_enterpriseProjectTypeGuid;

	public Guid EnterpriseProjectTypeGuid => m_enterpriseProjectTypeGuid;

	protected ReportingPostEnterpriseProjectTypeChangedEventArgs()
	{
	}

	public ReportingPostEnterpriseProjectTypeChangedEventArgs(Guid enterpriseProjectTypeGuid)
	{
		m_enterpriseProjectTypeGuid = enterpriseProjectTypeGuid;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "Enterprise Project Type UID: '{0}'", new object[1] { m_enterpriseProjectTypeGuid });
	}
}
