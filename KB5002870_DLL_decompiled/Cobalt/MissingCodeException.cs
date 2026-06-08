using System;
using System.Diagnostics.CodeAnalysis;

namespace Cobalt;

[ExcludeFromCodeCoverage]
[Serializable]
public class MissingCodeException : CatastrophicBugException
{
	public MissingCodeException()
	{
	}

	public MissingCodeException(string message)
		: base(message)
	{
	}
}
