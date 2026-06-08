using System;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Server.Library;

internal static class GeneralExceptionHandler
{
	public static void SendExceptionTag(uint tagID, ULSCatBase categoryID, Exception ex, string output = null, params object[] data)
	{
		output = string.Format(CultureInfo.InvariantCulture, "{0} {1}", new object[2]
		{
			GetExceptionLogMessageHashCodePrefix(ex),
			output ?? string.Empty
		});
		ULS.SendExceptionTag(tagID, categoryID, ex, output, data);
	}

	public static void SendTraceTag(uint tagID, ULSCatBase categoryID, ULSTraceLevel traceLevel, Exception ex, string output = null, params object[] data)
	{
		output = string.Format(CultureInfo.InvariantCulture, "{0} {1}", new object[2]
		{
			GetExceptionLoggingMessage(ex, output, data),
			output ?? string.Empty
		});
		ULS.SendTraceTag(tagID, categoryID, traceLevel, output, data);
	}

	public static string GetExceptionLoggingMessage(Exception ex, string format = null, params object[] args)
	{
		string text = string.Empty;
		if (ex.InnerException is COMException ex2)
		{
			text = string.Format(CultureInfo.InvariantCulture, " The exception was a COM exception. The error code was {0}", new object[1] { ex2.ErrorCode.ToString("X8") });
		}
		string text2 = string.Format(CultureInfo.InvariantCulture, "Exception details follow.{0} Type: '{1}', message: '{2}'  and stack trace: {3}", text, ex.GetType(), ex.Message, ex.StackTrace);
		string text3 = ((format != null) ? string.Format(CultureInfo.InvariantCulture, format, args) : string.Empty);
		return string.Format(CultureInfo.InvariantCulture, "{0} {1} {2}", new object[3]
		{
			GetExceptionLogMessageHashCodePrefix(ex),
			text3,
			text2
		});
	}

	private static string GetExceptionLogMessageHashCodePrefix(Exception ex)
	{
		return $"[bucketHash:{GetBucketHashRecurse(ex):X8}]";
	}

	private static int GetBucketHashRecurse(Exception ex)
	{
		if (ex == null)
		{
			return 0;
		}
		if (ex is AggregateException ex2)
		{
			return ex2.InnerExceptions.Aggregate(0, (int accum, Exception innerEx) => accum ^ GetBucketHashRecurse(innerEx), (int accum) => accum);
		}
		while (ex.InnerException != null)
		{
			ex = ex.InnerException;
		}
		return GetBucketHash(ex);
	}

	private static int GetBucketHash(Exception ex)
	{
		int num = ex.GetType().GetHashCode();
		if (ex.TargetSite != null)
		{
			num ^= ex.TargetSite.DeclaringType.Module.Name.GetHashCode() ^ ex.TargetSite.DeclaringType.FullName.GetHashCode() ^ ex.TargetSite.Name.GetHashCode();
		}
		return num;
	}
}
