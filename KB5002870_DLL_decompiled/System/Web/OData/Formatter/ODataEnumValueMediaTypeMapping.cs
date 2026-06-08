using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Formatter;

public class ODataEnumValueMediaTypeMapping : ODataRawValueMediaTypeMapping
{
	public ODataEnumValueMediaTypeMapping()
		: base("text/plain")
	{
	}

	protected override bool IsMatch(PropertySegment propertySegment)
	{
		if (propertySegment != null)
		{
			return EdmTypeSemantics.IsEnum(((IEdmProperty)propertySegment.Property).Type);
		}
		return false;
	}
}
