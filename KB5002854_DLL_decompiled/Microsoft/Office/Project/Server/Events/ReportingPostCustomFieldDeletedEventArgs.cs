using System;
using System.Globalization;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class ReportingPostCustomFieldDeletedEventArgs : PostEventArgs
{
	private Guid m_customFieldTypeGuid;

	public Guid CustomFieldTypeGuid => m_customFieldTypeGuid;

	protected ReportingPostCustomFieldDeletedEventArgs()
	{
	}

	public ReportingPostCustomFieldDeletedEventArgs(Guid customFieldTypeGuid)
	{
		m_customFieldTypeGuid = customFieldTypeGuid;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "Custom Field UID: '{0}'", new object[1] { m_customFieldTypeGuid });
	}
}
