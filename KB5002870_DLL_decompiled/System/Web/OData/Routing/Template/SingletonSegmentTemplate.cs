using System.Collections.Generic;
using System.Web.Http;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Routing.Template;

public class SingletonSegmentTemplate : ODataPathSegmentTemplate
{
	public SingletonSegment Segment { get; private set; }

	public SingletonSegmentTemplate(SingletonSegment segment)
	{
		if (segment == null)
		{
			throw Error.ArgumentNull("segment");
		}
		Segment = segment;
	}

	public override bool TryMatch(ODataPathSegment pathSegment, IDictionary<string, object> values)
	{
		SingletonSegment val = (SingletonSegment)(object)((pathSegment is SingletonSegment) ? pathSegment : null);
		if (val != null)
		{
			return val.Singleton == Segment.Singleton;
		}
		return false;
	}
}
