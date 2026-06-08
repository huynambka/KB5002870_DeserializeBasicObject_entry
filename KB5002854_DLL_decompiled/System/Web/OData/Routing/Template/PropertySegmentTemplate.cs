using System.Collections.Generic;
using System.Web.Http;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Routing.Template;

public class PropertySegmentTemplate : ODataPathSegmentTemplate
{
	public PropertySegment Segment { get; private set; }

	public PropertySegmentTemplate(PropertySegment segment)
	{
		if (segment == null)
		{
			throw Error.ArgumentNull("segment");
		}
		Segment = segment;
	}

	public override bool TryMatch(ODataPathSegment pathSegment, IDictionary<string, object> values)
	{
		PropertySegment val = (PropertySegment)(object)((pathSegment is PropertySegment) ? pathSegment : null);
		if (val != null)
		{
			return val.Property == Segment.Property;
		}
		return false;
	}
}
