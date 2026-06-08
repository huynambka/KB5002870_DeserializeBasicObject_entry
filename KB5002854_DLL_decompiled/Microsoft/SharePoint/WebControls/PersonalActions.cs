using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.Configuration;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Meetings;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class PersonalActions : ToolBarMenuButton, IPreRenderOverride
{
	private const string strIdLoginAsDifferentUser = "ID_LoginAsDifferentUser";

	private const string strIdLogOut = "ID_Logout";

	private const string strIdRequestAccess = "ID_RequestAccess";

	private const string strMuiSelectorScript = "function OnSelectionChange(value)\n{{\n    document.cookie = 'lcid=' + value + ';path=/{0}';\n    window.location.reload(false);\n}}\n";

	private const string strMuiScriptId = "MUISelectorToggleScriptID";

	private const int iMuiGroupId = 50;

	internal const string strLoginAsDifferentUserQueryKey = "loginasanotheruser";

	private static int maxChar = 40;

	public string ArrowImageUrl
	{
		get
		{
			return ViewState["ArrowImageUrl"] as string;
		}
		set
		{
			ViewState["ArrowImageUrl"] = value;
		}
	}

	public PersonalActions()
	{
		base.CallbackVisibileToUnauthenticated = true;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		ULS.SendTraceTag(959473971u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "PersonalActions::CreateChildControls() - Was called.");
		if (!HttpContext.Current.User.Identity.IsAuthenticated)
		{
			return;
		}
		base.CreateChildControls();
		if (!SPUtility.IsCompatibilityLevel15Up)
		{
			base.MenuTemplateControl.LargeIconMode = true;
			base.MenuControl.HoverCellActiveCssClass = "ms-SPLink ms-SpLinkButtonActive ms-welcomeMenu";
			base.MenuControl.HoverCellInActiveCssClass = "ms-SPLink ms-SpLinkButtonInActive ms-welcomeMenu";
		}
		else
		{
			base.MenuTemplateControl.LargeIconMode = false;
			base.MenuTemplateControl.HideIcons = true;
			base.MenuControl.HoverCellActiveCssClass = "ms-welcome-root ms-welcome-hover";
			base.MenuControl.HoverCellInActiveCssClass = "ms-welcome-root";
		}
		base.MenuControl.MenuFormat = MenuFormat.ArrowAlwaysVisible;
		base.MenuControl.UseDivForMenu = false;
		if (ArrowImageUrl == null)
		{
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				Menu menuControl = base.MenuControl;
				string hoverArrowImageUrl = (base.MenuControl.ArrowImageUrl = SPUtility.GetThemedImageUrl("/_layouts/15/images/spcommon.png?rev=43", "spcommon"));
				menuControl.HoverArrowImageUrl = hoverArrowImageUrl;
				Menu menuControl2 = base.MenuControl;
				int hoverArrowImageWidth = (base.MenuControl.ArrowImageWidth = 7);
				menuControl2.HoverArrowImageWidth = hoverArrowImageWidth;
				Menu menuControl3 = base.MenuControl;
				int hoverArrowImageHeight = (base.MenuControl.ArrowImageHeight = 4);
				menuControl3.HoverArrowImageHeight = hoverArrowImageHeight;
				base.MenuControl.ArrowImageOffsetX = 95;
				base.MenuControl.ArrowImageOffsetY = 259;
				base.MenuControl.HoverArrowImageOffsetX = 86;
				base.MenuControl.HoverArrowImageOffsetY = 259;
				base.MenuControl.MenuFormat = MenuFormat.ArrowAlwaysVisibleWithAlternateHover;
			}
			else
			{
				base.MenuControl.ArrowImageUrl = "/_layouts/images/fgimg.png";
				base.MenuControl.ArrowImageWidth = 5;
				base.MenuControl.ArrowImageHeight = 3;
				base.MenuControl.ArrowImageOffsetX = 0;
				base.MenuControl.ArrowImageOffsetY = 491;
			}
		}
		else
		{
			base.MenuControl.ArrowImageUrl = ArrowImageUrl;
		}
		PostCacheSubstitutionText postCacheSubstitutionText = new PostCacheSubstitutionText();
		postCacheSubstitutionText.TextType = PostCacheSubstitutionTextType.UserName;
		postCacheSubstitutionText.MaximumLength = maxChar;
		base.MenuControl.UseShortId = true;
		base.MenuControl.Controls.Add(postCacheSubstitutionText);
		SPUser currentUser = Web.CurrentUser;
		MenuItemTemplate menuItem = GetMenuItem("ID_PersonalInformation");
		if (menuItem != null)
		{
			if (currentUser == null || (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DonMTSettingsLinkBlock) && !Web.Site.WebApplication.IsUserLicensedForEntity("MySites")))
			{
				menuItem.Visible = false;
			}
			else
			{
				string serverRelativeUrlFromUrl = Web.GetServerRelativeUrlFromUrl(SPUtility.ContextLayoutsFolder + "/userdisp.aspx?Force=True");
				menuItem.ClientOnClickScript = "javascript:GoToPage('" + SPHttpUtility.EcmaScriptStringLiteralEncode(serverRelativeUrlFromUrl) + "');return false;";
				SPSite site = SPContext.Current.Site;
				if (site != null && SPUtility.IsCompatibilityLevel15Up)
				{
					menuItem.Description = SPResource.GetString("PersonalActions_PersonalInformationDescription15");
				}
			}
		}
		SPWebPartManager sPWebPartManager = null;
		if (!SPContext.Current.IsDesignTime)
		{
			sPWebPartManager = (SPWebPartManager)WebPartManager.GetCurrentWebPartManager(Page);
		}
		MenuItemTemplate menuItem2 = GetMenuItem("ID_PersonalizePage");
		if (menuItem2 != null && (sPWebPartManager == null || Page is WikiEditPage || (sPWebPartManager.WebParts != null && sPWebPartManager.WebParts.Count == 1 && sPWebPartManager.WebParts[0] is ListFormWebPart) || currentUser == null || sPWebPartManager.IsBasicPage || (sPWebPartManager.WebPartZones != null && sPWebPartManager.WebPartZones.Count == 0) || NoPersonalizableZones(sPWebPartManager.WebPartZones) || SPMeeting.IsMeetingWorkspaceWeb(Web) || sPWebPartManager.FileLevel != SPFileLevel.Published || sPWebPartManager.Web.IsAppWeb || IsOneDrivePage(sPWebPartManager)))
		{
			menuItem2.Visible = false;
		}
		if (SPUtility.ContextCompatibilityLevel < 15 && Web.IsMultilingual && !string.IsNullOrEmpty(Web.AlternateUICultures))
		{
			SubMenuTemplate subMenuTemplate = new SubMenuTemplate();
			subMenuTemplate.ID = "ID_UILanguage";
			subMenuTemplate.Text = SPResource.GetString("SelectDisplayLanguage");
			subMenuTemplate.MenuGroupId = 50;
			subMenuTemplate.Sequence = 50;
			SPLanguageCollection installedLanguages = SPContext.Current.RegionalSettings.InstalledLanguages;
			Hashtable hashtable = new Hashtable();
			foreach (SPLanguage item in installedLanguages)
			{
				int lCID = item.LCID;
				string text = SPResource.GetString(new CultureInfo(lCID, useUserOverride: false), "LanguageNameInLocalizedLanguage");
				string displayName = item.DisplayName;
				ListItem value = new ListItem(text, displayName);
				if (lCID == Thread.CurrentThread.CurrentUICulture.LCID)
				{
					subMenuTemplate.Description = SPResource.GetString("CurrentDisplayLanguage") + item.DisplayName;
				}
				hashtable.Add(lCID, value);
			}
			ListItem listItem = null;
			MenuItemTemplate menuItemTemplate = null;
			if (hashtable.ContainsKey((int)Web.Language))
			{
				listItem = (ListItem)hashtable[(int)Web.Language];
				menuItemTemplate = new MenuItemTemplate();
				menuItemTemplate.Text = listItem.Text;
				menuItemTemplate.Description = listItem.Value;
				menuItemTemplate.ID = Convert.ToString(Web.Language, CultureInfo.InvariantCulture);
				menuItemTemplate.UseShortId = true;
				menuItemTemplate.MenuGroupId = 50;
				menuItemTemplate.ClientOnClickNavigateUrl = "javascript:OnSelectionChange(" + menuItemTemplate.ID + ");";
				subMenuTemplate.Controls.Add(menuItemTemplate);
			}
			string[] array = Web.AlternateUICultures.Split(';');
			for (int i = 0; i < array.Length; i++)
			{
				int num3 = Convert.ToInt32(array[i], CultureInfo.InvariantCulture);
				if (hashtable.ContainsKey(num3))
				{
					listItem = (ListItem)hashtable[num3];
					menuItemTemplate = new MenuItemTemplate();
					menuItemTemplate.Text = listItem.Text;
					menuItemTemplate.Description = listItem.Value;
					menuItemTemplate.ID = Convert.ToString(num3, CultureInfo.InvariantCulture);
					menuItemTemplate.UseShortId = true;
					menuItemTemplate.MenuGroupId = 50;
					menuItemTemplate.ClientOnClickNavigateUrl = "javascript:OnSelectionChange(" + menuItemTemplate.ID + ");";
					subMenuTemplate.Controls.Add(menuItemTemplate);
				}
			}
			base.MenuTemplateControl.Controls.Add(subMenuTemplate);
			string text2 = ((SPAlternateUrl.ContextUri.Host.IndexOf('.') >= 0) ? string.Format(CultureInfo.InvariantCulture, ";domain={0}", new object[1] { SPAlternateUrl.ContextUri.Host }) : "");
			SPPageContentManager.RegisterStartupScript(Page, GetType(), "MUISelectorToggleScriptID", string.Format(CultureInfo.InvariantCulture, "function OnSelectionChange(value)\n{{\n    document.cookie = 'lcid=' + value + ';path=/{0}';\n    window.location.reload(false);\n}}\n", new object[1] { text2 }));
		}
		SetLoginAsDifferentUserMenuItemGoToPageUrl();
		SetSignOutMenuItemGoToPageUrl();
		HandleRequestForAccessMenuItem();
	}

	private bool NoPersonalizableZones(ArrayList webPartZones)
	{
		bool result = true;
		foreach (Microsoft.SharePoint.WebPartPages.WebPartZone webPartZone in webPartZones)
		{
			if (webPartZone.AllowPersonalization)
			{
				result = false;
				break;
			}
		}
		return result;
	}

	private bool IsOneDrivePage(SPWebPartManager wpm)
	{
		if (wpm != null && wpm.Web.WebTemplateId == 21 && wpm.WebParts != null && wpm.WebParts.Count > 0 && wpm.WebParts[0] is XsltListViewWebPart { SPList: not null } xsltListViewWebPart && xsltListViewWebPart.SPList.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary)
		{
			return true;
		}
		return false;
	}

	private void EnableMenuItemsIfNecessary()
	{
		MenuItemTemplate menuItem = GetMenuItem("ID_SwitchView");
		if (menuItem == null)
		{
			return;
		}
		menuItem.Visible = false;
		bool flag = false;
		SPWebPartManager sPWebPartManager = (SPWebPartManager)WebPartManager.GetCurrentWebPartManager(Page);
		if (sPWebPartManager == null || sPWebPartManager.DisplayMode != WebPartManager.BrowseDisplayMode)
		{
			return;
		}
		PageView pageView = SPWeb.PageViewFromUri(SPAlternateUrl.ContextUri, Context);
		if (pageView == PageView.Shared || pageView == PageView.Personal)
		{
			flag = true;
		}
		else if (sPWebPartManager.HasPersonalizedParts)
		{
			flag = true;
		}
		if (flag)
		{
			menuItem.Visible = true;
			if (pageView == PageView.Shared)
			{
				menuItem.Text = SPResource.GetString("PersonalActionsShowPersonalView");
				menuItem.Description = SPResource.GetString("PersonalActionsShowPersonalViewDescription");
				menuItem.ClientOnClickScript = "javascript:CoreInvoke('ChangeWebPartPageView',true)";
			}
			else
			{
				menuItem.Text = SPResource.GetString("PersonalActionsShowSharedView");
				menuItem.Description = SPResource.GetString("PersonalActionsShowSharedViewDescription");
				menuItem.ClientOnClickScript = "javascript:CoreInvoke('ChangeWebPartPageView',false)";
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		MenuItemTemplate menuItem = GetMenuItem("MSOMenu_RestoreDefaults");
		if (menuItem != null)
		{
			SPWebPartManager sPWebPartManager = (SPWebPartManager)WebPartManager.GetCurrentWebPartManager(Page);
			if (sPWebPartManager == null || !sPWebPartManager.HasPersonalizedParts)
			{
				menuItem.Visible = false;
			}
		}
		EnableMenuItemsIfNecessary();
		ULS.SendTraceTag(946173809u, ULSCat.msoulscat_WSS_SPDataSource, ULSTraceLevel.Verbose, "PersonalActions::OnPreRender() - Was called.");
	}

	private void SetLoginAsDifferentUserMenuItemGoToPageUrl()
	{
		MenuItemTemplate menuItem = GetMenuItem("ID_LoginAsDifferentUser");
		if (menuItem != null)
		{
			if (SPSecurity.AuthenticationMode == AuthenticationMode.None)
			{
				menuItem.Visible = false;
				return;
			}
			string serverRelativeUrlFromUrl = Web.GetServerRelativeUrlFromUrl(SPUtility.ContextLayoutsFolder + "/closeConnection.aspx?loginasanotheruser=true");
			menuItem.ClientOnClickScript = "javascript:LoginAsAnother('" + SPHttpUtility.EcmaScriptStringLiteralEncode(serverRelativeUrlFromUrl) + "', 0)";
		}
	}

	private void SetSignOutMenuItemGoToPageUrl()
	{
		MenuItemTemplate menuItem = GetMenuItem("ID_Logout");
		if (menuItem != null)
		{
			if (SPSecurity.AuthenticationMode == AuthenticationMode.None)
			{
				menuItem.Visible = false;
			}
			else
			{
				menuItem.ClientOnClickNavigateUrl = Web.GetServerRelativeUrlFromUrl(SPUtility.ContextLayoutsFolder + "/SignOut.aspx");
			}
		}
	}

	private void HandleRequestForAccessMenuItem()
	{
		MenuItemTemplate menuItem = GetMenuItem("ID_RequestAccess");
		if (menuItem == null)
		{
			return;
		}
		if (!Web.Site.WebApplication.RequestAccessEnabled || !Web.RequestAccessEnabled)
		{
			menuItem.Visible = false;
			return;
		}
		if (List != null && !List.RequestAccessEnabled)
		{
			menuItem.Visible = false;
		}
		if (menuItem.Visible)
		{
			string text = ((List == null) ? "web" : ("list&name=" + SPHttpUtility.UrlKeyValueEncode(List.InternalName)));
			menuItem.ClientOnClickNavigateUrl = "~site/" + SPUtility.ContextLayoutsFolder + "/reqacc.aspx?type=" + text;
		}
		if (Web.UIVersion > 4)
		{
			menuItem.Visible = false;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void OnPreRenderOverride(EventArgs arguments)
	{
		OnPreRender(arguments);
	}
}
