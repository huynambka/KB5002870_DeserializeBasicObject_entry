using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards.OlapReportViews;

[Serializable]
[XmlRoot("Members")]
public class OlapMembers : Collection<OlapMember>, ICloneable
{
	public virtual object Clone()
	{
		OlapMembers olapMembers = new OlapMembers();
		using IEnumerator<OlapMember> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			OlapMember current = enumerator.Current;
			olapMembers.Add((OlapMember)current.Clone());
		}
		return olapMembers;
	}
}
