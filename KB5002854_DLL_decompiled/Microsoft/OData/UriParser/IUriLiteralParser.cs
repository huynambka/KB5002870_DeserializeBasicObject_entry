using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

public interface IUriLiteralParser
{
	object ParseUriStringToType(string text, IEdmTypeReference targetType, out UriLiteralParsingException parsingException);
}
