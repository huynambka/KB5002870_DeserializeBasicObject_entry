using System;
using System.Diagnostics;

namespace Microsoft.OData;

[DebuggerDisplay("{Message}")]
public class ODataException : InvalidOperationException
{
	public ODataException()
		: this(Strings.ODataException_GeneralError)
	{
	}

	public ODataException(string message)
		: this(message, null)
	{
	}

	public ODataException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
