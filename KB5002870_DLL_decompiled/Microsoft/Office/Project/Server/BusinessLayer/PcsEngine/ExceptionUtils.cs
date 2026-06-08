using System;
using System.Threading;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

internal class ExceptionUtils
{
	public static bool IsFatalException(Exception exception)
	{
		if (!(exception is OutOfMemoryException) && !(exception is StackOverflowException) && !(exception is AccessViolationException) && !(exception is AppDomainUnloadedException))
		{
			return exception is ThreadAbortException;
		}
		return true;
	}
}
