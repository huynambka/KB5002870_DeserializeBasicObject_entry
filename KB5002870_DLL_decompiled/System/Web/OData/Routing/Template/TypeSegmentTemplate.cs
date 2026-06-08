using System.Collections.Generic;
using System.Web.Http;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Routing.Template;

public class TypeSegmentTemplate : ODataPathSegmentTemplate
{
	public TypeSegment Segment { get; private set; }

	public TypeSegmentTemplate(TypeSegment segment)
	{
		if (segment == null)
		{
			throw Error.ArgumentNull("segment");
		}
		Segment = segment;
	}

	public override bool TryMatch(ODataPathSegment pathSegment, IDictionary<string, object> values)
	{
		TypeSegment val = (TypeSegment)(object)((pathSegment is TypeSegment) ? pathSegment : null);
		if (val != null)
		{
			return ExtensionMethods.FullTypeName(((ODataPathSegment)val).EdmType) == ExtensionMethods.FullTypeName(((ODataPathSegment)Segment).EdmType);
		}
		return false;
	}
}
