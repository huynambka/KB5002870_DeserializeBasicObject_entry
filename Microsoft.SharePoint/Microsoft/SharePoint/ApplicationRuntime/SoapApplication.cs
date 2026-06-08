using System;
using System.IO;
using System.Web;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000FDA RID: 4058
	internal class SoapApplication
	{
		// Token: 0x0600A4CA RID: 42186 RVA: 0x0043159C File Offset: 0x0042F79C
		internal void Application_Error(HttpApplication app)
		{
			bool flag = true;
			if ((app.Context != null && app.Context.Request != null && SPUtility.IsSearchRequest(app.Context.Request)) || SPUtility.IsAuthenticatedWopiRequest())
			{
				flag = false;
			}
			SoapApplication.HandleError(app, flag);
		}

		// Token: 0x0600A4CB RID: 42187 RVA: 0x004315E4 File Offset: 0x0042F7E4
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
					string url = contextWeb.Url;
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
					if (SPKillSwitch.IsActivated(SoapApplication.PreventWritingErrorWhenFromVroomKillSwitch, "02/08/2018", "PreventWritingErrorWhenFromVroomKillSwitch") || !VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenSupportOAuthErrorForPartners) || !FileServiceHelper.IsCurrentRequestVroomCall(app.Context))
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

		// Token: 0x04005F1F RID: 24351
		private static readonly Guid PreventWritingErrorWhenFromVroomKillSwitch = new Guid("A41F05EE-C397-42FF-942A-13F5FCC15FEA");
	}
}
