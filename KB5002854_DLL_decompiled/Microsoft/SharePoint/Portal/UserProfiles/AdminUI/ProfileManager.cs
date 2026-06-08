using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.Office.Server.WebControls.UserProfileHelper;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.UserProfiles.AdminUI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ProfileManager : ProfileAdminPage
{
	protected PageLevelError PageLevelError;

	protected LabelLoc lblNumProfiles;

	protected LabelLoc lblFilterNumProfiles;

	protected LabelLoc lblPageDescription;

	protected ButtonLoc btnFind;

	protected TextBoxLoc txtSearch;

	protected ProfileQueryUsers ProfileQuery;

	protected bool m_ShowActive;

	private ProfileType m_propProfileType;

	private UserProfileManager m_upManager;

	protected override void OnLoad(EventArgs e)
	{
		string value = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "ConsoleView");
		if (value == null || StringSupport.StringCompareInvariantCulture(value, "Active", ignoreCase: true) == 0)
		{
			m_ShowActive = true;
		}
		else
		{
			m_ShowActive = false;
		}
		ProfileQuery.bShowActive = m_ShowActive;
		if (m_propProfileType == ProfileType.Organization)
		{
			PageTitle1.LocId = (LocStringId)1826;
			PageHeader1.LocId = (LocStringId)1826;
			lblPageDescription.Text = StringResourceManager.GetString((LocStringId)1833);
		}
		if (PeopleSetup.OnlyBasicFeaturesInstalled() && m_propProfileType == ProfileType.User)
		{
			lblPageDescription.Text = StringResourceManager.GetString((LocStringId)1832);
		}
		try
		{
			m_upManager = ProfileAdminPage.CurrentUserProfileManager;
			SiteContext currentSiteContext = ProfileAdminPage.CurrentSiteContext;
			ProfileSubtypeProperty propertyByName = m_upManager.DefaultProfileSubtypeProperties.GetPropertyByName("AccountName");
			ProfileSubtypeProperty propertyByName2 = m_upManager.DefaultProfileSubtypeProperties.GetPropertyByName("PreferredName");
			ProfileSubtypeProperty propertyByName3 = m_upManager.DefaultProfileSubtypeProperties.GetPropertyByName("WorkEmail");
			txtSearch.MaxLength = min(propertyByName.CoreProperty.Length, min(propertyByName2.CoreProperty.Length, propertyByName3.CoreProperty.Length));
			if (m_propProfileType == ProfileType.User)
			{
				lblNumProfiles.Text = AdminUIGlobal.ToStringWithNumberFormat(m_upManager.Count, currentSiteContext, 0);
			}
			else
			{
				OrganizationProfileManager organizationProfileManager = new OrganizationProfileManager(ProfileAdminPage.CurrentApplicationProxy, ProfileAdminPage.CurrentPartitionId);
				lblNumProfiles.Text = AdminUIGlobal.ToStringWithNumberFormat(organizationProfileManager.Count, currentSiteContext, 0);
			}
		}
		catch
		{
		}
		HandlePostBacks();
		((LayoutsPageBase)this).OnLoad(e);
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (ProfileQuery.TotalMatches >= ((DataResultBase)ProfileQuery).MaxMatchingItemsNumber)
		{
			PageLevelError.ErrorText = string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)1834), new object[1] { AdminUIGlobal.ToStringWithNumberFormat(((DataResultBase)ProfileQuery).MaxMatchingItemsNumber, SiteContext.Current, 0) });
			PageLevelError.Image = PageLevelErrorImage.Warning;
		}
	}

	private int min(int a, int b)
	{
		if (a >= b)
		{
			return b;
		}
		return a;
	}

	protected override void OnPreInit(EventArgs e)
	{
		((LayoutsPageBase)this).OnPreInit(e);
	}

	protected override void OnInit(EventArgs e)
	{
		btnFind.Attributes.Add("onClick", "javascript:" + SPHttpUtility.NoEncode("RestartNumberingAndSubmit") + "();");
		ProfileQuery.StartsWith = txtSearch;
		m_propProfileType = ProfileType.User;
		string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "ProfileType");
		if (value == "Organization")
		{
			m_propProfileType = ProfileType.Organization;
		}
		base.OnInit(e);
	}

	private static string GetSiteUrlHelper(Guid guid)
	{
		UserProfileManager userProfileManager = new UserProfileManager(ProfileAdminPage.CurrentApplicationProxy, ProfileAdminPage.CurrentPartitionId);
		UserProfile userProfile = userProfileManager.GetUserProfile(guid);
		string text = (string)userProfile["PersonalSpace"].Value;
		if (text == null || text.Length <= 0 || text == "SPSSITEERROR")
		{
			throw new UserProfileException(StringResourceManager.GetString((LocStringId)1822));
		}
		return PersonalSpaceGlobal.EnsureTrailingSlash(userProfile.PersonalUrl.AbsoluteUri);
	}

	private void HandlePostBacks()
	{
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Expected O, but got Unknown
		if (!((Control)(object)this).Page.IsPostBack)
		{
			return;
		}
		HttpRequest request = HttpContext.Current.Request;
		string text = string.Empty;
		try
		{
			if (!string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(request, "__ParamDelP__", (SPRequestParameterSource)1)))
			{
				text = StringResourceManager.GetString((LocStringId)1821);
				switch (m_propProfileType)
				{
				case ProfileType.User:
				{
					UserProfileManager userProfileManager = new UserProfileManager(ProfileAdminPage.CurrentApplicationProxy, ProfileAdminPage.CurrentPartitionId);
					userProfileManager.RemoveUserProfile(SPRequestParameterUtility.GetValue<Guid?>(request, "__ParamDelP__", (SPRequestParameterSource)1).Value);
					break;
				}
				case ProfileType.Organization:
					RemoveOrgProfile(SPRequestParameterUtility.GetValue<Guid?>(request, "__ParamDelP__", (SPRequestParameterSource)1).Value);
					break;
				}
			}
			else if (!string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(request, "__ParamMngPS__", (SPRequestParameterSource)1)))
			{
				text = StringResourceManager.GetString((LocStringId)1822);
				string siteUrlHelper = GetSiteUrlHelper(SPRequestParameterUtility.GetValue<Guid?>(request, "__ParamMngPS__", (SPRequestParameterSource)1).Value);
				string text2 = "_layouts/settings.aspx";
				SPUtility.Redirect(siteUrlHelper + text2, (SPRedirectFlags)66, HttpContext.Current);
			}
			else if (!string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(request, "__ParamAddPSOwners__", (SPRequestParameterSource)1)))
			{
				text = StringResourceManager.GetString((LocStringId)1822);
				string siteUrlHelper2 = GetSiteUrlHelper(SPRequestParameterUtility.GetValue<Guid?>(request, "__ParamAddPSOwners__", (SPRequestParameterSource)1).Value);
				SPSite val = new SPSite(siteUrlHelper2);
				try
				{
					if (ProfileAdminPage.IsTenantAdmin)
					{
						string resourceFileUrl = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.LayoutsPageWithSubWeb, "TA_SiteCollectionOwnersDialog.aspx");
						resourceFileUrl = UrlUtility.SafeAppendQueryStringParameter(resourceFileUrl, "site", siteUrlHelper2);
						string text3 = "function ShowAddOwnerDialog() { \r\n                                var showDialog = function() {\r\n                                    var href = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(resourceFileUrl) + "';\r\n                                    var dialogOptions = {width:640, height:340};\r\n                                    dialogOptions.title = SP.Res.tenantAdmin_SiteCollectionOwnersDialogTitle;\r\n                                    SP.SOD.executeFunc('sp.ui.dialog.js', 'SP.UI.ModalDialog.commonModalDialogOpen', function() { SP.UI.ModalDialog.commonModalDialogOpen(href, dialogOptions, null, null); });\r\n                                };\r\n                                SP.SOD.executeFunc('sp.res.resx', 'SP.Res.tenantAdmin_SiteCollectionOwnersDialogTitle', showDialog);\r\n                            }\r\n                            _spBodyOnLoadFunctionNames.push('ShowAddOwnerDialog');";
						SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "__ADDOWNERDLG__", text3);
					}
					else
					{
						string strUrl = "/_admin/owners.aspx";
						strUrl = UrlUtility.SafeAppendQueryStringParameter(strUrl, "SiteId", val.ID.ToString());
						SPUtility.Redirect(strUrl, (SPRedirectFlags)66, HttpContext.Current);
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
		}
		catch (UserNotFoundException)
		{
			PageLevelError.ErrorText = StringResourceManager.GetString((LocStringId)2034);
		}
		catch (RemoveUserFailedException)
		{
			PageLevelError.ErrorText = StringResourceManager.GetString((LocStringId)2034);
		}
		catch (FileNotFoundException)
		{
			PageLevelError.ErrorText = StringResourceManager.GetString((LocStringId)5425);
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(929593703u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "ProfileQueryUsers.HandlePostBacks(): {0}.", ex4);
			if (!string.IsNullOrEmpty(text))
			{
				PageLevelError.ErrorText = text;
			}
		}
		if (string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(request, "__ParamDelC__", (SPRequestParameterSource)1)))
		{
			return;
		}
		string value = SPRequestParameterUtility.GetValue<string>(request, "cbCheckedUsers", (SPRequestParameterSource)1);
		if (value == null || value.Length <= 0)
		{
			return;
		}
		bool flag = true;
		int num = 0;
		checked
		{
			while (flag)
			{
				int num2 = value.IndexOf(",", num);
				if (num2 == -1)
				{
					num2 = value.Length;
					flag = false;
				}
				string text4 = value.Substring(num, num2 - num);
				num = num2 + 1;
				try
				{
					switch (m_propProfileType)
					{
					case ProfileType.User:
					{
						UserProfileManager userProfileManager2 = new UserProfileManager(ProfileAdminPage.CurrentApplicationProxy, ProfileAdminPage.CurrentPartitionId);
						userProfileManager2.RemoveUserProfile(new Guid(text4));
						break;
					}
					case ProfileType.Organization:
						RemoveOrgProfile(new Guid(text4));
						break;
					}
				}
				catch (Exception ex5)
				{
					ULS.SendTraceTag(929593704u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Failed to delete user id '{0}': {1}.", text4, ex5);
				}
			}
		}
	}

	[Obsolete("This method is no longer supported.")]
	private static void RemoveOrgProfile(Guid profileGuid)
	{
		OrganizationProfileManager organizationProfileManager = new OrganizationProfileManager(ProfileAdminPage.CurrentApplicationProxy, ProfileAdminPage.CurrentPartitionId);
		OrganizationProfile organizationProfile = organizationProfileManager.GetOrganizationProfile(profileGuid);
		if (organizationProfile.Parent != null)
		{
			OrganizationProfile[] children = organizationProfile.GetChildren();
			foreach (OrganizationProfile organizationProfile2 in children)
			{
				organizationProfile2.Parent = organizationProfile.Parent;
				organizationProfile2.Commit();
			}
			organizationProfileManager.RemoveProfile(organizationProfile);
		}
	}
}
