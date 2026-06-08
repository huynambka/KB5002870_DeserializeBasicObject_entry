using System;
using System.IO;
using System.Web;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationRuntime;

internal class SoapApplication
{
	private static readonly Guid PreventWritingErrorWhenFromVroomKillSwitch = new Guid("A41F05EE-C397-42FF-942A-13F5FCC15FEA");

	internal void Application_Error(HttpApplication app)
	{
		bool tryUseRedirect = true;
		if ((app.Context != null && app.Context.Request != null && SPUtility.IsSearchRequest(app.Context.Request)) || SPUtility.IsAuthenticatedWopiRequest())
		{
			tryUseRedirect = false;
		}
		HandleError(app, tryUseRedirect);
	}

	internal static void HandleError(HttpApplication app, bool tryUseRedirect)
	{
		Exception ex = app.Server.GetLastError();
		if (ex == null)
		{
			return;
		}
		while (ex.InnerException != null)
		{
			ex = ex.InnerException;
		}
		SPRequestModule.HandleAccessDenied(ex);
		HttpException ex2 = ex as HttpException;
		FileNotFoundException ex3 = ex as FileNotFoundException;
		DirectoryNotFoundException ex4 = ex as DirectoryNotFoundException;
		string text = string.Empty;
		try
		{
			app.Server.ClearError();
			text = ex.Message;
			if (ex3 != null || ex4 != null)
			{
				throw ex;
			}
			if (ex2 != null && ex2.GetHttpCode() == 404)
			{
				throw ex2;
			}
			if (tryUseRedirect)
			{
				SPWeb contextWeb = SPControl.GetContextWeb(app.Context);
				if (contextWeb == null)
				{
					throw new FileNotFoundException();
				}
				_ = contextWeb.Url;
				string text2 = "error.aspx";
				if (text != null)
				{
					if (text.Length > 1000)
					{
						text = text.Substring(0, 996) + " ...";
					}
					text2 = text2 + "?ErrorText=" + SPHttpUtility.UrlKeyValueEncode(text);
				}
				SPUtility.Redirect(text2, SPRedirectFlags.RelativeToLayoutsPage, app.Context);
			}
			else
			{
				if (ex3 != null || ex4 != null)
				{
					app.Response.StatusCode = 404;
				}
				else if (ex2 != null)
				{
					app.Response.StatusCode = ex2.GetHttpCode();
				}
				else
				{
					app.Response.StatusCode = 500;
				}
				if (SPKillSwitch.IsActivated(PreventWritingErrorWhenFromVroomKillSwitch, "02/08/2018", "PreventWritingErrorWhenFromVroomKillSwitch") || !VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenSupportOAuthErrorForPartners) || !FileServiceHelper.IsCurrentRequestVroomCall(app.Context))
				{
					SPHttpUtility.HtmlEncode(text, app.Response.Output);
				}
			}
		}
		catch (Exception ex5)
		{
			app.Response.Clear();
			HttpException ex6 = ex5 as HttpException;
			if (ex3 != null || ex4 != null || ex5 is FileNotFoundException || ex5 is DirectoryNotFoundException)
			{
				app.Response.StatusCode = 404;
			}
			else if (ex2 != null)
			{
				app.Response.StatusCode = ex2.GetHttpCode();
			}
			else if (ex6 != null)
			{
				app.Response.StatusCode = ex6.GetHttpCode();
			}
			else
			{
				SPHttpUtility.HtmlEncode(text, app.Response.Output);
			}
		}
		finally
		{
			app.CompleteRequest();
		}
	}
}
