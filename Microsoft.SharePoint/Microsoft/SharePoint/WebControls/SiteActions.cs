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

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002385 RID: 9093
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class SiteActions : ToolBarMenuButton
	{
		// Token: 0x060163FD RID: 91133 RVA: 0x00886180 File Offset: 0x00884380
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (!string.IsNullOrEmpty(this.ThemeKey))
			{
				base.ImageUrl = SPUtility.GetThemedImageUrl(base.ImageUrl, this.ThemeKey);
			}
			if ("SiteActionsMenuMainData" == this.ID)
			{
				if (SPUtility.IsCompatibilityLevel15Up && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ShellNavBar))
				{
					this.Page.Items[typeof(SiteActions)] = this;
					return;
				}
			}
			else if (!this.Page.Items.Contains(typeof(SiteActions)))
			{
				this.Page.Items[typeof(SiteActions)] = this;
			}
		}

		// Token: 0x060163FE RID: 91134 RVA: 0x00886232 File Offset: 0x00884432
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				ScriptLink.RegisterOnDemand(this.Page, "offline.js", false);
			}
		}

		// Token: 0x060163FF RID: 91135 RVA: 0x00886254 File Offset: 0x00884454
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SiteActionLogging))
			{
				foreach (object obj in base.MenuTemplateControl.Controls)
				{
					Control control = (Control)obj;
					if (control is MenuItemTemplate || control is SubMenuTemplate || control is MenuSeparatorTemplate)
					{
						SPUserEngagement.WriteDiagnosticEvent("SiteActions." + control.ID, null);
					}
				}
			}
		}

		// Token: 0x06016400 RID: 91136 RVA: 0x008862EC File Offset: 0x008844EC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public static SiteActions GetCurrent(Page page)
		{
			if (page == null)
			{
				return null;
			}
			return page.Items[typeof(SiteActions)] as SiteActions;
		}

		// Token: 0x17006A3B RID: 27195
		// (get) Token: 0x06016401 RID: 91137 RVA: 0x0088630D File Offset: 0x0088450D
		// (set) Token: 0x06016402 RID: 91138 RVA: 0x00886332 File Offset: 0x00884532
		public override string Text
		{
			get
			{
				if (!SPUtility.IsCompatibilityLevel15Up)
				{
					return SPHttpUtility.NoEncode(SPResource.GetString("SiteActionsMenuTitle", new object[0]));
				}
				return this.m_text;
			}
			set
			{
				this.m_text = value;
			}
		}

		// Token: 0x17006A3C RID: 27196
		// (get) Token: 0x06016403 RID: 91139 RVA: 0x0088633B File Offset: 0x0088453B
		// (set) Token: 0x06016404 RID: 91140 RVA: 0x00886343 File Offset: 0x00884543
		public bool LargeIconMode
		{
			get
			{
				return this.m_largeIconMode;
			}
			set
			{
				this.m_largeIconMode = value;
			}
		}

		// Token: 0x17006A3D RID: 27197
		// (get) Token: 0x06016405 RID: 91141 RVA: 0x0088634C File Offset: 0x0088454C
		// (set) Token: 0x06016406 RID: 91142 RVA: 0x00886354 File Offset: 0x00884554
		public bool HideIcons
		{
			get
			{
				return this.m_hideIcons;
			}
			set
			{
				this.m_hideIcons = value;
			}
		}

		// Token: 0x17006A3E RID: 27198
		// (get) Token: 0x06016407 RID: 91143 RVA: 0x0088635D File Offset: 0x0088455D
		// (set) Token: 0x06016408 RID: 91144 RVA: 0x00886374 File Offset: 0x00884574
		public string ThemeKey
		{
			get
			{
				return this.ViewState["ThemeKey"] as string;
			}
			set
			{
				this.ViewState["ThemeKey"] = value;
			}
		}

		// Token: 0x17006A3F RID: 27199
		// (get) Token: 0x06016409 RID: 91145 RVA: 0x00886387 File Offset: 0x00884587
		public override SPList List
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0601640A RID: 91146 RVA: 0x0088638C File Offset: 0x0088458C
		private static bool NoCustomizableZones(ArrayList webPartZones)
		{
			bool flag = true;
			foreach (object obj in webPartZones)
			{
				Microsoft.SharePoint.WebPartPages.WebPartZone webPartZone = (Microsoft.SharePoint.WebPartPages.WebPartZone)obj;
				if (webPartZone.AllowCustomization)
				{
					flag = false;
					break;
				}
			}
			return flag;
		}

		// Token: 0x0601640B RID: 91147 RVA: 0x008863E8 File Offset: 0x008845E8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			base.CreateChildControls();
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				string text = SPHttpUtility.NoEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "SettingsMenuTitle", new object[0]));
				base.MenuControl.ImageAlternativeText = text;
				base.MenuControl.ToolTip = text;
				base.MenuControl.MenuFormat = MenuFormat.NoArrow;
				base.MenuControl.HoverCellActiveCssClass = "ms-siteactions-normal ms-siteactions-hover";
				base.MenuControl.HoverCellInActiveCssClass = "ms-siteactions-normal";
				base.MenuControl.ImageSpanCssClass = "ms-siteactions-imgspan";
				base.MenuTemplateControl.LargeIconMode = this.m_largeIconMode;
				base.MenuTemplateControl.HideIcons = this.m_hideIcons;
			}
			else
			{
				base.MenuControl.HoverCellActiveCssClass = "ms-siteactionsmenuhover";
				base.MenuControl.HoverCellInActiveCssClass = "ms-siteactionsmenuinner";
				base.MenuControl.UseDivForMenu = false;
				base.MenuTemplateControl.LargeIconMode = true;
				if (this.ArrowImageUrl != null)
				{
					base.MenuControl.ArrowImageUrl = this.ArrowImageUrl;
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
			if (SPUtility.IsCompatibilityLevel15Up && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DonMTSettingsLinkBlock) && (this.Web.WebTemplateId == 21 || this.Web.WebTemplateId == 54) && !this.Web.Site.WebApplication.IsUserLicensedForEntity("MySites"))
			{
				MenuItemTemplate menuItem = base.GetMenuItem("MenuItem_Settings");
				if (menuItem != null)
				{
					menuItem.Visible = false;
				}
				MenuItemTemplate menuItem2 = base.GetMenuItem("MenuItem_ViewAllSiteContents");
				if (menuItem2 != null && !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DonMTSettingsLinkSoftBlock))
				{
					menuItem2.Visible = false;
				}
				MenuItemTemplate menuItem3 = base.GetMenuItem("MenuItem_Create");
				if (menuItem3 != null)
				{
					menuItem3.Visible = false;
				}
			}
			MenuItemTemplate menuItem4 = base.GetMenuItem("MenuItem_EditPage");
			if (menuItem4 != null && !this.ShowEditPageMenuItem)
			{
				menuItem4.Visible = false;
			}
			if (menuItem4 != null && menuItem4.Visible && SPContext.Current.ContextPageInfo != null && SPContext.Current.ContextPageInfo.ItemId > 0 && (SPContext.Current.ContextPageInfo.ListFlags & 262144L) != 0L)
			{
				menuItem4.ClientOnClickNavigateUrl = string.Concat(new string[]
				{
					"javascript:EnsureCheckoutAndChangeLayoutModeToEdit('",
					SPContext.Current.ContextPageInfo.ListId.ToString("D"),
					"',",
					SPContext.Current.ContextPageInfo.ItemId.ToString(CultureInfo.InvariantCulture),
					",false);"
				});
			}
			if (menuItem4 != null)
			{
				WikiEditPage wikiEditPage = this.Page as WikiEditPage;
				if (wikiEditPage != null)
				{
					menuItem4.Text = (SPUtility.IsCompatibilityLevel15Up ? SPResource.GetString("SiteActionsEditWikiPageContent15", new object[0]) : SPResource.GetString("SiteActionsEditWikiPageContent", new object[0]));
					menuItem4.Description = SPResource.GetString("SiteActionsEditWikiPageContentDescription", new object[0]);
					menuItem4.ClientOnClickNavigateUrl = "javascript:{EnsureScriptParams('ribbon', 'ChangeWikiPageMode', true);}";
				}
			}
			MenuItemTemplate menuItem5 = base.GetMenuItem("MenuItem_CreatePage");
			if (menuItem5 != null)
			{
				if (this.Web == null || this.Web.UIVersion < 4 || (this.Web.WebTemplateId != 1 && this.Web.WebTemplateId != 4) || this.Web.Configuration == 1)
				{
					menuItem5.Visible = false;
				}
				else if (SPContext.Current.SiteSubscription.IsSitePagesEnabledOnSiteSubscription() && SPUtility.IsCompatibilityLevel15Up && (this.Web.WebTemplateId == 1 || this.Web.WebTemplateId == 68 || this.Web.WebTemplateId == 64) && this.Web.Features.GetFeature(FeatureIds.SitePages) != null && menuItem5.ClientOnClickScriptContainingPrefixedUrl.StartsWith("OpenCreateWebPageDialog", StringComparison.InvariantCultureIgnoreCase))
				{
					menuItem5.ClientOnClickScriptContainingPrefixedUrl = "GoToCreateNewPage()";
				}
			}
			MenuItemTemplate menuItem6 = base.GetMenuItem("MenuItem_ShareThisSite");
			if (menuItem6 != null && this.Web != null && this.Web.UIVersion > 4 && !SPUtility.IsGroupWeb(this.Web) && !SPUtility.IsUserAnonymous)
			{
				if (SPAccessRequestsUtility.CanUserShareWeb(this.Web))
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
				MenuItemTemplate menuItem7 = base.GetMenuItem("MenuItem_TakeOffline");
				if (menuItem7 != null)
				{
					if (this.Web.EffectiveExcludeFromOfflineClient)
					{
						menuItem7.Visible = false;
					}
					else
					{
						int num = 1;
						int webTemplateId = this.Web.WebTemplateId;
						string url = this.Web.Url;
						int num2 = -1;
						int num3 = -1;
						string empty = string.Empty;
						menuItem7.ClientOnClickScript = string.Concat(new object[]
						{
							"EnsureScriptFunc('offline.js', 'TakeOfflineToClientReal', function () { TakeOfflineToClientReal(",
							num,
							", ",
							webTemplateId,
							", '",
							SPHttpUtility.EcmaScriptStringLiteralEncode(url),
							"', ",
							num2,
							", ",
							num3,
							", '",
							empty,
							"');}); return false;"
						});
						menuItem7.HiddenScript = string.Concat(new object[] { "EnsureScriptFunc('offline.js', 'TakeOfflineDisabled', function () { TakeOfflineDisabled(", num, ", ", webTemplateId, ", ", num2, ", ", num3, "); });" });
					}
				}
			}
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				MenuItemTemplate menuItem8 = base.GetMenuItem("MenuItem_SwitchToMobileView");
				if (menuItem8 != null)
				{
					SPContext context = SPContext.GetContext(this.Context);
					if (this.Context.Request != null && context != null)
					{
						if (SPMobileUtility.AutoRedirectionEnabled(this.Context.Request.Browser) && SPMobileUtility.IsAutoMobileBrowserRedirectActive())
						{
							SPView spview = ((context.ViewContext == null) ? null : context.ViewContext.View);
							if (spview != null)
							{
								if (spview.MobileView && SPMobileUtility.IsValidViewForMobile(spview))
								{
									menuItem8.Visible = true;
								}
							}
							else
							{
								menuItem8.Visible = true;
							}
						}
						else if (SPTouchAppHelper.IsUserAgentSupportedByTouchApp(this.Context) && !string.IsNullOrEmpty(SPTouchAppHelper.GetTouchAppUrl(context.Web, this.Context.Request)))
						{
							menuItem8.Visible = true;
						}
					}
				}
			}
			MenuItemTemplate menuItem9 = base.GetMenuItem("MenuItem_ChangeTheLook");
			if (menuItem9 != null && (this.IsCentralAdmin || this.IsTenantAdmin))
			{
				menuItem9.Visible = false;
			}
			base.MenuControl.ID = "SiteActionsMenu";
			base.MenuControl.UseShortId = true;
		}

		// Token: 0x0601640C RID: 91148 RVA: 0x00886B04 File Offset: 0x00884D04
		internal static bool ShouldShowEditPageMenuItem(Page page)
		{
			SPWebPartManager spwebPartManager = null;
			SPContext spcontext = SPContext.Current;
			if (!spcontext.IsDesignTime && page != null)
			{
				spwebPartManager = (SPWebPartManager)WebPartManager.GetCurrentWebPartManager(page);
			}
			bool flag = spwebPartManager != null && spwebPartManager.IsBasicPage;
			bool flag2 = spcontext.FormContext != null && spcontext.FormContext.FormMode != SPControlMode.Invalid && SPContext.Current.PageItemId == 0;
			WikiEditPage wikiEditPage = page as WikiEditPage;
			if (spwebPartManager == null || flag || spwebPartManager.WebPartZones == null || spwebPartManager.WebPartZones.Count == 0 || SiteActions.NoCustomizableZones(spwebPartManager.WebPartZones))
			{
				return false;
			}
			if (SPContext.IsPageDoclibItem && SPContext.Current.ItemVersion > 0 && SPContext.Current.ListItemVersion != null && SPContext.Current.ListItemVersion.VersionId != 0)
			{
				return false;
			}
			if (SPContext.IsPageDoclibItem && wikiEditPage != null)
			{
				string text = spcontext.ListItem[SPBuiltInFieldId.CheckoutUser] as string;
				if (!string.IsNullOrEmpty(text))
				{
					SPFieldLookupValue spfieldLookupValue = new SPFieldLookupValue(text);
					if (spcontext.Web.CurrentUser != null && spfieldLookupValue.LookupId != spcontext.Web.CurrentUser.ID)
					{
						return false;
					}
				}
			}
			if ((!flag2 || wikiEditPage != null) && RightsSensitiveVisibilityHelper.UserHasRights(PermissionContext.CurrentItem, SPBasePermissions.EditListItems, PermissionMode.All, spcontext, null, null))
			{
				return true;
			}
			if (spcontext.List != null && spcontext.PageBasePermissions != null && spcontext.PageBasePermissions != null)
			{
				return false;
			}
			if (spcontext.List != null)
			{
				return spcontext.List.BaseTemplate != SPListTemplateType.MySiteDocumentLibrary && spcontext.List.DoesUserHavePermissionsForUI(SPBasePermissions.ManageLists);
			}
			return spcontext.Web.DoesUserHavePermissions(SPBasePermissions.AddAndCustomizePages);
		}

		// Token: 0x17006A40 RID: 27200
		// (get) Token: 0x0601640D RID: 91149 RVA: 0x00886CA6 File Offset: 0x00884EA6
		private bool IsCentralAdmin
		{
			get
			{
				return SPContext.Current.Web != null && SPContext.Current.Web.WebTemplateId == 3;
			}
		}

		// Token: 0x17006A41 RID: 27201
		// (get) Token: 0x0601640E RID: 91150 RVA: 0x00886CC8 File Offset: 0x00884EC8
		private bool IsTenantAdmin
		{
			get
			{
				return SPContext.Current.Site != null && SPContext.Current.Site.AdministrationSiteType == SPAdministrationSiteType.TenantAdministration;
			}
		}

		// Token: 0x17006A42 RID: 27202
		// (get) Token: 0x0601640F RID: 91151 RVA: 0x00886CEA File Offset: 0x00884EEA
		private bool ShowEditPageMenuItem
		{
			get
			{
				return SiteActions.ShouldShowEditPageMenuItem(this.Page);
			}
		}

		// Token: 0x17006A43 RID: 27203
		// (get) Token: 0x06016410 RID: 91152 RVA: 0x00886CF8 File Offset: 0x00884EF8
		// (set) Token: 0x06016411 RID: 91153 RVA: 0x00886D1C File Offset: 0x00884F1C
		public string ArrowImageUrl
		{
			get
			{
				return this.ViewState["ArrowImageUrl"] as string;
			}
			set
			{
				this.ViewState["ArrowImageUrl"] = value;
			}
		}

		// Token: 0x0400E3BA RID: 58298
		private const string c_SiteActionsDataControlId = "SiteActionsMenuMainData";

		// Token: 0x0400E3BB RID: 58299
		private const string c_FarmPropertyRequiredForSiteActionsDataControl = "TenantXP_ShellEndpointAddress";

		// Token: 0x0400E3BC RID: 58300
		private string m_text = (SPUtility.IsCompatibilityLevel15Up ? null : SPHttpUtility.NoEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "SiteActionsMenuTitle", new object[0])));

		// Token: 0x0400E3BD RID: 58301
		private bool m_largeIconMode;

		// Token: 0x0400E3BE RID: 58302
		private bool m_hideIcons = true;
	}
}
