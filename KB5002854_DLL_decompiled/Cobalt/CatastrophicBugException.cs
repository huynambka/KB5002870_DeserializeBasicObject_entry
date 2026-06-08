using System;
using System.Diagnostics.CodeAnalysis;

namespace Cobalt;

[ExcludeFromCodeCoverage]
[Serializable]
public class CatastrophicBugException : Exception
{
	public CatastrophicBugException()
	{
	}

	public CatastrophicBugException(string message)
		: base(message)
	{
	}
}
