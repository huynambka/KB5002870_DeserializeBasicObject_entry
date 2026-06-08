using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Access.Server.Calculation.Interop;

internal class ASInteropException : Exception
{
	internal static Exception GetExceptionFromHr(int hr, string msg, [MarshalAs(UnmanagedType.U1)] bool returnDefault)
	{
		if (hr == -2147024882)
		{
			return new OutOfMemoryException();
		}
		Exception exceptionFromHr = AbortException.GetExceptionFromHr(hr, msg);
		if (exceptionFromHr != null)
		{
			return exceptionFromHr;
		}
		if (returnDefault)
		{
			return new InvalidOperationException(msg + ", Hr=" + Convert.ToString(hr, CultureInfo.InvariantCulture));
		}
		return null;
	}

	internal static Exception GetExceptionFromHr(int hr, string msg)
	{
		return GetExceptionFromHr(hr, msg, returnDefault: true);
	}

	internal static Exception GetExceptionFromHr(int hr, [MarshalAs(UnmanagedType.U1)] bool returnDefault)
	{
		return GetExceptionFromHr(hr, string.Empty, returnDefault);
	}

	internal static Exception GetExceptionFromHr(int hr)
	{
		return GetExceptionFromHr(hr, string.Empty, returnDefault: true);
	}
}
