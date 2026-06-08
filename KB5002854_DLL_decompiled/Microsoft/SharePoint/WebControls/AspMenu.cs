using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.PageInstrumentation;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Designer(typeof(AspMenuDesigner))]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[ToolboxData("<{0}:AspMenu runat=\"server\" />")]
public sealed class AspMenu : System.Web.UI.WebControls.Menu, ICallbackEventHandler
{
	private const string cssFile = "menu-21.css";

	private string m_idPrefix;

	private Dictionary<string, System.Web.UI.WebControls.MenuItem> menuItemDictionary = new Dictionary<string, System.Web.UI.WebControls.MenuItem>(StringComparer.OrdinalIgnoreCase);

	private Dictionary<string, Tuple<System.Web.UI.WebControls.MenuItem, bool>> docLibAndGenericListDictionary = new Dictionary<string, Tuple<System.Web.UI.WebControls.MenuItem, bool>>(StringComparer.OrdinalIgnoreCase);

	private bool allowScriptUrls = true;

	private Dictionary<System.Web.UI.WebControls.MenuItem, bool> allowScriptUrlItems;

	private bool adjustForShowStartingNode;

	private bool adjustForShowStartingNodePerformed;

	private bool customSelectionEnabled = true;

	private System.Web.UI.WebControls.MenuItem urlMatchedSelectedItem;

	private bool selectStaticItemsOnly = true;

	private bool performTargetBinding = true;

	private bool useSimpleRendering;

	private bool ajaxRender;

	private bool editable = true;

	private bool encodeTitle = true;

	private bool renderBlankImage;

	private bool accessKeyWritten;

	private bool dynamicMenuItemsRendered;

	private bool useSeparateCss;

	private VirtualNavigationWebPart m_loggingWebPart;

	private static readonly Guid s_ListOnePageKillSwitch = new Guid("231319CB-52CC-4B6B-86B7-547665CEB111");

	private int localStaticDisplayLevels;

	private int localDynamicDisplayLevels;

	private string callbackEventArgument;

	[Category("Behavior")]
	public bool CustomSelectionEnabled
	{
		get
		{
			return customSelectionEnabled;
		}
		set
		{
			customSelectionEnabled = value;
		}
	}

	[Category("Behavior")]
	public bool SelectStaticItemsOnly
	{
		get
		{
			return selectStaticItemsOnly;
		}
		set
		{
			selectStaticItemsOnly = value;
		}
	}

	[Category("Behavior")]
	public bool PerformTargetBinding
	{
		get
		{
			return performTargetBinding;
		}
		set
		{
			performTargetBinding = value;
		}
	}

	[Category("Behavior")]
	public bool UseSimpleRendering
	{
		get
		{
			return useSimpleRendering;
		}
		set
		{
			useSimpleRendering = value;
		}
	}

	public bool AJAXRender
	{
		get
		{
			return ajaxRender;
		}
		set
		{
			ajaxRender = value;
		}
	}

	public bool Editable
	{
		get
		{
			return editable;
		}
		set
		{
			editable = value;
		}
	}

	[Category("Behavior")]
	public bool UseSeparateCSS
	{
		get
		{
			return useSeparateCss;
		}
		set
		{
			useSeparateCss = value;
		}
	}

	[Category("Behavior")]
	public bool EncodeTitle
	{
		get
		{
			return encodeTitle;
		}
		set
		{
			encodeTitle = value;
		}
	}

	[Category("Behavior")]
	public bool RenderBlankImage
	{
		get
		{
			return renderBlankImage;
		}
		set
		{
			renderBlankImage = value;
		}
	}

	[Category("Behavior")]
	public bool AllowScriptUrls
	{
		get
		{
			return allowScriptUrls;
		}
		set
		{
			allowScriptUrls = value;
		}
	}

	[Category("Important")]
	public new int StaticDisplayLevels
	{
		get
		{
			return base.StaticDisplayLevels;
		}
		set
		{
			base.StaticDisplayLevels = value;
		}
	}

	[Category("Important")]
	public bool AdjustForShowStartingNode
	{
		get
		{
			return adjustForShowStartingNode;
		}
		set
		{
			adjustForShowStartingNode = value;
		}
	}

