using System;

namespace Cobalt.Base.Diagnostics;

public class DebugAssertException : Exception
{
	public DebugAssertException(string message)
		: base(message)
	{
	}
}
