using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022F3 RID: 8947
	[ParseChildren(true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public abstract class ToolBarMenuButton : TemplateBasedControl
	{
		// Token: 0x06015F5C RID: 89948 RVA: 0x00866DE0 File Offset: 0x00864FE0
		internal static ViewToolBar GetParentViewToolBar(Control control)
		{
			Control control2 = control.Parent;
			while (control2 != null && !(control2 is HtmlForm))
			{
				ViewToolBar viewToolBar = control2 as ViewToolBar;
				if (viewToolBar != null)
				{
					return viewToolBar;
				}
				control2 = control2.Parent;
			}
			return null;
		}

		// Token: 0x06015F5D RID: 89949 RVA: 0x00866E18 File Offset: 0x00865018
		internal static WebPart GetParentWebPart(Control control)
		{
			Control control2 = control.Parent;
			while (control2 != null && !(control2 is HtmlForm))
			{
				WebPart webPart = control2 as WebPart;
				if (webPart != null)
				{
					return webPart;
				}
				control2 = control2.Parent;
			}
			return null;
		}

		// Token: 0x170068C3 RID: 26819
		// (get) Token: 0x06015F5E RID: 89950 RVA: 0x00866E4D File Offset: 0x0086504D
		// (set) Token: 0x06015F5F RID: 89951 RVA: 0x00866E55 File Offset: 0x00865055
		public virtual string Text
		{
			get
			{
				return this.m_text;
			}
			set
			{
				this.m_text = value;
			}
		}

		// Token: 0x170068C4 RID: 26820
		// (get) Token: 0x06015F60 RID: 89952 RVA: 0x00866E5E File Offset: 0x0086505E
		// (set) Token: 0x06015F61 RID: 89953 RVA: 0x00866E66 File Offset: 0x00865066
		public string ToolTip
		{
			get
			{
				return this.m_tooltip;
			}
			set
			{
				this.m_tooltip = value;
			}
		}

		// Token: 0x170068C5 RID: 26821
		// (get) Token: 0x06015F62 RID: 89954 RVA: 0x00866E70 File Offset: 0x00865070
		// (set) Token: 0x06015F63 RID: 89955 RVA: 0x00866E99 File Offset: 0x00865099
		public virtual SPList List
		{
			get
			{
				SPList list = base.RenderContext.List;
				if (this._list == null)
				{
					return list;
				}
				return this._list;
			}
			internal set
			{
				this._list = value;
			}
		}

		// Token: 0x170068C6 RID: 26822
		// (get) Token: 0x06015F64 RID: 89956 RVA: 0x00866EA2 File Offset: 0x008650A2
		public Guid ListId
		{
			get
			{
				return base.RenderContext.ListId;
			}
		}

		// Token: 0x170068C7 RID: 26823
		// (get) Token: 0x06015F65 RID: 89957 RVA: 0x00866EAF File Offset: 0x008650AF
		internal string ListIdForUrlKeyValue
		{
			get
			{
				return this.List.IdForUrlKeyValue;
			}
		}

		// Token: 0x170068C8 RID: 26824
		// (get) Token: 0x06015F66 RID: 89958 RVA: 0x00866EBC File Offset: 0x008650BC
		public SPView View
		{
			get
			{
				return base.RenderContext.ViewContext.View;
			}
		}

		// Token: 0x170068C9 RID: 26825
		// (get) Token: 0x06015F67 RID: 89959 RVA: 0x00866ECE File Offset: 0x008650CE
		public Guid ViewId
		{
			get
			{
				return base.RenderContext.ViewContext.ViewId;
			}
		}

		// Token: 0x170068CA RID: 26826
		// (get) Token: 0x06015F68 RID: 89960 RVA: 0x00866EE0 File Offset: 0x008650E0
		protected override ITemplate ControlTemplate
		{
			get
			{
				if (this.Page != null && this.Page.IsCallback && this.AlternateTemplateContainsCallbackMenuItems)
				{
					return base.AlternateTemplate;
				}
				return base.ControlTemplate;
			}
		}

		// Token: 0x170068CB RID: 26827
		// (get) Token: 0x06015F69 RID: 89961 RVA: 0x00866F0C File Offset: 0x0086510C
		// (set) Token: 0x06015F6A RID: 89962 RVA: 0x00866F3D File Offset: 0x0086513D
		public MenuTemplate MenuTemplateControl
		{
			get
			{
				if (this.m_menuTemplate == null)
				{
					if (this.ControlTemplate != null)
					{
						this.EnsureChildControls();
					}
					if (this.m_menuTemplate == null)
					{
						this.m_menuTemplate = new FeatureMenuTemplate();
					}
				}
				return this.m_menuTemplate;
			}
			set
			{
				this.m_menuTemplate = value;
			}
		}

		// Token: 0x170068CC RID: 26828
		// (get) Token: 0x06015F6B RID: 89963 RVA: 0x00866F46 File Offset: 0x00865146
		// (set) Token: 0x06015F6C RID: 89964 RVA: 0x00866F5C File Offset: 0x0086515C
		public Menu MenuControl
		{
			get
			{
				if (this.m_menu == null)
				{
					this.EnsureChildControls();
				}
				return this.m_menu;
			}
			set
			{
				this.m_menu = value;
			}
		}

		// Token: 0x170068CD RID: 26829
		// (get) Token: 0x06015F6D RID: 89965 RVA: 0x00866F65 File Offset: 0x00865165
		// (set) Token: 0x06015F6E RID: 89966 RVA: 0x00866F6D File Offset: 0x0086516D
		public string AccessKey
		{
			get
			{
				return this.m_accessKey;
			}
			set
			{
				this.m_accessKey = value;
			}
		}

		// Token: 0x170068CE RID: 26830
		// (get) Token: 0x06015F6F RID: 89967 RVA: 0x00866F76 File Offset: 0x00865176
		// (set) Token: 0x06015F70 RID: 89968 RVA: 0x00866F7E File Offset: 0x0086517E
		public MenuAlignment MenuAlignment
		{
			get
			{
				return this.m_menuAlignment;
			}
			set
			{
				this.m_menuAlignment = value;
			}
		}

		// Token: 0x170068CF RID: 26831
		// (get) Token: 0x06015F71 RID: 89969 RVA: 0x00866F87 File Offset: 0x00865187
		// (set) Token: 0x06015F72 RID: 89970 RVA: 0x00866F8F File Offset: 0x0086518F
		public string AlignmentElementOverrideClientId
		{
			get
			{
				return this.alignmentElementOverrideClientId;
			}
			set
			{
				this.alignmentElementOverrideClientId = value;
			}
		}

		// Token: 0x170068D0 RID: 26832
		// (get) Token: 0x06015F73 RID: 89971 RVA: 0x00866F98 File Offset: 0x00865198
		// (set) Token: 0x06015F74 RID: 89972 RVA: 0x00866FA0 File Offset: 0x008651A0
		public bool AlignToParent
		{
			get
			{
				return this.m_alignToParent;
			}
			set
			{
				this.m_alignToParent = value;
			}
		}

		// Token: 0x170068D1 RID: 26833
		// (get) Token: 0x06015F75 RID: 89973 RVA: 0x00866FA9 File Offset: 0x008651A9
		// (set) Token: 0x06015F76 RID: 89974 RVA: 0x00866FB1 File Offset: 0x008651B1
		public string ImageUrl
		{
			get
			{
				return this.m_imageUrl;
			}
			set
			{
				this.m_imageUrl = value;
			}
		}

		// Token: 0x170068D2 RID: 26834
		// (get) Token: 0x06015F77 RID: 89975 RVA: 0x00866FBA File Offset: 0x008651BA
		// (set) Token: 0x06015F78 RID: 89976 RVA: 0x00866FC2 File Offset: 0x008651C2
		public string PrefixHtml
		{
			get
			{
				return this.m_prefixHtml;
			}
			set
			{
				this.m_prefixHtml = value;
			}
		}

		// Token: 0x170068D3 RID: 26835
		// (get) Token: 0x06015F79 RID: 89977 RVA: 0x00866FCB File Offset: 0x008651CB
		// (set) Token: 0x06015F7A RID: 89978 RVA: 0x00866FD3 File Offset: 0x008651D3
		public string SuffixHtml
		{
			get
			{
				return this.m_suffixHtml;
			}
			set
			{
				this.m_suffixHtml = value;
			}
		}

		// Token: 0x170068D4 RID: 26836
		// (get) Token: 0x06015F7B RID: 89979 RVA: 0x00866FDC File Offset: 0x008651DC
		// (set) Token: 0x06015F7C RID: 89980 RVA: 0x00866FE4 File Offset: 0x008651E4
		public string MenuNotVisibleHtml
		{
			get
			{
				return this.m_menuNotVisibleHtml;
			}
			set
			{
				this.m_menuNotVisibleHtml = value;
			}
		}

		// Token: 0x170068D5 RID: 26837
		// (get) Token: 0x06015F7D RID: 89981 RVA: 0x00866FED File Offset: 0x008651ED
		// (set) Token: 0x06015F7E RID: 89982 RVA: 0x00866FF5 File Offset: 0x008651F5
		public SPBasePermissions CallbackVisibilityPermission
		{
			get
			{
				return this.m_callbackVisibilityPermission;
			}
			set
			{
				this.m_callbackVisibilityPermission = value;
			}
		}

		// Token: 0x170068D6 RID: 26838
		// (get) Token: 0x06015F7F RID: 89983 RVA: 0x00866FFE File Offset: 0x008651FE
		// (set) Token: 0x06015F80 RID: 89984 RVA: 0x00867006 File Offset: 0x00865206
		public bool CallbackVisibileToUnauthenticated
		{
			get
			{
				return this.m_callbackVisibileToUnauthenticated;
			}
			set
			{
				this.m_callbackVisibileToUnauthenticated = value;
			}
		}

		// Token: 0x170068D7 RID: 26839
		// (get) Token: 0x06015F81 RID: 89985 RVA: 0x00867010 File Offset: 0x00865210
		// (set) Token: 0x06015F82 RID: 89986 RVA: 0x00867109 File Offset: 0x00865309
		public override bool Visible
		{
			get
			{
				if (this.AlternateTemplateContainsCallbackMenuItems)
				{
					if (!this.CallbackVisibileToUnauthenticated && !HttpContext.Current.User.Identity.IsAuthenticated)
					{
						return false;
					}
					if (this.CallbackVisibilityPermission == SPBasePermissions.EmptyMask)
					{
						return true;
					}
					SPBasePermissions spbasePermissions = SPBasePermissions.EmptyMask;
					if (SPContext.Current.Web != null)
					{
						spbasePermissions |= SPContext.Current.Web.EffectiveBasePermissions;
					}
					if (SPContext.Current.List != null)
					{
						spbasePermissions |= SPContext.Current.List.EffectiveBasePermissionsForUI;
					}
					if (SPContext.Current.PageBasePermissions != null)
					{
						spbasePermissions |= SPContext.Current.PageBasePermissions.Value;
					}
					else if (SPContext.Current.ListItem != null && SPContext.Current.ListItem.ID != 0)
					{
						spbasePermissions |= SPContext.Current.ListItem.EffectiveBasePermissionsForUI;
					}
					SPBasePermissions spbasePermissions2 = ~(SPBasePermissions.ViewListItems | SPBasePermissions.OpenItems | SPBasePermissions.ViewVersions | SPBasePermissions.ViewFormPages | SPBasePermissions.Open | SPBasePermissions.ViewPages | SPBasePermissions.CreateSSCSite | SPBasePermissions.BrowseUserInfo | SPBasePermissions.UseClientIntegration | SPBasePermissions.UseRemoteAPIs | SPBasePermissions.CreateAlerts);
					SPBasePermissions spbasePermissions3 = spbasePermissions & spbasePermissions2;
					if (spbasePermissions3 == SPBasePermissions.EmptyMask)
					{
						return false;
					}
				}
				return base.Visible;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x170068D8 RID: 26840
		// (get) Token: 0x06015F83 RID: 89987 RVA: 0x00867114 File Offset: 0x00865314
		internal string WebLayoutsPath
		{
			get
			{
				string text = this.List.ParentWebUrl;
				if (!text.EndsWith("/"))
				{
					text += "/";
				}
				return text + SPUtility.ContextLayoutsFolder + "/";
			}
		}

		// Token: 0x170068D9 RID: 26841
		// (get) Token: 0x06015F84 RID: 89988 RVA: 0x00867156 File Offset: 0x00865356
		// (set) Token: 0x06015F85 RID: 89989 RVA: 0x0086715E File Offset: 0x0086535E
		public bool AlternateTemplateContainsCallbackMenuItems
		{
			get
			{
				return this.m_alternateTemplateContainsCallbackMenuItems;
			}
			set
			{
				this.m_alternateTemplateContainsCallbackMenuItems = value;
			}
		}

		// Token: 0x06015F86 RID: 89990 RVA: 0x00867167 File Offset: 0x00865367
		protected virtual void SetMenuItemProperties()
		{
		}

		// Token: 0x06015F87 RID: 89991 RVA: 0x00867169 File Offset: 0x00865369
		protected virtual void AddMenuItems()
		{
		}

		// Token: 0x06015F88 RID: 89992 RVA: 0x0086716B File Offset: 0x0086536B
		public MenuItemTemplate GetMenuItem(string menuItemId)
		{
			return this.GetMenuItem(this.MenuTemplateControl.Controls, menuItemId);
		}

		// Token: 0x06015F89 RID: 89993 RVA: 0x00867180 File Offset: 0x00865380
		private MenuItemTemplate GetMenuItem(ControlCollection controls, string menuItemId)
		{
			foreach (object obj in controls)
			{
				Control control = (Control)obj;
				if (control is MenuItemTemplate)
				{
					if (control.ID == menuItemId)
					{
						return (MenuItemTemplate)control;
					}
				}
				else if (!(control is MenuSeparatorTemplate) && !(control is SubMenuTemplate) && control.Controls.Count != 0)
				{
					MenuItemTemplate menuItem = this.GetMenuItem(control.Controls, menuItemId);
					if (menuItem != null)
					{
						return menuItem;
					}
				}
			}
			return null;
		}

		// Token: 0x06015F8A RID: 89994 RVA: 0x00867224 File Offset: 0x00865424
		public void HideMenuItemGroup(int menuItemGroupId)
		{
			this.SetMenuItemGroupVisibility(this.MenuTemplateControl.Controls, menuItemGroupId, false);
		}

		// Token: 0x06015F8B RID: 89995 RVA: 0x00867239 File Offset: 0x00865439
		public void ShowMenuItemGroup(int menuItemGroupId)
		{
			this.SetMenuItemGroupVisibility(this.MenuTemplateControl.Controls, menuItemGroupId, true);
		}

		// Token: 0x06015F8C RID: 89996 RVA: 0x00867250 File Offset: 0x00865450
		private void SetMenuItemGroupVisibility(ControlCollection controls, int menuItemGroupId, bool visible)
		{
			foreach (object obj in controls)
			{
				Control control = (Control)obj;
				if (control is MenuItemTemplate)
				{
					if (((MenuItemTemplate)control).MenuGroupId != menuItemGroupId)
					{
						continue;
					}
					control.Visible = visible;
				}
				if (control is MenuSeparatorTemplate)
				{
					if (((MenuSeparatorTemplate)control).MenuGroupId != menuItemGroupId)
					{
						continue;
					}
					control.Visible = visible;
				}
				if (control is SubMenuTemplate)
				{
					if (((SubMenuTemplate)control).MenuGroupId != menuItemGroupId)
					{
						continue;
					}
					control.Visible = visible;
				}
				this.SetMenuItemGroupVisibility(control.Controls, menuItemGroupId, visible);
			}
		}

		// Token: 0x06015F8D RID: 89997 RVA: 0x00867304 File Offset: 0x00865504
		public virtual MenuItemTemplate AddMenuItem(string id, string displayName, string imageUrl, string description, string navigateUrl, string onClickScript)
		{
			return this.AddMenuItem(id, displayName, imageUrl, description, navigateUrl, onClickScript, SPBasePermissions.EmptyMask, PermissionContext.CurrentSite);
		}

		// Token: 0x06015F8E RID: 89998 RVA: 0x00867324 File Offset: 0x00865524
		public virtual MenuItemTemplate AddMenuItem(string id, string displayName, string imageUrl, string description, string navigateUrl, string onClickScript, SPBasePermissions permissions, PermissionContext context)
		{
			MenuItemTemplate menuItemTemplate = new MenuItemTemplate();
			menuItemTemplate.ID = id;
			menuItemTemplate.Text = displayName;
			menuItemTemplate.Description = description;
			menuItemTemplate.Permissions = permissions;
			menuItemTemplate.PermissionContext = context;
			if (!string.IsNullOrEmpty(imageUrl))
			{
				if (imageUrl.IndexOf("/") == -1)
				{
					imageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/" + imageUrl;
				}
				menuItemTemplate.ImageUrl = imageUrl;
			}
			else
			{
				imageUrl = SPHttpUtility.NoEncode("/" + SPUtility.ContextLayoutsFolder + "/images/MenuNewItem.gif");
				menuItemTemplate.ImageUrl = imageUrl;
			}
			if (!string.IsNullOrEmpty(navigateUrl))
			{
				menuItemTemplate.ClientOnClickNavigateUrl = navigateUrl;
			}
			else
			{
				menuItemTemplate.ClientOnClickScript = onClickScript;
			}
			this.MenuTemplateControl.Controls.Add(menuItemTemplate);
			return menuItemTemplate;
		}

		// Token: 0x06015F8F RID: 89999 RVA: 0x008673E2 File Offset: 0x008655E2
		public void AddMenuItemSeparator()
		{
			this.MenuTemplateControl.Controls.Add(new MenuSeparatorTemplate());
		}

		// Token: 0x06015F90 RID: 90000 RVA: 0x008673FC File Offset: 0x008655FC
		public static ToolBarMenuButton GetMenuControl(Control childControl)
		{
			if (childControl == null)
			{
				throw new ArgumentNullException("childControl");
			}
			Control control = childControl.Parent;
			while (control != null && !(control is HtmlForm))
			{
				if (control is ToolBarMenuButton)
				{
					return (ToolBarMenuButton)control;
				}
				control = control.Parent;
			}
			return null;
		}

		// Token: 0x170068DA RID: 26842
		// (get) Token: 0x06015F91 RID: 90001 RVA: 0x00867442 File Offset: 0x00865642
		internal bool DoclibExplorerView
		{
			get
			{
				return this.List.BaseType == SPBaseType.DocumentLibrary && this.View != null && this.View.BaseViewID == "3";
			}
		}

		// Token: 0x06015F92 RID: 90002 RVA: 0x00867474 File Offset: 0x00865674
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "ToolBarMenuButton.CreateChildControls for {0}", new object[] { base.GetType().Name })))
			{
				base.CreateChildControls();
				foreach (object obj in this.TemplateContainer.Controls)
				{
					Control control = (Control)obj;
					if (control is MenuTemplate)
					{
						this.m_menuTemplate = (MenuTemplate)control;
					}
					if (control is Menu)
					{
						this.m_menu = (Menu)control;
					}
				}
				if (this.m_menu == null)
				{
					this.m_menu = new Menu();
					this.m_menu.ID = "Menu";
					this.Controls.Add(this.m_menu);
				}
				if (this.m_menuTemplate == null)
				{
					this.Controls.Add(this.TemplateContainer);
				}
				if (!base.InDesign)
				{
					this.AddMenuItems();
				}
				this.MenuControl.Text = this.Text;
				this.MenuControl.Template = this.MenuTemplateControl;
				this.MenuControl.AccessKey = this.AccessKey;
				this.MenuControl.ImageUrl = this.ImageUrl;
				this.MenuControl.PrefixHtml = this.PrefixHtml;
				this.MenuControl.SuffixHtml = this.SuffixHtml;
				this.MenuControl.MenuNotVisibleHtml = this.MenuNotVisibleHtml;
				this.MenuControl.MenuFormat = MenuFormat.ArrowAlwaysVisible;
				this.MenuControl.HoverCellActiveCssClass = "ms-menubuttonactivehover";
				this.MenuControl.HoverCellInActiveCssClass = "ms-menubuttoninactivehover";
				this.MenuControl.MenuAlignment = this.MenuAlignment;
				this.MenuControl.AlignmentElementOverrideClientId = this.AlignmentElementOverrideClientId;
				if (this.AlternateTemplateContainsCallbackMenuItems)
				{
					this.MenuControl.CallbackMenuGeneration += this.CallbackMenuGenerationHandler;
				}
				if (this.AlignToParent && this.Parent != null)
				{
					this.MenuControl.AlignmentElementOverrideClientId = this.Parent.ClientID.ToString();
				}
				if (!string.IsNullOrEmpty(this.ToolTip))
				{
					this.MenuControl.ToolTip = this.ToolTip;
				}
				if (this.MenuTemplateControl is FeatureMenuTemplate && this.List != null)
				{
					((FeatureMenuTemplate)this.MenuTemplateControl).ListTemplateId = this.List.BaseTemplate.ToString("D");
				}
				this.TemplateContainer.Controls.Add(this.MenuTemplateControl);
				this.TemplateContainer.Controls.Add(this.MenuControl);
			}
		}

		// Token: 0x06015F93 RID: 90003 RVA: 0x0086774C File Offset: 0x0086594C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (!DeltaPage.IsStartPage)
			{
				if (this.Page != null && this.Page.IsPostBack && !this.Page.IsCallback && this.AlternateTemplateContainsCallbackMenuItems)
				{
					base.TemplateOverride = TemplateOverride.Both;
					this.AlternateTemplateContainsCallbackMenuItems = false;
				}
				if (!base.InDesign && this.Page != null && !this.AlternateTemplateContainsCallbackMenuItems)
				{
					this.Page.PreRenderComplete += this.CheckVisibleChildControls;
				}
			}
		}

		// Token: 0x06015F94 RID: 90004 RVA: 0x008677CE File Offset: 0x008659CE
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (!base.InDesign)
			{
				this.SetMenuItemProperties();
			}
			this.EnsureChildControls();
		}

		// Token: 0x06015F95 RID: 90005 RVA: 0x008677EB File Offset: 0x008659EB
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			ImageLink.AddImageToPage(this.ImageUrl);
		}

		// Token: 0x06015F96 RID: 90006 RVA: 0x008677FF File Offset: 0x008659FF
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			this.EnsureChildControls();
			if (base.InDesign || this.Visible || this.AlternateTemplateContainsCallbackMenuItems)
			{
				base.Render(output);
				return;
			}
			output.Write(this.MenuNotVisibleHtml);
		}

		// Token: 0x06015F97 RID: 90007 RVA: 0x00867834 File Offset: 0x00865A34
		private void CheckVisibleChildControls(object sender, EventArgs e)
		{
			if (!SPKillSwitch.IsActivated(SPSharePromotedActionButton.checkClientRenderlKillSwitch, "3/23/2017", "Return if ClientRender."))
			{
				DeltaPage deltaPage = this.Page as DeltaPage;
				if (deltaPage != null && deltaPage.IsClientRender)
				{
					return;
				}
			}
			if ((this.MenuControl == null || string.IsNullOrEmpty(this.MenuControl.ClientAlternativeOnClickScript)) && !this.HasVisibleButtonItem(this.Controls))
			{
				this.Visible = false;
			}
		}

		// Token: 0x06015F98 RID: 90008 RVA: 0x008678A0 File Offset: 0x00865AA0
		private bool HasVisibleButtonItem(ControlCollection controls)
		{
			foreach (object obj in controls)
			{
				Control control = (Control)obj;
				if (!(control is LiteralControl) && control.Visible)
				{
					if (control is SPLinkButton || control is ToolBarButton || control is MenuItemTemplate)
					{
						if (control.Visible)
						{
							return true;
						}
					}
					else if (this.HasVisibleButtonItem(control.Controls))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06015F99 RID: 90009 RVA: 0x00867938 File Offset: 0x00865B38
		protected void CallbackMenuGenerationHandler(object sender, CallbackMenuGenerationEventArgs arguments)
		{
			List<Control> list = new List<Control>();
			foreach (object obj in this.MenuTemplateControl.Controls)
			{
				Control control = (Control)obj;
				list.Add(control);
			}
			foreach (Control control2 in list)
			{
				arguments.CallbackTemplate.Controls.Add(control2);
			}
		}

		// Token: 0x0400E136 RID: 57654
		private string m_text = string.Empty;

		// Token: 0x0400E137 RID: 57655
		private string m_tooltip = string.Empty;

		// Token: 0x0400E138 RID: 57656
		private SPList _list;

		// Token: 0x0400E139 RID: 57657
		private MenuTemplate m_menuTemplate;

		// Token: 0x0400E13A RID: 57658
		private Menu m_menu;

		// Token: 0x0400E13B RID: 57659
		private string m_accessKey;

		// Token: 0x0400E13C RID: 57660
		private MenuAlignment m_menuAlignment = MenuAlignment.Left;

		// Token: 0x0400E13D RID: 57661
		private string alignmentElementOverrideClientId;

		// Token: 0x0400E13E RID: 57662
		private bool m_alignToParent;

		// Token: 0x0400E13F RID: 57663
		private string m_imageUrl;

		// Token: 0x0400E140 RID: 57664
		private string m_prefixHtml;

		// Token: 0x0400E141 RID: 57665
		private string m_suffixHtml;

		// Token: 0x0400E142 RID: 57666
		private string m_menuNotVisibleHtml;

		// Token: 0x0400E143 RID: 57667
		private SPBasePermissions m_callbackVisibilityPermission;

		// Token: 0x0400E144 RID: 57668
		private bool m_callbackVisibileToUnauthenticated;

		// Token: 0x0400E145 RID: 57669
		private bool m_alternateTemplateContainsCallbackMenuItems;
	}
}
