using System;

namespace Microsoft.Office.Access.Server.Calculation.Interop;

internal class AbortException : ASRecoverableException, ICloneable
{
	internal AbortException(string message, Exception inner)
		: base(message, inner)
	{
	}

	internal AbortException(string message)
		: base(message)
	{
	}

	internal static Exception GetExceptionFromHr(int hr)
	{
		return GetExceptionFromHr(hr, string.Empty);
	}

	internal static Exception GetExceptionFromHr(int __unnamed000, string msg)
	{
		return new AbortException(msg);
	}

	public override object Clone()
	{
		return new AbortException(base.Message);
	}
}
