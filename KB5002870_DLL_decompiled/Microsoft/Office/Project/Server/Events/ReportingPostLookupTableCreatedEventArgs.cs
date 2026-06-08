using System;
using System.Globalization;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class ReportingPostLookupTableCreatedEventArgs : PostEventArgs
{
	private Guid m_lookupTableGuid;

	public Guid LookupTableGuid => m_lookupTableGuid;

	protected ReportingPostLookupTableCreatedEventArgs()
	{
	}

	public ReportingPostLookupTableCreatedEventArgs(Guid lookupTableGuid)
	{
		m_lookupTableGuid = lookupTableGuid;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "Lookup table UID: '{0}'", new object[1] { m_lookupTableGuid });
	}
}
