using System;
using System.Diagnostics;

namespace Microsoft.OData.UriParser;

[DebuggerDisplay("{Message}")]
public sealed class UriLiteralParsingException : ODataException
{
	public UriLiteralParsingException()
	{
	}

	public UriLiteralParsingException(string message)
		: base(message)
	{
	}

	public UriLiteralParsingException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
