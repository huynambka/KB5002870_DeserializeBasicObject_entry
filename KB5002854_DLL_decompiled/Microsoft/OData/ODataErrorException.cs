using System;
using System.Diagnostics;

namespace Microsoft.OData;

[DebuggerDisplay("{Message}")]
public sealed class ODataErrorException : ODataException
{
	private struct ODataErrorExceptionSafeSerializationState
	{
		public ODataError ODataError { get; set; }
	}

	private ODataErrorExceptionSafeSerializationState state;

	public ODataError Error => state.ODataError;

	public ODataErrorException()
		: this(Strings.ODataErrorException_GeneralError)
	{
	}

	public ODataErrorException(string message)
		: this(message, (Exception)null)
	{
	}

	public ODataErrorException(string message, Exception innerException)
		: this(message, innerException, new ODataError())
	{
	}

	public ODataErrorException(ODataError error)
		: this(Strings.ODataErrorException_GeneralError, null, error)
	{
	}

	public ODataErrorException(string message, ODataError error)
		: this(message, null, error)
	{
	}

	public ODataErrorException(string message, Exception innerException, ODataError error)
		: base(message, innerException)
	{
		state.ODataError = error;
	}
}
