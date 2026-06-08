using System;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class CommunityJoinPage : LayoutsPageBase
{
	protected AccessRequestsDialog AccessRequestsDialog;

	protected FormattedString JoinDialogText;

	protected FormattedString ErrorMsgText;

	protected ButtonSection AutoApprovalButtonSection;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		if (((UnsecuredLayoutsPageBase)this).Web.Site.ReadOnly)
		{
			((Control)(object)ErrorMsgText).Visible = true;
			ErrorMsgText.FormatText = StringResourceManager.GetString((LocStringId)8145);
		}
		else if (CommunityUtils.IsAutoApprovalEnabled(((UnsecuredLayoutsPageBase)this).Web))
		{
			JoinDialogText.FormatText = StringResourceManager.GetString((LocStringId)8144);
			((Control)(object)AccessRequestsDialog).Visible = false;
			AccessRequestsDialog.RedirectToHostPageOnPostback = false;
			((Control)(object)AutoApprovalButtonSection).Visible = true;
		}
		else if (!CommunityUtils.IsRequestAccessEnabled(((UnsecuredLayoutsPageBase)this).Web))
		{
			((Control)(object)ErrorMsgText).Visible = true;
			ErrorMsgText.FormatText = StringResourceManager.GetString((LocStringId)8146);
		}
		if (((Control)(object)ErrorMsgText).Visible)
		{
			((Control)(object)AccessRequestsDialog).Visible = false;
			AccessRequestsDialog.RedirectToHostPageOnPostback = false;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		CssRegistration.Register(CommunitiesConstants.CommunitiesCssFile);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnUnload(EventArgs e)
	{
		if (((Control)(object)this).Page.IsPostBack && !CommunityUtils.IsAutoApprovalEnabled(((UnsecuredLayoutsPageBase)this).Web))
		{
			CommunityUtils.EnsureCommunityAccessRequestsEventReceiver(((UnsecuredLayoutsPageBase)this).Web);
		}
		((Control)this).OnUnload(e);
	}

	protected void BtnJoinYes_Click(object sender, EventArgs e)
	{
		if (CommunityUtils.IsAutoApprovalEnabled(((UnsecuredLayoutsPageBase)this).Web))
		{
			CommunityUtils.HandleAutoApprovalRequest(((UnsecuredLayoutsPageBase)this).Web, ((UnsecuredLayoutsPageBase)this).Web.CurrentUser);
			CommunityJoinUtils.FollowAndNotify(((UnsecuredLayoutsPageBase)this).Web);
			if (((UnsecuredLayoutsPageBase)this).IsDialogMode)
			{
				string s = "<script type=\"text/javascript\">window.frameElement.commonModalDialogClose(1, null);</script>";
				((Page)this).Response.Clear();
				((Page)this).Response.Write(s);
				((Page)this).Response.End();
			}
		}
	}
}
