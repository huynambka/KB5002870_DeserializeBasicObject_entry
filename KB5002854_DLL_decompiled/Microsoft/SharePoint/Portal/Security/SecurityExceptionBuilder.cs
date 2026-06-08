using System;
using System.Data;

namespace Microsoft.SharePoint.Portal.Security;

internal class SecurityExceptionBuilder
{
	internal static SecurityInternalErrorException SecurityInternalErrorException(string message, Exception inner)
	{
		return new SecurityInternalErrorException(message, inner);
	}

	internal static SecurityInternalErrorException SecurityInternalErrorException(string message)
	{
		return new SecurityInternalErrorException(message, null);
	}

	internal static ScopeMismatchException ScopeMismatchException(string message, Exception inner)
	{
		return new ScopeMismatchException(message, inner);
	}

	internal static ScopeMismatchException ScopeMismatchException(string message)
	{
		return new ScopeMismatchException(message, null);
	}

	internal static UserNotFoundException UserNotFoundException(string message, string username, Exception inner)
	{
		return new UserNotFoundException(message, username, inner);
	}

	internal static UserNotFoundException UserNotFoundException(string message, string username)
	{
		return new UserNotFoundException(message, username, null);
	}

	internal static ReadOnlyException ReadOnlyException(string message)
	{
		return new ReadOnlyException(message);
	}

	internal static ArgumentOutOfRangeException ArgumentOutOfRangeException(string message)
	{
		return new ArgumentOutOfRangeException(message);
	}

	internal static ArgumentNullException ArgumentNullException(string message)
	{
		return new ArgumentNullException(message);
	}

	internal static NullReferenceException NullReferenceException(string message)
	{
		return new NullReferenceException(message);
	}
}
