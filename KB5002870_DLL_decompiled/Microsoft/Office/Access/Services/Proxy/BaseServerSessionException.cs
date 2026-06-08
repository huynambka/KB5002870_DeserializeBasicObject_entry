using System;

namespace Microsoft.Office.Access.Services.Proxy;

[Serializable]
internal abstract class BaseServerSessionException : Exception
{
	internal BaseServerSessionException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
