using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Microsoft.OData.UriParser;

[DebuggerDisplay("{Message}")]
public sealed class ODataUnrecognizedPathException : ODataException
{
	public IEnumerable<ODataPathSegment> ParsedSegments { get; set; }

	public string CurrentSegment { get; set; }

	public IEnumerable<string> UnparsedSegments { get; set; }

	public ODataUnrecognizedPathException()
		: this(Strings.ODataUriParserException_GeneralError, null)
	{
	}

	public ODataUnrecognizedPathException(string message)
		: this(message, null)
	{
	}

	public ODataUnrecognizedPathException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
