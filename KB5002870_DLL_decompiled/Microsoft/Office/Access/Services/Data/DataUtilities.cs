using System;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Data;

internal sealed class DataUtilities
{
	internal static string FormatDateTime(DateTime value, string formatString, DateTimeFormatInfo dateTimeInfo)
	{
		switch (formatString)
		{
		case "general date":
			return value.ToString("G", dateTimeInfo);
		case "long date":
			return value.ToString("D", dateTimeInfo);
		case "medium date":
		case "short date":
			return value.ToString("d", dateTimeInfo);
		case "long time":
			return value.ToString("T", dateTimeInfo);
		case "medium time":
		case "short time":
			return value.ToString("t", dateTimeInfo);
		default:
			ULS.SendTraceTag(1718825844u, ULSCat.msoulscat_ACCSRV_UI, ULSTraceLevel.Unexpected, "DataUtilities.FormatDateTime: Unknown format string: {0}", formatString);
			return value.ToString("G", dateTimeInfo);
		}
	}
}
