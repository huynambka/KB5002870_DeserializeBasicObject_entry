using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Threading.Tasks;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.EmailDigest;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class Email : IHttpHandler
{
	private string url;

	private string requestId;

	private string docId;

	private string sourceType;

	private string linkType;

	private string clickId;

	private HttpResponse response;

	public bool IsReusable => true;

	public void ProcessRequest(HttpContext context)
	{
		HttpRequest request = context.Request;
		response = context.Response;
		url = HttpUtility.UrlDecode(SPRequestParameterUtility.TryGetValue<string>(request, "url", (SPRequestParameterSource)2));
		requestId = SPRequestParameterUtility.TryGetValue<string>(request, "id", (SPRequestParameterSource)2);
		docId = SPRequestParameterUtility.TryGetValue<string>(request, "docid", (SPRequestParameterSource)2);
		sourceType = SPRequestParameterUtility.TryGetValue<string>(request, "sourceType", (SPRequestParameterSource)2);
		linkType = SPRequestParameterUtility.TryGetValue<string>(request, "linktype", (SPRequestParameterSource)2);
		clickId = SPRequestParameterUtility.TryGetValue<string>(request, "clickid", (SPRequestParameterSource)2);
		switch (sourceType)
		{
		case "EmailDigest":
			ProcessEmailDigestRequest(context);
			break;
		case "ViralNotification":
			ProcessViralNotificationRequest();
			break;
		case "DelveEmbed":
			ProcessDelveEmbedRequest();
			break;
		default:
			ProcessRequestDefault();
			break;
		}
	}

	private void ProcessViralNotificationRequest()
	{
		if (!string.IsNullOrEmpty(url))
		{
			ULS.SendTraceTag(7702626u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Redirection of request '{0}' successful", requestId);
			SPSimpleUsageEventLog.WriteLog("PulseWeb", new Dictionary<string, object>
			{
				{ "EventType", "Usage" },
				{
					"Message",
					string.Format("ViralNotification#{{\"url\":\"{0}\", \"clickid\":\"{1}\", \"pRedirected\":\"true\" }}", "<PII this.url>", clickId)
				}
			});
			response.Redirect(url);
		}
		ULS.SendTraceTag(7702627u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Redirection of request '{0}' failed", requestId);
		SPSimpleUsageEventLog.WriteLog("PulseWeb", new Dictionary<string, object>
		{
			{ "EventType", "Usage" },
			{
				"Message",
				string.Format("ViralNotification#{{\"url\":\"{0}\", \"clickid\":\"{1}\", \"pRedirected\":\"false\" }}", "<PII this.url>", clickId)
			}
		});
	}

	private void ProcessEmailDigestRequest(HttpContext context)
	{
		ULS.SendTraceTag(6107276u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Redirect Request Id: '{0}'", requestId);
		if (!string.IsNullOrEmpty(url))
		{
			if (!string.IsNullOrEmpty(docId))
			{
				SendShownAndClickedSignals(context, url, requestId, docId);
			}
			SPUtility.Redirect(url, (SPRedirectFlags)0, HttpContext.Current);
		}
		ULS.SendTraceTag(6107278u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Redirection of request '{0}' failed", requestId);
	}

	private void ProcessDelveEmbedRequest()
	{
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Expected O, but got Unknown
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected O, but got Unknown
		if (!string.IsNullOrEmpty(url) && !string.IsNullOrEmpty(linkType))
		{
			ULS.SendTraceTag(8451231u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Redirection of request '{0}' with link type '{1}' is successful", requestId, linkType);
			EmailDigestUtils.WriteSlapiLog((SPSimpleUsageEvent)new DelveEmbedClickLog(EmailDigestUtils.GetGuidFromStringId(requestId), "<PII url>", linkType, true));
			SPUtility.Redirect(url, (SPRedirectFlags)0, HttpContext.Current);
		}
		ULS.SendTraceTag(8451232u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Redirection of request '{0}' with link type '{1}' failed", requestId, linkType);
		EmailDigestUtils.WriteSlapiLog((SPSimpleUsageEvent)new DelveEmbedClickLog(EmailDigestUtils.GetGuidFromStringId(requestId), "<PII url>", linkType, false));
	}

	private void ProcessRequestDefault()
	{
		if (!string.IsNullOrEmpty(url))
		{
			ULS.SendTraceTag(8451233u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Redirection of request '{0}' is successful", requestId);
			SPUtility.Redirect(url, (SPRedirectFlags)0, HttpContext.Current);
		}
		ULS.SendTraceTag(8451234u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Redirection of request '{0}' failed", requestId);
	}

	private static void SendShownAndClickedSignals(HttpContext context, string url, string requestId, string docId)
	{
		try
		{
			UserProfile userProfile = ProfileLoader.GetProfileLoader(SPServiceContext.Current).GetUserProfile();
			EmailDigestDelveApiConnector emailDigestDelveApiConnector = new EmailDigestDelveApiConnector(context, userProfile, url, requestId, docId);
			Task<bool> task = emailDigestDelveApiConnector.ExecuteSendShownSignalPostAsync();
			task.Wait();
			ULS.SendTraceTag(7436131u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Shown signal call was successful: '{0}'", task.IsCompleted && task.Result);
			Task<bool> task2 = emailDigestDelveApiConnector.ExecuteSendClickedSignalPostAsync();
			task2.Wait();
			ULS.SendTraceTag(7436160u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Clicked signal call was successful: '{0}'", task2.IsCompleted && task2.Result);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7436161u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "We failed to send Signals: {0}", ex.GetType());
			throw;
		}
	}
}
