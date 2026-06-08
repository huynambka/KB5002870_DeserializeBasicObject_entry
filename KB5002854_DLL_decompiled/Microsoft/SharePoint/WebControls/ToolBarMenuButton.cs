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

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class ToolBarMenuButton : TemplateBasedControl
{
	private string m_text = string.Empty;

	private string m_tooltip = string.Empty;

	private SPList _list;

	private MenuTemplate m_menuTemplate;

	private Menu m_menu;

	private string m_accessKey;

	private MenuAlignment m_menuAlignment = MenuAlignment.Left;

	private string alignmentElementOverrideClientId;

	private bool m_alignToParent;

	private string m_imageUrl;

	private string m_prefixHtml;

	private string m_suffixHtml;

	private string m_menuNotVisibleHtml;

	private SPBasePermissions m_callbackVisibilityPermission;

	private bool m_callbackVisibileToUnauthenticated;

	private bool m_alternateTemplateContainsCallbackMenuItems;

	public virtual string Text
	{
		get
		{
			return m_text;
		}
		set
		{
			m_text = value;
		}
	}

	public string ToolTip
	{
		get
		{
			return m_tooltip;
		}
		set
		{
			m_tooltip = value;
		}
	}

	public virtual SPList List
	{
		get
		{
			SPList list = base.RenderContext.List;
			if (_list == null)
			{
				return list;
			}
			return _list;
		}
		internal set
		{
			_list = value;
		}
	}

	public Guid ListId => base.RenderContext.ListId;

	internal string ListIdForUrlKeyValue => List.IdForUrlKeyValue;

	public SPView View => base.RenderContext.ViewContext.View;

	public Guid ViewId => base.RenderContext.ViewContext.ViewId;

	protected override ITemplate ControlTemplate
	{
		get
		{
			if (Page != null && Page.IsCallback && AlternateTemplateContainsCallbackMenuItems)
			{
				return base.AlternateTemplate;
			}
			return base.ControlTemplate;
		}
	}

	public MenuTemplate MenuTemplateControl
	{
		get
		{
			if (m_menuTemplate == null)
			{
				if (ControlTemplate != null)
				{
					EnsureChildControls();
				}
				if (m_menuTemplate == null)
				{
					m_menuTemplate = new FeatureMenuTemplate();
				}
			}
			return m_menuTemplate;
		}
		set
		{
			m_menuTemplate = value;
		}
	}

	public Menu MenuControl
	{
		get
		{
			if (m_menu == null)
			{
				EnsureChildControls();
			}
			return m_menu;
		}
		set
		{
			m_menu = value;
		}
	}

	public string AccessKey
	{
		get
		{
			return m_accessKey;
		}
		set
		{
			m_accessKey = value;
		}
	}

	public MenuAlignment MenuAlignment
	{
		get
		{
			return m_menuAlignment;
		}
		set
		{
			m_menuAlignment = value;
		}
	}

	public string AlignmentElementOverrideClientId
	{
		get
		{
			return alignmentElementOverrideClientId;
		}
		set
		{
			alignmentElementOverrideClientId = value;
		}
	}

	public bool AlignToParent
	{
		get
		{
			return m_alignToParent;
		}
		set
		{
			m_alignToParent = value;
		}
	}

	public string ImageUrl
	{
		get
		{
			return m_imageUrl;
		}
		set
		{
			m_imageUrl = value;
		}
	}

	public string PrefixHtml
	{
		get
		{
			return m_prefixHtml;
		}
		set
		{
			m_prefixHtml = value;
		}
	}

	public string SuffixHtml
	{
		get
		{
			return m_suffixHtml;
		}
		set
		{
			m_suffixHtml = value;
		}
	}

	public string MenuNotVisibleHtml
	{
		get
		{
			return m_menuNotVisibleHtml;
		}
		set
		{
			m_menuNotVisibleHtml = value;
		}
	}

	public SPBasePermissions CallbackVisibilityPermission
	{
		get
		{
			return m_callbackVisibilityPermission;
		}
		set
		{
			m_callbackVisibilityPermission = value;
		}
	}

	public bool CallbackVisibileToUnauthenticated
	{
		get
		{
			return m_callbackVisibileToUnauthenticated;
		}
		set
		{
			m_callbackVisibileToUnauthenticated = value;
		}
	}

	public override bool Visible
	{
		get
		{
			if (AlternateTemplateContainsCallbackMenuItems)
			{
				if (!CallbackVisibileToUnauthenticated && !HttpContext.Current.User.Identity.IsAuthenticated)
				{
					return false;
				}
				if (CallbackVisibilityPermission == SPBasePermissions.EmptyMask)
				{
					return true;
				}
				SPBasePermissions sPBasePermissions = SPBasePermissions.EmptyMask;
				if (SPContext.Current.Web != null)
				{
					sPBasePermissions |= SPContext.Current.Web.EffectiveBasePermissions;
				}
				if (SPContext.Current.List != null)
				{
					sPBasePermissions |= SPContext.Current.List.EffectiveBasePermissionsForUI;
				}
				if (SPContext.Current.PageBasePermissions.HasValue)
				{
					sPBasePermissions |= SPContext.Current.PageBasePermissions.Value;
				}
				else if (SPContext.Current.ListItem != null && SPContext.Current.ListItem.ID != 0)
				{
					sPBasePermissions |= SPContext.Current.ListItem.EffectiveBasePermissionsForUI;
				}
				SPBasePermissions sPBasePermissions2 = ~(SPBasePermissions.ViewListItems | SPBasePermissions.OpenItems | SPBasePermissions.ViewVersions | SPBasePermissions.ViewFormPages | SPBasePermissions.Open | SPBasePermissions.ViewPages | SPBasePermissions.CreateSSCSite | SPBasePermissions.BrowseUserInfo | SPBasePermissions.UseClientIntegration | SPBasePermissions.UseRemoteAPIs | SPBasePermissions.CreateAlerts);
				SPBasePermissions sPBasePermissions3 = sPBasePermissions & sPBasePermissions2;
				if (sPBasePermissions3 == SPBasePermissions.EmptyMask)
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

	internal string WebLayoutsPath
	{
		get
		{
			string text = List.ParentWebUrl;
			if (!text.EndsWith("/"))
			{
				text += "/";
			}
			return text + SPUtility.ContextLayoutsFolder + "/";
		}
	}

	public bool AlternateTemplateContainsCallbackMenuItems
	{
		get
		{
			return m_alternateTemplateContainsCallbackMenuItems;
		}
		set
		{
			m_alternateTemplateContainsCallbackMenuItems = value;
		}
	}

	internal bool DoclibExplorerView
	{
		get
		{
			if (List.BaseType == SPBaseType.DocumentLibrary && View != null && View.BaseViewID == "3")
			{
				return true;
			}
			return false;
		}
	}

	internal static ViewToolBar GetParentViewToolBar(Control control)
	{
		Control parent = control.Parent;
		while (parent != null && !(parent is HtmlForm))
		{
			if (parent is ViewToolBar result)
			{
				return result;
			}
			parent = parent.Parent;
		}
		return null;
	}

	internal static WebPart GetParentWebPart(Control control)
	{
		Control parent = control.Parent;
		while (parent != null && !(parent is HtmlForm))
		{
			if (parent is WebPart result)
			{
				return result;
			}
			parent = parent.Parent;
		}
		return null;
	}

	protected virtual void SetMenuItemProperties()
	{
	}

	protected virtual void AddMenuItems()
	{
	}

	public MenuItemTemplate GetMenuItem(string menuItemId)
	{
		return GetMenuItem(MenuTemplateControl.Controls, menuItemId);
	}

	private MenuItemTemplate GetMenuItem(ControlCollection controls, string menuItemId)
	{
		foreach (Control control in controls)
		{
			if (control is MenuItemTemplate)
			{
				if (control.ID == menuItemId)
				{
					return (MenuItemTemplate)control;
				}
			}
			else if (!(control is MenuSeparatorTemplate) && !(control is SubMenuTemplate) && control.Controls.Count != 0)
			{
				MenuItemTemplate menuItem = GetMenuItem(control.Controls, menuItemId);
				if (menuItem != null)
				{
					return menuItem;
				}
			}
		}
		return null;
	}

	public void HideMenuItemGroup(int menuItemGroupId)
	{
		SetMenuItemGroupVisibility(MenuTemplateControl.Controls, menuItemGroupId, visible: false);
	}

	public void ShowMenuItemGroup(int menuItemGroupId)
	{
		SetMenuItemGroupVisibility(MenuTemplateControl.Controls, menuItemGroupId, visible: true);
	}

	private void SetMenuItemGroupVisibility(ControlCollection controls, int menuItemGroupId, bool visible)
	{
		foreach (Control control in controls)
		{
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
			SetMenuItemGroupVisibility(control.Controls, menuItemGroupId, visible);
		}
	}

	public virtual MenuItemTemplate AddMenuItem(string id, string displayName, string imageUrl, string description, string navigateUrl, string onClickScript)
	{
		return AddMenuItem(id, displayName, imageUrl, description, navigateUrl, onClickScript, SPBasePermissions.EmptyMask, PermissionContext.CurrentSite);
	}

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
		MenuTemplateControl.Controls.Add(menuItemTemplate);
		return menuItemTemplate;
	}

	public void AddMenuItemSeparator()
	{
		MenuTemplateControl.Controls.Add(new MenuSeparatorTemplate());
	}

	public static ToolBarMenuButton GetMenuControl(Control childControl)
	{
		if (childControl == null)
		{
			throw new ArgumentNullException("childControl");
		}
		Control parent = childControl.Parent;
		while (parent != null && !(parent is HtmlForm))
		{
			if (parent is ToolBarMenuButton)
			{
				return (ToolBarMenuButton)parent;
			}
			parent = parent.Parent;
		}
		return null;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "ToolBarMenuButton.CreateChildControls for {0}", new object[1] { GetType().Name })))
		{
			base.CreateChildControls();
			foreach (Control control in TemplateContainer.Controls)
			{
				if (control is MenuTemplate)
				{
					m_menuTemplate = (MenuTemplate)control;
				}
				if (control is Menu)
				{
					m_menu = (Menu)control;
				}
			}
			if (m_menu == null)
			{
				m_menu = new Menu();
				m_menu.ID = "Menu";
				Controls.Add(m_menu);
			}
			if (m_menuTemplate == null)
			{
				Controls.Add(TemplateContainer);
			}
			if (!base.InDesign)
			{
				AddMenuItems();
			}
			MenuControl.Text = Text;
			MenuControl.Template = MenuTemplateControl;
			MenuControl.AccessKey = AccessKey;
			MenuControl.ImageUrl = ImageUrl;
			MenuControl.PrefixHtml = PrefixHtml;
			MenuControl.SuffixHtml = SuffixHtml;
			MenuControl.MenuNotVisibleHtml = MenuNotVisibleHtml;
			MenuControl.MenuFormat = MenuFormat.ArrowAlwaysVisible;
			MenuControl.HoverCellActiveCssClass = "ms-menubuttonactivehover";
			MenuControl.HoverCellInActiveCssClass = "ms-menubuttoninactivehover";
			MenuControl.MenuAlignment = MenuAlignment;
			MenuControl.AlignmentElementOverrideClientId = AlignmentElementOverrideClientId;
			if (AlternateTemplateContainsCallbackMenuItems)
			{
				MenuControl.CallbackMenuGeneration += CallbackMenuGenerationHandler;
			}
			if (AlignToParent && Parent != null)
			{
				MenuControl.AlignmentElementOverrideClientId = Parent.ClientID.ToString();
			}
			if (!string.IsNullOrEmpty(ToolTip))
			{
				MenuControl.ToolTip = ToolTip;
			}
			if (MenuTemplateControl is FeatureMenuTemplate && List != null)
			{
				((FeatureMenuTemplate)MenuTemplateControl).ListTemplateId = List.BaseTemplate.ToString("D");
			}
			TemplateContainer.Controls.Add(MenuTemplateControl);
			TemplateContainer.Controls.Add(MenuControl);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (!DeltaPage.IsStartPage)
		{
			if (Page != null && Page.IsPostBack && !Page.IsCallback && AlternateTemplateContainsCallbackMenuItems)
			{
				base.TemplateOverride = TemplateOverride.Both;
				AlternateTemplateContainsCallbackMenuItems = false;
			}
			if (!base.InDesign && Page != null && !AlternateTemplateContainsCallbackMenuItems)
			{
				Page.PreRenderComplete += CheckVisibleChildControls;
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!base.InDesign)
		{
			SetMenuItemProperties();
		}
		EnsureChildControls();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		ImageLink.AddImageToPage(ImageUrl);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		EnsureChildControls();
		if (base.InDesign || Visible || AlternateTemplateContainsCallbackMenuItems)
		{
			base.Render(output);
		}
		else
		{
			output.Write(MenuNotVisibleHtml);
		}
	}

	private void CheckVisibleChildControls(object sender, EventArgs e)
	{
		if ((SPKillSwitch.IsActivated(SPSharePromotedActionButton.checkClientRenderlKillSwitch, "3/23/2017", "Return if ClientRender.") || !(Page is DeltaPage { IsClientRender: not false })) && (MenuControl == null || string.IsNullOrEmpty(MenuControl.ClientAlternativeOnClickScript)) && !HasVisibleButtonItem(Controls))
		{
			Visible = false;
		}
	}

	private bool HasVisibleButtonItem(ControlCollection controls)
	{
		foreach (Control control in controls)
		{
			if (control is LiteralControl || !control.Visible)
			{
				continue;
			}
			if (control is SPLinkButton || control is ToolBarButton || control is MenuItemTemplate)
			{
				if (control.Visible)
				{
					return true;
				}
			}
			else if (HasVisibleButtonItem(control.Controls))
			{
				return true;
			}
		}
		return false;
	}

	protected void CallbackMenuGenerationHandler(object sender, CallbackMenuGenerationEventArgs arguments)
	{
		List<Control> list = new List<Control>();
		foreach (Control control in MenuTemplateControl.Controls)
		{
			list.Add(control);
		}
		foreach (Control item in list)
		{
			arguments.CallbackTemplate.Controls.Add(item);
		}
	}
}
