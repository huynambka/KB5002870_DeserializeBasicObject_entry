using System;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

public sealed class MySiteCustomizeSiteActionsAndQuickLaunch : SPControl
{
	private UserProfile Profile { get; set; }

	private UserProfile MyProfile { get; set; }

	private SPWeb PersonalWeb { get; set; }

	private SPSite PersonalSite { get; set; }

	private string PersonalSiteUrl { get; set; }

	private bool IsViewListsPage
	{
		get
		{
			if (((Control)(object)this).Page is LayoutsPageBase)
			{
				return "ASP._layouts_15_viewlsts_aspx".Equals(((Control)(object)this).Page.GetType().FullName, StringComparison.Ordinal);
			}
			return false;
		}
	}

	internal bool ShouldRegisterProfileHeaderScript
	{
		get
		{
			if (IsViewListsPage)
			{
				if (Profile != null && !Profile.IsSelf)
				{
					return !SPRequestParameterUtility.TryGetValue<bool>(((Control)(object)this).Page.Request, "MaintainUserChrome");
				}
				return false;
			}
			return false;
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Expected O, but got Unknown
		((Control)this).OnPreRender(e);
		if (((Control)(object)this).Page is PersonalWebPartPage personalWebPartPage)
		{
			Profile = personalWebPartPage.Profile;
			MyProfile = personalWebPartPage.MyProfile;
			if (Profile != null && MyProfile != null)
			{
				if (Profile.IsSelf)
				{
					PersonalSiteUrl = personalWebPartPage.PersonalSiteUrl;
					PersonalWeb = personalWebPartPage.PersonalWeb;
				}
				else
				{
					PersonalSite = MyProfile.GetPersonalSite(GetPersonalSiteOptions.None);
					if (PersonalSite != null)
					{
						PersonalSiteUrl = MyProfile.MakePersonalSiteUrl();
						PersonalWeb = PersonalSite.OpenWeb(PersonalSite.ServerRelativeUrl, (SPSiteOpenWebOptions)0);
					}
				}
			}
			else
			{
				ULS.SendTraceTag(4235989u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "User Profile loading error");
			}
		}
		else
		{
			try
			{
				ProfilePropertyLoader profilePropertyLoader;
				if (IsViewListsPage)
				{
					profilePropertyLoader = new ProfilePropertyLoader();
					((Control)(object)this).Controls.Add(profilePropertyLoader);
				}
				else
				{
					profilePropertyLoader = ProfilePropertyLoader.FindLoader(((Control)(object)this).Page);
				}
				if (profilePropertyLoader != null)
				{
					Profile = profilePropertyLoader.ProfileLoaded;
					MyProfile = profilePropertyLoader.ProfileCurrentUser;
				}
				else
				{
					ProfileLoader profileLoader = ProfileLoader.GetProfileLoader();
					if (profileLoader != null)
					{
						profileLoader.LoadFullProfile = true;
						Profile = profileLoader.GetUserProfile();
						MyProfile = Profile;
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4235990u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "User Profile loading error: {0}.", ex);
			}
			if (Profile != null)
			{
				PersonalSiteUrl = MyProfile.MakePersonalSiteUrl();
				SPSite personalSite = MyProfile.GetPersonalSite(GetPersonalSiteOptions.None);
				if (personalSite != null)
				{
					try
					{
						SuppressAccessDeniedRedirectInScope val = new SuppressAccessDeniedRedirectInScope();
						try
						{
							PersonalWeb = personalSite.OpenWeb(personalSite.ServerRelativeUrl, (SPSiteOpenWebOptions)1);
						}
						finally
						{
							((IDisposable)val)?.Dispose();
						}
					}
					catch (UnauthorizedAccessException)
					{
					}
				}
			}
		}
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			CustomizeSiteActions();
			CustomizeQuickLaunch();
			if (ShouldRegisterProfileHeaderScript)
			{
				PersonalWebPartPage.RegisterProfileHeaderScript(Profile, ((Control)(object)this).Page);
			}
		}
	}

	private void CustomizeSiteActions()
	{
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
		if (contextWeb == null || PersonalWeb == null)
		{
			return;
		}
		SiteActions current = SiteActions.GetCurrent(((Control)(object)this).Page);
		if (current == null)
		{
			return;
		}
		string text = "?Source=" + SPHttpUtility.UrlKeyValueEncode(SPAlternateUrl.ContextUri.ToString());
		string text2 = SPUrlUtility.CombineUrl(PersonalSiteUrl, SPUtility.ContextLayoutsFolder);
		int menuGroupId = 200;
		int num = 230;
		foreach (Control control in ((Control)(object)((ToolBarMenuButton)current).MenuTemplateControl).Controls)
		{
			MenuItemTemplate val = (MenuItemTemplate)(object)((control is MenuItemTemplate) ? control : null);
			if (val == null)
			{
				continue;
			}
			if (contextWeb.WebTemplateId == 21)
			{
				if (string.Equals(((Control)(object)val).ID, "MenuItem_EditPage", StringComparison.OrdinalIgnoreCase))
				{
					((Control)(object)val).Visible = false;
				}
				else if (string.Equals(((Control)(object)val).ID, "MenuItem_Create", StringComparison.OrdinalIgnoreCase))
				{
					((Control)(object)val).Visible &= contextWeb.Site.WebApplication.IsUserLicensedForEntity("MySites");
				}
			}
			else if (!SPUtility.IsCompatibilityLevel15Up || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DonMTSettingsLinkBlock) || contextWeb.Site.WebApplication.IsUserLicensedForEntity("MySites"))
			{
				if (string.Equals(((Control)(object)val).ID, "MenuItem_Create", StringComparison.OrdinalIgnoreCase))
				{
					val.ClientOnClickNavigateUrl = SPUrlUtility.CombineUrl(text2, "addanapp.aspx") + text;
					((Control)(object)val).Visible = ((SPSecurableObject)PersonalWeb).DoesUserHavePermissions(val.Permissions);
					val.Permissions = (SPBasePermissions)131072;
				}
				if (string.Equals(((Control)(object)val).ID, "MenuItem_ViewAllSiteContents", StringComparison.OrdinalIgnoreCase))
				{
					val.ClientOnClickNavigateUrl = SPUrlUtility.CombineUrl(text2, "viewlsts.aspx");
					((Control)(object)val).Visible = ((SPSecurableObject)PersonalWeb).DoesUserHavePermissions(val.Permissions);
					val.Permissions = (SPBasePermissions)131072;
				}
				if (string.Equals(((Control)(object)val).ID, "MenuItem_Settings", StringComparison.OrdinalIgnoreCase))
				{
					menuGroupId = val.MenuGroupId;
					num = val.Sequence;
				}
			}
		}
		checked
		{
			if (contextWeb.WebTemplateId == 54 && contextWeb.UserIsSiteAdmin)
			{
				string localizedString = SPUtility.GetLocalizedString("$Resources:spscore,ManageSharedAppsDisplayName", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				string localizedString2 = SPUtility.GetLocalizedString("$Resources:spscore,ManageSharedAppsDescription", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				string text3 = SPUrlUtility.CombineUrl(SPUtility.ContextLayoutsFolder, "/images/allcontent32.png");
				MenuItemTemplate val2 = ((ToolBarMenuButton)current).AddMenuItem("MenuItem_ViewAllSiteContents_ForAdmins", localizedString, text3, localizedString2, "~siteLayouts/viewlsts.aspx", "");
				val2.MenuGroupId = menuGroupId;
				val2.Sequence = num + 1;
			}
		}
	}

	private void CustomizeQuickLaunch()
	{
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Expected O, but got Unknown
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Expected O, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected O, but got Unknown
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		ContentPlaceHolder contentPlaceHolder = (ContentPlaceHolder)((Control)(object)this).Page.Master.FindControl("PlaceHolderLeftNavBar");
		ContentPlaceHolder contentPlaceHolder2 = (ContentPlaceHolder)contentPlaceHolder.FindControl("PlaceHolderQuickLaunchBottom");
		string text = SPUrlUtility.CombineUrl(PersonalSiteUrl, SPUtility.ContextLayoutsFolder);
		if (!string.IsNullOrEmpty(text))
		{
			if (contentPlaceHolder2 != null)
			{
				SPLinkButton val = (SPLinkButton)contentPlaceHolder2.FindControl("idNavLinkViewAll");
				if (val != null)
				{
					val.NavigateUrl = SPUrlUtility.CombineUrl(text, "/viewlsts.aspx");
				}
				SPLinkButton val2 = (SPLinkButton)contentPlaceHolder2.FindControl("idNavLinkRecycleBin");
				if (val2 != null)
				{
					val2.NavigateUrl = SPUrlUtility.CombineUrl(text, "/recyclebin.aspx");
				}
				if (val != null && (PersonalWeb == null || (Profile != null && !Profile.IsSelf)))
				{
					((Control)(object)val).Visible = false;
				}
			}
			SPLinkButton val3 = (SPLinkButton)contentPlaceHolder.FindControl("idNavLinkSiteHierarchy");
			if (val3 != null)
			{
				val3.NavigateUrl = SPUrlUtility.CombineUrl(text, "/viewlsts.aspx");
			}
		}
		SPHierarchyDataSourceControl val4 = (SPHierarchyDataSourceControl)contentPlaceHolder.FindControl("TreeViewDataSource");
		if (val4 != null && PersonalWeb != null)
		{
			val4.Web = PersonalWeb;
			val4.RootWebId = PersonalWeb.ID.ToString();
			val4.RootContextObject = null;
		}
	}

	protected override void OnUnload(EventArgs e)
	{
		((Control)this).OnUnload(e);
		if (!(((Control)(object)this).Page is PersonalWebPartPage) || (Profile != null && !Profile.IsSelf))
		{
			if (PersonalWeb != null)
			{
				PersonalWeb.Close();
				PersonalWeb = null;
			}
			if (PersonalSite != null)
			{
				PersonalSite.Dispose();
				PersonalSite = null;
			}
		}
	}
}
