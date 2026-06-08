using System;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.Infrastructure;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class CreateProfileRedirector : LayoutsPageBase
{
	internal const string CloseDialogQueryString = "CloseDialog";

	internal const string ReturnSiteID = "ReturnSiteID";

	internal const string CloseDialogScript = "commonModalDialogClose(1, null);";

	internal const string CloseDialogScriptWithCancelResult = "commonModalDialogClose(0, null);";

	internal const string CloseDialogScriptKey = "CloseDialogScript";

	private const string ProfileDialogRelativeUrl = "_layouts/CreateProfileDialog.aspx";

	private string serviceAppId;

	protected string ServiceAppId
	{
		get
		{
			if (string.IsNullOrEmpty(serviceAppId))
			{
				serviceAppId = ((Control)(object)this).Page.Request["AppId"];
				if (!string.IsNullOrEmpty(serviceAppId))
				{
					serviceAppId = serviceAppId.Trim();
				}
			}
			return serviceAppId;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		if (SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "CloseDialog") != null)
		{
			bool value = SPRequestParameterUtility.GetValue<bool?>(((Page)this).Request, "CloseDialog").Value;
			SPPageContentManager.RegisterStartupScript((Page)(object)this, ((object)this).GetType(), "CloseDialogScript", value ? "commonModalDialogClose(0, null);" : "commonModalDialogClose(1, null);");
			return;
		}
		ProfileProvisioner profileProvisioner = new ProfileProvisioner(ServiceAppId);
		Uri hostSiteUri = profileProvisioner.GetHostSiteUri();
		if (hostSiteUri == null)
		{
			ErrorUtils.RedirectToStandardErrorPage(StringResourceManager.GetString((LocStringId)24));
			return;
		}
		string text = hostSiteUri.ToString();
		try
		{
			profileProvisioner.ValidateHost(text);
		}
		catch (ProfileProvisionHostSiteException ex)
		{
			SPUtility.TransferToErrorPage(ex.Message);
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(SPUrlUtility.CombineUrl(text, "_layouts/CreateProfileDialog.aspx"));
		stringBuilder.Append(SPAlternateUrl.ContextUri.Query);
		if (SPContext.Current != null && SPContext.Current.Site != null)
		{
			stringBuilder.Append('&');
			stringBuilder.Append("ReturnSiteID");
			stringBuilder.Append('=');
			stringBuilder.Append(SPContext.Current.Site.ID);
		}
		SPUtility.Redirect(stringBuilder.ToString(), (SPRedirectFlags)1, ((Control)(object)this).Context);
	}
}
