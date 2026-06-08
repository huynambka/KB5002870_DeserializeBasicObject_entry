using System;
using System.Web;
using Microsoft.Office.Web.Common.EnvironmentAdapters;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common;

public class SecureMobileRenderingSettings
{
	public static bool IsSecureMobileRenderingEnabled(HttpContext context)
	{
		return IsSecureMobileRenderingEnabled(new HttpContextWrapper(context));
	}

	public static bool IsSecureMobileRenderingEnabled(HttpContextBase context)
	{
		try
		{
			if (context.Request.QueryString["wdsmr"] == "1")
			{
				return true;
			}
			if (!Config.GetValue("SecureMobileRenderingIsEnabled", defaultValue: false))
			{
				return false;
			}
			BaseDocument baseDocument = HostEnvironment.MainStorage.CreateBaseDocumentFromContext(context.ApplicationInstance.Context);
			if (baseDocument == null)
			{
				Log.TraceTag(7649421u, (LogCategory)385, Log.Level.Warning, "IsSecureMobileRenderingEnabled: BaseDocument was NULL.");
				return true;
			}
			return !ConfigSettingsUtil.ListValueContainsEntry("SecureMobileRenderingHostDenyList", baseDocument.FileSource);
		}
		catch (Exception ex)
		{
			Log.TraceTag(7649422u, (LogCategory)385, Log.Level.Warning, "IsSecureMobileRenderingEnabled: Exception thrown. [Exception: {0}]", ex.Message);
			if (ExceptionUtils.IsFatalException(ex))
			{
				throw;
			}
		}
		return true;
	}
}
