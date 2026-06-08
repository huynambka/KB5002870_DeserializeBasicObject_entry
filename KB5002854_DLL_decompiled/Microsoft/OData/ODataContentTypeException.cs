using System;
using System.Diagnostics;

namespace Microsoft.OData;

[DebuggerDisplay("{Message}")]
public class ODataContentTypeException : ODataException
{
	public ODataContentTypeException()
		: this(Strings.ODataException_GeneralError)
	{
	}

	public ODataContentTypeException(string message)
		: this(message, null)
	{
	}

	public ODataContentTypeException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
