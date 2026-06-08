using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Threading;

namespace Microsoft.Office.Web.Common.Util;

public static class ExceptionUtils
{
	public static bool IsFatalException(Exception e)
	{
		if (!IsProcessCritical(e) && !(e is BadImageFormatException))
		{
			return e is MissingMethodException;
		}
		return true;
	}

	public static bool IsProcessCritical(Exception ex)
	{
		if (!(ex is AccessViolationException) && !(ex is AppDomainUnloadedException) && !(ex is OutOfMemoryException) && !(ex is StackOverflowException) && !(ex is SecurityException) && !(ex is SEHException))
		{
			return ex is ThreadAbortException;
		}
		return true;
	}
}
