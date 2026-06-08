using System;
using System.Runtime.InteropServices;

namespace Microsoft.Ceres.SearchCore.FastServer;

internal static class ManagedAsserts
{
	public static void Verify<TException>([MarshalAs(UnmanagedType.U1)] bool condition, string errorInfo) where TException : Exception
	{
		if (!condition)
		{
			throw (TException)Activator.CreateInstance(args: new object[1] { errorInfo }, type: typeof(TException));
		}
	}

	public static void Verify<TException>([MarshalAs(UnmanagedType.U1)] bool condition) where TException : Exception
	{
		if (!condition)
		{
			throw Activator.CreateInstance<TException>();
		}
	}

	public static void VerifyArgumentRange([MarshalAs(UnmanagedType.U1)] bool condition, string paramName, object actualValue, string errorInfo)
	{
		if (!condition)
		{
			throw new ArgumentOutOfRangeException(paramName, actualValue, errorInfo);
		}
	}
}
