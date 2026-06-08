using System;
using System.Diagnostics;
using System.Globalization;
using System.Threading;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Server.Library;

internal static class ThrowHelper
{
	[DebuggerStepThrough]
	public static void ThrowIfDisposed(bool objectDisposed, string objectName)
	{
		string message = string.Format(CultureInfo.InvariantCulture, "{0} was disposed", new object[1] { objectName });
		ThrowIfDisposed(objectDisposed, objectName, message);
	}

	[DebuggerStepThrough]
	public static void ThrowIfDisposed(bool objectDisposed, string objectName, string message)
	{
		if (objectDisposed)
		{
			string message2 = $"{message}, stack trace = {new StackTrace()}";
			ObjectDisposedException ex = new ObjectDisposedException(objectName, message2);
			ULS.SendExceptionTag(2883607u, ULSCat.msoulscat_PS_ProjectServerGeneral, ex);
			throw ex;
		}
	}

	[DebuggerStepThrough]
	public static void ThrowIfTerminating(Exception ex)
	{
		if (IsTerminating(ex))
		{
			throw ex;
		}
	}

	[DebuggerStepThrough]
	public static bool IsTerminating(Exception ex)
	{
		if (!(ex is OutOfMemoryException) && !(ex is StackOverflowException))
		{
			return ex is InsufficientExecutionStackException;
		}
		return true;
	}

	[DebuggerStepThrough]
	public static void ThrowIfOnDifferentThread(int managedThreadId, string message)
	{
		int managedThreadId2 = Thread.CurrentThread.ManagedThreadId;
		if (managedThreadId != managedThreadId2)
		{
			ULS.SendTraceTag(2883608u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.High, "accessor thread id = {0}, managed thread id = {1}, message: {2}", managedThreadId2, managedThreadId, message);
			throw new InvalidOperationException(message);
		}
	}
}
