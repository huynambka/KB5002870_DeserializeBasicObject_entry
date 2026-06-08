using System.Collections.Generic;
using System.Web.Http;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Routing.Template;

public class NavigationPropertySegmentTemplate : ODataPathSegmentTemplate
{
	public NavigationPropertySegment Segment { get; private set; }

	public NavigationPropertySegmentTemplate(NavigationPropertySegment segment)
	{
		if (segment == null)
		{
			throw Error.ArgumentNull("segment");
		}
		Segment = segment;
	}

	public override bool TryMatch(ODataPathSegment pathSegment, IDictionary<string, object> values)
	{
		NavigationPropertySegment val = (NavigationPropertySegment)(object)((pathSegment is NavigationPropertySegment) ? pathSegment : null);
		if (val != null)
		{
			return val.NavigationProperty == Segment.NavigationProperty;
		}
		return false;
	}
}
