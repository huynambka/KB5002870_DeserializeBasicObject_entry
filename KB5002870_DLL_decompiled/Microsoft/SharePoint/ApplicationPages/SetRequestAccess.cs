using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class SetRequestAccess : WebAdminPageBase
{
	private const int iEmailMaxLength = 255;

	protected Label labelDefaultSection;

	protected Label emailLabel;

	protected Literal litCheckAccessRequestsState;

	protected Literal litCheckMembersCanShareState;

	protected Literal chkMembersCanAddToGroupErrorDesc;

	protected CheckBox chkMembersCanAddToGroup;

	protected CheckBox chkMembersCanShare;

	protected CheckBox chkRequestAccess;

	protected PlaceHolder PanelMembersCanShare;

	protected PlaceHolder PanelEmailAddress;

	protected Literal txtObjectName1;

	protected Literal txtDescriptionMore;

	protected HtmlInputRadioButton defaultValue;

	protected HtmlInputRadioButton otherValue;

	protected InputFormTextBox txtEmail;

	protected InputFormTextBox txtEmail1;

	protected Button btnSubmit;

	protected FormattedString settingsString;

	protected HyperLink objLink;

	protected TextBox txtAccreqCustomMsg;

	protected string errorLiteralHTMl = "<div class='ms-error' style='margin-left:20px;'>{0}</div>";

	private SPList m_list;

	private string m_strEmail;

	private bool m_isAccessRequestSettingsEnabled;

	protected bool ShouldShowMembersCanShareSettings
	{
		get
		{
			if (SPUtility.IsCompatibilityLevel15Up && ((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Web).HasUniqueRoleAssignments && m_list == null)
			{
				ULS.SendTraceTag(3237080u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "SetRequestAccess::ShouldShowMembersCanShareSettings_get() - returning true. Members can share settings maybe visible.");
				return true;
			}
			ULS.SendTraceTag(3237081u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "SetRequestAccess::ShouldShowMembersCanShareSettings_get() - returning false. Members can share settings NOT visible.");
			return false;
		}
	}

	protected bool CanUserChangeMemberGroupSettings
	{
		get
		{
			SPGroup val = default(SPGroup);
			SPMembersCanShareUtility.TryGetDefaultMemberGroup(((UnsecuredLayoutsPageBase)this).Web, ref val);
			bool flag = val != null && val.CanCurrentUserManageGroup;
			ULS.SendTraceTag(3237082u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "SetRequestAccess::CanUserChangeMemberGroupSettings_get() - AssociatedMemberGroup for web exists = {0}.", new object[1] { ((UnsecuredLayoutsPageBase)this).Web.AssociatedMemberGroup != null });
			ULS.SendTraceTag(3237083u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "SetRequestAccess::CanUserChangeMemberGroupSettings_get() - CanCurrentUserManageGroup = {0}.", new object[1] { flag });
			return flag;
		}
	}

	protected bool IsAccessRequestSettingsEnabled => m_isAccessRequestSettingsEnabled;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)4611686018427387904L;

	protected override void OnLoad(EventArgs e)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		base.OnLoad(e);
		m_isAccessRequestSettingsEnabled = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AccessRequestSettings);
		if (!((UnsecuredLayoutsPageBase)this).Web.Site.WebApplication.RequestAccessEnabled)
		{
			if (!SPUtility.IsCompatibilityLevel15Up)
			{
				throw new SPException(SPResource.GetString("NoRequestAccess", new object[0]));
			}
			string script = "<script type=\"text/javascript\">\r\n                                 //<![CDATA[\r\n                                      var statusId = addStatus('', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.HtmlEncode(SPResource.GetString("NoRequestAccess", new object[0]))) + "', false); setStatusPriColor(statusId, 'yellow');\r\n                                //]]>\r\n                                </script>";
			ScriptManager.RegisterStartupScript(((Control)(object)this).Page, typeof(SPRibbon), "permstatus", script, addScriptTags: false);
			chkRequestAccess.Enabled = false;
			((WebControl)(object)txtEmail).Enabled = false;
			if (IsAccessRequestSettingsEnabled)
			{
				((WebControl)(object)txtEmail1).Enabled = false;
				defaultValue.Disabled = true;
				otherValue.Disabled = true;
				txtAccreqCustomMsg.Enabled = false;
			}
			ULS.SendTraceTag(3237084u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "SetRequestAccess::OnLoad() - Access requests are not enabled on the web application");
		}
		if (SPRequestParameterUtility.QueryStringEquals(((Page)(object)this).Request, "type", "list", StringComparison.Ordinal))
		{
			Guid? guid = SPRequestParameterUtility.TryGetValue<Guid?>(((Page)(object)this).Request, "name");
			if (!guid.HasValue)
			{
				throw new SPException(SPResource.GetString("NoValidObject", new object[0]));
			}
			m_list = ((UnsecuredLayoutsPageBase)this).Web.Lists[guid.Value];
			if (m_list == null)
			{
				throw new SPException(SPResource.GetString("NoValidObject", new object[0]));
			}
			((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)m_list;
		}
		if (!((Page)(object)this).IsPostBack)
		{
			btnSubmit.Enabled = !((UnsecuredLayoutsPageBase)this).Site.ReadOnly;
			if (IsAccessRequestSettingsEnabled)
			{
				txtAccreqCustomMsg.Text = ((UnsecuredLayoutsPageBase)this).Web.AccessRequestSiteDescription;
			}
			CheckODBAccessRequestsState();
			if (!ToggleSelectedAndSetObjectType())
			{
				throw new SPException(SPResource.GetString("NoValidObject", new object[0]));
			}
			if (ShouldShowMembersCanShareSettings)
			{
				SetupMembersCanShareControls();
			}
			else if (SPUtility.IsCompatibilityLevel15Up)
			{
				PanelMembersCanShare.Visible = false;
			}
		}
	}

	private void CheckODBAccessRequestsState()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Invalid comparison between Unknown and I4
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		SharingState val = (SharingState)0;
		if (SPGlobal.IsSPO && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ODBAccessRequests) && ((UnsecuredLayoutsPageBase)this).Web.WebTemplateId == 21)
		{
			val = ((UnsecuredLayoutsPageBase)this).Site.SiteSubscription.SharingSettings.GetODBAccessRequests(((UnsecuredLayoutsPageBase)this).Web);
		}
		if ((int)val != 0)
		{
			litCheckAccessRequestsState.Text = string.Format(CultureInfo.CurrentUICulture, SPResource.GetString("OrganizationManagingSettingsMessage", new object[0]));
			litCheckAccessRequestsState.Visible = true;
			chkRequestAccess.Checked = true;
			chkRequestAccess.Enabled = false;
			((WebControl)(object)txtEmail).Enabled = true;
			if (IsAccessRequestSettingsEnabled)
			{
				((WebControl)(object)txtEmail1).Enabled = true;
			}
			if ((int)val == 2)
			{
				chkRequestAccess.Checked = false;
				((WebControl)(object)txtEmail).Enabled = false;
				if (IsAccessRequestSettingsEnabled)
				{
					((WebControl)(object)txtEmail1).Enabled = false;
				}
			}
		}
		else
		{
			litCheckAccessRequestsState.Visible = false;
		}
	}

	private void SetupMembersCanShareControls()
	{
		chkMembersCanShare.Visible = true;
		chkMembersCanShare.Checked = ((UnsecuredLayoutsPageBase)this).Web.MembersCanShare;
		chkMembersCanShare.Text = SPResource.GetString("AllowMembersCanShareSettingStr", new object[0]);
		CheckODBMembersCanShareState();
		MakeGroupCBVisible();
		bool canUserChangeMemberGroupSettings = CanUserChangeMemberGroupSettings;
		SPGroup val = default(SPGroup);
		if (!SPMembersCanShareUtility.TryGetDefaultMemberGroup(((UnsecuredLayoutsPageBase)this).Web, ref val))
		{
			chkMembersCanAddToGroup.Visible = false;
			chkMembersCanAddToGroup.Enabled = false;
			if (21 == ((UnsecuredLayoutsPageBase)this).Web.WebTemplateId)
			{
				chkMembersCanAddToGroupErrorDesc.Visible = false;
			}
			else
			{
				chkMembersCanAddToGroupErrorDesc.Visible = true;
				chkMembersCanAddToGroupErrorDesc.Text = string.Format(CultureInfo.InvariantCulture, errorLiteralHTMl, new object[1] { SPResource.GetString("SetReqAccNoAssocMemberGroupErrorDesc", new object[0]) });
				ULS.SendTraceTag(3237085u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "SetRequestAccess::SetupMembersCanShareControls() - No member group present on the web.");
			}
		}
		else if (!canUserChangeMemberGroupSettings)
		{
			chkMembersCanAddToGroup.Enabled = false;
			chkMembersCanAddToGroupErrorDesc.Visible = true;
			chkMembersCanAddToGroupErrorDesc.Text = string.Format(CultureInfo.InvariantCulture, errorLiteralHTMl, new object[1] { string.Format(CultureInfo.InvariantCulture, SPResource.GetString("SetReqAccNoModifyAssocMemberGroupErrorDesc", new object[0]), new object[1] { ((SPPrincipal)((UnsecuredLayoutsPageBase)this).Web.AssociatedMemberGroup).Name }) });
			ULS.SendTraceTag(3237086u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "SetRequestAccess::SetupMembersCanShareControls() - Current user cannot change member group settings.");
		}
		string text = "var g_CanEditMembersGroupSettings=" + canUserChangeMemberGroupSettings.ToString().ToLowerInvariant() + ";";
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, typeof(CheckBox), "membersGroupCheckBox", text);
	}

	private void CheckODBMembersCanShareState()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		SharingState val = (SharingState)0;
		if (SPGlobal.IsSPO && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ODBMembersCanShare) && ((UnsecuredLayoutsPageBase)this).Web.WebTemplateId == 21)
		{
			val = ((UnsecuredLayoutsPageBase)this).Site.SiteSubscription.SharingSettings.GetODBMembersCanShare(((UnsecuredLayoutsPageBase)this).Web);
		}
		if ((int)val != 0)
		{
			litCheckMembersCanShareState.Visible = true;
			litCheckMembersCanShareState.Text = string.Format(CultureInfo.CurrentUICulture, SPResource.GetString("OrganizationManagingSettingsMessage", new object[0]));
			chkMembersCanShare.Enabled = false;
		}
		else
		{
			litCheckMembersCanShareState.Visible = false;
		}
	}

	private void MakeGroupCBVisible()
	{
		chkMembersCanAddToGroup.Visible = true;
		SPGroup val = default(SPGroup);
		if (SPMembersCanShareUtility.TryGetDefaultMemberGroup(((UnsecuredLayoutsPageBase)this).Web, ref val))
		{
			chkMembersCanAddToGroup.Checked = val.AllowMembersEditMembership;
			chkMembersCanAddToGroup.Text = string.Format(CultureInfo.InvariantCulture, SPResource.GetString("AllowMembersGroupCanShareSettingStr", new object[0]), new object[1] { ((SPPrincipal)((UnsecuredLayoutsPageBase)this).Web.AssociatedMemberGroup).Name });
		}
	}

	protected void BtnSubmit_Click(object sender, EventArgs e)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		if (!ValidEntries())
		{
			throw new SPException(SPResource.GetString("SetReqAccIncorrectParams", new object[0]));
		}
		if (!SPUtility.IsCompatibilityLevel15Up)
		{
			if (SetRequestAccessMethod(chkRequestAccess.Checked))
			{
				RedirectOnSuccess();
				return;
			}
			throw new SPException(SPResource.GetString("RequestAccessNotSet", new object[0]));
		}
		if (ShouldShowMembersCanShareSettings)
		{
			ULS.SendTraceTag(3237087u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "SetRequestAccess::BtnSubmit_Click() - Updating members can share settings.");
			SetMembersCanShare();
		}
		if (((UnsecuredLayoutsPageBase)this).Web.Site.WebApplication.RequestAccessEnabled)
		{
			if (!SetRequestAccessMethod(chkRequestAccess.Checked))
			{
				ULS.SendTraceTag(3237088u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, SPResource.GetString("SetReqAccFailed", new object[0]));
			}
		}
		else
		{
			ULS.SendTraceTag(3237089u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)200, SPResource.GetString("SetReqAccIgnored", new object[0]));
		}
		RedirectOnSuccess();
	}

	private void RedirectOnSuccess()
	{
		if (((UnsecuredLayoutsPageBase)this).IsDialogMode)
		{
			string empty = string.Empty;
			SPUtility.DetermineRedirectUrl("user.aspx", (SPRedirectFlags)21, ((Control)(object)this).Context, (string)null, ref empty);
			((Control)(object)this).Context.Response.Write("<script type='text/javascript'>window.frameElement.commitPopup('" + empty + "');</script>");
			((Control)(object)this).Context.Response.Flush();
			((Control)(object)this).Context.Response.End();
		}
		else
		{
			SPUtility.Redirect("user.aspx", (SPRedirectFlags)21, ((Control)(object)this).Context);
		}
	}

	private void SetMembersCanShare()
	{
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Expected O, but got Unknown
		if (m_list == null)
		{
			((UnsecuredLayoutsPageBase)this).Web.MembersCanShare = chkMembersCanShare.Checked;
			ULS.SendTraceTag(3237090u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "SetRequestAccess::SetMembersCanShare() - MembersCanShare set to {0}.", new object[1] { chkMembersCanShare.Checked });
			if (CanUserChangeMemberGroupSettings)
			{
				((UnsecuredLayoutsPageBase)this).Web.AssociatedMemberGroup.AllowMembersEditMembership = chkMembersCanAddToGroup.Checked;
				((UnsecuredLayoutsPageBase)this).Web.AssociatedMemberGroup.Update();
				ULS.SendTraceTag(3237091u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "SetRequestAccess::SetMembersCanShare() - AllowMembersEditMembership set to {0}.", new object[1] { chkMembersCanAddToGroup.Checked });
			}
			GrantAdditionalPermissionsInScope val = new GrantAdditionalPermissionsInScope((SPBasePermissions)262144);
			try
			{
				((UnsecuredLayoutsPageBase)this).Web.Update();
				return;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		ULS.SendTraceTag(3237120u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, SPResource.GetString("ExceptionSetMembersCanShareForLists", new object[0]));
	}

	private bool ValidEntries()
	{
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Expected O, but got Unknown
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Expected O, but got Unknown
		if (m_list == null && chkRequestAccess.Checked)
		{
			if (!IsAccessRequestSettingsEnabled)
			{
				m_strEmail = ((TextBox)(object)txtEmail).Text.Trim();
				if (m_strEmail.Length == 0 || m_strEmail.Length > 255 || m_strEmail.IndexOf("@") < 0)
				{
					return false;
				}
			}
			else if (otherValue.Checked && !string.IsNullOrEmpty(((TextBox)(object)txtEmail1).Text))
			{
				m_strEmail = ((TextBox)(object)txtEmail1).Text.Trim();
				if (!SPUtility.IsValidEmailAddress(m_strEmail))
				{
					return false;
				}
				RecipientInternal val = new RecipientInternal();
				val.Email = m_strEmail;
				SPUserPermissionResult val2 = new SPUserPermissionResult();
				val2.Role = (Role)0;
				val2.HasAccess = false;
				val2.Provider = val.Provider;
				SPUserPermissionResult val3 = val2;
				SPUser val4 = null;
				PickerEntity val5 = SPSecurableObjectExtensions.ResolveRecipient(((UnsecuredLayoutsPageBase)this).Web, val, ref val3, ref val4);
				if (val5 == null)
				{
					return false;
				}
			}
		}
		return true;
	}

	private bool ToggleSelectedAndSetObjectType()
	{
		//IL_0440: Unknown result type (might be due to invalid IL or missing references)
		//IL_0445: Unknown result type (might be due to invalid IL or missing references)
		//IL_0447: Unknown result type (might be due to invalid IL or missing references)
		//IL_044b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0459: Expected I4, but got Unknown
		//IL_0459: Unknown result type (might be due to invalid IL or missing references)
		//IL_045d: Unknown result type (might be due to invalid IL or missing references)
		//IL_046b: Expected I4, but got Unknown
		if (m_list != null)
		{
			objLink.NavigateUrl = SPEncode.UrlEncodeAsUrl(SPAlternateUrl.ContextUri.GetLeftPart(UriPartial.Authority) + m_list.DefaultViewUrl, true);
			objLink.Text = SPHttpUtility.HtmlEncode(m_list.Title);
		}
		else
		{
			objLink.NavigateUrl = SPHttpUtility.UrlPathEncode(((UnsecuredLayoutsPageBase)this).Web.Url, true);
			objLink.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).Web.Title);
		}
		string value = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "selected");
		if (value != null)
		{
			switch (value.ToString().ToLower(CultureInfo.InvariantCulture))
			{
			case "true":
				chkRequestAccess.Checked = true;
				break;
			case "false":
				chkRequestAccess.Checked = false;
				break;
			}
		}
		else if (m_list != null)
		{
			chkRequestAccess.Checked = m_list.RequestAccessEnabled;
			if (!((UnsecuredLayoutsPageBase)this).Web.RequestAccessEnabled)
			{
				chkRequestAccess.Enabled = false;
			}
		}
		else
		{
			chkRequestAccess.Checked = ((UnsecuredLayoutsPageBase)this).Web.RequestAccessEnabled;
		}
		if (m_list == null)
		{
			if (!IsAccessRequestSettingsEnabled)
			{
				((TextBox)(object)txtEmail).Text = ((UnsecuredLayoutsPageBase)this).Web.RequestAccessEmail;
				if (!chkRequestAccess.Checked)
				{
					if (string.IsNullOrEmpty(((TextBox)(object)txtEmail).Text))
					{
						((TextBox)(object)txtEmail).Text = ((UnsecuredLayoutsPageBase)this).Web.OldRequestAccessEmail;
					}
					((WebControl)(object)txtEmail).Enabled = false;
				}
			}
			else
			{
				((TextBox)(object)txtEmail1).Text = ((UnsecuredLayoutsPageBase)this).Web.RequestAccessEmail;
				if (!chkRequestAccess.Checked)
				{
					if (string.IsNullOrEmpty(((TextBox)(object)txtEmail1).Text) && otherValue.Checked)
					{
						((TextBox)(object)txtEmail1).Text = ((UnsecuredLayoutsPageBase)this).Web.OldRequestAccessEmail;
					}
					((WebControl)(object)txtEmail1).Enabled = false;
				}
			}
		}
		else
		{
			PanelEmailAddress.Visible = false;
		}
		if (chkRequestAccess.Enabled && chkRequestAccess.Checked && IsAccessRequestSettingsEnabled)
		{
			defaultValue.Disabled = false;
			otherValue.Disabled = false;
			if (!((UnsecuredLayoutsPageBase)this).Web.UseAccessRequestDefault)
			{
				otherValue.Checked = true;
			}
			else
			{
				defaultValue.Checked = true;
			}
		}
		if (IsAccessRequestSettingsEnabled)
		{
			if (((UnsecuredLayoutsPageBase)this).Web.WebTemplateId == 21)
			{
				labelDefaultSection.Text = SPHttpUtility.HtmlEncode(((SPPrincipal)((UnsecuredLayoutsPageBase)this).Web.Site.Owner).Name);
				emailLabel.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("AccessRequestEmailForODB", new object[0]));
			}
			else if (((UnsecuredLayoutsPageBase)this).Web.Site.GroupId != Guid.Empty)
			{
				labelDefaultSection.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("AccessRequestGroupSitesAdmins", new object[1] { ((UnsecuredLayoutsPageBase)this).Web.Title }));
				emailLabel.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("AccessRequestEmail", new object[1] { ((UnsecuredLayoutsPageBase)this).Web.Title }));
			}
			else if (((UnsecuredLayoutsPageBase)this).Web.AssociatedOwnerGroup != null)
			{
				labelDefaultSection.Text = SPHttpUtility.HtmlEncode(((SPPrincipal)((UnsecuredLayoutsPageBase)this).Web.AssociatedOwnerGroup).Name);
				emailLabel.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("AccessRequestEmail", new object[1] { ((SPPrincipal)((UnsecuredLayoutsPageBase)this).Web.AssociatedOwnerGroup).Name }));
			}
			else
			{
				labelDefaultSection.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("NoOwnerGroupDefined", new object[0]));
				defaultValue.Disabled = true;
				otherValue.Checked = true;
			}
		}
		if (m_list != null)
		{
			if (((UnsecuredLayoutsPageBase)this).Web.Site.CompatibilityLevel < 15)
			{
				txtDescriptionMore.Text = SPResource.GetString("ReqAccTextList", new object[0]);
			}
			SPListTemplateType baseTemplate = m_list.BaseTemplate;
			switch (baseTemplate - 101)
			{
			default:
				switch (baseTemplate - 108)
				{
				case 0:
					txtObjectName1.Text = SPResource.GetString("ReqAccDiscussionBoard", new object[0]);
					break;
				case 1:
					txtObjectName1.Text = SPResource.GetString("ReqAccPictureLibrary", new object[0]);
					break;
				default:
					txtObjectName1.Text = SPResource.GetString("ObjectTypeList", new object[0]);
					break;
				}
				break;
			case 0:
				txtObjectName1.Text = SPResource.GetString("ReqAccDocumentLibrary", new object[0]);
				break;
			case 1:
				txtObjectName1.Text = SPResource.GetString("ReqAccSurvey", new object[0]);
				break;
			}
		}
		else if (ShouldShowMembersCanShareSettings)
		{
			settingsString.FormatText = SPResource.GetString("setrqacc_membersCanShareDesc", new object[0]);
		}
		else
		{
			txtDescriptionMore.Text = SPResource.GetVersionedString15("ReqAccTextWeb", new object[0]);
			txtObjectName1.Text = SPResource.GetString("ObjectTypeWeb", new object[0]);
		}
		return true;
	}

	private bool SetRequestAccessMethod(bool fChecked)
	{
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Expected O, but got Unknown
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected O, but got Unknown
		try
		{
			if (m_list == null)
			{
				if (fChecked)
				{
					if (IsAccessRequestSettingsEnabled)
					{
						GrantAdditionalPermissionsInScope val = new GrantAdditionalPermissionsInScope((SPBasePermissions)262144);
						try
						{
							((UnsecuredLayoutsPageBase)this).Web.UseAccessRequestDefault = defaultValue.Checked;
							((UnsecuredLayoutsPageBase)this).Web.Update();
							((UnsecuredLayoutsPageBase)this).Web.AccessRequestSiteDescription = txtAccreqCustomMsg.Text;
						}
						finally
						{
							((IDisposable)val)?.Dispose();
						}
					}
					if (m_strEmail != null)
					{
						((UnsecuredLayoutsPageBase)this).Web.RequestAccessEmail = m_strEmail;
					}
					else
					{
						((UnsecuredLayoutsPageBase)this).Web.RequestAccessEmail = string.Empty;
					}
					try
					{
						GrantAdditionalPermissionsInScope val2 = new GrantAdditionalPermissionsInScope((SPBasePermissions)262144);
						try
						{
							((UnsecuredLayoutsPageBase)this).Web.OldRequestAccessEmail = string.Empty;
						}
						finally
						{
							((IDisposable)val2)?.Dispose();
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(9057697u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "SetRequestAccess.SetRequestAccessMethod(): Failed to clear the value of OldRequestAccessEmail property. Exception: {0}", new object[1] { ex });
					}
				}
				else
				{
					if (IsAccessRequestSettingsEnabled)
					{
						GrantAdditionalPermissionsInScope val3 = new GrantAdditionalPermissionsInScope((SPBasePermissions)262144);
						try
						{
							((UnsecuredLayoutsPageBase)this).Web.UseAccessRequestDefault = false;
							((UnsecuredLayoutsPageBase)this).Web.Update();
						}
						finally
						{
							((IDisposable)val3)?.Dispose();
						}
					}
					((UnsecuredLayoutsPageBase)this).Web.RequestAccessEmail = string.Empty;
				}
			}
			else
			{
				m_list.RequestAccessEnabled = fChecked;
			}
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}
}
