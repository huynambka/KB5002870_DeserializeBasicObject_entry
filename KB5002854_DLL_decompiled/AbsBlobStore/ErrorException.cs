using System;
using System.Text;

namespace AbsBlobStore;

[Serializable]
public class ErrorException : Exception
{
	public Error Error { get; private set; }

	public ErrorException(Error error)
	{
		Error = error;
	}

	public ErrorException(Error error, Exception innerException)
		: base(string.Empty, innerException)
	{
		Error = error;
	}

	public ErrorException(ErrorCodes errorValue)
		: this(new Error(errorValue))
	{
	}

	public ErrorException(ErrorCodes errorValue, string message)
		: this(new Error(errorValue, message))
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
		stringBuilder.Append(Error.ToString());
		stringBuilder.Append(" --- Error message: ");
		stringBuilder.Append(Error.Message);
		if (base.InnerException != null)
		{
			stringBuilder.Append(" ---> ");
			stringBuilder.Append(base.InnerException.ToString());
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
}
