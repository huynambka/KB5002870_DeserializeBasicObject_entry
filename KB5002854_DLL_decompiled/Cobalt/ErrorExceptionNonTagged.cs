using System;
using System.Runtime.CompilerServices;

namespace Cobalt;

[Serializable]
public class ErrorExceptionNonTagged : ErrorException
{
	public ErrorExceptionNonTagged(Error error, [CallerMemberName] string memberName = "", [CallerFilePath] string sourceFilePath = "", [CallerLineNumber] int sourceLineNumber = 0)
		: base(error)
	{
	}

	public ErrorExceptionNonTagged(Error error, Exception innerException, [CallerMemberName] string memberName = "", [CallerFilePath] string sourceFilePath = "", [CallerLineNumber] int sourceLineNumber = 0)
		: base(error, innerException)
	{
	}

	public ErrorExceptionNonTagged(ErrorValue errorValue, [CallerMemberName] string memberName = "", [CallerFilePath] string sourceFilePath = "", [CallerLineNumber] int sourceLineNumber = 0)
		: base(errorValue)
	{
	}

	public ErrorExceptionNonTagged(ErrorValue errorValue, string message, [CallerMemberName] string memberName = "", [CallerFilePath] string sourceFilePath = "", [CallerLineNumber] int sourceLineNumber = 0)
		: base(errorValue, message)
	{
	}
}
