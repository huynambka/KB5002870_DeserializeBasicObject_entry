using System.Collections.Generic;
using System.Web.Http;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Routing.Template;

public class NavigationPropertyLinkSegmentTemplate : ODataPathSegmentTemplate
{
	public NavigationPropertyLinkSegment Segment { get; private set; }

	public NavigationPropertyLinkSegmentTemplate(NavigationPropertyLinkSegment segment)
	{
		if (segment == null)
		{
			throw Error.ArgumentNull("segment");
		}
		Segment = segment;
	}

	public override bool TryMatch(ODataPathSegment pathSegment, IDictionary<string, object> values)
	{
		NavigationPropertyLinkSegment val = (NavigationPropertyLinkSegment)(object)((pathSegment is NavigationPropertyLinkSegment) ? pathSegment : null);
		if (val != null)
		{
			return val.NavigationProperty == Segment.NavigationProperty;
		}
		return false;
	}
}
