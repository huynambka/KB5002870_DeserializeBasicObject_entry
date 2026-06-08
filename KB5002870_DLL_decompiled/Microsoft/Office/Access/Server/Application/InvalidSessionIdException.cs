using System;

namespace Microsoft.Office.Access.Server.Application;

internal sealed class InvalidSessionIdException : Exception
{
	internal InvalidSessionIdException(string message)
		: base(message)
	{
	}
}
