using System;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.SystemHealth;

internal abstract class ErrorCodeHandler
{
	private static Lazy<ErrorCodeHandler> _firstHandler = new Lazy<ErrorCodeHandler>(CreateInstance);

	private ErrorCodeHandler _nextHandler;

	private static ErrorCodeHandler Instance => _firstHandler.Value;

	public static int? ExtractErrorCode(Exception exception)
	{
		if (exception == null)
		{
			return null;
		}
		int? result = Instance.Handle(exception);
		if (!result.HasValue && exception.HResult != 0)
		{
			result = exception.HResult;
		}
		return result;
	}

	protected abstract int? ExtractErrorCodeInternal(Exception exception);

	internal int? Handle(Exception exception)
	{
		if (exception == null)
		{
			return null;
		}
		int? result = ExtractErrorCodeInternal(exception);
		if (!result.HasValue && _nextHandler != null)
		{
			result = _nextHandler.Handle(exception);
		}
		return result;
	}

	private static ErrorCodeHandler CreateInstance()
	{
		return AddHandler(AddHandler(AddHandler(null, new WebExceptionErrorHandler()), new HttpExceptionErrorHandler()), new SqlExceptionErrorHandler());
	}

	private static ErrorCodeHandler AddHandler(ErrorCodeHandler head, ErrorCodeHandler newHandler)
	{
		newHandler._nextHandler = head;
		return newHandler;
	}
}
