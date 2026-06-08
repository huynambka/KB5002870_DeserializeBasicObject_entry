using System;

namespace Microsoft.Vroom.Helpers;

public class ErrorCode
{
	private readonly string errorCode;

	public ErrorCode(string errorCode)
	{
		this.errorCode = errorCode;
	}

	public ErrorCode(Exception exception)
	{
		errorCode = ((exception == null) ? "DefaultErrorCode" : exception.GetType().Name);
	}

	public override string ToString()
	{
		return errorCode;
	}
}
