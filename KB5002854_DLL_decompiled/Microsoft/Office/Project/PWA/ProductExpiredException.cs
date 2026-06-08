using System;

namespace Microsoft.Office.Project.PWA;

internal sealed class ProductExpiredException : Exception
{
	internal ProductExpiredException(string message)
		: base(message)
	{
	}
}
