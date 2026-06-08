using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class PersonalSpaceActionBar : ToolBar
{
	private UserProfile objMyProfile;

	private UserProfile objProfile;

	private bool m_bButtonsAdded;

	public PersonalSpaceActionBar()
	{
		base.TitleLocId = (LocStringId)4445;
		base.Orientation = ToolBarOrientation.Vertical;
		base.PreRender += PreRenderControl;
	}

	private void PreRenderControl(object sender, EventArgs e)
	{
		if (DesignTimeHtmlProviderHelper.IsRenderingDesignTime)
		{
			return;
		}
		PersonalWebPartPage personalWebPartPage = Page as PersonalWebPartPage;
		if (personalWebPartPage == null || (!personalWebPartPage.IsPersonal && personalWebPartPage.IsProfileError))
		{
			Visible = false;
		}
		if (!Visible)
		{
			return;
		}
		objProfile = personalWebPartPage.Profile;
		bool canPersonalize = personalWebPartPage.MyProfile.CanPersonalize;
		bool canCreatePersonalSite = personalWebPartPage.MyProfile.CanCreatePersonalSite;
		if (personalWebPartPage.IsPersonal || objProfile.IsSelf)
		{
			if (canPersonalize)
			{
				AddEditProfileButton(objProfile);
				AddManageColleagues(objProfile);
				AddManageMemberships(objProfile);
				AddManageLinks(objProfile);
			}
			if (personalWebPartPage.IsPersonal)
			{
				objMyProfile = personalWebPartPage.MyProfile;
				if (personalWebPartPage.PersonalSite != null)
				{
					AddActiveXButton(objMyProfile);
					AddCreateSTSListPageLinks();
				}
				else if ((Page.Response.StatusCode < 300 || Page.Response.StatusCode >= 400) && !(bool)personalWebPartPage.Profile["SPS-MySiteUpgrade"].Value && canCreatePersonalSite)
				{
					_ = (string)objMyProfile["PersonalSpace"].Value;
					string resourceFileUrl = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.LayoutsPageWithSubWeb, "MySite.aspx");
					SPUtility.Redirect(resourceFileUrl, (SPRedirectFlags)64, HttpContext.Current);
				}
			}
		}
		else if (!personalWebPartPage.IsPersonal && canPersonalize)
		{
			AddPinSubscribeActions();
		}
		AddSTSReturnToSiteLink();
		if (!m_bButtonsAdded)
		{
			Visible = false;
		}
	}

	private void AddActiveXButton(UserProfile objProfile)
	{
		SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
		if (((SPSecurableObject)contextWeb).DoesUserHavePermissions((SPBasePermissions)68719476736L) && UserProfileGlobal.IsWindowsAuth())
		{
			ToolBarButton toolBarButton = new ToolBarButton();
			toolBarButton.TextLocId = (LocStringId)1935;
			toolBarButton.AllowScriptInUrl = true;
			toolBarButton.NavigateUrl = "javascript:setPersonalSite();";
			toolBarButton.RowId = "setofficesitebtn";
			toolBarButton.ID = "setofficebtn";
			Controls.Add(toolBarButton);
			m_bButtonsAdded = true;
			RegisterActiveXScript(Page, null);
		}
	}

	internal static void RegisterActiveXScript(Page objPage, string additionalSectionId)
	{
		if (objPage is IPersonalPage { PersonalSiteUrl: var personalSiteUrl })
		{
			string text = SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString((LocStringId)1735));
			string text2 = SPHttpUtility.EcmaScriptStringLiteralEncode(HttpEncodingUtility.UrlPathEncode(personalSiteUrl));
			string text3 = "\r\n\r\n    var objPersonalSite = null;\r\n    try { objPersonalSite = new ActiveXObject(\"PortalConnect12.PersonalSite.1\"); } catch (e) { }\r\n    if (objPersonalSite == null)\r\n    {\r\n        try { objPersonalSite = new ActiveXObject(\"PortalConnect.PersonalSite.1\"); } catch (e) { }\r\n    } \r\n\r\n    function checkPersonalSite() {\r\n        if (null == objPersonalSite) \r\n        {\r\n            setActionVisibility(false);\r\n            return;\r\n        }\r\n        try {\r\n            var state = objPersonalSite.IsPersonalSite('" + text2 + "');\r\n            if (state == 0 || state == 2) // disabled or same\r\n            {                \r\n                setActionVisibility(false);\r\n            }\r\n            else if (state == 1) // not set\r\n            {\r\n                setPersonalSite();\r\n            }\r\n            else if (state == 3 || state == 4) // different\r\n            {\r\n                setActionVisibility(true);\r\n            }\r\n        }\r\n        catch (e) {\r\n            setActionVisibility(true);\r\n        }\r\n    }\r\n    function setActionVisibility(visible) {\r\n        obj = document.getElementById('setofficesitebtn');\r\n        if (obj != null) {\r\n            obj.style.display = (visible) ? \"inline\" : \"none\";\r\n        }\r\n\r\n        " + ((!string.IsNullOrEmpty(additionalSectionId)) ? ("\r\n        obj = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(additionalSectionId) + "');\r\n\r\n        if(obj != null) {\r\n            obj.style.display = (visible) ? \"inline\" : \"none\";\r\n        }") : "") + "\r\n    }\r\n    function setPersonalSite() {\r\n        if (null == objPersonalSite) return;\r\n        try {\r\n            var click = objPersonalSite.SetPersonalSite('" + text + "', '" + text2 + "');\r\n            if (click == 0) {\r\n                setActionVisibility(true);\r\n            }\r\n            else {\r\n                setActionVisibility(false);\r\n            }\r\n        }\r\n        catch (e) {\r\n        }\r\n    }\r\n    setTimeout('checkPersonalSite();', 1);\r\n    ";
			SPPageContentManager.RegisterStartupScript(objPage, objPage.GetType(), "setpersonalsite", text3);
		}
	}

	private void AddCreateSTSListPageLinks()
	{
		ToolBarButton toolBarButton = new ToolBarButton();
		toolBarButton.TextLocId = (LocStringId)4446;
		toolBarButton.NavigateUrl = ((IPersonalPage)Page).PersonalSiteLayoutsUrl + "create.aspx";
		toolBarButton.ID = "createlist";
		Controls.Add(toolBarButton);
		toolBarButton = new ToolBarButton();
		toolBarButton.TextLocId = (LocStringId)4447;
		toolBarButton.NavigateUrl = ((IPersonalPage)Page).PersonalSiteLayoutsUrl + "spcf.aspx";
		toolBarButton.ID = "createpage";
		Controls.Add(toolBarButton);
		m_bButtonsAdded = true;
	}

	private void AddSTSReturnToSiteLink()
	{
		HttpRequest request = Page.Request;
		if (!string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(request, "ReturnUrl")))
		{
			ToolBarButton toolBarButton = new ToolBarButton();
			toolBarButton.NavigateUrl = SPRequestParameterUtility.GetValue<string>(request, "ReturnUrl");
			toolBarButton.TextLocId = (LocStringId)1932;
			Controls.Add(toolBarButton);
			m_bButtonsAdded = true;
		}
		if (!string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(request, "Source")))
		{
			ToolBarButton toolBarButton = new ToolBarButton();
			toolBarButton.NavigateUrl = SPRequestParameterUtility.GetValue<string>(request, "Source");
			string text = SPRequestParameterUtility.GetValue<string>(request, "Title");
			if (text == null)
			{
				text = string.Empty;
			}
			toolBarButton.Text = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)1933), new object[1] { text });
			Controls.Add(toolBarButton);
			m_bButtonsAdded = true;
		}
	}

	private void AddEditProfileButton(UserProfile userProfile)
	{
		ToolBarButton toolBarButton = new ToolBarButton();
		toolBarButton.ID = "upedit";
		toolBarButton.TextLocId = (LocStringId)1979;
		toolBarButton.NavigateUrl = UserProfileGlobal.GetMySitePortalLayoutsUrl(userProfile, "EditProfile.aspx");
		Controls.Add(toolBarButton);
		m_bButtonsAdded = true;
	}

	private void AddManageColleagues(UserProfile objProfile)
	{
		ToolBarButton toolBarButton = new ToolBarButton();
		toolBarButton.ID = "mngcolleagues";
		toolBarButton.TextLocId = (LocStringId)1981;
		toolBarButton.NavigateUrl = UserProfileGlobal.GetMySitePortalLayoutsUrl(objProfile, "MyContactLinks.aspx");
		Controls.Add(toolBarButton);
		m_bButtonsAdded = true;
	}

	private void AddManageMemberships(UserProfile objProfile)
	{
		ToolBarButton toolBarButton = new ToolBarButton();
		toolBarButton.ID = "mngmemberships";
		toolBarButton.TextLocId = (LocStringId)1982;
		toolBarButton.NavigateUrl = UserProfileGlobal.GetMySitePortalLayoutsUrl(objProfile, "MyMemberships.aspx");
		Controls.Add(toolBarButton);
		m_bButtonsAdded = true;
	}

	private void AddManageLinks(UserProfile objProfile)
	{
		ToolBarButton toolBarButton = new ToolBarButton();
		toolBarButton.ID = "mnglinks";
		toolBarButton.TextLocId = (LocStringId)1980;
		toolBarButton.NavigateUrl = UserProfileGlobal.GetMySitePortalLayoutsUrl(objProfile, "MyQuickLinks.aspx");
		Controls.Add(toolBarButton);
		m_bButtonsAdded = true;
	}

	private void AddPinSubscribeActions()
	{
		ToolBarButton toolBarButton = new ToolBarButton();
		QuickLinkCreator.Initialize(Page);
		toolBarButton.ID = "addlink";
		toolBarButton.AllowScriptInUrl = true;
		toolBarButton.NavigateUrl = QuickLinkCreator.GetPersonLink((string)objProfile["AccountName"].Value);
		toolBarButton.TextLocId = (LocStringId)4370;
		Controls.Add(toolBarButton);
		m_bButtonsAdded = true;
	}
}
