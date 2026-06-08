using System;
using System.Globalization;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class ReportingPostLookupTableChangedEventArgs : PostEventArgs
{
	private Guid m_lookupTableGuid;

	public Guid LookupTableGuid => m_lookupTableGuid;

	protected ReportingPostLookupTableChangedEventArgs()
	{
	}

	public ReportingPostLookupTableChangedEventArgs(Guid lookupTableGuid)
	{
		m_lookupTableGuid = lookupTableGuid;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "Lookup table UID: '{0}'", new object[1] { m_lookupTableGuid });
	}
}
