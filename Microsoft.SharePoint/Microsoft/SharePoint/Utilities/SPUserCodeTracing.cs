using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001F50 RID: 8016
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class SPUserCodeTracing
	{
		// Token: 0x06013D38 RID: 81208 RVA: 0x007AF932 File Offset: 0x007ADB32
		internal static Exception TraceExceptionTag(uint tag, ULSCat category, Exception exception, string extendedMessageFormat, params object[] arguments)
		{
			return SPUserCodeTracing.TraceExceptionTag(tag, category, ULSTraceLevel.Medium, exception, extendedMessageFormat, arguments);
		}

		// Token: 0x06013D39 RID: 81209 RVA: 0x007AF944 File Offset: 0x007ADB44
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
			SPUserCodeTracing.SendTraceTag(tag, category, level, text, new object[0]);
			return exception;
		}

		// Token: 0x06013D3A RID: 81210 RVA: 0x007AF9B4 File Offset: 0x007ADBB4
		internal static void SendTraceTag(uint tag, ULSCat category, ULSTraceLevel level, string messageFormat, params object[] arguments)
		{
			string text;
			if (!string.IsNullOrEmpty(messageFormat))
			{
				if (arguments != null && arguments.Length > 0)
				{
					text = " - " + string.Format(CultureInfo.InvariantCulture, messageFormat, arguments);
				}
				else
				{
					text = " - " + messageFormat;
				}
			}
			else
			{
				text = string.Empty;
			}
			ULS.SendTraceTag(tag, category, level, text.ToString());
		}
	}
}
