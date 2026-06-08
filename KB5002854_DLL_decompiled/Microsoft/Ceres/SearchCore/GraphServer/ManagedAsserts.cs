using System;
using System.Runtime.InteropServices;

namespace Microsoft.Ceres.SearchCore.GraphServer;

internal static class ManagedAsserts
{
	public static void Verify<TException>([MarshalAs(UnmanagedType.U1)] bool condition, string message) where TException : Exception
	{
		if (!condition)
		{
			throw (TException)Activator.CreateInstance(args: new object[1] { message }, type: typeof(TException));
		}
	}

	public static void Verify<TException>([MarshalAs(UnmanagedType.U1)] bool condition) where TException : Exception
	{
		if (!condition)
		{
			throw Activator.CreateInstance<TException>();
		}
	}

	public static void VerifyArgumentRange([MarshalAs(UnmanagedType.U1)] bool condition, string paramName, object actualValue, string message)
	{
		if (!condition)
		{
			throw new ArgumentOutOfRangeException(paramName, actualValue, message);
		}
	}
}
