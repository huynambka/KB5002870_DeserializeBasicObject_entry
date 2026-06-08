using System;
using System.Diagnostics;

namespace Microsoft.OData;

[DebuggerDisplay("{Message}")]
public sealed class ODataInnerError
{
	public string Message { get; set; }

	public string TypeName { get; set; }

	public string StackTrace { get; set; }

	public ODataInnerError InnerError { get; set; }

	public ODataInnerError()
	{
	}

	public ODataInnerError(Exception exception)
	{
		ExceptionUtils.CheckArgumentNotNull(exception, "exception");
		Message = exception.Message ?? string.Empty;
		TypeName = ((object)exception).GetType().FullName;
		StackTrace = exception.StackTrace;
		if (exception.InnerException != null)
		{
			InnerError = new ODataInnerError(exception.InnerException);
		}
	}
}
