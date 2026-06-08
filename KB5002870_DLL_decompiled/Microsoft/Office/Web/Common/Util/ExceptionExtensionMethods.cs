using System;

namespace Microsoft.Office.Web.Common.Util;

public static class ExceptionExtensionMethods
{
	public static bool IsFatal(this Exception e)
	{
		return ExceptionUtils.IsFatalException(e);
	}

	public static bool IsProcessCritical(this Exception e)
	{
		return ExceptionUtils.IsProcessCritical(e);
	}
}
