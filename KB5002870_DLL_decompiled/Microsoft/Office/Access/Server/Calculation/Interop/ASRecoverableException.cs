using System;

namespace Microsoft.Office.Access.Server.Calculation.Interop;

internal class ASRecoverableException : Exception, ICloneable
{
	protected ASRecoverableException(string message, Exception inner)
		: base(message, inner)
	{
	}

	protected ASRecoverableException(string message)
		: base(message)
	{
	}

	protected ASRecoverableException()
	{
	}

	public virtual object Clone()
	{
		return new ASRecoverableException(Message, this);
	}
}
