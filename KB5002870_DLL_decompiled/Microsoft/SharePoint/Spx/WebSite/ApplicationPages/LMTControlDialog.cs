using System;
using System.Text;
using Microsoft.Security.Application;
using Microsoft.SharePoint.Spx.WebSite.Controls;
using Microsoft.SharePoint.Spx.WebsiteCore;

namespace Microsoft.SharePoint.Spx.WebSite.ApplicationPages;

public class LMTControlDialog : WebHostingDialogBase
{
	protected static string GetFormats(string cultureName)
	{
		if (cultureName == null)
		{
			throw new ArgumentNullException("cultureName");
		}
		StringBuilder stringBuilder = new StringBuilder();
		if (cultureName.Equals("es-ES", StringComparison.OrdinalIgnoreCase))
		{
			cultureName = "es-MX";
		}
		AppendTimeFormats(stringBuilder, cultureName);
		stringBuilder.AppendLine();
		AppendDateFormats(stringBuilder, cultureName);
		return stringBuilder.ToString();
	}

	protected static void AppendTimeFormats(StringBuilder buf, string cultureName)
	{
		if (buf == null)
		{
			throw new ArgumentNullException("buf");
		}
		if (cultureName == null)
		{
			throw new ArgumentNullException("cultureName");
		}
		DateTime dt = new DateTime(2007, 4, 21, 18, 7, 0);
		buf.AppendLine("var aszTimeFormats =");
		buf.AppendLine("[");
		if (cultureName.Equals("ja-JP", StringComparison.OrdinalIgnoreCase))
		{
			AppendFormat(buf, dt, string.Empty, cultureName, null);
			buf.Append(",");
			AppendFormat(buf, dt, "tt hh:mm:ss", cultureName, null);
			buf.Append(",");
			AppendFormat(buf, dt, "tt hh:mm", cultureName, null);
			buf.Append(",");
			AppendFormat(buf, dt, "HH:mm:ss", cultureName, null);
			buf.Append(",");
			AppendFormat(buf, dt, "HH:mm", cultureName, null);
			buf.Append(",");
			AppendFormat(buf, dt, "tt hh:mm:ss TZ", cultureName, null);
			buf.Append(",");
			AppendFormat(buf, dt, "tt hh:mm TZ", cultureName, null);
			buf.Append(",");
			AppendFormat(buf, dt, "HH:mm:ss TZ", cultureName, null);
			buf.Append(",");
			AppendFormat(buf, dt, "HH:mm TZ", cultureName, null);
			buf.AppendLine();
		}
		else if (cultureName.Equals("fr-FR", StringComparison.OrdinalIgnoreCase) || cultureName.Equals("de-DE", StringComparison.OrdinalIgnoreCase))
		{
			AppendFormat(buf, dt, string.Empty, cultureName, null);
			buf.Append(",");
			AppendFormat(buf, dt, "HH:mm:ss", cultureName, null);
			buf.Append(",");
			AppendFormat(buf, dt, "HH:mm", cultureName, null);
			buf.Append(",");
			AppendFormat(buf, dt, "HH:mm:ss TZ", cultureName, null);
			buf.Append(",");
			AppendFormat(buf, dt, "HH:mm TZ", cultureName, null);
			buf.AppendLine();
		}
		else
		{
			AppendFormat(buf, dt, string.Empty, cultureName, null);
			buf.Append(",");
			AppendFormat(buf, dt, "hh:mm:ss tt", cultureName, null);
			buf.Append(",");
			AppendFormat(buf, dt, "hh:mm tt", cultureName, null);
			buf.Append(",");
			AppendFormat(buf, dt, "HH:mm:ss", cultureName, null);
			buf.Append(",");
			AppendFormat(buf, dt, "HH:mm", cultureName, null);
			buf.Append(",");
			AppendFormat(buf, dt, "hh:mm:ss tt TZ", cultureName, null);
			buf.Append(",");
			AppendFormat(buf, dt, "hh:mm tt TZ", cultureName, null);
			buf.Append(",");
			AppendFormat(buf, dt, "HH:mm:ss TZ", cultureName, null);
			buf.Append(",");
			AppendFormat(buf, dt, "HH:mm TZ", cultureName, null);
			buf.AppendLine();
		}
		buf.AppendLine("];");
	}

