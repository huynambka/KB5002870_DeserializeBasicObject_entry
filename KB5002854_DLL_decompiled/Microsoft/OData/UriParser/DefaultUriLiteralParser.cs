using System.Collections.Generic;
using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

internal sealed class DefaultUriLiteralParser : IUriLiteralParser
{
	private List<IUriLiteralParser> uriTypeParsers;

	private static DefaultUriLiteralParser singleInstance = new DefaultUriLiteralParser();

	internal static DefaultUriLiteralParser Instance => singleInstance;

	private DefaultUriLiteralParser()
	{
		uriTypeParsers = new List<IUriLiteralParser>
		{
			CustomUriLiteralParsers.Instance,
			UriPrimitiveTypeParser.Instance
		};
	}

	public object ParseUriStringToType(string text, IEdmTypeReference targetType, out UriLiteralParsingException parsingException)
	{
		parsingException = null;
		foreach (IUriLiteralParser uriTypeParser in uriTypeParsers)
		{
			object obj = uriTypeParser.ParseUriStringToType(text, targetType, out parsingException);
			if (parsingException != null)
			{
				return null;
			}
			if (obj != null)
			{
				return obj;
			}
		}
		return null;
	}
}
