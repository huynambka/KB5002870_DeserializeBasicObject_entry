using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Formatter;

public class ODataBinaryValueMediaTypeMapping : ODataRawValueMediaTypeMapping
{
	public ODataBinaryValueMediaTypeMapping()
		: base("application/octet-stream")
	{
	}

	protected override bool IsMatch(PropertySegment propertySegment)
	{
		if (propertySegment != null)
		{
			return EdmTypeSemantics.IsBinary(((IEdmProperty)propertySegment.Property).Type);
		}
		return false;
	}
}