	protected static void AppendDateFormats(StringBuilder buf, string cultureName)
	{
		if (buf == null)
		{
			throw new ArgumentNullException("buf");
		}
		if (cultureName == null)
		{
			throw new ArgumentNullException("cultureName");
		}
		DateTime dt = new DateTime(2007, 4, 21, 18, 7, 0);
		buf.AppendLine("var aszDateFormats =");
		buf.AppendLine("[");
		if (cultureName.Equals("ja-JP", StringComparison.OrdinalIgnoreCase))
		{
			AppendFormat(buf, dt, string.Empty, cultureName, null);
			buf.Append(",");
			AppendFormat(buf, dt, "yyyy'年'M'月'd'日'", cultureName, null);
			buf.Append(",");
			AppendFormat(buf, dt, "yyyy/MM/dd", cultureName, null);
			buf.Append(",");
			AppendFormat(buf, dt, "gg y'年'M'月'd'日'", cultureName, "Japanese");
			buf.AppendLine();
		}
		else
		{
			AppendFormat(buf, dt, string.Empty, cultureName, null);
			buf.Append(",");
			AppendFormat(buf, dt, "dddd, MMMM dd, yyyy", cultureName, null);
			buf.Append(",");
			AppendFormat(buf, dt, "MMMM dd, yyyy", cultureName, null);
			buf.Append(",");
			AppendFormat(buf, dt, "dd MMMM, yyyy", cultureName, null);
			buf.Append(",");
			AppendFormat(buf, dt, "dd MMM yyyy", cultureName, null);
			buf.Append(",");
			AppendFormat(buf, dt, "dd MMMM yyyy", cultureName, null);
			buf.Append(",");
			AppendFormat(buf, dt, "dd/MM/yy", cultureName, null);
			buf.Append(",");
			AppendFormat(buf, dt, "MM/dd/yy", cultureName, null);
			buf.Append(",");
			AppendFormat(buf, dt, "MM.dd.yy", cultureName, null);
			buf.Append(",");
			AppendFormat(buf, dt, "MM.dd.yyyy", cultureName, null);
			buf.Append(",");
			AppendFormat(buf, dt, "dd-MMM-yyyy", cultureName, null);
			buf.Append(",");
			AppendFormat(buf, dt, "yyyy-MM-dd", cultureName, null);
			buf.Append(",");
			AppendFormat(buf, dt, "yy-MM-dd", cultureName, null);
			buf.Append(",");
			AppendFormat(buf, dt, "dd-MM-yy", cultureName, null);
			buf.Append(",");
			AppendFormat(buf, dt, "dd-MM-yyyy", cultureName, null);
			buf.Append(",");
			AppendFormat(buf, dt, "MMMM, yyyy", cultureName, null);
			buf.Append(",");
			AppendFormat(buf, dt, "MMM-yy", cultureName, null);
			buf.Append(",");
			AppendFormat(buf, dt, "dddd MMMM dd,yyyy", cultureName, null);
			buf.Append(",");
			AppendFormat(buf, dt, "dddd, dd MMMM yyyy", cultureName, null);
			buf.Append(",");
			AppendFormat(buf, dt, "dddd, dd. MMMM yyyy", cultureName, null);
			buf.AppendLine();
		}
		buf.AppendLine("];");
	}

	protected static void AppendFormat(StringBuilder buf, DateTime dt, string format, string cultureName, string calendarName)
	{
		if (buf == null)
		{
			throw new ArgumentNullException("buf");
		}
		buf.Append("['");
		if (format != null)
		{
			buf.Append(AntiXss.JavaScriptEncode(format, false));
		}
		buf.Append("','");
		if (format == null || format.Length == 0)
		{
			buf.Append(AntiXss.JavaScriptEncode(Loc.Get("L_TimeFormat0Eg_Text"), false));
		}
		else
		{
			buf.Append(AntiXss.JavaScriptEncode(LMTControl.FormatDate(dt, format, cultureName, calendarName), false));
		}
		buf.Append("','");
		if (calendarName != null)
		{
			buf.Append(AntiXss.JavaScriptEncode(calendarName, false));
		}
		buf.Append("']");
	}
}
