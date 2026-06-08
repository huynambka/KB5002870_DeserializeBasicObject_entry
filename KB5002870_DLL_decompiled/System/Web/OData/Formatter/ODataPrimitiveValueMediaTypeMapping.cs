using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Formatter;

public class ODataPrimitiveValueMediaTypeMapping : ODataRawValueMediaTypeMapping
{
	public ODataPrimitiveValueMediaTypeMapping()
		: base("text/plain")
	{
	}

	protected override bool IsMatch(PropertySegment propertySegment)
	{
		if (propertySegment != null && EdmTypeSemantics.IsPrimitive(((IEdmProperty)propertySegment.Property).Type))
		{
			return !EdmTypeSemantics.IsBinary(((IEdmProperty)propertySegment.Property).Type);
		}
		return false;
	}
}
