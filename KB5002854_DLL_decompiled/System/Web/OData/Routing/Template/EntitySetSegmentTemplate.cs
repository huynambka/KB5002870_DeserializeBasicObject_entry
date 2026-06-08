using System.Collections.Generic;
using System.Web.Http;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Routing.Template;

public class EntitySetSegmentTemplate : ODataPathSegmentTemplate
{
	public EntitySetSegment Segment { get; private set; }

	public EntitySetSegmentTemplate(EntitySetSegment segment)
	{
		if (segment == null)
		{
			throw Error.ArgumentNull("segment");
		}
		Segment = segment;
	}

	public override bool TryMatch(ODataPathSegment pathSegment, IDictionary<string, object> values)
	{
		EntitySetSegment val = (EntitySetSegment)(object)((pathSegment is EntitySetSegment) ? pathSegment : null);
		if (val != null)
		{
			return val.EntitySet == Segment.EntitySet;
		}
		return false;
	}
}
