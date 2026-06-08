using System;
using System.Globalization;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.AppMonitoring.ApplicationPages;

public class AppMonitoringErrorDetails : IHttpHandler
{
	public bool IsReusable => true;

	public void ProcessRequest(HttpContext context)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			SPMonitoredScope val = new SPMonitoredScope("App Monitoring Error Details Callout Handler");
			try
			{
				string threadCulture = context.Request.QueryString["lcid"];
				AppMonPagesUtil.SetThreadCulture(threadCulture);
				DateTime utcNow = DateTime.UtcNow;
				DateTime toTime = utcNow;
				DateTime usageStartTime = AppMonPagesUtil.GetUsageStartTime(utcNow);
				int entryType = AppMonPagesUtil.ProcessQueryStringIntegerParameter(context.Request, "entryCode");
				AppUsageEventId appUsageEventId = AppMonPagesUtil.GetAppUsageEventId(entryType);
				Guid appInstanceId = AppMonPagesUtil.ProcessQueryStringGuidParameter(context.Request, "appInstanceId");
				if (SPContext.Current.Web.UserIsWebAdmin)
				{
					AppMonPagesUtil.GetAppInstance(SPContext.Current.Site.ID, SPContext.Current.Web.ID, appInstanceId);
				}
				else
				{
					ULS.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMonitoring, (ULSTraceLevel)20, "AppMonitoringErrorDetails:ProcessRequest user is not a site admin");
					SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
				}
				context.Response.BufferOutput = true;
				context.Response.ContentType = "text/html";
				context.Response.Cache.SetCacheability(HttpCacheability.NoCache);
				ULS.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMonitoring, (ULSTraceLevel)100, "AppMonitoringErrorDetails:ProcessRequest get error details table");
				string appInstanceErrorTable = AppMonPagesUtil.GetAppInstanceErrorTable(appInstanceId, toTime, usageStartTime, appUsageEventId, 100u, SPContext.Current.Site.ID, SPContext.Current.Web.ID, (PersonaType)2);
				context.Response.Output.WriteLine(appInstanceErrorTable);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMonitoring, (ULSTraceLevel)20, "AppMonitoringErrorDetails:ProcessRequest Error occured while retrieving error details.");
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppMonDetailsErrorDetailsExp", new object[0]), ex);
		}
		context.Response.End();
	}
}
