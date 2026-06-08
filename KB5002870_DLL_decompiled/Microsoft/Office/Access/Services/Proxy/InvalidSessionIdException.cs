using System;

namespace Microsoft.Office.Access.Services.Proxy;

[Serializable]
internal sealed class InvalidSessionIdException : Exception
{
	internal InvalidSessionIdException(string message)
		: base(message)
	{
	}
}
