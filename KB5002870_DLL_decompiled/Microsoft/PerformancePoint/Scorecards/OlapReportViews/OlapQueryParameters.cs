using System;
using System.Collections.ObjectModel;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards.OlapReportViews;

[XmlRoot("Parameters")]
public class OlapQueryParameters : Collection<OlapQueryParameter>
{
	public OlapQueryParameter Find(Predicate<OlapQueryParameter> match)
	{
		if (match == null)
		{
			throw new ArgumentNullException("match");
		}
		for (int i = 0; i < base.Count; i++)
		{
			if (match(base.Items[i]))
			{
				return base.Items[i];
			}
		}
		return null;
	}

	public void ForEach(Action<OlapQueryParameter> action)
	{
		if (action == null)
		{
			throw new ArgumentNullException("action");
		}
		for (int i = 0; i < base.Items.Count; i++)
		{
			action(base.Items[i]);
		}
	}
}
