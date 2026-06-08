using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages;

public class DefaultCss : IHttpHandler, IRequestResources
{
	private const string ThemeImageResourceFileName = "/images/spcommon.png";

	private const string ThemeImageResourceName = "spcommon";

	private static readonly Guid s_logClientThemedRequestsKillSwitch = new Guid("545CD835-821D-4848-AB5B-B92E66173136");

	public bool IsReusable => false;

	public RequestResources RequestResources => (RequestResources)34;

	public Guid RequestViewGuid => Guid.Empty;

	public void ProcessRequest(HttpContext context)
	{
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Expected O, but got Unknown
		HttpResponse response = context.Response;
		HttpRequest request = context.Request;
		SPWeb web = SPContext.Current.Web;
		string value = SPRequestParameterUtility.GetValue<string>(request, "lcid");
		int result = 0;
		if (value != null)
		{
			if (int.TryParse(value, out result))
			{
				ULS.SendTraceTag(1967234u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "defaultcss.ashx: Setting lcid value: {1} in the thread context from the query string in site {0} but this is not a valid integer.", new object[2]
				{
					web.ID.ToString(),
					result
				});
				Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo(result);
			}
			else
			{
				ULS.SendTraceTag(1967235u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "defaultcss.ashx: Got lcid value: {1} from the query string in site {0} but this is not a valid integer.", new object[2]
				{
					web.ID.ToString(),
					value
				});
			}
		}
		string value2 = SPRequestParameterUtility.GetValue<string>(request, "resource");
		bool getResource = !string.IsNullOrEmpty(value2) && value2.Equals("spcommon", StringComparison.OrdinalIgnoreCase);
		bool clientThemed = SPRequestParameterUtility.HasParameter(request, "ClientThemed");
		ULS.SendTraceTag(2650268u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "defaultcss.ashx: resource specified {0}", new object[1] { (value2 == null) ? "null" : value2 });
		if (!SPKillSwitch.IsActivated(s_logClientThemedRequestsKillSwitch, "6/26/2017", "LogClientThemedRequestsForDefaultCssKillSwitch"))
		{
			if (clientThemed)
			{
				SPReliabilityMonitorBase.WriteStartTag(TaggingUtilities.ReserveTag(24152161u), "DefaultCss.ashx requested with client theming opt-in parameter", (string)null, default(Guid), (SPLogType)1, (Dictionary<string, object>)null, (string)null);
			}
			else
			{
				SPReliabilityMonitorBase.WriteStartTag(TaggingUtilities.ReserveTag(24152162u), "DefaultCss.ashx requested without client theming opt-in parameter", (string)null, default(Guid), (SPLogType)1, (Dictionary<string, object>)null, (string)null);
			}
		}
		string fileUrl = null;
		bool catchAccessDeniedException = SPSecurity.CatchAccessDeniedException;
		SPSecurity.CatchAccessDeniedException = false;
		try
		{
			fileUrl = GetResourceUrl(web, getResource, clientThemed);
		}
		catch (Exception ex)
		{
			Exception e = ex;
			if (SPUtility.FIsFatalException(e))
			{
				throw;
			}
			SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
			{
				//IL_0015: Unknown result type (might be due to invalid IL or missing references)
				//IL_001b: Expected O, but got Unknown
				SPSite val = new SPSite(web.Site.ID);
				try
				{
					SPWeb val2 = null;
					try
					{
						ULS.SendTraceTag(2650269u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "defaultcss.ashx: using elevated codepath to get css file or other resource because the non-elevated code path failed to get it. {0}", new object[1] { e.ToString() });
						val2 = val.OpenWeb(web.ID);
						fileUrl = GetResourceUrl(val2, getResource, clientThemed);
					}
					finally
					{
						if (val2 != null)
						{
							val2.Close();
						}
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			});
		}
		finally
		{
			SPSecurity.CatchAccessDeniedException = catchAccessDeniedException;
		}
		if (!string.IsNullOrEmpty(fileUrl))
		{
			ULS.SendTraceTag(2650270u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "defaultcss.ashx: creating final redirect url and send 301.");
			string value3 = web.Site.MakeFullUrl(fileUrl);
			response.Clear();
			response.AddHeader("Location", value3);
			response.Cache.SetExpires(DateTime.Now.AddYears(1));
			response.AddHeader("Cache-Control", "max-age=31536000");
			response.StatusCode = 301;
			response.StatusDescription = "Moved Permanently";
			response.End();
		}
		else
		{
			ULS.SendTraceTag(2650271u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "defaultcss.ashx: fileUrl was null or empty.  Something went wrong.");
			SPUtility.SetBrowserCacheHeaders(context);
			response.Write("");
			response.Flush();
		}
	}

	private string GetResourceUrl(SPWeb web, bool getResource, bool clientThemed)
	{
		string text = null;
		if (web.IsAppWeb)
		{
			ULS.SendTraceTag(2650272u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "defaultcss.ashx: setting web to web.ParentWeb since the themed resources are stored in the parent web.");
			web = web.ParentWeb;
		}
		if (getResource)
		{
			ULS.SendTraceTag(2650273u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "defaultcss.ashx: attempting to get resource url.");
			return GetResourceUrlFromWeb(web, clientThemed);
		}
		ULS.SendTraceTag(2486688u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "defaultcss.ashx: attempting to get web.MasterCssUrl");
		return web.GetMasterCssUrl(clientThemed);
	}

	private string GetResourceUrlFromWeb(SPWeb web, bool clientThemed)
	{
		string text = "/" + SPUtility.GetLayoutsFolder(web) + "/images/spcommon.png";
		if (!clientThemed && ThemingUtils.UseClientSideTheming(web))
		{
			return SPUtility.GetThemedImageUrlForGenericClient(text, "spcommon");
		}
		return SPUtility.GetThemedImageUrl(text, "spcommon");
	}
}
