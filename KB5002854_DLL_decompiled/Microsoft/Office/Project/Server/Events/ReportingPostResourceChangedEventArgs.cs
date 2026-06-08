using System;
using System.Globalization;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class ReportingPostResourceChangedEventArgs : PostEventArgs
{
	private bool m_fNonTimePhasedDataChanged;

	private bool m_fCapacityDataChanged;

	private Guid m_resourceUid;

	public Guid ResourceUid => m_resourceUid;

	public bool NonTimePhasedDataChanged => m_fNonTimePhasedDataChanged;

	public bool CapacityDataChanged => m_fCapacityDataChanged;

	protected ReportingPostResourceChangedEventArgs()
	{
	}

	public ReportingPostResourceChangedEventArgs(Guid resourceUid, bool fNonTimePhasedDataChanged, bool fCapacityDataChanged)
	{
		m_resourceUid = resourceUid;
		m_fNonTimePhasedDataChanged = fNonTimePhasedDataChanged;
		m_fCapacityDataChanged = fCapacityDataChanged;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "Resource UID: '{0}' NonTimePhasedDataChanged flag = {1} CapacityDataChanged flag = {2}", new object[3] { m_resourceUid, m_fNonTimePhasedDataChanged, m_fCapacityDataChanged });
	}
}
