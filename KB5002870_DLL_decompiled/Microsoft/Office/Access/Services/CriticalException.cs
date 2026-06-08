using System;

namespace Microsoft.Office.Access.Services;

[Serializable]
internal class CriticalException : Exception
{
	internal CriticalException(string message, Exception inner)
		: base(message, inner)
	{
	}

	internal CriticalException(string message)
		: this(message, null)
	{
	}

	internal CriticalException()
		: this(null, null)
	{
	}

	internal CriticalException(Exception inner)
		: this(null, inner)
	{
	}
}
