using System;
using System.Globalization;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class ReportingPostResourceCapacitiesChangedEventArgs : PostEventArgs
{
	private Guid[] m_resourceUidArray;

	public Guid[] ResourceUidArray => m_resourceUidArray;

	protected ReportingPostResourceCapacitiesChangedEventArgs()
	{
	}

	public ReportingPostResourceCapacitiesChangedEventArgs(Guid[] resourceUidArray)
	{
		m_resourceUidArray = resourceUidArray;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "Resource count: {0}", new object[1] { m_resourceUidArray.Length });
	}
}
