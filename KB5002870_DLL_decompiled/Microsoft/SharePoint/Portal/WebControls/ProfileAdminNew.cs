using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ProfileAdminNew : ProfileUI
{
	private ProfileBase m_parentProfile;

	private ProfileManagerBase m_profileManager;

	public ProfileAdminNew()
	{
		try
		{
			HttpRequest request = HttpContext.Current.Request;
			string text = string.Empty;
			if (SPRequestParameterUtility.GetValue<string>(request, "q") != null)
			{
				text = "?q=" + SPHttpUtility.UrlKeyValueEncode(SPRequestParameterUtility.GetValue<string>(request, "q"));
				if (SPRequestParameterUtility.GetValue<string>(request, "ConsoleView") != null)
				{
					text = text + "&ConsoleView=" + SPHttpUtility.UrlKeyValueEncode(SPRequestParameterUtility.GetValue<string>(request, "ConsoleView"));
				}
			}
			if (SPRequestParameterUtility.GetValue<string>(request, "ParentID") != null && SPRequestParameterUtility.GetValue<string>(request, "ParentType") != null)
			{
				long value = SPRequestParameterUtility.GetValue<long?>(request, "ParentID").Value;
				if (SPRequestParameterUtility.GetValue<string>(request, "ParentType").Equals(ProfileType.Organization.ToString(), StringComparison.InvariantCultureIgnoreCase))
				{
					m_profileManager = new OrganizationProfileManager();
					m_parentProfile = (m_profileManager as OrganizationProfileManager).GetOrganizationProfile(value);
				}
				else if (SPRequestParameterUtility.GetValue<string>(request, "ParentType").Equals(ProfileType.User.ToString(), StringComparison.InvariantCultureIgnoreCase))
				{
					m_profileManager = new UserProfileManager(ProfileUI.CurrentApplicationProxy, ProfileUI.CurrentPartitionId);
					m_parentProfile = (m_profileManager as UserProfileManager).GetUserProfile(value);
				}
			}
			if (SPRequestParameterUtility.GetValue<string>(request, "RedirectToProfileOnSave") != null)
			{
				base.RedirectToProfileOnSave = SPRequestParameterUtility.GetValue<bool?>(request, "RedirectToProfileOnSave").Value;
			}
			base.DefaultReturnUrl = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.LayoutsPageWithSubWebAndTenantCheck, "ProfMngr.aspx") + text;
			base.ShowMappedIcon = true;
			base.IsEditMode = true;
			base.IsNewMode = true;
			base.IgnoreIsEditableFlags = true;
			base.IgnoreLoadedProfile = true;
			base.FirstPageElementId = "SettingsOrReturnURL";
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1890372u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileAdminNew: Unhandled exception inside constructor: " + ex.ToString());
			throw;
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		base.OnPreRender(e);
		if (!Page.IsPostBack)
		{
			PeopleEditor val = (PeopleEditor)FindControl(m_strPropertyEditPrefix_Id + FixPropertyNameID("AccountName"));
			if (val != null)
			{
				SPPageContentManager.RegisterStartupScript(Page, GetType(), "FirstFocus", "\r\n                    function setFirstFocus()\r\n                    {\r\n                        var accountName=document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(((Control)(object)val).ClientID + "_upLevelDiv") + "');\r\n                        if(accountName!=null)\r\n                            accountName.focus();\r\n                    }\r\n                    setTimeout('setFirstFocus()', 1000);\r\n                    ");
			}
		}
	}

	protected override void Save_Click(object sender, ToolBarButtonClickEventArgs e)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Expected O, but got Unknown
		try
		{
			HttpRequest request = HttpContext.Current.Request;
			ProfileBase profileBase = null;
			ProfileSubtypeProperty prop = null;
			PeopleEditor val = (PeopleEditor)FindControl(m_strPropertyEditPrefix_Id + FixPropertyNameID("AccountName"));
			string accountName = null;
			if (val != null)
			{
				((EntityEditor)val).Validate();
				if (((EntityEditor)val).ResolvedEntities.Count == 0)
				{
					prop = objLoader.GetProperty("AccountName").SubtypeProperty;
					SetFormError((LocStringId)1986);
					SetValidationError(prop, (LocStringId)2012);
				}
				else
				{
					accountName = (string)val.Accounts[0];
				}
			}
			if (IsFormError())
			{
				return;
			}
			try
			{
				string text = _GetSelectedSubtypeName();
				if (string.IsNullOrEmpty(text))
				{
					text = ProfileSubtypeManager.GetDefaultProfileName(objLoader.Type);
				}
				if (objLoader.Type == ProfileType.Organization)
				{
					ProfileSubtype profileSubtype = objLoader.ProfileManager.ProfileSubtypeManager.GetProfileSubtype(text);
					ProfilesEditor profilesEditor = (ProfilesEditor)(object)FindControl(m_strPropertyEditPrefix_Id + FixPropertyNameID("SPS-Parent"));
					if (profilesEditor != null)
					{
						List<ProfileBase> profiles = profilesEditor.Profiles;
						if (profiles.Count > 0)
						{
							m_parentProfile = profiles[0];
						}
					}
					profileBase = ((OrganizationProfileManager)objLoader.LoadedProfileManager).CreateOrganizationProfile(profileSubtype, m_parentProfile);
				}
				else if (objLoader.Type == ProfileType.User)
				{
					string text2 = SPRequestParameterUtility.GetValue<string>(request, m_strPropertyEditPrefix_ClientId + "PreferredName", (SPRequestParameterSource)1);
					if (string.IsNullOrEmpty(text2))
					{
						PickerEntity val2 = (PickerEntity)((EntityEditor)val).ResolvedEntities[0];
						if (val2 != null)
						{
							text2 = val2.DisplayText;
						}
					}
					profileBase = objLoader.ProfileManager.CreateUserProfile(accountName, text2);
				}
			}
			catch (UserExistsException)
			{
				SetFormError((LocStringId)1985);
			}
			catch (UnauthorizedAccessException)
			{
				SetFormError((LocStringId)2023);
			}
			catch (UserNotFoundException)
			{
				SetFormError();
				SetValidationError(prop, (LocStringId)1987);
			}
			catch (UserNameFormatException)
			{
				SetFormError();
				if (objLoader.ProfileManager.AccountNameFormat.Equals(UserFormat.NTAccountName))
				{
					SetValidationError(prop, (LocStringId)2013);
				}
				else if (objLoader.ProfileManager.AccountNameFormat.Equals(UserFormat.UserPrincipalName))
				{
					SetValidationError(prop, (LocStringId)2014);
				}
			}
			catch
			{
				SetFormError((LocStringId)1988);
			}
			if (IsFormError())
			{
				return;
			}
			if (SaveProfile(profileBase, bIgnoreEmpty: true))
			{
				string empty = string.Empty;
				empty = ((!base.RedirectToProfileOnSave) ? base.ReturnUrl : profileBase.PublicUrl.ToString());
				empty = ProfileUI.GetFullReturnUrl(empty);
				SPUtility.Redirect(empty, (SPRedirectFlags)64, HttpContext.Current);
			}
			if (!IsFormError())
			{
				return;
			}
			try
			{
				objLoader.LoadedProfileManager.RemoveProfile(profileBase);
			}
			catch
			{
			}
		}
		catch (Exception ex5)
		{
			ULS.SendTraceTag(1890373u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileAdminNew: Unhandled exception inside Save_Click: " + ex5.ToString());
			throw;
		}
	}
}
