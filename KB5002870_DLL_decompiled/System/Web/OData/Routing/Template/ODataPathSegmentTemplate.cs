using System.Collections.Generic;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Routing.Template;

public abstract class ODataPathSegmentTemplate
{
	public virtual bool TryMatch(ODataPathSegment pathSegment, IDictionary<string, object> values)
	{
		return false;
	}
}
public class ODataPathSegmentTemplate<T> : ODataPathSegmentTemplate where T : ODataPathSegment
{
	public override bool TryMatch(ODataPathSegment pathSegment, IDictionary<string, object> values)
	{
		return pathSegment is T;
	}
}
