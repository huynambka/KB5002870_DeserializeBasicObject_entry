using System;
using System.Net;
using System.Security.Permissions;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.EmailDigest;
using Microsoft.Office.Server.Search.EmailDigest.Common;
using Microsoft.Office.Server.Search.EmailDigest.ViralNotification;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class Unsubscribe : LayoutsPageBase
{
	protected Label UserOptOutResult;

	private HttpContext context;

	private string sourceType;

	private bool optOutToggleValue;

	private string requestId;

	private UserProfile userProfile;

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		context = HttpContext.Current;
		requestId = GetParameterValue<string>(context, "id");
		sourceType = GetParameterValue<string>(context, "sourceType");
		userProfile = ProfileLoader.GetProfileLoader(SPServiceContext.Current).GetUserProfile();
	}

	protected void Btn_Unsubscribe_Click(object sender, EventArgs e)
	{
		optOutToggleValue = true;
		if (EmailDigestUtils.IsEmailDigestOptOutForceEnabled())
		{
			if (GetParameterValue<bool>(context, "force"))
			{
				optOutToggleValue = GetParameterValue<bool>(context, "optout");
				ULS.SendTraceTag(7352778u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Unsubscribe request '{0}' with force, optout='{1}'", requestId, optOutToggleValue);
			}
			else
			{
				ULS.SendTraceTag(7352779u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Unsubscribe request '{0}'", requestId);
			}
		}
		switch (sourceType)
		{
		case "EmailDigest":
			ProcessEmailDigestUnsubscribeRequest();
			break;
		case "ViralNotification":
			ProcessViralNotificationUnsubscribeRequest();
			break;
		default:
			ProcessEmailDigestUnsubscribeRequest();
			break;
		}
	}

	private void ProcessViralNotificationUnsubscribeRequest()
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("UnSubscribeAspx-ProcessViralNotificationUnsubscribeRequest", TaggingUtilities.ReserveTag(9191582u), TaggingUtilities.ReserveTag(9191583u), TaggingUtilities.ReserveTag(9191584u), (SPLogType)0);
		try
		{
			UnsubscribeFromEmail(new ViralNotificationDelveApiConnector(context, userProfile), "Unsubscribed", "We could not unsubscribe you. Please try again later.");
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9191585u), ex);
			ShowAndLogFailure(ex, "We could not unsubscribe you. Please try again later.");
		}
		sPReliabilityMonitor.Success();
	}

	private void ProcessEmailDigestUnsubscribeRequest()
	{
		try
		{
			UnsubscribeFromEmail(new EmailDigestDelveApiConnector(context, userProfile), StringResourceManager.GetString(LocStringId.EmailDigestUserOptOutTextSuccess), StringResourceManager.GetString(LocStringId.EmailDigestUserOptOutTextFailure));
		}
		catch (Exception ex)
		{
			ShowAndLogFailure(ex, StringResourceManager.GetString(LocStringId.EmailDigestUserOptOutTextFailure));
		}
	}

	private void ShowAndLogFailure(Exception ex, string failureMessage)
	{
		UserOptOutResult.Text = HttpUtility.HtmlEncode(failureMessage);
		ULS.SendTraceTag(7352782u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Failed to get the user profile for request '{0}'. Exception: '{1}'", requestId, ex.GetType());
	}

	private void UnsubscribeFromEmail(DelveApiConnectorBase delveApiConnector, string successString, string failureString)
	{
		Task<bool> task = delveApiConnector.ExecuteUnsubscribePostAsync(optOutToggleValue);
		task.Wait();
		UserOptOutResult.Text = HttpUtility.HtmlEncode((task.IsCompleted && task.Result) ? successString : failureString);
		ULS.SendTraceTag(7352781u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Unsubscribe was successful: '{0}'", task.IsCompleted && task.Result);
	}

	private static T GetParameterValue<T>(HttpContext context, string name)
	{
		try
		{
			return SPRequestParameterUtility.GetValue<T>(context.Request, name);
		}
		catch (Exception)
		{
			EmailDigestUtils.SendSpecificHttpStatusCode(context, HttpStatusCode.BadRequest);
			throw;
		}
	}
}
