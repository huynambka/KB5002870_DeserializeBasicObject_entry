using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SiteActions : ToolBarMenuButton
{
	private const string c_SiteActionsDataControlId = "SiteActionsMenuMainData";

	private const string c_FarmPropertyRequiredForSiteActionsDataControl = "TenantXP_ShellEndpointAddress";

	private string m_text = (SPUtility.IsCompatibilityLevel15Up ? null : SPHttpUtility.NoEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "SiteActionsMenuTitle")));

	private bool m_largeIconMode;

	private bool m_hideIcons = true;

	public override string Text
	{
		get
		{
			if (!SPUtility.IsCompatibilityLevel15Up)
			{
				return SPHttpUtility.NoEncode(SPResource.GetString("SiteActionsMenuTitle"));
			}
			return m_text;
		}
		set
		{
			m_text = value;
		}
	}

	public bool LargeIconMode
	{
		get
		{
			return m_largeIconMode;
		}
		set
		{
			m_largeIconMode = value;
		}
	}

	public bool HideIcons
	{
		get
		{
			return m_hideIcons;
		}
		set
		{
			m_hideIcons = value;
		}
	}

	public string ThemeKey
	{
		get
		{
			return ViewState["ThemeKey"] as string;
		}
		set
		{
			ViewState["ThemeKey"] = value;
		}
	}

	public override SPList List => null;

	private bool IsCentralAdmin
	{
		get
		{
			if (SPContext.Current.Web != null)
			{
				return SPContext.Current.Web.WebTemplateId == 3;
			}
			return false;
		}
	}

	private bool IsTenantAdmin
	{
		get
		{
			if (SPContext.Current.Site != null)
			{
				return SPContext.Current.Site.AdministrationSiteType == SPAdministrationSiteType.TenantAdministration;
			}
			return false;
		}
	}

	private bool ShowEditPageMenuItem => ShouldShowEditPageMenuItem(Page);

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

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (!string.IsNullOrEmpty(ThemeKey))
		{
			base.ImageUrl = SPUtility.GetThemedImageUrl(base.ImageUrl, ThemeKey);
		}
		if ("SiteActionsMenuMainData" == ID)
		{
			if (SPUtility.IsCompatibilityLevel15Up && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ShellNavBar))
			{
				Page.Items[typeof(SiteActions)] = this;
			}
		}
		else if (!Page.Items.Contains(typeof(SiteActions)))
		{
			Page.Items[typeof(SiteActions)] = this;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			ScriptLink.RegisterOnDemand(Page, "offline.js", localizable: false);
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SiteActionLogging))
		{
			return;
		}
		foreach (Control control in base.MenuTemplateControl.Controls)
		{
			if (control is MenuItemTemplate || control is SubMenuTemplate || control is MenuSeparatorTemplate)
			{
				SPUserEngagement.WriteDiagnosticEvent("SiteActions." + control.ID);
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public static SiteActions GetCurrent(Page page)
	{
		if (page == null)
		{
			return null;
		}
		return page.Items[typeof(SiteActions)] as SiteActions;
	}

	private static bool NoCustomizableZones(ArrayList webPartZones)
	{
		bool result = true;
		foreach (Microsoft.SharePoint.WebPartPages.WebPartZone webPartZone in webPartZones)
		{
			if (webPartZone.AllowCustomization)
			{
				result = false;
				break;
			}
		}
		return result;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			string text = SPHttpUtility.NoEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "SettingsMenuTitle"));
			base.MenuControl.ImageAlternativeText = text;
			base.MenuControl.ToolTip = text;
			base.MenuControl.MenuFormat = MenuFormat.NoArrow;
			base.MenuControl.HoverCellActiveCssClass = "ms-siteactions-normal ms-siteactions-hover";
			base.MenuControl.HoverCellInActiveCssClass = "ms-siteactions-normal";
			base.MenuControl.ImageSpanCssClass = "ms-siteactions-imgspan";
			base.MenuTemplateControl.LargeIconMode = m_largeIconMode;
			base.MenuTemplateControl.HideIcons = m_hideIcons;
		}
		else
		{
			base.MenuControl.HoverCellActiveCssClass = "ms-siteactionsmenuhover";
			base.MenuControl.HoverCellInActiveCssClass = "ms-siteactionsmenuinner";
			base.MenuControl.UseDivForMenu = false;
			base.MenuTemplateControl.LargeIconMode = true;
			if (ArrowImageUrl != null)
			{
				base.MenuControl.ArrowImageUrl = ArrowImageUrl;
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
		if (SPUtility.IsCompatibilityLevel15Up && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DonMTSettingsLinkBlock) && (Web.WebTemplateId == 21 || Web.WebTemplateId == 54) && !Web.Site.WebApplication.IsUserLicensedForEntity("MySites"))
		{
			MenuItemTemplate menuItem = GetMenuItem("MenuItem_Settings");
			if (menuItem != null)
			{
				menuItem.Visible = false;
			}
			MenuItemTemplate menuItem2 = GetMenuItem("MenuItem_ViewAllSiteContents");
			if (menuItem2 != null && !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DonMTSettingsLinkSoftBlock))
			{
				menuItem2.Visible = false;
			}
			MenuItemTemplate menuItem3 = GetMenuItem("MenuItem_Create");
			if (menuItem3 != null)
			{
				menuItem3.Visible = false;
			}
		}
		MenuItemTemplate menuItem4 = GetMenuItem("MenuItem_EditPage");
		if (menuItem4 != null && !ShowEditPageMenuItem)
		{
			menuItem4.Visible = false;
		}
		if (menuItem4 != null && menuItem4.Visible && SPContext.Current.ContextPageInfo != null && SPContext.Current.ContextPageInfo.ItemId > 0 && (SPContext.Current.ContextPageInfo.ListFlags & 0x40000) != 0)
		{
			menuItem4.ClientOnClickNavigateUrl = "javascript:EnsureCheckoutAndChangeLayoutModeToEdit('" + SPContext.Current.ContextPageInfo.ListId.ToString("D") + "'," + SPContext.Current.ContextPageInfo.ItemId.ToString(CultureInfo.InvariantCulture) + ",false);";
		}
		if (menuItem4 != null && Page is WikiEditPage)
		{
			menuItem4.Text = (SPUtility.IsCompatibilityLevel15Up ? SPResource.GetString("SiteActionsEditWikiPageContent15") : SPResource.GetString("SiteActionsEditWikiPageContent"));
			menuItem4.Description = SPResource.GetString("SiteActionsEditWikiPageContentDescription");
			menuItem4.ClientOnClickNavigateUrl = "javascript:{EnsureScriptParams('ribbon', 'ChangeWikiPageMode', true);}";
		}
		MenuItemTemplate menuItem5 = GetMenuItem("MenuItem_CreatePage");
		if (menuItem5 != null)
		{
			if (Web == null || Web.UIVersion < 4 || (Web.WebTemplateId != 1 && Web.WebTemplateId != 4) || Web.Configuration == 1)
			{
				menuItem5.Visible = false;
			}
			else if (SPContext.Current.SiteSubscription.IsSitePagesEnabledOnSiteSubscription() && SPUtility.IsCompatibilityLevel15Up && (Web.WebTemplateId == 1 || Web.WebTemplateId == 68 || Web.WebTemplateId == 64) && Web.Features.GetFeature(FeatureIds.SitePages) != null && menuItem5.ClientOnClickScriptContainingPrefixedUrl.StartsWith("OpenCreateWebPageDialog", StringComparison.InvariantCultureIgnoreCase))
			{
				menuItem5.ClientOnClickScriptContainingPrefixedUrl = "GoToCreateNewPage()";
			}
		}
		MenuItemTemplate menuItem6 = GetMenuItem("MenuItem_ShareThisSite");
		if (menuItem6 != null && Web != null && Web.UIVersion > 4 && !SPUtility.IsGroupWeb(Web) && !SPUtility.IsUserAnonymous)
		{
			if (SPAccessRequestsUtility.CanUserShareWeb(Web))
			{
				menuItem6.ClientOnClickScriptContainingPrefixedUrl = "EnsureScriptFunc('sharing.js', 'DisplaySharedWithDialog', function () { DisplaySharedWithDialog('~site/'); })";
			}
			else
			{
				menuItem6.ClientOnClickScriptContainingPrefixedUrl = "EnsureScriptFunc('sharing.js', 'DisplaySharedWithDialog', function () { DisplaySharedWithDialog('~site/',null,null,null,true); })";
			}
		}
		else if (menuItem6 != null)
		{
			menuItem6.Visible = false;
		}
		if (!SPUtility.IsCompatibilityLevel15Up)
		{
			MenuItemTemplate menuItem7 = GetMenuItem("MenuItem_TakeOffline");
			if (menuItem7 != null)
			{
				if (Web.EffectiveExcludeFromOfflineClient)
				{
					menuItem7.Visible = false;
				}
				else
				{
					int num = 1;
					int webTemplateId = Web.WebTemplateId;
					string url = Web.Url;
					int num2 = -1;
					int num3 = -1;
					string empty = string.Empty;
					menuItem7.ClientOnClickScript = "EnsureScriptFunc('offline.js', 'TakeOfflineToClientReal', function () { TakeOfflineToClientReal(" + num + ", " + webTemplateId + ", '" + SPHttpUtility.EcmaScriptStringLiteralEncode(url) + "', " + num2 + ", " + num3 + ", '" + empty + "');}); return false;";
					menuItem7.HiddenScript = "EnsureScriptFunc('offline.js', 'TakeOfflineDisabled', function () { TakeOfflineDisabled(" + num + ", " + webTemplateId + ", " + num2 + ", " + num3 + "); });";
				}
			}
		}
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			MenuItemTemplate menuItem8 = GetMenuItem("MenuItem_SwitchToMobileView");
			if (menuItem8 != null)
			{
				SPContext context = SPContext.GetContext(Context);
				if (Context.Request != null && context != null)
				{
					if (SPMobileUtility.AutoRedirectionEnabled(Context.Request.Browser) && SPMobileUtility.IsAutoMobileBrowserRedirectActive())
					{
						SPView sPView = ((context.ViewContext == null) ? null : context.ViewContext.View);
						if (sPView != null)
						{
							if (sPView.MobileView && SPMobileUtility.IsValidViewForMobile(sPView))
							{
								menuItem8.Visible = true;
							}
						}
						else
						{
							menuItem8.Visible = true;
						}
					}
					else if (SPTouchAppHelper.IsUserAgentSupportedByTouchApp(Context) && !string.IsNullOrEmpty(SPTouchAppHelper.GetTouchAppUrl(context.Web, Context.Request)))
					{
						menuItem8.Visible = true;
					}
				}
			}
		}
		MenuItemTemplate menuItem9 = GetMenuItem("MenuItem_ChangeTheLook");
		if (menuItem9 != null && (IsCentralAdmin || IsTenantAdmin))
		{
			menuItem9.Visible = false;
		}
		base.MenuControl.ID = "SiteActionsMenu";
		base.MenuControl.UseShortId = true;
	}

	internal static bool ShouldShowEditPageMenuItem(Page page)
	{
		SPWebPartManager sPWebPartManager = null;
		SPContext current = SPContext.Current;
		if (!current.IsDesignTime && page != null)
		{
			sPWebPartManager = (SPWebPartManager)WebPartManager.GetCurrentWebPartManager(page);
		}
		bool flag = sPWebPartManager?.IsBasicPage ?? false;
		bool flag2 = current.FormContext != null && current.FormContext.FormMode != SPControlMode.Invalid && SPContext.Current.PageItemId == 0;
		WikiEditPage wikiEditPage = page as WikiEditPage;
		if (sPWebPartManager == null || flag || sPWebPartManager.WebPartZones == null || sPWebPartManager.WebPartZones.Count == 0 || NoCustomizableZones(sPWebPartManager.WebPartZones))
		{
			return false;
		}
		if (SPContext.IsPageDoclibItem && SPContext.Current.ItemVersion > 0 && SPContext.Current.ListItemVersion != null && SPContext.Current.ListItemVersion.VersionId != 0)
		{
			return false;
		}
		if (SPContext.IsPageDoclibItem && wikiEditPage != null)
		{
			string text = current.ListItem[SPBuiltInFieldId.CheckoutUser] as string;
			if (!string.IsNullOrEmpty(text))
			{
				SPFieldLookupValue sPFieldLookupValue = new SPFieldLookupValue(text);
				if (current.Web.CurrentUser != null && sPFieldLookupValue.LookupId != current.Web.CurrentUser.ID)
				{
					return false;
				}
			}
		}
		if ((!flag2 || wikiEditPage != null) && RightsSensitiveVisibilityHelper.UserHasRights(PermissionContext.CurrentItem, SPBasePermissions.EditListItems, PermissionMode.All, current, null, null))
		{
			return true;
		}
		if (current.List != null && current.PageBasePermissions.HasValue && current.PageBasePermissions.HasValue)
		{
			return false;
		}
		if (current.List != null)
		{
			if (current.List.BaseTemplate != SPListTemplateType.MySiteDocumentLibrary)
			{
				return current.List.DoesUserHavePermissionsForUI(SPBasePermissions.ManageLists);
			}
			return false;
		}
		return current.Web.DoesUserHavePermissions(SPBasePermissions.AddAndCustomizePages);
	}
}
