using System;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.Configuration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Utilities;

internal class ErrorUtility
{
	public static void RedirectToStandardErrorPage(string errorMessage)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(errorMessage))
		{
			throw new ArgumentNullException("errorMessage");
		}
		if (HttpContext.Current == null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString("Exception_ErrorUtility_cs0"));
		}
		HttpCapabilitiesBase browser = HttpContext.Current.Request.Browser;
		if (browser != null && browser.IsMobileDevice)
		{
			throw new SPException(errorMessage);
		}
		SPUtility.TransferToErrorPage(errorMessage);
	}

	public static string ReportUnhandledPageLevelException(Exception exceptionCaught, string classAndMethodName)
	{
		for (Exception ex = exceptionCaught; ex != null; ex = ex.InnerException)
		{
			if (ex is ThreadAbortException && ex.StackTrace != null && ex.StackTrace.IndexOf("System.Web.HttpResponse.Redirect") >= 0)
			{
				throw exceptionCaught;
			}
			if (ex is SqlException)
			{
				SqlException sqle = ex as SqlException;
				LogSqlException(sqle);
			}
		}
		string text = null;
		if (HttpContext.Current != null && HttpContext.Current.Request != null)
		{
			text = HttpContext.Current.Request.Path;
		}
		if (exceptionCaught != null)
		{
			ULS.SendExceptionTag(1701721206u, ULSCat.msoulscat_OSRV_General, exceptionCaught, "Unhandled page level exception. Path: {0}, Error: {1}, Details: {2}", text, exceptionCaught.Message, exceptionCaught.ToString());
		}
		string empty = string.Empty;
		empty = ((classAndMethodName == null) ? StringResourceManager.GetString("ErrorUtilityExceptionCaughtInUI") : string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString("ErrorUtilityExceptionCaughtInKnownClass"), new object[1] { classAndMethodName }));
		if (exceptionCaught != null)
		{
			empty += string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString("ErrorUtilityExceptionInformationText"), new object[1] { exceptionCaught.Message });
		}
		return empty;
	}

	public static string LogExceptionAndMakeShortErrorMessage(Exception exceptionCaught)
	{
		if (exceptionCaught is SqlException)
		{
			SqlException sqle = exceptionCaught as SqlException;
			LogSqlException(sqle);
		}
		else if (exceptionCaught != null)
		{
			ULS.SendTraceTag(1701721207u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.High, exceptionCaught.ToString());
		}
		return string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString("InputErrorText"), new object[1] { exceptionCaught.Message });
	}

	public static string UnknownExceptionMakeShortErrorMessage()
	{
		ULS.SendTraceTag(1701721208u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.High, "Unknown exception occurred");
		return StringResourceManager.GetString("UnknownInputErrorText");
	}

	public static void LogSqlException(SqlException sqle)
	{
		ULS.SendTraceTag(1701721209u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.High, "********** SQL exception thrown - Start dump **********");
		ULS.SendTraceTag(1701721210u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.High, "SqlException Info - Source: " + sqle.Source + "\nNumber: " + sqle.Number.ToString(CultureInfo.InvariantCulture) + "\nState: " + sqle.State.ToString(CultureInfo.InvariantCulture) + "\nClass: " + sqle.Class.ToString(CultureInfo.InvariantCulture) + "\nServer: " + sqle.Server + "\nMessage: " + sqle.Message + "\nProcedure: " + sqle.Procedure + "\nLine: " + sqle.LineNumber.ToString(CultureInfo.InvariantCulture));
		ULS.SendTraceTag(1701721392u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.High, "********** SQL exception thrown - End dump **********");
	}

	public static string GetCompleteExceptionDescription(Exception ex)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (Exception ex2 = ex; ex2 != null; ex2 = ex2.InnerException)
		{
			if (stringBuilder.Length <= 0)
			{
				stringBuilder.Append("Exception information: ");
			}
			else
			{
				stringBuilder.Append("; Inner exception: ");
			}
			stringBuilder.Append(ex2.ToString());
		}
		return stringBuilder.ToString();
	}
}
