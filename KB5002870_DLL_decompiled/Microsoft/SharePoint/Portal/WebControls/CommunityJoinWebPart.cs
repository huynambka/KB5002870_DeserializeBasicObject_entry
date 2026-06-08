using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class CommunityJoinWebPart : WebPart, IPostBackEventHandler
{
	private const string strJoinCommunityJSKey = "__CommunityJoinJS_";

	private bool m_hideWebPart;

	private HtmlGenericControl _joinContainer;

	private Label _designTimeMessage;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		((WebPart)this).OnInit(e);
		m_hideWebPart = true;
		try
		{
			SPWeb web = SPContext.Current.Web;
			if (!CommunityUtils.IsAnonymousAccess() && (CommunityUtils.IsRequestAccessEnabled(web) || CommunityUtils.IsAutoApprovalEnabled(web)))
			{
				EventChangeRecord record = new EventChangeRecord(web);
				SPListItem membersListItemForUser = CommunityUtils.GetMembersListItemForUser(record, web.CurrentUser);
				if (membersListItemForUser == null || !CommunityUtils.IsMemberActive(membersListItemForUser))
				{
					ULS.SendTraceTag(791875u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "The user is not an active member in the community. Making the community join web part visible");
					m_hideWebPart = false;
				}
			}
		}
		catch (ArgumentException)
		{
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		((Control)this).OnLoad(e);
		CssRegistration.Register(CommunitiesConstants.CommunitiesCssFile);
		if (!IsInEditMode())
		{
			CommunityUtils.SetWebPartVisibility(m_hideWebPart, (WebPart)(object)this);
		}
	}

	protected override bool RequiresWebPartClientScript()
	{
		return false;
	}

	private static string _GenerateJoinCommunityJS(SPWeb web)
	{
		StringBuilder stringBuilder = new StringBuilder(1024);
		string text = string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString((LocStringId)8181), new object[1] { web.Title });
		string layoutsPageUrl = CommunityUtils.GetLayoutsPageUrl(web, CommunitiesConstants.CommunityJoinPage);
		stringBuilder.Append("\r\n                    var OnCloseDialogCallback = function(dialogResult, dialogReturnValue)\r\n                    {\r\n                        SP.UI.ModalDialog.RefreshPage(1);\r\n                    }\r\n\r\n                    function ShowCommunityJoinDialog()\r\n                    {\t\r\n                        var options = { \r\n                            url: '" + SPHttpUtility.EcmaScriptStringLiteralEncode(layoutsPageUrl) + "', \r\n                            title: '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "',\r\n                            dialogReturnValueCallback: OnCloseDialogCallback\r\n                        };\r\n\r\n                        SP.UI.ModalDialog.showModalDialog(options);\r\n                    }\r\n\r\n                    function CommunityJoinDelayUntilCoreLoaded()\r\n                    {\r\n                        ExecuteOrDelayUntilScriptLoaded(ShowCommunityJoinDialog, \"sp.ui.dialog.js\");\r\n                    }\r\n\r\n                    _spBodyOnLoadFunctionNames.push('CommunityJoinDelayUntilCoreLoaded');\r\n            ");
		return stringBuilder.ToString();
	}

	protected override void OnPreRender(EventArgs e)
	{
		if (IsInEditMode())
		{
			_designTimeMessage.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)8143));
			_designTimeMessage.Visible = true;
		}
		((WebPart)this).OnPreRender(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void RaisePostBackEvent(string eventArgument)
	{
		if (eventArgument == "JoinCommand")
		{
			OnJoinButtonClicked();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		((Control)this).CreateChildControls();
		_designTimeMessage = new Label();
		_designTimeMessage.ID = "DesignTimeMessage";
		_designTimeMessage.Visible = false;
		((Control)(object)this).Controls.Add(_designTimeMessage);
		if (m_hideWebPart)
		{
			return;
		}
		string text = "__doPostBack('" + ((Control)(object)this).UniqueID + "','JoinCommand')";
		string text2 = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)8142));
		SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
		if (!CommunityUtils.IsAutoApprovalEnabled(contextWeb))
		{
			int accessRequestStatusForCurrentUser = CommunityUtils.GetAccessRequestStatusForCurrentUser(contextWeb);
			if (accessRequestStatusForCurrentUser == CommunitiesConstants.AccessRequestsListStatusPending)
			{
				ULS.SendTraceTag(791877u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "There is an access request pending for the current user.");
				text2 = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)8182));
			}
		}
		_joinContainer = new HtmlGenericControl("div");
		_joinContainer.ID = "JoinContainer";
		_joinContainer.Attributes["class"] = "ms-core-defaultFont ms-comm-joinButtonContainer";
		_joinContainer.InnerHtml = "<input type=\"button\" id=\"JoinButton\" class=\"ms-comm-joinButton ms-button-emphasize\" \r\n                                        value=\"" + text2 + "\" \r\n                                        onclick=\"" + text + "\"></input>";
		((Control)(object)this).Controls.Add(_joinContainer);
	}

	protected override void RenderWebPart(HtmlTextWriter output)
	{
		if (!CommunityUtils.IsCommunitySiteFeatureActivated(SPContext.Current.Web))
		{
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.WriteEncodedText(StringResourceManager.GetString((LocStringId)8147));
			output.RenderEndTag();
		}
		else
		{
			((WebPart)this).RenderWebPart(output);
		}
	}

	private void OnJoinButtonClicked()
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected O, but got Unknown
		CodeToRunElevated val = null;
		SPWeb web = SPControl.GetContextWeb(((Control)(object)this).Context);
		bool flag = false;
		if (CommunityUtils.IsAutoApprovalEnabled(web))
		{
			CommunityUtils.HandleAutoApprovalRequest(web, web.CurrentUser);
			flag = true;
		}
		else if (CommunityUtils.DoesUserHavePermissionsToBecomeMember(web, web.CurrentUser))
		{
			if (!SPUtility.ValidateFormDigest())
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "PageSecurityValidationFailed", new object[0]));
			}
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					//IL_0010: Unknown result type (might be due to invalid IL or missing references)
					//IL_0016: Expected O, but got Unknown
					SPSite val2 = new SPSite(web.Site.ID);
					try
					{
						SPWeb val3 = val2.OpenWeb(web.ID);
						try
						{
							EventChangeRecord eventChangeRecord = new EventChangeRecord(val3);
							CommunityUtils.EnsureUserInMembersList(eventChangeRecord, web.CurrentUser);
							eventChangeRecord.UpdateDirtyItems();
						}
						finally
						{
							((IDisposable)val3)?.Dispose();
						}
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
			flag = true;
		}
		else
		{
			ULS.SendTraceTag(791876u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "The user does not have enough permissions to become a member.");
			SPPageContentManager.RegisterClientScriptBlock((Control)(object)this, ((object)this).GetType(), "__CommunityJoinJS_", _GenerateJoinCommunityJS(web));
		}
		if (flag)
		{
			SPPageContentManager.RegisterClientScriptBlock((Control)(object)this, ((object)this).GetType(), "__JoinSuccessNotificationJS_", CommunityJoinUtils.GenerateJoinSuccessNotificationJS(web));
			m_hideWebPart = true;
			CommunityJoinUtils.FollowAndNotify(web);
		}
	}

	private bool IsInEditMode()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Invalid comparison between Unknown and I4
		bool result = false;
		if (((Control)(object)this).Page is WikiEditPage)
		{
			SPContext current = SPContext.Current;
			result = current.FormContext != null && (int)current.FormContext.FormMode == 2;
		}
		else if (((WebPart)this).WebPartManager != null)
		{
			result = ((WebPart)this).WebPartManager.DisplayMode != WebPartManager.BrowseDisplayMode;
		}
		return result;
	}
}
