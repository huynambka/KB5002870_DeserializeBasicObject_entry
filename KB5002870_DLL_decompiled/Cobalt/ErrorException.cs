using System;
using System.Text;

namespace Cobalt;

[Serializable]
public class ErrorException : Exception
{
	public override string Message => string.Format("Error={0}", (Error != null) ? Error.ToVerboseString() : "<null>");

	public Error Error { get; private set; }

	public ErrorException(Error error, uint tag = 0u)
	{
		error = error ?? new Error(ErrorValue.Unknown);
		Error = error;
		base.HResult = CobaltErrorHresultUtils.MapToCustomHresult(error.ErrorValue);
		if (tag != 0)
		{
			Error.EnsureTagSet(tag);
		}
		LogErrorTag();
	}

	public ErrorException(Error error, Exception innerException, uint tag = 0u)
		: base(string.Empty, innerException)
	{
		error = error ?? new Error(ErrorValue.Unknown);
		Error = error;
		base.HResult = CobaltErrorHresultUtils.MapToCustomHresult(error.ErrorValue);
		if (tag != 0)
		{
			Error.EnsureTagSet(tag);
		}
		LogErrorTag();
	}

	public ErrorException(ErrorValue errorValue, uint tag = 0u)
		: this(new Error(errorValue, tag))
	{
	}

	public ErrorException(ErrorValue errorValue, string message, uint tag = 0u)
		: this(new Error(errorValue, message, tag))
	{
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder(GetType().Name);
		if (!string.IsNullOrEmpty(Message))
		{
			stringBuilder.Append(": ");
			stringBuilder.Append(Message);
		}
		stringBuilder.Append(" --- Error: ");
		stringBuilder.Append(Error);
		stringBuilder.Append(" --- Error message: ");
		stringBuilder.Append(Error.Message);
		if (base.InnerException != null)
		{
			stringBuilder.Append(" ---> ");
			stringBuilder.Append(base.InnerException);
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("   --- End of inner exception stack trace ---");
		}
		if (StackTrace != null)
		{
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("at");
			stringBuilder.Append(StackTrace);
		}
		return stringBuilder.ToString();
	}

	private void LogErrorTag()
	{
		if (Error.ErrorValue.GetErrorInfo().HasFlag(ErrorInfo.UnexpectedFailure) || Error.ErrorValue == ErrorValue.BadKnowledge)
		{
			Log.WriteTag(Error.Tag, ComponentId.ExceptionLogging, Log.Level.Error, "ErrorException thrown:{0}", Error.ToVerboseString());
		}
	}
}
