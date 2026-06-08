using System;
using System.Diagnostics.CodeAnalysis;

namespace Cobalt;

[ExcludeFromCodeCoverage]
[Serializable]
public class ShipAssertFailedException : Exception
{
	public ShipAssertFailedException()
	{
	}

	public ShipAssertFailedException(string message)
		: base(message)
	{
	}
}