	public override string ClientID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (m_idPrefix == null)
			{
				m_idPrefix = SPUtility.GetNewIdPrefix(Context);
			}
			return SPUtility.GetShortId(m_idPrefix, this);
		}
	}

	private string DropInitScript => "g_QuickLaunchControlIds.push(\"" + ClientID + "\");_spBodyOnLoadFunctionNames.push('QuickLaunchInitDroppable'); ";

	private string NavEditInitScript
	{
		get
		{
			if (!Editable)
			{
				return string.Empty;
			}
			SiteMapDataSource dataSource = GetDataSource() as SiteMapDataSource;
			IEditableSiteMapProvider editableSiteMapProvider = GetEditableSiteMapProvider(dataSource);
			if (editableSiteMapProvider == null)
			{
				return string.Empty;
			}
			ULS.SendTraceTag(2418651u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "IEditableSiteMapProvider.IsEditable = " + editableSiteMapProvider.IsEditable);
			if (!editableSiteMapProvider.IsEditable || !string.IsNullOrEmpty(editableSiteMapProvider.EditLinksAlternateAction))
			{
				return string.Empty;
			}
			return "_spBodyOnLoadFunctionNames.push('QuickLaunchInitDroppable');  function " + ClientID + "_Callback(data, errorHandlerName) { " + Page.ClientScript.GetCallbackEventReference(this, "data", "AspMenuHandleDataRefresh", "g_QuickLaunchMenu.Id", "errorHandlerName", useAsync: true) + "; }";
		}
	}

	public AspMenu()
	{
		RenderingCompatibility = new Version(3, 5);
	}

	protected override void PerformDataBinding()
	{
		ULS.SendTraceTag(2365536u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.VerboseEx, "AspMenu.PerformDataBinding()");
		base.PerformDataBinding();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnMenuItemDataBound(MenuEventArgs e)
	{
		base.OnMenuItemDataBound(e);
		if (!(e.Item.DataItem is SiteMapNode siteMapNode))
		{
			return;
		}
		if (customSelectionEnabled)
		{
			menuItemDictionary[siteMapNode.Url] = e.Item;
			if (siteMapNode.Url.Length > 0)
			{
				Uri result = null;
				Uri.TryCreate(siteMapNode.Url, UriKind.RelativeOrAbsolute, out result);
				if (result != null)
				{
					if (SPContext.Current != null && SPContext.Current.Web != null)
					{
						if (!result.IsAbsoluteUri && SPContext.Current.Web.Site != null)
						{
							result = new Uri(SPContext.Current.Web.Site.MakeFullUrl(siteMapNode.Url));
						}
						Uri uriB = new Uri(SPContext.Current.Web.Url);
						if (SPContext.Current.IsWebWelcomePage && SPUrlUtility.AbsolutePathsEqual(result, uriB))
						{
							urlMatchedSelectedItem = e.Item;
						}
					}
					if (SPUrlUtility.AbsolutePathsEqual(SPAlternateUrl.ContextUri, result))
					{
						urlMatchedSelectedItem = e.Item;
					}
					if (SPContext.Current != null && SPContext.IsListViewOrListFormPageApproximately && !string.IsNullOrEmpty(SPContext.Current.QueryStringRootFolderUrl))
					{
						Uri uriB2 = new Uri(SPContext.Current.Web.Site.MakeFullUrl(SPContext.Current.QueryStringRootFolderUrl));
						if (SPUrlUtility.AbsolutePathsEqual(result, uriB2))
						{
							urlMatchedSelectedItem = e.Item;
						}
					}
				}
			}
		}
		bool result2 = false;
		if (bool.TryParse(siteMapNode["AllowScriptUrl"], out result2) && result2)
		{
			if (allowScriptUrlItems == null)
			{
				allowScriptUrlItems = new Dictionary<System.Web.UI.WebControls.MenuItem, bool>();
			}
			allowScriptUrlItems.Add(e.Item, value: true);
		}
		if (performTargetBinding)
		{
			string text = siteMapNode["Target"];
			if (!string.IsNullOrEmpty(text))
			{
				e.Item.Target = text;
			}
		}
		SPSiteMapNode sPSiteMapNode = siteMapNode as SPSiteMapNode;
		if (sPSiteMapNode != null && (sPSiteMapNode.IsDocLib || (!SPKillSwitch.IsActivated(s_ListOnePageKillSwitch, "9/21/2017", "list onepage") && (sPSiteMapNode.ListTemplateType == SPListTemplateType.GenericList || sPSiteMapNode.ListTemplateType == SPListTemplateType.Announcements || sPSiteMapNode.ListTemplateType == SPListTemplateType.Links))))
		{
			docLibAndGenericListDictionary[siteMapNode.Url] = new Tuple<System.Web.UI.WebControls.MenuItem, bool>(e.Item, sPSiteMapNode.IsDocLib);
			return;
		}
		bool result3 = false;
		bool.TryParse(siteMapNode["vti_navisdoclib"], out result3);
		SPListTemplateType result4 = SPListTemplateType.NoListTemplate;
		Enum.TryParse<SPListTemplateType>(siteMapNode["vti_navlisttemplatetype"], out result4);
		if (sPSiteMapNode == null && DeltaPage.ClassicToModernOnePageNavigationEnabled && (result3 || result4 == SPListTemplateType.GenericList || (!SPKillSwitch.IsActivated(s_ListOnePageKillSwitch, "9/21/2017", "list onepage") && (result4 == SPListTemplateType.Announcements || result4 == SPListTemplateType.Links)) || result4 == SPListTemplateType.DocumentLibrary))
		{
			docLibAndGenericListDictionary[siteMapNode.Url] = new Tuple<System.Web.UI.WebControls.MenuItem, bool>(e.Item, result3);
		}
	}

	private void AdjustForProviderMaximumDepth()
	{
		if (!(GetDataSource() is SiteMapDataSource dataSource))
		{
			return;
		}
		IEditableSiteMapProvider editableSiteMapProvider = GetEditableSiteMapProvider(dataSource);
		if (editableSiteMapProvider != null)
		{
			int maximumSupportedNodeDepth = editableSiteMapProvider.MaximumSupportedNodeDepth;
			int num = StaticDisplayLevels + base.MaximumDynamicDisplayLevels;
			if (maximumSupportedNodeDepth > 0 && maximumSupportedNodeDepth < num)
			{
				int num2 = num - maximumSupportedNodeDepth;
				int num3 = Math.Min(num2, base.MaximumDynamicDisplayLevels);
				base.MaximumDynamicDisplayLevels -= num3;
				num2 -= num3;
				StaticDisplayLevels -= Math.Min(num2, StaticDisplayLevels);
			}
		}
	}

	private void AdjustForStartingNode()
	{
		if (adjustForShowStartingNode && !adjustForShowStartingNodePerformed)
		{
			adjustForShowStartingNodePerformed = true;
			if (GetDataSource() is SiteMapDataSource siteMapDataSource && StaticDisplayLevels > 1 && !siteMapDataSource.ShowStartingNode)
			{
				ULS.SendTraceTag(2365537u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.VerboseEx, "AspMenu.OnPreRender(): StaticDisplayLevels property was decremented to {0} because AdjustForShowStartingNode=true (data source = {1})", StaticDisplayLevels - 1, siteMapDataSource.ID ?? "(null)");
				StaticDisplayLevels--;
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		AdjustForProviderMaximumDepth();
		AdjustForStartingNode();
		if (!useSimpleRendering)
		{
			OnComplexPreRender(e);
		}
		else
		{
			if (useSeparateCss)
			{
				CssRegistration.Register(this, "menu-21.css");
			}
			if (SPUtility.ContextCompatibilityLevel >= 15)
			{
				ScriptLink.RegisterOnDemand(Page, "SP.Core.js", localizable: false);
				ScriptLink.RegisterOnDemand(Page, "DragDrop.js", localizable: false);
				ScriptLink.RegisterOnDemand(Page, "quicklaunch.js", localizable: false);
			}
			else
			{
				ScriptLink.RegisterOnDemand(Page, "SP.js", localizable: false);
			}
			EnsureDataBound();
		}
		DetermineHighlightedItem();
		RegisterForLogging();
	}

	internal void DetermineHighlightedItem()
	{
		System.Web.UI.WebControls.MenuItem value = base.SelectedItem;
		SiteMapDataSource siteMapDataSource = GetDataSource() as SiteMapDataSource;
		SiteMapProvider siteMapProvider = siteMapDataSource?.Provider;
		if (value == null && siteMapProvider == null)
		{
			return;
		}
		bool flag = siteMapProvider == null || siteMapProvider.GetType() != typeof(SPNavigationProvider) || siteMapDataSource.StartingNodeUrl == "sid:1002";
		if (value != null && !flag)
		{
			value.Selected = false;
			value = null;
		}
		if (value == null)
		{
			if (urlMatchedSelectedItem != null)
			{
				value = urlMatchedSelectedItem;
			}
			else if (flag && siteMapProvider != null && customSelectionEnabled)
			{
				SiteMapNode siteMapNode = siteMapProvider.CurrentNode;
				while (siteMapNode != null && !menuItemDictionary.TryGetValue(siteMapNode.Url, out value))
				{
					string text = siteMapNode["AlternateUrl"];
					if (!string.IsNullOrEmpty(text) && menuItemDictionary.TryGetValue(text, out value))
					{
						break;
					}
					siteMapNode = siteMapNode.ParentNode;
				}
			}
		}
		if (selectStaticItemsOnly)
		{
			while (value != null && value.Depth >= StaticDisplayLevels)
			{
				value = value.Parent;
			}
		}
		if (value != null && value.Selectable)
		{
			value.Selected = true;
		}
	}

	private void OnComplexPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (base.Orientation == System.Web.UI.WebControls.Orientation.Vertical && ((string.IsNullOrEmpty(base.StaticPopOutImageUrl) && base.StaticEnableDefaultPopOutImage) || (string.IsNullOrEmpty(base.DynamicPopOutImageUrl) && base.DynamicEnableDefaultPopOutImage)))
		{
			SPWeb web = SPContext.Current.Web;
			if (web != null)
			{
				bool flag = SPUtility.IsRightToLeft(web, web.Language);
				string text = "/" + SPUtility.ContextLayoutsFolder + "/images/" + (flag ? "largearrowleft.gif" : "largearrowright.gif");
				if (string.IsNullOrEmpty(base.StaticPopOutImageUrl) && base.StaticEnableDefaultPopOutImage)
				{
					base.StaticPopOutImageUrl = text;
				}
				if (string.IsNullOrEmpty(base.DynamicPopOutImageUrl) && base.DynamicEnableDefaultPopOutImage)
				{
					base.DynamicPopOutImageUrl = text;
				}
			}
		}
		SPPageContentManager.RegisterStartupScript(Page, typeof(AspMenu), "overrideMenu_HoverStatic", "if (typeof(overrideMenu_HoverStatic) == 'function' && typeof(Menu_HoverStatic) == 'function')\n{\n_spBodyOnLoadFunctionNames.push('enableFlyoutsAfterDelay');\nMenu_HoverStatic = overrideMenu_HoverStatic;\n}\n");
		try
		{
			if (SPUtility.IEVersion(Context.Request, out var majorVersion, out var _) && majorVersion <= 6)
			{
				SPPageContentManager.RegisterStartupScript(Page, typeof(AspMenu), "MenuHttpsWorkaround" + ClientID, ClientID + "_Data.iframeUrl='/" + SPUtility.ContextLayoutsFolder + "/images/blank.gif';");
			}
		}
		catch
		{
			ULS.SendTraceTag(1920626282u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Failed adding AspMenu workaround for SSL");
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		if (Page != null)
		{
			Page.VerifyRenderingInServerForm(this);
		}
		DetermineHighlightedItem();
		bool flag = true;
		if (SPContext.Current != null && SPContext.Current.Web != null && !SPContext.Current.Web.DoesUserHavePermissions(SPBasePermissions.ViewPages))
		{
			flag = false;
		}
		if ((base.Items.Count > 0 || Editable) && flag)
		{
			if (GetDataSource() is SiteMapDataSource siteMapDataSource)
			{
				HttpContext.Current.Items["IEditableSiteMapProvider_StartingNodeUrl"] = siteMapDataSource.StartingNodeUrl;
			}
			if (!AJAXRender)
			{
				RenderBeginTag(writer);
				RenderContents(writer);
				RenderEndTag(writer);
			}
			else
			{
				RenderContents(writer);
				ScriptManager.RegisterClientScriptBlock(Page, Page.GetType(), ClientID + "_JsQuickLaunchDropInitAjaxScript", DropInitScript, addScriptTags: true);
			}
			HttpContext.Current.Items["IEditableSiteMapProvider_StartingNodeUrl"] = null;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void RenderBeginTag(HtmlTextWriter writer)
	{
		if (!useSimpleRendering)
		{
			base.RenderBeginTag(writer);
			return;
		}
		if (!string.IsNullOrEmpty(ClientID))
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Id, ClientID);
		}
		string text = CssClass + " noindex";
		if (SPUtility.ContextCompatibilityLevel >= 15)
		{
			text = text + " ms-core-listMenu-" + base.Orientation.ToString().ToLowerInvariant() + "Box";
			writer.AddAttribute(HtmlTextWriterAttribute.Class, text);
		}
		else
		{
			if (!string.IsNullOrEmpty(text))
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Class, text);
			}
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			text = "menu " + base.Orientation.ToString().ToLowerInvariant() + " menu-" + base.Orientation.ToString().ToLowerInvariant();
			if (!string.IsNullOrEmpty(text))
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Class, text);
			}
		}
		if (SPUtility.ContextCompatibilityLevel >= 15 && (DeltaPage.IsRenderingDelta(Page) || (SPContext.Current.Web != null && SPContext.Current.Web.EnableMinimalDownload)))
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Onclick, SPHttpUtility.HtmlUrlAttributeEncode("return AjaxNavigate$OnClickHook(event, this);"), fEncode: false);
		}
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void RenderEndTag(HtmlTextWriter writer)
	{
		if (!useSimpleRendering)
		{
			base.RenderEndTag(writer);
			return;
		}
		writer.RenderEndTag();
		if (SPUtility.ContextCompatibilityLevel < 15)
		{
			writer.RenderEndTag();
		}
		if (Page == null)
		{
			return;
		}
		string text = (SPUtility.IsCompatibilityLevel15Up ? "SP.Core.js" : "SP.js");
		string text2 = "ExecuteOrDelayUntilScriptLoaded(init_" + ClientID + ", '" + text + "');\n";
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			ScriptManager.RegisterStartupScript(this, GetType(), ClientID + "_JsQuickLaunchDropInitScript", DropInitScript, addScriptTags: true);
			if (Editable)
			{
				ScriptManager.RegisterStartupScript(this, GetType(), ClientID + "_JsQuickLaunchEditInitScript", NavEditInitScript, addScriptTags: true);
			}
			if (localDynamicDisplayLevels > 0 && dynamicMenuItemsRendered)
			{
				text2 = "if(g_spPreFetchKeys) {{ g_spPreFetchKeys.push('" + text + "');}}EnsureScriptFunc('" + text + "', 'SP.UI.AspMenu', init_" + ClientID + ");\n";
			}
		}
		ScriptManager.RegisterStartupScript(this, GetType(), ClientID, string.Format(CultureInfo.CurrentUICulture, "var g_{0} = null; function init_{0}() {{ if (g_{0} == null) g_{0} = $create(SP.UI.AspMenu, null, null, null, $get('{0}')); }} ", new object[1] { ClientID }) + text2, addScriptTags: true);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderContents(HtmlTextWriter writer)
	{
		if (!useSimpleRendering)
		{
			base.RenderContents(writer);
			return;
		}
		localStaticDisplayLevels = StaticDisplayLevels;
		localDynamicDisplayLevels = base.MaximumDynamicDisplayLevels;
		PageImpressionList piList = ((m_loggingWebPart != null) ? m_loggingWebPart.AddList() : null);
		BuildChildItems(null, piList, writer);
	}

	private void BuildChildItems(System.Web.UI.WebControls.MenuItem item, PageImpressionList piList, HtmlTextWriter writer)
	{
		System.Web.UI.WebControls.MenuItemCollection menuItemCollection = null;
		menuItemCollection = ((item != null) ? item.ChildItems : base.Items);
		if (menuItemCollection.Count <= 0 && item != null)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		if (item == null)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Id, SPUtility.GetNewIdPrefix(Context) + "_RootAspMenu");
			AddClass(stringBuilder, "root");
			AddClass(stringBuilder, "ms-core-listMenu-root");
		}
		if (item == null || item.Depth + 1 < localStaticDisplayLevels)
		{
			AddClass(stringBuilder, "static");
		}
		else
		{
			AddClass(stringBuilder, "dynamic");
			writer.AddAttribute("aria-hidden", "true");
			dynamicMenuItemsRendered = true;
		}
		writer.AddAttribute(HtmlTextWriterAttribute.Class, stringBuilder.ToString());
		writer.RenderBeginTag(HtmlTextWriterTag.Ul);
		for (int i = 0; i < menuItemCollection.Count; i++)
		{
			BuildItem(menuItemCollection[i], i, piList, writer);
		}
		if (Editable && SPContext.Current != null && SPContext.Current.Web != null && SPUtility.ContextCompatibilityLevel >= 15 && item == null)
		{
			SiteMapDataSource siteMapDataSource = GetDataSource() as SiteMapDataSource;
			IEditableSiteMapProvider editableSiteMapProvider = GetEditableSiteMapProvider(siteMapDataSource);
			if (editableSiteMapProvider != null && editableSiteMapProvider.IsEditable)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "static ms-verticalAlignTop ms-listMenu-editLink ms-navedit-editArea");
				writer.RenderBeginTag(HtmlTextWriterTag.Li);
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-navedit-editSpan");
				writer.AddAttribute(HtmlTextWriterAttribute.Id, ClientID + "_NavMenu_Edit");
				writer.RenderBeginTag(HtmlTextWriterTag.Span);
				string text = editableSiteMapProvider.EditLinksAlternateAction;
				if (string.IsNullOrEmpty(text))
				{
					int staticDisplayLevels = StaticDisplayLevels;
					text = string.Format(CultureInfo.CurrentUICulture, "g_QuickLaunchMenu = null; EnsureScriptParams('quicklaunch.js', 'QuickLaunchInitEditMode', '{0}', {1}, {2}, {3}, '{4}'); cancelDefault(event); return false;", ClientID, (siteMapDataSource != null && siteMapDataSource.ShowStartingNode && staticDisplayLevels > 1) ? (staticDisplayLevels - 1) : staticDisplayLevels, base.MaximumDynamicDisplayLevels, (int)base.Orientation, SPHttpUtility.EcmaScriptStringLiteralEncode(siteMapDataSource.StartingNodeUrl));
				}
				writer.AddAttribute(HtmlTextWriterAttribute.Id, ClientID + "_NavMenu_EditLinks");
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-navedit-editLinksText");
				writer.AddAttribute(HtmlTextWriterAttribute.Href, "#", fEncode: false);
				writer.AddAttribute(HtmlTextWriterAttribute.Onclick, SPHttpUtility.HtmlEncode(text), fEncode: false);
				writer.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "EditLinksText")), fEncode: false);
				writer.RenderBeginTag(HtmlTextWriterTag.A);
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-displayInlineBlock");
				writer.RenderBeginTag(HtmlTextWriterTag.Span);
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-navedit-editLinksIconWrapper ms-verticalAlignMiddle");
				writer.RenderBeginTag(HtmlTextWriterTag.Span);
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-navedit-editLinksIcon");
				writer.AddAttribute(HtmlTextWriterAttribute.Src, SPUtility.GetThemedImageUrl("/_layouts/15/images/spcommon.png?rev=43", "spcommon"));
				writer.AddAttribute(HtmlTextWriterAttribute.Alt, SPHttpUtility.HtmlEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "EditLinksText")));
				writer.AddAttribute("role", "presentation");
				writer.RenderBeginTag(HtmlTextWriterTag.Img);
				writer.RenderEndTag();
				writer.RenderEndTag();
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-metadata ms-verticalAlignMiddle");
				writer.RenderBeginTag(HtmlTextWriterTag.Span);
				writer.Write(SPHttpUtility.HtmlEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "EditLinksText")));
				writer.RenderEndTag();
				writer.RenderEndTag();
				writer.RenderEndTag();
				writer.AddAttribute(HtmlTextWriterAttribute.Id, ClientID + "_NavMenu_Loading");
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-navedit-menuLoading ms-hide");
				writer.RenderBeginTag(HtmlTextWriterTag.Span);
				writer.AddAttribute(HtmlTextWriterAttribute.Id, ClientID + "_NavMenu_GearsLink");
				writer.AddAttribute(HtmlTextWriterAttribute.Href, "#", fEncode: false);
				writer.AddAttribute(HtmlTextWriterAttribute.Onclick, "HideGears(); return false;", fEncode: false);
				writer.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "GearTooltipText")));
				writer.RenderBeginTag(HtmlTextWriterTag.A);
				writer.AddAttribute(HtmlTextWriterAttribute.Id, ClientID + "_NavMenu_GearsImage");
				writer.AddAttribute(HtmlTextWriterAttribute.Src, SPUtility.GetImageUrlWithRevision(SPUtility.ContextImagesRoot + "loadingcirclests16.gif"));
				writer.AddAttribute(HtmlTextWriterAttribute.Alt, SPHttpUtility.HtmlEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "GearTooltipText")));
				writer.RenderBeginTag(HtmlTextWriterTag.Img);
				writer.RenderEndTag();
				writer.RenderEndTag();
				writer.RenderEndTag();
				writer.AddAttribute(HtmlTextWriterAttribute.Id, ClientID + "_NavMenu_ErrorMsg");
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-navedit-errorMsg");
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				writer.RenderEndTag();
				writer.RenderEndTag();
				writer.RenderEndTag();
			}
		}
		writer.RenderEndTag();
	}

	private static void AddClass(StringBuilder classes, string newClass)
	{
		if (classes.Length > 0)
		{
			classes.Append(" ").Append(newClass);
		}
		else
		{
			classes.Append(newClass);
		}
	}

	private void BuildItem(System.Web.UI.WebControls.MenuItem item, int itemIndex, PageImpressionList piList, HtmlTextWriter writer)
	{
		if (item == null || writer == null)
		{
			return;
		}
		PageImpressionListItem piListItem = null;
		if (piList != null)
		{
			piListItem = piList.AddListItem();
		}
		StringBuilder stringBuilder = new StringBuilder();
		if (item.Depth < localStaticDisplayLevels)
		{
			AddClass(stringBuilder, "static");
		}
		else
		{
			AddClass(stringBuilder, "dynamic");
		}
		if (item.ChildItems.Count > 0 && item.Depth + 1 >= localStaticDisplayLevels)
		{
			AddClass(stringBuilder, "dynamic-children");
		}
		if (item.Selected)
		{
			AddClass(stringBuilder, "selected");
		}
		if (Editable && AJAXRender)
		{
			SiteMapNode siteMapNode = item.DataItem as SiteMapNode;
			string value = null;
			if (siteMapNode != null && !string.IsNullOrEmpty(siteMapNode.Key))
			{
				value = siteMapNode.Key;
			}
			else if (!string.IsNullOrEmpty(item.DataPath))
			{
				value = item.DataPath;
			}
			if (!string.IsNullOrEmpty(value))
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Id, value);
			}
			AddClass(stringBuilder, "ms-navedit-dropNode");
		}
		writer.AddAttribute(HtmlTextWriterAttribute.Class, stringBuilder.ToString());
		writer.RenderBeginTag(HtmlTextWriterTag.Li);
		if ((item.Depth < localStaticDisplayLevels && base.StaticItemTemplate != null) || (item.Depth >= localStaticDisplayLevels && base.DynamicItemTemplate != null))
		{
			MenuItemTemplateContainer menuItemTemplateContainer = new MenuItemTemplateContainer(itemIndex, item);
			if (item.Depth < localStaticDisplayLevels)
			{
				base.StaticItemTemplate.InstantiateIn(menuItemTemplateContainer);
			}
			else
			{
				base.DynamicItemTemplate.InstantiateIn(menuItemTemplateContainer);
			}
			menuItemTemplateContainer.DataBind();
			menuItemTemplateContainer.RenderControl(writer);
		}
		else
		{
			if (docLibAndGenericListDictionary.TryGetValue(item.NavigateUrl, out var value2) && value2.Item2)
			{
				AddClass(stringBuilder, "ms-quicklaunch-dropNode");
			}
			BuildDefaultInnerItem(item, piListItem, writer, stringBuilder, value2 != null);
		}
		if (item.Depth < localStaticDisplayLevels + localDynamicDisplayLevels && item.ChildItems != null && item.ChildItems.Count > 0)
		{
			BuildChildItems(item, piList, writer);
		}
		writer.RenderEndTag();
	}

	private void BuildDefaultInnerItem(System.Web.UI.WebControls.MenuItem item, PageImpressionListItem piListItem, HtmlTextWriter writer, StringBuilder className, bool isLibItem = false)
	{
		if (piListItem != null)
		{
			piListItem.AddField("Title", item.Text);
			piListItem.AddField("FileRef", item.NavigateUrl);
			piListItem.AddField("ID", piListItem.Position.ToString(CultureInfo.InvariantCulture));
		}
		AddClass(className, "menu-item");
		AddClass(className, "ms-core-listMenu-item");
		AddClass(className, "ms-displayInline");
		if (item.Selected)
		{
			AddClass(className, "ms-core-listMenu-selected");
		}
		if (!string.IsNullOrEmpty(item.Target) && item.Target.Equals("_blank", StringComparison.OrdinalIgnoreCase))
		{
			AddClass(className, "new-window");
		}
		AddClass(className, "ms-navedit-linkNode");
		writer.AddAttribute(HtmlTextWriterAttribute.Class, className.ToString());
		if (isLibItem && DeltaPage.ClassicToModernOnePageNavigationEnabled)
		{
			writer.AddAttribute("onepagenavigationaction", "1", fEndode: false);
			SPUtility.SetThreadContextValue("ShouldDeferLoadModuleLinkControl", value: true);
		}
		if (!string.IsNullOrEmpty(item.ToolTip))
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Title, item.ToolTip);
		}
		string navigateUrl = item.NavigateUrl;
		if (item != null && item.Enabled && (!string.IsNullOrEmpty(navigateUrl) || item.Selectable))
		{
			if (!string.IsNullOrEmpty(navigateUrl))
			{
				if (navigateUrl.StartsWith("javascript:", StringComparison.OrdinalIgnoreCase))
				{
					if (allowScriptUrls || (allowScriptUrlItems != null && allowScriptUrlItems.ContainsKey(item)))
					{
						writer.AddAttribute("href", SPHttpUtility.HtmlEncode(navigateUrl), fEndode: false);
					}
				}
				else
				{
					try
					{
						writer.AddAttribute("href", SPHttpUtility.HtmlUrlAttributeEncode(navigateUrl), fEndode: false);
					}
					catch (ArgumentException)
					{
					}
				}
			}
			if (piListItem != null)
			{
				string valueToEncode = string.Format(CultureInfo.InvariantCulture, "RecordClick('{0}', '{1}');", new object[2]
				{
					SPHttpUtility.EcmaScriptStringLiteralEncode(PageImpressionClickType.Navigation.ToString()),
					SPHttpUtility.EcmaScriptStringLiteralEncode(piListItem.GetItemClickData())
				});
				writer.AddAttribute(HtmlTextWriterAttribute.Onclick, SPHttpUtility.HtmlEncode(valueToEncode), fEncode: false);
			}
			if (!string.IsNullOrEmpty(item.Target))
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Target, item.Target);
			}
			if (!string.IsNullOrEmpty(AccessKey) && !accessKeyWritten)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Accesskey, AccessKey);
				accessKeyWritten = true;
			}
			writer.RenderBeginTag(HtmlTextWriterTag.A);
		}
		else
		{
			writer.RenderBeginTag(HtmlTextWriterTag.Span);
		}
		StringBuilder stringBuilder = new StringBuilder();
		AddClass(stringBuilder, "additional-background ms-navedit-flyoutArrow");
		if (item.ChildItems.Count > 0 && item.Depth + 1 >= localStaticDisplayLevels)
		{
			AddClass(stringBuilder, "dynamic-children");
			writer.AddAttribute("aria-haspopup", "true");
		}
		writer.AddAttribute(HtmlTextWriterAttribute.Class, stringBuilder.ToString());
		writer.RenderBeginTag(HtmlTextWriterTag.Span);
		if (!string.IsNullOrEmpty(item.ImageUrl) || renderBlankImage)
		{
			StringBuilder stringBuilder2 = new StringBuilder("menu-item-image");
			if (string.IsNullOrEmpty(item.ImageUrl))
			{
				AddClass(stringBuilder2, "placeholder");
				item.ImageUrl = SPUtility.ContextLayoutsFolder + "/images/blank.gif";
			}
			writer.AddAttribute(HtmlTextWriterAttribute.Class, stringBuilder2.ToString());
			writer.AddAttribute(HtmlTextWriterAttribute.Src, item.ImageUrl);
			writer.AddAttribute(HtmlTextWriterAttribute.Alt, "");
			writer.RenderBeginTag(HtmlTextWriterTag.Img);
			writer.RenderEndTag();
		}
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "menu-item-text");
		writer.RenderBeginTag(HtmlTextWriterTag.Span);
		writer.Write(encodeTitle ? SPHttpUtility.HtmlEncode(item.Text) : item.Text);
		writer.RenderEndTag();
		if (item.Selected)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-hidden");
			writer.RenderBeginTag(HtmlTextWriterTag.Span);
			writer.Write(SPResource.GetString("CurrentlySelected"));
			writer.RenderEndTag();
		}
		writer.RenderEndTag();
		writer.RenderEndTag();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override IDictionary GetDesignModeState()
	{
		if (!useSimpleRendering)
		{
			return base.GetDesignModeState();
		}
		IDictionary dictionary = new Dictionary<string, string>();
		CreateChildControls();
		foreach (Control control in Controls)
		{
			control.DataBind();
		}
		using StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
		using HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
		CssLink.RenderSingleCssLinkFromCssRef(htmlTextWriter, SPContext.Current.Web, "menu-21.css", bInDesign: true);
		RenderBeginTag(htmlTextWriter);
		RenderContents(htmlTextWriter);
		RenderEndTag(htmlTextWriter);
		dictionary["GetDesignTimeStaticHtml"] = stringWriter.ToString();
		return dictionary;
	}

	private void RegisterForLogging()
	{
		try
		{
			SPUsageManager local = SPUsageManager.Local;
			if (local == null || !local.LoggingEnabled || !(Page is WebPartPage page))
			{
				return;
			}
			SiteMapDataSource siteMapDataSource = GetDataSource() as SiteMapDataSource;
			SiteMapProvider siteMapProvider = siteMapDataSource?.Provider;
			if (siteMapProvider != null && !(siteMapProvider.GetType() != typeof(SPNavigationProvider)))
			{
				VirtualNavigationWebPart instance = null;
				if (VirtualNavigationWebPart.ProvisionInstance(siteMapDataSource.StartingNodeUrl, page, out instance) && instance != null)
				{
					m_loggingWebPart = instance;
				}
			}
		}
		catch (Exception ex)
		{
			SPWeb web = SPContext.Current.Web;
			ULS.SendTraceTag(3287253u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Failed to register instrumentation for SPNavigationProvider on page:{0}. Exception: {1}", (web != null) ? web.Url : " ", ex);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void RaiseCallbackEvent(string eventArgument)
	{
		callbackEventArgument = eventArgument;
	}

	private string GetCallbackErrorJson(string message)
	{
		ULS.SendTraceTag(1406689u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "AspMenu: Drag and drop operation failed: " + message);
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("Error", message);
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		return javaScriptSerializer.Serialize(dictionary);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public string GetCallbackResult()
	{
		try
		{
			return GetCallbackResultWrapped();
		}
		catch (Exception ex)
		{
			return GetCallbackErrorJson(SPResource.GetString(CultureInfo.CurrentUICulture, "UnexpectedErrorMessage", ex.Message));
		}
	}

	private string GetCallbackResultWrapped()
	{
		int num = callbackEventArgument.IndexOf(":", StringComparison.OrdinalIgnoreCase);
		if (num == -1)
		{
			return GetCallbackErrorJson(SPResource.GetString(CultureInfo.CurrentUICulture, "DragDropUnknownOperation"));
		}
		string text = callbackEventArgument.Substring(0, num);
		string text2 = callbackEventArgument.Substring(num + 1);
		SiteMapDataSource siteMapDataSource = GetDataSource() as SiteMapDataSource;
		IEditableSiteMapProvider editableSiteMapProvider = GetEditableSiteMapProvider(siteMapDataSource);
		if (editableSiteMapProvider == null)
		{
			return GetCallbackErrorJson(SPResource.GetString(CultureInfo.CurrentUICulture, "SiteMapProviderNotFound"));
		}
		if (!editableSiteMapProvider.IsEditable)
		{
			return GetCallbackErrorJson(SPResource.GetString(CultureInfo.CurrentUICulture, "ProviderNoDragDropSupport"));
		}
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		bool flag = false;
		switch (text)
		{
		case "Edit":
			flag = true;
			break;
		default:
			return GetCallbackErrorJson(string.Format(CultureInfo.CurrentCulture, SPResource.GetString(CultureInfo.CurrentUICulture, "DragDropUnknownOperation")));
		case "Read":
		case "Save":
			break;
		}
		if (text.Equals("Save", StringComparison.OrdinalIgnoreCase))
		{
			EditableAspMenuState editableAspMenuState;
			try
			{
				editableAspMenuState = javaScriptSerializer.Deserialize<EditableAspMenuState>(text2);
				if (editableAspMenuState == null)
				{
					throw new ArgumentNullException(SPResource.GetString(CultureInfo.CurrentUICulture, "JSONDeserializeErrorMessage"));
				}
			}
			catch (Exception ex)
			{
				return GetCallbackErrorJson(SPResource.GetString(CultureInfo.CurrentUICulture, "DragDropSaveFailed", SPResource.GetString(CultureInfo.CurrentUICulture, "JSONDeserializeErrorMessage", ex.Message)));
			}
			try
			{
				editableSiteMapProvider.SaveUpdatedMenuState(editableAspMenuState);
			}
			catch (Exception ex2)
			{
				return GetCallbackErrorJson(SPResource.GetString(CultureInfo.CurrentUICulture, "DragDropSaveFailed", ex2.Message));
			}
			ULS.SendTraceTag(1406690u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "AspMenu: Successfully saved new menu state");
		}
		Hashtable hashtable = new Hashtable();
		AdjustForProviderMaximumDepth();
		int num2 = -1;
		if (flag)
		{
			HttpContext.Current.Items["IEditableSiteMapProvider_IsRendering"] = true;
			if (siteMapDataSource.ShowStartingNode)
			{
				siteMapDataSource.ShowStartingNode = false;
				num2 = StaticDisplayLevels;
				if (StaticDisplayLevels > 1)
				{
					StaticDisplayLevels--;
				}
			}
		}
		AdjustForStartingNode();
		DataBind();
		AJAXRender = true;
		StringBuilder stringBuilder = new StringBuilder();
		HtmlTextWriter htmlTextWriter = new HtmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
		RenderControl(htmlTextWriter);
		htmlTextWriter.Flush();
		AJAXRender = false;
		hashtable["Html"] = stringBuilder.ToString();
		if (HttpContext.Current.Items["IEditableSiteMapProvider_RequiresDataRefresh"] as bool? == true)
		{
			hashtable["IEditableSiteMapProvider_RequiresDataRefresh"] = true;
			HttpContext.Current.Items["IEditableSiteMapProvider_RequiresDataRefresh"] = null;
		}
		SiteMapNode startingNode = GetStartingNode(siteMapDataSource, editableSiteMapProvider, text2);
		if (startingNode == null)
		{
			return GetCallbackErrorJson(SPResource.GetString(CultureInfo.CurrentUICulture, "SiteMapDataSourceStartingNodeError"));
		}
		string key = startingNode.Key;
		int num3 = base.MaximumDynamicDisplayLevels + StaticDisplayLevels;
		if (num3 < base.MaximumDynamicDisplayLevels || num3 < StaticDisplayLevels)
		{
			num3 = int.MaxValue;
		}
		if (flag && num2 != -1)
		{
			siteMapDataSource.ShowStartingNode = true;
			StaticDisplayLevels = num2;
		}
		try
		{
			EditableAspMenuState menuState = editableSiteMapProvider.GetMenuState(key, num3, null);
			hashtable["Data"] = menuState;
		}
		catch (Exception ex3)
		{
			return GetCallbackErrorJson(SPResource.GetString(CultureInfo.CurrentUICulture, "MenuStateRenderingError", ex3.Message));
		}
		HttpContext.Current.Items["IEditableSiteMapProvider_IsRendering"] = null;
		return javaScriptSerializer.Serialize(hashtable);
	}

	private static IEditableSiteMapProvider GetEditableSiteMapProvider(SiteMapDataSource dataSource)
	{
		if (dataSource == null)
		{
			return null;
		}
		SiteMapProvider provider = dataSource.Provider;
		if (provider == null || provider.RootNode == null)
		{
			return null;
		}
		return provider as IEditableSiteMapProvider;
	}

	private SiteMapNode GetStartingNode(SiteMapDataSource dataSource, IEditableSiteMapProvider editableProvider, string data)
	{
		SiteMapNode siteMapNode = null;
		HierarchicalDataSourceView data2 = GetData(string.Empty);
		if (data2 != null)
		{
			IHierarchicalEnumerable hierarchicalEnumerable = data2.Select();
			if (hierarchicalEnumerable != null)
			{
				{
					IEnumerator enumerator = hierarchicalEnumerable.GetEnumerator();
					try
					{
						if (enumerator.MoveNext())
						{
							object current = enumerator.Current;
							siteMapNode = hierarchicalEnumerable.GetHierarchyData(current) as SiteMapNode;
						}
					}
					finally
					{
						IDisposable disposable = enumerator as IDisposable;
						if (disposable != null)
						{
							disposable.Dispose();
						}
					}
				}
			}
		}
		if (siteMapNode == null)
		{
			SiteMapProvider siteMapProvider = (SiteMapProvider)editableProvider;
			if (data.StartsWith("sid:", StringComparison.OrdinalIgnoreCase))
			{
				siteMapNode = siteMapProvider.FindSiteMapNode(data);
			}
			if (siteMapNode == null)
			{
				siteMapNode = (dataSource.StartFromCurrentNode ? siteMapProvider.CurrentNode : siteMapProvider.RootNode);
			}
		}
		else if (!dataSource.ShowStartingNode)
		{
			SiteMapNode parentNode = siteMapNode.ParentNode;
			if (parentNode != null)
			{
				siteMapNode = parentNode;
			}
		}
		return siteMapNode;
	}
}
