using System;
using System.Diagnostics.CodeAnalysis;

namespace Cobalt;

[ExcludeFromCodeCoverage]
[Serializable]
public class InvalidCodeException : CatastrophicBugException
{
	public InvalidCodeException()
	{
	}

	public InvalidCodeException(string message)
		: base(message)
	{
	}
}
