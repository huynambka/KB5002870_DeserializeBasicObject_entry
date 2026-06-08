using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPUserCodeTracing
{
	internal static Exception TraceExceptionTag(uint tag, ULSCat category, Exception exception, string extendedMessageFormat, params object[] arguments)
	{
		return TraceExceptionTag(tag, category, ULSTraceLevel.Medium, exception, extendedMessageFormat, arguments);
	}

	internal static Exception TraceExceptionTag(uint tag, ULSCat category, ULSTraceLevel level, Exception exception, string extendedMessageFormat, params object[] arguments)
	{
		string text = " - " + exception.Message;
		if (!string.IsNullOrEmpty(extendedMessageFormat))
		{
			text = text + " - " + string.Format(CultureInfo.InvariantCulture, extendedMessageFormat, arguments);
		}
		if (exception.InnerException != null)
		{
			text = text + " - Inner Exception: " + exception.InnerException.ToString();
		}
		SendTraceTag(tag, category, level, text);
		return exception;
	}

	internal static void SendTraceTag(uint tag, ULSCat category, ULSTraceLevel level, string messageFormat, params object[] arguments)
	{
		string text = (string.IsNullOrEmpty(messageFormat) ? string.Empty : ((arguments == null || arguments.Length <= 0) ? (" - " + messageFormat) : (" - " + string.Format(CultureInfo.InvariantCulture, messageFormat, arguments))));
		ULS.SendTraceTag(tag, category, level, text.ToString());
	}
}
