using System;
using System.Globalization;
using Microsoft.Office.Server.Internal.Resources;

namespace Microsoft.Office.Server.Administration;

internal sealed class StateServiceLocalizedException : Exception
{
	private static string LocalizeAndFormat(string resourceId, params object[] args)
	{
		string format = StringResourceManager.GetString(resourceId);
		return string.Format(CultureInfo.CurrentUICulture, format, args);
	}

	internal StateServiceLocalizedException(string resourceId, params object[] args)
		: base(LocalizeAndFormat(resourceId, args))
	{
	}

	internal StateServiceLocalizedException()
		: this("StateServiceRuntimeExceptionText")
	{
	}
}
