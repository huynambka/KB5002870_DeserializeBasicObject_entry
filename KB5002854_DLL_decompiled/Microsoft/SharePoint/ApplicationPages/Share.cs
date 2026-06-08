using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class Share : WebAdminPageBase
{
	private enum TabToShow
	{
		SharingDialog,
		GetLinks,
		SharedWith
	}

	private ObjectSharingContext m_sharingObj;

	protected Label lblRolesError;

	protected PeopleEditor userPicker;

	protected ClientPeoplePicker peoplePicker;

	protected InputFormTextBox txtEmailBody;

	protected InputFormTextBox txtEmailSubject;

	protected InputFormCheckBox chkSendEmail;

	protected CheckBox chkAclPropagation;

	protected CheckBox chkSendEmailv15;

	protected InputFormSection ifsSendEmail;

	protected PlaceHolder PanelPropagateAcl;

	protected PlaceHolder PanelSendEmail;

	protected PlaceHolder PanelEmailBody;

	protected PlaceHolder PanelRequireSignIn;

	protected CheckBox chkRequireSignIn;

	protected DropDownList DdlGroup;

	protected RadioButton RadAddToRole;

	protected RadioButton RadAddToGroup;

	protected HtmlGenericControl SharingDialogCore;

	protected HtmlGenericControl GetLinksDialogCore;

	protected HtmlGenericControl SharedWithDlgCore;

	protected PlaceHolder PanelShowHideMoreOptions;

	protected PlaceHolder PanelViewGroupPerm;

	protected PlaceHolder PanelCannotAddUserToRoleNoPerm;

	protected PlaceHolder PanelCannotAddUserToRoleInheritedPerm;

	protected InputFormSection IfsGivePermissions;

	protected PlaceHolder PanelGivePermissions;

	protected Label Label_Aclinv_PageDesc;

	protected HtmlGenericControl WelcomeAreaFormSection;

	protected HtmlGenericControl divWelcomeMessage;

	protected InputFormCheckBoxListValidator ValCblRoles;

	protected PlaceHolder PanelPictureLibraryNote;

	protected PlaceHolder PanelSimplifiedRoleSelector;

	protected DropDownList DdlSimplifiedRoles;

	protected HtmlTableCell tabsTD;

	protected HtmlTableCell tabCenter;

	protected HtmlGenericControl lnkShrItem;

	protected HtmlGenericControl lnkSharedWithDlgItem;

	protected HtmlGenericControl lnkGetLnkItem;

	protected Panel sharingDialogMainContentRegion;

	protected HtmlGenericControl mainAclinv;

	protected InputFormCheckBoxList cblRoles;

	protected CustomValidator CusValNoPermissionToInviteGroups;

	protected RequiredFieldValidator ReqValJustification;

	protected RequiredFieldValidator ReqValGroup;

	protected CustomValidator CusValGroup;

	protected RequiredFieldValidator ReqValEmailSubject;

	protected override bool SupportsReadOnlySite => false;

	public override string PageToRedirectOnCancel => CUtil.StrGetWebRelativePath(((Control)(object)this).Page) + m_sharingObj.PageToRedirectOnCancel;

	internal ObjectSharingSettings Settings => m_sharingObj.Settings;

	internal PickerSettings PickerSettings => ((SharingBase)m_sharingObj).PickerSettings;

	protected override void OnInit(EventArgs e)
	{
		int num = SPRequestParameterUtility.TryGetValue<int>(((Control)(object)this).Context.Request, "GroupId");
		m_sharingObj = SPWeb.GetObjectSharingContext(SPHttpUtility.UrlPathDecode(SPAlternateUrl.ContextUri.AbsoluteUri, true), num, false);
	}

	protected override void OnPreRender(EventArgs e)
	{
		ObjectSharingSettings settings = m_sharingObj.Settings;
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			string text = "\"" + SPHttpUtility.EcmaScriptStringLiteralEncode(string.Join("\",\"", (IEnumerable<SharingPermissionInformation>)settings.SharingPermissions)) + "\"";
			SPPageContentManager.RegisterArrayDeclaration((Page)(object)this, "SharingPermissions", text);
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DLPSharingTips))
			{
				ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "sharing.js", false);
			}
		}
		else
		{
			SPPageContentManager.RegisterArrayDeclaration((Page)(object)this, "AddToGroupEmailSubjectLines", settings.SharePointSettings.AddToGroupEmailSubjectLines);
			SPPageContentManager.RegisterArrayDeclaration((Page)(object)this, "AddToRoleEmailSubjectLines", settings.SharePointSettings.AddToRoleEmailSubjectLines);
		}
		ScriptLink.RegisterOnDemand((Control)(object)this, ((Control)(object)this).Page, "inplview", "inplview.js", false);
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		if (!SPUtilityInternal.IsUserAuthenticated)
		{
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
		ObjectSharingSettings settings = m_sharingObj.Settings;
		if (!((Page)(object)this).IsPostBack)
		{
			Label_Aclinv_PageDesc.Text = settings.SharePointSettings.Label_Aclinv_PageDescText;
			ConfigurePicker();
			SetRolesAndGroups();
			SetPropagateAcl();
			SetEmail();
		}
		((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)((SharingBase)m_sharingObj).Securable;
		CheckRights();
		int num = SPRequestParameterUtility.TryGetValue<int>(((Page)(object)this).Request, "tts");
		ConfigureTabs(num);
		if (settings.SharePointSettings.IntendedForSharing && (!m_sharingObj.TabbedDialogEnabled || num == 0) && !settings.CanShareFolder)
		{
			SPSharingUtility.RegisterSharingLockdownScript(((Control)(object)this).Page, ((UnsecuredLayoutsPageBase)this).Web, mainAclinv);
			settings.SharePointSettings.ShouldShowLockdownSharingPage = true;
		}
	}

	protected override void Render(HtmlTextWriter writer)
	{
		if (IsMobileView() && mainAclinv != null)
		{
			mainAclinv.Attributes.Add("class", "ms-aclinv-mobile");
		}
		((UnsecuredLayoutsPageBase)this).Render(writer);
	}

	private void SetEmail()
	{
		ObjectSharingSettings settings = m_sharingObj.Settings;
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			PanelSendEmail.Visible = settings.CanSendEmail;
			PanelEmailBody.Visible = settings.CanSendEmail;
		}
		else
		{
			((Control)(object)ifsSendEmail).Visible = settings.SharePointSettings.ifsSendEmailVisible;
		}
		((TextBox)(object)txtEmailSubject).Text = settings.SharePointSettings.txtEmailSubjectText;
	}

	private void SetPropagateAcl()
	{
		if (PanelPropagateAcl != null)
		{
			if (((SharingBase)m_sharingObj).SupportAclPropagation)
			{
				PanelPropagateAcl.Visible = true;
				chkAclPropagation.Checked = true;
			}
			else
			{
				PanelPropagateAcl.Visible = false;
				chkAclPropagation.Checked = false;
			}
		}
	}

	private bool ShouldSendEmail()
	{
		if (!SPUtility.IsCompatibilityLevel15Up)
		{
			if (((Control)(object)chkSendEmail).Visible)
			{
				return ((CheckBox)(object)chkSendEmail).Checked;
			}
			return false;
		}
		if (chkSendEmailv15.Visible)
		{
			return chkSendEmailv15.Checked;
		}
		return false;
	}

	private void ConfigureTabs(int tabToShow)
	{
		bool flag = false;
		if (m_sharingObj.TabbedDialogEnabled)
		{
			ULS.SendTraceTag(5849879u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "Aclinv Tabbed Sharing dialog start.");
			int num = 3;
			StringBuilder stringBuilder = new StringBuilder("Tabs enabled: ");
			if (!m_sharingObj.SharedWithEnabled)
			{
				lnkSharedWithDlgItem.Visible = false;
				if (SharedWithDlgCore != null)
				{
					SharedWithDlgCore.Visible = false;
				}
				num--;
			}
			else
			{
				stringBuilder.Append("SharedWith ");
			}
			if (!m_sharingObj.ShareByLinkUIEnabled)
			{
				lnkGetLnkItem.Visible = false;
				if (GetLinksDialogCore != null)
				{
					GetLinksDialogCore.Visible = false;
				}
				num--;
			}
			else
			{
				stringBuilder.Append("GetLinks ");
			}
			if (!m_sharingObj.Settings.CanShareFolder)
			{
				lnkShrItem.Visible = false;
				num--;
				ULS.SendTraceTag(6160449u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "Aclinv Disabled Invite tab - Cannot share folders while limited access lockdown is enabled on this site.");
			}
			else
			{
				stringBuilder.Append("InvitePeople ");
			}
			ULS.SendTraceTag(6160450u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "AclInv Number of tabs enabled: {0}. {1}", new object[2]
			{
				num,
				stringBuilder.ToString()
			});
			tabsTD.Visible = false;
			if (num >= 2)
			{
				flag = true;
				divWelcomeMessage.Visible = false;
				tabsTD.Visible = true;
				tabCenter.Visible = true;
				sharingDialogMainContentRegion.Attributes.Add("class", "ms-aclinv-mainPanel-tabbedMode");
			}
			if (tabToShow == 1 && !((Page)(object)this).IsPostBack)
			{
				string text = "setTimeout(ShowGetLinksTab, 0);";
				SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(Share), "ShowTab", text);
			}
			else if (m_sharingObj.SharedWithEnabled && tabToShow == 2 && !((Page)(object)this).IsPostBack)
			{
				ULS.SendTraceTag(5849880u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "Aclinv Shared With tab start.");
				string text2 = "setTimeout(ShowSharedWithTab, 0);";
				SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(Share), "ShowTab", text2);
				ULS.SendTraceTag(5849881u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "Aclinv Shared With tab success.");
			}
			ULS.SendTraceTag(5849882u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "Aclinv Tabbed Sharing dialog success");
		}
		if (!flag)
		{
			tabsTD.Visible = false;
			tabCenter.Visible = false;
		}
	}

	public override void Validate()
	{
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			CusValNoPermissionToInviteGroups.Enabled = m_sharingObj.AccessRequestMode;
			ReqValGroup.Enabled = true;
			CusValGroup.Enabled = true;
		}
		else
		{
			((WebControl)(object)ValCblRoles).Enabled = RadAddToRole.Checked;
			ReqValEmailSubject.Enabled = ((CheckBox)(object)chkSendEmail).Checked;
			ReqValGroup.Enabled = RadAddToGroup.Checked;
			CusValGroup.Enabled = RadAddToGroup.Checked;
		}
		((Page)(object)this).Validate();
	}

	public void CusValNoPermissionToInviteGroups_ServerValidate(object sender, ServerValidateEventArgs args)
	{
		args.IsValid = m_sharingObj.CusValNoPermissionToInviteGroups_ServerValidate(GetResolvedEntities());
	}

	public void CusValGroup_ServerValidate(object sender, ServerValidateEventArgs args)
	{
		bool flag = !SPUtility.IsCompatibilityLevel15Up && RadAddToGroup.Checked;
		args.IsValid = m_sharingObj.CusValGroup_ServerValidate(flag, GetRoleValue());
	}

	private string GetMyPermissionsPageUrl()
	{
		return CUtil.StrGetWebRelativePath(((Control)(object)this).Page) + "MyPermissions.aspx";
	}

	private void RedirectToPage(string page, bool useSource, string responseScript)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		SPRedirectFlags val = (SPRedirectFlags)65;
		if (useSource)
		{
			val = (SPRedirectFlags)(val | 0x10);
		}
		if (((UnsecuredLayoutsPageBase)this).IsDialogMode)
		{
			string empty = string.Empty;
			SPUtility.DetermineRedirectUrl(page, val, ((Control)(object)this).Context, (string)null, ref empty);
			string text = "<script type='text/javascript'>";
			if (responseScript != null)
			{
				text += responseScript;
			}
			text = text + "window.frameElement.commitPopup('" + empty + "');</script>";
			((Control)(object)this).Context.Response.Write(text);
			((Control)(object)this).Context.Response.Flush();
			((Control)(object)this).Context.Response.End();
		}
		else
		{
			SPUtility.Redirect(page, val, ((Control)(object)this).Context);
		}
	}

	private ArrayList GetResolvedEntities()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		ArrayList resolvedEntities;
		if (!SPUtility.IsCompatibilityLevel15Up)
		{
			resolvedEntities = ((EntityEditor)userPicker).ResolvedEntities;
		}
		else
		{
			resolvedEntities = peoplePicker.ResolvedEntities;
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50))
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (PickerEntity item in resolvedEntities)
				{
					PickerEntity val = item;
					stringBuilder.Append((string)val.EntityData[PeopleInfo.Email] + ";");
				}
				ULS.SendTraceTag(5849883u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "AclInv::GetPickerResolvedEntities: Resolved Entities email addresses: {0}", new object[1] { stringBuilder.ToString() });
			}
		}
		return resolvedEntities;
	}

	private string GetRoleValue()
	{
		bool flag = SPUtility.IsSimplifiedSiteSharingEnabled();
		ObjectSharingSettings settings = m_sharingObj.Settings;
		ListItem listItem = ((m_sharingObj.HasStandardRoles || (flag && settings.SimplifiedRoles.Count > 0)) ? DdlSimplifiedRoles.SelectedItem : DdlGroup.SelectedItem);
		return listItem.Value;
	}

	private void ConfigurePicker()
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		PickerSettings pickerSettings = ((SharingBase)m_sharingObj).PickerSettings;
		string value = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Context.Request, "users");
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			peoplePicker.PrincipalAccountType = pickerSettings.PrincipalAccountType;
			peoplePicker.AllowEmailAddresses = pickerSettings.AllowEmailAddresses;
			peoplePicker.AllowOnlyEmailAddresses = pickerSettings.AllowOnlyEmailAddresses;
			if (pickerSettings.VisibleSuggestions > 0)
			{
				peoplePicker.VisibleSuggestions = pickerSettings.VisibleSuggestions;
			}
			peoplePicker.PrincipalSource = pickerSettings.PrincipalSource;
			if (!string.IsNullOrEmpty(value))
			{
				peoplePicker.InitialUserAccounts = value;
			}
			peoplePicker.PickerQuerySettings = pickerSettings.QuerySettings;
		}
		else
		{
			userPicker.SelectionSet = pickerSettings.SelectionSet;
			userPicker.AcceptAnyEmailAddresses = pickerSettings.AcceptAnyEmailAddresses;
			if (!string.IsNullOrEmpty(value))
			{
				userPicker.CommaSeparatedAccounts = value;
			}
			((EntityEditor)userPicker).SetFocus();
		}
	}

	private void SetRolesAndGroups()
	{
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_032f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0335: Invalid comparison between Unknown and I4
		ObjectSharingSettings settings = m_sharingObj.Settings;
		PanelPictureLibraryNote.Visible = settings.IsPictureLibrary;
		foreach (string key in settings.SimplifiedRoles.Keys)
		{
			ListItem listItem = new ListItem(key, settings.SimplifiedRoles[key]);
			listItem.Selected = settings.SharePointSettings.SelectedGroup != null && settings.SharePointSettings.SelectedGroup.Equals(settings.SimplifiedRoles[key], StringComparison.OrdinalIgnoreCase);
			DdlSimplifiedRoles.Items.Add(listItem);
		}
		if (settings.PermissionInformationCollection.Count == 0 && !SPUtility.IsCompatibilityLevel15Up)
		{
			PanelViewGroupPerm.Visible = false;
		}
		if ((int)((SharingBase)m_sharingObj).UIMode != 0 || DdlSimplifiedRoles.Items.Count == 0)
		{
			foreach (SharingPermissionInformation item4 in settings.PermissionInformationCollection)
			{
				ListItem listItem2 = new ListItem(item4.PermissionName, item4.PermissionId);
				listItem2.Selected = settings.SharePointSettings.SelectedGroup != null && settings.SharePointSettings.SelectedGroup.Equals(item4.PermissionId, StringComparison.OrdinalIgnoreCase);
				DdlGroup.Items.Add(listItem2);
			}
			if (DdlGroup.Items.Count == 0)
			{
				ListItem item = new ListItem(SPResource.GetString("DropDownListNoneValue", new object[0]), string.Empty);
				DdlGroup.Items.Add(item);
			}
		}
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			if (!settings.CanSendEmail && DdlGroup.Items.Count == 0)
			{
				PanelShowHideMoreOptions.Visible = false;
			}
			PanelSimplifiedRoleSelector.Visible = settings.SharePointSettings.PanelSimplifiedRoleSelectorVisible;
			PanelRequireSignIn.Visible = settings.CanSendEmail && settings.CanSendLink;
			chkRequireSignIn.Text = settings.SharePointSettings.chkRequireSignInText;
			PanelGivePermissions.Visible = settings.SharePointSettings.PanelGivePermissionsVisible;
		}
		else
		{
			((Control)(object)IfsGivePermissions).Visible = settings.SharePointSettings.IfsGivePermissionsVisible;
			RadAddToGroup.Enabled = m_sharingObj.GroupsAvailable;
			RadAddToRole.Checked = !m_sharingObj.AddToGroup && m_sharingObj.GroupsAvailable;
			RadAddToGroup.Checked = !RadAddToRole.Checked;
		}
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			return;
		}
		if (!m_sharingObj.CanGrantPermission)
		{
			((Control)(object)cblRoles).Visible = false;
			RadAddToRole.Enabled = false;
			RadAddToRole.Checked = false;
			if (!((SharingBase)m_sharingObj).Securable.HasUniqueRoleAssignments)
			{
				PanelCannotAddUserToRoleInheritedPerm.Visible = true;
			}
			else
			{
				PanelCannotAddUserToRoleNoPerm.Visible = true;
			}
			return;
		}
		if (SPUtility.IsSimplifiedSiteSharingEnabled())
		{
			foreach (SharingPermissionInformation item5 in settings.PermissionInformationCollection)
			{
				if ((int)item5.PermissionKind == 1)
				{
					ListItem item2 = new ListItem(item5.PermissionName, item5.PermissionId);
					((ListControl)(object)cblRoles).Items.Add(item2);
				}
			}
			return;
		}
		foreach (string key2 in settings.Roles.Keys)
		{
			ListItem item3 = new ListItem(key2, settings.Roles[key2]);
			((ListControl)(object)cblRoles).Items.Add(item3);
		}
	}

	public bool AclPageAccessRequestMode()
	{
		return m_sharingObj.AclPageAccessRequestMode();
	}

	public string AclPageAddToGroupModeName()
	{
		return m_sharingObj.AclPageAddToGroupModeName();
	}

	public string AclPageInheritingWebLink()
	{
		return m_sharingObj.AclPageInheritingWebLink();
	}

	public bool AclPagePermissionsOnlyMode()
	{
		return m_sharingObj.AclPagePermissionsOnlyMode();
	}

	public void AclPageTitle()
	{
		SPHttpUtility.NoEncode((object)m_sharingObj.GetPageTitle(), ((Control)(object)this).Context.Response.Output);
	}

	public string AclPageWebLink()
	{
		return m_sharingObj.AclPageWebLink();
	}

	public string AclPageItemName()
	{
		return m_sharingObj.AclPageItemName();
	}

	public string AclPageItemID()
	{
		return m_sharingObj.AclPageItemID();
	}

	public string AclPageListID()
	{
		return m_sharingObj.AclPageListID();
	}

	public bool AclPageCanManageLink()
	{
		return m_sharingObj.AclPageCanManageLink();
	}

	public string AclPageSharingInformation()
	{
		return m_sharingObj.AclPageSharingInformation();
	}

	public string AclPageUserDisp()
	{
		return m_sharingObj.Settings.SharePointSettings.UserDisplayUrl;
	}

	public bool AclShowExternalSharingWarning()
	{
		return m_sharingObj.Settings.ShowExternalSharingWarning;
	}

	public bool IsMobileView()
	{
		if (!string.IsNullOrWhiteSpace(SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "objURL")))
		{
			return true;
		}
		return false;
	}

	public void CheckRights()
	{
		((LayoutsPageBase)this).CheckRights();
	}
}
