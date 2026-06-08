using System;

namespace Microsoft.Office.Server;

internal sealed class ProductExpiredException : Exception
{
	internal ProductExpiredException(string message)
		: base(message)
	{
	}
}
