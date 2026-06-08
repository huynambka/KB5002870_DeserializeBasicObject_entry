using System;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.Infrastructure;

internal class ErrorUtils
{
	private const int SqlError_TimeOut = -2;

	public static string ErrorPageUrl => ResourceFilePath.SharedOrStsGlobalAdminPageUrl("error.aspx");

	public static string ErrorMessageUrlParameterName => "ErrorText";

	[Obsolete("WSS no longer supports redirecting (http get) to error.aspx page.  Use SPUtility.TransferToErrorPage instead.")]
	public static string GetUrlToStandardErrorPage(string strErrorMessage)
	{
		return string.Empty;
	}

	public static void RedirectToStandardErrorPage(string stringErrorMessage)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		if (stringErrorMessage == null)
		{
			throw new ArgumentNullException(StringResourceManager.GetString((LocStringId)7065), "stringErrorMessage");
		}
		if (stringErrorMessage.Length <= 0)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)7064), "stringErrorMessage");
		}
		if (HttpContext.Current == null)
		{
			throw new InvalidOperationException("This method cannot be called in a context where HttpContext.Current is null.");
		}
		if (HttpContext.Current.Response == null)
		{
			throw new InvalidOperationException("This method cannot be called in a context where HttpContext.Current.Response is null.");
		}
		HttpCapabilitiesBase browser = HttpContext.Current.Request.Browser;
		if (browser != null && browser.IsMobileDevice)
		{
			throw new SPException(stringErrorMessage);
		}
		SPUtility.TransferToErrorPage(stringErrorMessage);
	}

	public static void RedirectToStandardErrorPage(LocStringId lsidErrorText)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		RedirectToStandardErrorPage(StringResourceManager.GetString(lsidErrorText));
	}

	public static string ReportUnhandledPageLevelException(Exception exCaught, string strClassAndMethodName)
	{
		bool flag = false;
		for (Exception ex = exCaught; ex != null; ex = ex.InnerException)
		{
			if (ex is ThreadAbortException && ex.StackTrace != null && (ex.StackTrace.IndexOf("System.Web.HttpResponse.Redirect") >= 0 || ex.StackTrace.IndexOf("StopProcessingRequestIfNotNeeded") > 0))
			{
				throw exCaught;
			}
			if (ex is ViewStateException)
			{
				throw exCaught;
			}
			if (!flag && HttpContext.Current != null && HttpContext.Current.Request != null)
			{
				HttpRequest request = HttpContext.Current.Request;
				if (request.Path != null)
				{
					ULS.SendTraceTag(930114869u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.High, "Url Path: \"" + request.Path + "\"");
				}
			}
			flag = true;
			if (ex is SqlException)
			{
				SqlException ex2 = ex as SqlException;
				try
				{
					ULS.SendTraceTag(930114870u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.High, "********** SQL exception happens - Start dump **********");
					ULS.SendTraceTag(930114871u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.High, "SqlException Info, Source: " + ex2.Source + "\nNumber: " + ex2.Number.ToString(NumberFormatInfo.InvariantInfo) + "\nState: " + ex2.State.ToString(CultureInfo.InvariantCulture) + "\nClass: " + ex2.Class.ToString(CultureInfo.InvariantCulture) + "\nServer: " + ex2.Server + "\nMessage: " + ex2.Message + "\nProcedure: " + ex2.Procedure + "\nLine: " + ex2.LineNumber.ToString(NumberFormatInfo.InvariantInfo));
					ULS.SendTraceTag(930114872u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.High, "********** SQL exception happens - End dump **********");
				}
				catch
				{
				}
				if (-2 == ex2.Number)
				{
					ULS.SendExceptionTag(930114873u, ULSCat.msoulscat_SPS_Runtime, ex);
					RedirectToStandardErrorPage((LocStringId)5907);
				}
			}
			if (ex is SharedServicesPortalNotFoundException)
			{
				RedirectToStandardErrorPage((LocStringId)8377);
			}
		}
		string empty = string.Empty;
		empty = ((strClassAndMethodName == null) ? "Unhandled exception caught in an unknown method of a page base class." : ("Unhandled exception caught during execution of " + strClassAndMethodName + "."));
		if (exCaught != null)
		{
			empty = empty + " Exception information: " + GetCompleteExceptionDescription(exCaught);
		}
		if (exCaught != null)
		{
			ULS.SendExceptionTag(930114913u, ULSCat.msoulscat_SPS_Runtime, exCaught, empty);
		}
		return empty;
	}

	public static string GetCompleteExceptionDescription(Exception ex)
	{
		StringBuilder stringBuilder = new StringBuilder(2048);
		for (Exception ex2 = ex; ex2 != null; ex2 = ex2.InnerException)
		{
			if (stringBuilder.Length <= 0)
			{
				stringBuilder.Append("Exception information: ");
			}
			else
			{
				stringBuilder.Append(";  Inner exception: ");
			}
			stringBuilder.Append(ex2.ToString());
		}
		return stringBuilder.ToString();
	}

	public static Exception GetSourceException(Exception ex)
	{
		Exception ex2 = ex;
		while (ex2.InnerException != null)
		{
			ex2 = ex2.InnerException;
		}
		return ex2;
	}
}
