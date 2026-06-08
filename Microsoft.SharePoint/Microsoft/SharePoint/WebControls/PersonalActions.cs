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

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022F4 RID: 8948
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class PersonalActions : ToolBarMenuButton, IPreRenderOverride
	{
		// Token: 0x06015F9B RID: 90011 RVA: 0x00867A0D File Offset: 0x00865C0D
		public PersonalActions()
		{
			base.CallbackVisibileToUnauthenticated = true;
		}

		// Token: 0x06015F9C RID: 90012 RVA: 0x00867A1C File Offset: 0x00865C1C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			ULS.SendTraceTag(959473971U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "PersonalActions::CreateChildControls() - Was called.");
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
			if (this.ArrowImageUrl == null)
			{
				if (SPUtility.IsCompatibilityLevel15Up)
				{
					base.MenuControl.HoverArrowImageUrl = (base.MenuControl.ArrowImageUrl = SPUtility.GetThemedImageUrl("/_layouts/15/images/spcommon.png?rev=43", "spcommon"));
					base.MenuControl.HoverArrowImageWidth = (base.MenuControl.ArrowImageWidth = 7);
					base.MenuControl.HoverArrowImageHeight = (base.MenuControl.ArrowImageHeight = 4);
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
				base.MenuControl.ArrowImageUrl = this.ArrowImageUrl;
			}
			PostCacheSubstitutionText postCacheSubstitutionText = new PostCacheSubstitutionText();
			postCacheSubstitutionText.TextType = PostCacheSubstitutionTextType.UserName;
			postCacheSubstitutionText.MaximumLength = PersonalActions.maxChar;
			base.MenuControl.UseShortId = true;
			base.MenuControl.Controls.Add(postCacheSubstitutionText);
			SPUser currentUser = this.Web.CurrentUser;
			MenuItemTemplate menuItem = base.GetMenuItem("ID_PersonalInformation");
			if (menuItem != null)
			{
				if (currentUser == null || (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DonMTSettingsLinkBlock) && !this.Web.Site.WebApplication.IsUserLicensedForEntity("MySites")))
				{
					menuItem.Visible = false;
				}
				else
				{
					string serverRelativeUrlFromUrl = this.Web.GetServerRelativeUrlFromUrl(SPUtility.ContextLayoutsFolder + "/userdisp.aspx?Force=True");
					menuItem.ClientOnClickScript = "javascript:GoToPage('" + SPHttpUtility.EcmaScriptStringLiteralEncode(serverRelativeUrlFromUrl) + "');return false;";
					SPSite site = SPContext.Current.Site;
					if (site != null && SPUtility.IsCompatibilityLevel15Up)
					{
						menuItem.Description = SPResource.GetString("PersonalActions_PersonalInformationDescription15", new object[0]);
					}
				}
			}
			SPWebPartManager spwebPartManager = null;
			if (!SPContext.Current.IsDesignTime)
			{
				spwebPartManager = (SPWebPartManager)WebPartManager.GetCurrentWebPartManager(this.Page);
			}
			MenuItemTemplate menuItem2 = base.GetMenuItem("ID_PersonalizePage");
			if (menuItem2 != null && (spwebPartManager == null || this.Page is WikiEditPage || (spwebPartManager.WebParts != null && spwebPartManager.WebParts.Count == 1 && spwebPartManager.WebParts[0] is ListFormWebPart) || (currentUser == null || spwebPartManager.IsBasicPage || (spwebPartManager.WebPartZones != null && spwebPartManager.WebPartZones.Count == 0)) || this.NoPersonalizableZones(spwebPartManager.WebPartZones) || SPMeeting.IsMeetingWorkspaceWeb(this.Web) || spwebPartManager.FileLevel != SPFileLevel.Published || spwebPartManager.Web.IsAppWeb || this.IsOneDrivePage(spwebPartManager)))
			{
				menuItem2.Visible = false;
			}
			if (SPUtility.ContextCompatibilityLevel < 15 && this.Web.IsMultilingual && !string.IsNullOrEmpty(this.Web.AlternateUICultures))
			{
				SubMenuTemplate subMenuTemplate = new SubMenuTemplate();
				subMenuTemplate.ID = "ID_UILanguage";
				subMenuTemplate.Text = SPResource.GetString("SelectDisplayLanguage", new object[0]);
				subMenuTemplate.MenuGroupId = 50;
				subMenuTemplate.Sequence = 50;
				SPLanguageCollection installedLanguages = SPContext.Current.RegionalSettings.InstalledLanguages;
				Hashtable hashtable = new Hashtable();
				foreach (object obj in installedLanguages)
				{
					SPLanguage splanguage = (SPLanguage)obj;
					int lcid = splanguage.LCID;
					string @string = SPResource.GetString(new CultureInfo(lcid, false), "LanguageNameInLocalizedLanguage", new object[0]);
					string displayName = splanguage.DisplayName;
					ListItem listItem = new ListItem(@string, displayName);
					if (lcid == Thread.CurrentThread.CurrentUICulture.LCID)
					{
						subMenuTemplate.Description = SPResource.GetString("CurrentDisplayLanguage", new object[0]) + splanguage.DisplayName;
					}
					hashtable.Add(lcid, listItem);
				}
				if (hashtable.ContainsKey((int)this.Web.Language))
				{
					ListItem listItem2 = (ListItem)hashtable[(int)this.Web.Language];
					MenuItemTemplate menuItemTemplate = new MenuItemTemplate();
					menuItemTemplate.Text = listItem2.Text;
					menuItemTemplate.Description = listItem2.Value;
					menuItemTemplate.ID = Convert.ToString(this.Web.Language, CultureInfo.InvariantCulture);
					menuItemTemplate.UseShortId = true;
					menuItemTemplate.MenuGroupId = 50;
					menuItemTemplate.ClientOnClickNavigateUrl = "javascript:OnSelectionChange(" + menuItemTemplate.ID + ");";
					subMenuTemplate.Controls.Add(menuItemTemplate);
				}
				string[] array = this.Web.AlternateUICultures.Split(new char[] { ';' });
				for (int i = 0; i < array.Length; i++)
				{
					int num = Convert.ToInt32(array[i], CultureInfo.InvariantCulture);
					if (hashtable.ContainsKey(num))
					{
						ListItem listItem2 = (ListItem)hashtable[num];
						MenuItemTemplate menuItemTemplate = new MenuItemTemplate();
						menuItemTemplate.Text = listItem2.Text;
						menuItemTemplate.Description = listItem2.Value;
						menuItemTemplate.ID = Convert.ToString(num, CultureInfo.InvariantCulture);
						menuItemTemplate.UseShortId = true;
						menuItemTemplate.MenuGroupId = 50;
						menuItemTemplate.ClientOnClickNavigateUrl = "javascript:OnSelectionChange(" + menuItemTemplate.ID + ");";
						subMenuTemplate.Controls.Add(menuItemTemplate);
					}
				}
				base.MenuTemplateControl.Controls.Add(subMenuTemplate);
				string text = ((SPAlternateUrl.ContextUri.Host.IndexOf('.') >= 0) ? string.Format(CultureInfo.InvariantCulture, ";domain={0}", new object[] { SPAlternateUrl.ContextUri.Host }) : "");
				SPPageContentManager.RegisterStartupScript(this.Page, base.GetType(), "MUISelectorToggleScriptID", string.Format(CultureInfo.InvariantCulture, "function OnSelectionChange(value)\n{{\n    document.cookie = 'lcid=' + value + ';path=/{0}';\n    window.location.reload(false);\n}}\n", new object[] { text }));
			}
			this.SetLoginAsDifferentUserMenuItemGoToPageUrl();
			this.SetSignOutMenuItemGoToPageUrl();
			this.HandleRequestForAccessMenuItem();
		}

		// Token: 0x06015F9D RID: 90013 RVA: 0x00868158 File Offset: 0x00866358
		private bool NoPersonalizableZones(ArrayList webPartZones)
		{
			bool flag = true;
			foreach (object obj in webPartZones)
			{
				Microsoft.SharePoint.WebPartPages.WebPartZone webPartZone = (Microsoft.SharePoint.WebPartPages.WebPartZone)obj;
				if (webPartZone.AllowPersonalization)
				{
					flag = false;
					break;
				}
			}
			return flag;
		}

		// Token: 0x06015F9E RID: 90014 RVA: 0x008681B4 File Offset: 0x008663B4
		private bool IsOneDrivePage(SPWebPartManager wpm)
		{
			if (wpm != null && wpm.Web.WebTemplateId == 21 && wpm.WebParts != null && wpm.WebParts.Count > 0)
			{
				XsltListViewWebPart xsltListViewWebPart = wpm.WebParts[0] as XsltListViewWebPart;
				if (xsltListViewWebPart != null && xsltListViewWebPart.SPList != null && xsltListViewWebPart.SPList.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06015F9F RID: 90015 RVA: 0x0086821C File Offset: 0x0086641C
		private void EnableMenuItemsIfNecessary()
		{
			MenuItemTemplate menuItem = base.GetMenuItem("ID_SwitchView");
			if (menuItem != null)
			{
				menuItem.Visible = false;
				bool flag = false;
				SPWebPartManager spwebPartManager = (SPWebPartManager)WebPartManager.GetCurrentWebPartManager(this.Page);
				if (spwebPartManager != null && spwebPartManager.DisplayMode == WebPartManager.BrowseDisplayMode)
				{
					PageView pageView = SPWeb.PageViewFromUri(SPAlternateUrl.ContextUri, this.Context);
					if (pageView == PageView.Shared || pageView == PageView.Personal)
					{
						flag = true;
					}
					else if (spwebPartManager.HasPersonalizedParts)
					{
						flag = true;
					}
					if (flag)
					{
						menuItem.Visible = true;
						if (pageView == PageView.Shared)
						{
							menuItem.Text = SPResource.GetString("PersonalActionsShowPersonalView", new object[0]);
							menuItem.Description = SPResource.GetString("PersonalActionsShowPersonalViewDescription", new object[0]);
							menuItem.ClientOnClickScript = "javascript:CoreInvoke('ChangeWebPartPageView',true)";
							return;
						}
						menuItem.Text = SPResource.GetString("PersonalActionsShowSharedView", new object[0]);
						menuItem.Description = SPResource.GetString("PersonalActionsShowSharedViewDescription", new object[0]);
						menuItem.ClientOnClickScript = "javascript:CoreInvoke('ChangeWebPartPageView',false)";
					}
				}
			}
		}

		// Token: 0x06015FA0 RID: 90016 RVA: 0x00868310 File Offset: 0x00866510
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			MenuItemTemplate menuItem = base.GetMenuItem("MSOMenu_RestoreDefaults");
			if (menuItem != null)
			{
				SPWebPartManager spwebPartManager = (SPWebPartManager)WebPartManager.GetCurrentWebPartManager(this.Page);
				if (spwebPartManager == null || !spwebPartManager.HasPersonalizedParts)
				{
					menuItem.Visible = false;
				}
			}
			this.EnableMenuItemsIfNecessary();
			ULS.SendTraceTag(946173809U, ULSCat.msoulscat_WSS_SPDataSource, ULSTraceLevel.Verbose, "PersonalActions::OnPreRender() - Was called.");
		}

		// Token: 0x06015FA1 RID: 90017 RVA: 0x0086836C File Offset: 0x0086656C
		private void SetLoginAsDifferentUserMenuItemGoToPageUrl()
		{
			MenuItemTemplate menuItem = base.GetMenuItem("ID_LoginAsDifferentUser");
			if (menuItem != null)
			{
				if (SPSecurity.AuthenticationMode == AuthenticationMode.None)
				{
					menuItem.Visible = false;
					return;
				}
				string serverRelativeUrlFromUrl = this.Web.GetServerRelativeUrlFromUrl(SPUtility.ContextLayoutsFolder + "/closeConnection.aspx?loginasanotheruser=true");
				menuItem.ClientOnClickScript = "javascript:LoginAsAnother('" + SPHttpUtility.EcmaScriptStringLiteralEncode(serverRelativeUrlFromUrl) + "', 0)";
			}
		}

		// Token: 0x06015FA2 RID: 90018 RVA: 0x008683D0 File Offset: 0x008665D0
		private void SetSignOutMenuItemGoToPageUrl()
		{
			MenuItemTemplate menuItem = base.GetMenuItem("ID_Logout");
			if (menuItem != null)
			{
				if (SPSecurity.AuthenticationMode == AuthenticationMode.None)
				{
					menuItem.Visible = false;
					return;
				}
				menuItem.ClientOnClickNavigateUrl = this.Web.GetServerRelativeUrlFromUrl(SPUtility.ContextLayoutsFolder + "/SignOut.aspx");
			}
		}

		// Token: 0x06015FA3 RID: 90019 RVA: 0x0086841C File Offset: 0x0086661C
		private void HandleRequestForAccessMenuItem()
		{
			MenuItemTemplate menuItem = base.GetMenuItem("ID_RequestAccess");
			if (menuItem != null)
			{
				if (!this.Web.Site.WebApplication.RequestAccessEnabled || !this.Web.RequestAccessEnabled)
				{
					menuItem.Visible = false;
					return;
				}
				if (this.List != null && !this.List.RequestAccessEnabled)
				{
					menuItem.Visible = false;
				}
				if (menuItem.Visible)
				{
					string text = ((this.List == null) ? "web" : ("list&name=" + SPHttpUtility.UrlKeyValueEncode(this.List.InternalName)));
					menuItem.ClientOnClickNavigateUrl = "~site/" + SPUtility.ContextLayoutsFolder + "/reqacc.aspx?type=" + text;
				}
				if (this.Web.UIVersion > 4)
				{
					menuItem.Visible = false;
				}
			}
		}

		// Token: 0x170068DB RID: 26843
		// (get) Token: 0x06015FA4 RID: 90020 RVA: 0x008684E5 File Offset: 0x008666E5
		// (set) Token: 0x06015FA5 RID: 90021 RVA: 0x008684FC File Offset: 0x008666FC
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

		// Token: 0x06015FA6 RID: 90022 RVA: 0x0086850F File Offset: 0x0086670F
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void OnPreRenderOverride(EventArgs arguments)
		{
			this.OnPreRender(arguments);
		}

		// Token: 0x0400E146 RID: 57670
		private const string strIdLoginAsDifferentUser = "ID_LoginAsDifferentUser";

		// Token: 0x0400E147 RID: 57671
		private const string strIdLogOut = "ID_Logout";

		// Token: 0x0400E148 RID: 57672
		private const string strIdRequestAccess = "ID_RequestAccess";

		// Token: 0x0400E149 RID: 57673
		private const string strMuiSelectorScript = "function OnSelectionChange(value)\n{{\n    document.cookie = 'lcid=' + value + ';path=/{0}';\n    window.location.reload(false);\n}}\n";

		// Token: 0x0400E14A RID: 57674
		private const string strMuiScriptId = "MUISelectorToggleScriptID";

		// Token: 0x0400E14B RID: 57675
		private const int iMuiGroupId = 50;

		// Token: 0x0400E14C RID: 57676
		internal const string strLoginAsDifferentUserQueryKey = "loginasanotheruser";

		// Token: 0x0400E14D RID: 57677
		private static int maxChar = 40;
	}
}
