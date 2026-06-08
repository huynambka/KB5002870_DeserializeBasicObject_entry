using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Designer(typeof(AspMenuDesigner))]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[ToolboxData("<{0}:AspMenu runat=\"server\" />")]
public sealed class MobileAspMenu : System.Web.UI.WebControls.Menu
{
	private const string cssFile = "menu-21.css";

	private string m_idPrefix;

	private Dictionary<string, MenuItem> menuItemDictionary = new Dictionary<string, MenuItem>(StringComparer.OrdinalIgnoreCase);

	private bool allowScriptUrls = true;

	private Dictionary<MenuItem, bool> allowScriptUrlItems;

	private bool customSelectionEnabled = true;

	private MenuItem urlMatchedSelectedItem;

	private bool selectStaticItemsOnly = true;

	private bool performTargetBinding = true;

	private bool encodeTitle = true;

	private bool renderBlankImage;

	private bool useSeparateCss;

	private bool bHighlight;

	private int localStaticDisplayLevels;

	private int localDynamicDisplayLevels;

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

	public MobileAspMenu()
	{
		RenderingCompatibility = new Version(3, 5);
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
			if (string.Equals(SPHttpUtility.UrlPathDecode(SPAlternateUrl.ContextUri.AbsolutePath, allowHashParameter: true), siteMapNode.Url, StringComparison.OrdinalIgnoreCase))
			{
				urlMatchedSelectedItem = e.Item;
			}
		}
		bool result = false;
		if (bool.TryParse(siteMapNode["AllowScriptUrl"], out result) && result)
		{
			if (allowScriptUrlItems == null)
			{
				allowScriptUrlItems = new Dictionary<MenuItem, bool>();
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
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		if (useSeparateCss)
		{
			CssRegistration.Register("menu-21.css");
		}
		EnsureDataBound();
		MenuItem value = base.SelectedItem;
		SiteMapProvider siteMapProvider = ((GetDataSource() is SiteMapDataSource siteMapDataSource) ? siteMapDataSource.Provider : null);
		if (value == null && siteMapProvider == null)
		{
			return;
		}
		if (value != null && !bHighlight)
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
			else if (bHighlight && siteMapProvider != null && customSelectionEnabled)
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
			while (value != null && value.Depth >= base.StaticDisplayLevels)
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
		if ((string.IsNullOrEmpty(base.StaticPopOutImageUrl) && base.StaticEnableDefaultPopOutImage) || (string.IsNullOrEmpty(base.DynamicPopOutImageUrl) && base.DynamicEnableDefaultPopOutImage))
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
		Page.ClientScript.RegisterStartupScript(typeof(MobileAspMenu), "overrideMenu_HoverStatic", "if (typeof(overrideMenu_HoverStatic) == 'function' && typeof(Menu_HoverStatic) == 'function')\n{\n_spBodyOnLoadFunctionNames.push('enableFlyoutsAfterDelay');\nMenu_HoverStatic = overrideMenu_HoverStatic;\n}\n", addScriptTags: true);
		try
		{
			if (SPUtility.IEVersion(Context.Request, out var majorVersion, out var _) && majorVersion <= 6)
			{
				Page.ClientScript.RegisterStartupScript(typeof(MobileAspMenu), "MenuHttpsWorkaround" + ClientID, ClientID + "_Data.iframeUrl='/" + SPUtility.ContextLayoutsFolder + "/images/blank.gif';", addScriptTags: true);
			}
		}
		catch
		{
			ULS.SendTraceTag(603989u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Failed adding AspMenu workaround for SSL");
			throw;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		if (Page != null)
		{
			Page.VerifyRenderingInServerForm(this);
		}
		if (base.Items.Count > 0)
		{
			RenderBeginTag(writer);
			RenderContents(writer);
			RenderEndTag(writer);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void RenderBeginTag(HtmlTextWriter writer)
	{
		if (!string.IsNullOrEmpty(ClientID))
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Id, ClientID);
		}
		string cssClass = CssClass;
		if (!string.IsNullOrEmpty(cssClass))
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Class, cssClass);
		}
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void RenderEndTag(HtmlTextWriter writer)
	{
		writer.RenderEndTag();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderContents(HtmlTextWriter writer)
	{
		localStaticDisplayLevels = base.StaticDisplayLevels;
		localDynamicDisplayLevels = base.MaximumDynamicDisplayLevels;
		BuildChildItems(null, writer);
	}

	private void BuildChildItems(MenuItem item, HtmlTextWriter writer)
	{
		MenuItemCollection menuItemCollection = null;
		menuItemCollection = ((item != null) ? item.ChildItems : base.Items);
		if (menuItemCollection.Count > 0)
		{
			for (int i = 0; i < menuItemCollection.Count; i++)
			{
				BuildItem(menuItemCollection[i], i, writer);
			}
		}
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

	private void BuildItem(MenuItem item, int itemIndex, HtmlTextWriter writer)
	{
		SiteMapDataSource siteMapDataSource = GetDataSource() as SiteMapDataSource;
		bool flag = (string.Compare(siteMapDataSource.SiteMapProvider, "GlobalNavigation", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(siteMapDataSource.SiteMapProvider, "GlobalNavigationSwitchableProvider", StringComparison.OrdinalIgnoreCase) == 0) && item.Depth == 0;
		if (item == null || writer == null)
		{
			return;
		}
		StringBuilder className = new StringBuilder();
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
		else if (!flag)
		{
			BuildDefaultInnerItem(item, writer, className, itemIndex);
		}
		if (item.Depth < localStaticDisplayLevels + localDynamicDisplayLevels && item.ChildItems != null && item.ChildItems.Count > 0)
		{
			if (!string.IsNullOrEmpty(item.Text) && !flag)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "sub-Mobile_{0}_{1}_{2}", new object[3] { siteMapDataSource.SiteMapProvider, item.Depth, itemIndex });
				writer.AddAttribute(HtmlTextWriterAttribute.Id, stringBuilder.ToString());
				writer.AddAttribute(HtmlTextWriterAttribute.Style, "display:block");
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-nav-sub");
			}
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			BuildChildItems(item, writer);
			writer.RenderEndTag();
		}
	}

	private void BuildDefaultInnerItem(MenuItem item, HtmlTextWriter writer, StringBuilder className, int itemIndex)
	{
		SiteMapDataSource siteMapDataSource = GetDataSource() as SiteMapDataSource;
		AddClass(className, "menu-item");
		if (!string.IsNullOrEmpty(item.Target) && item.Target.Equals("_blank", StringComparison.OrdinalIgnoreCase))
		{
			AddClass(className, "new-window");
		}
		if (!string.IsNullOrEmpty(item.ToolTip))
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Title, item.ToolTip);
		}
		string navigateUrl = item.NavigateUrl;
		bool flag = item != null && item.Enabled && (!string.IsNullOrEmpty(navigateUrl) || item.Selectable);
		if (item.ChildItems.Count > 0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "Mobile_{0}_{1}_{2}", new object[3] { siteMapDataSource.SiteMapProvider, item.Depth, itemIndex });
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-nav-top");
			writer.AddAttribute(HtmlTextWriterAttribute.Id, stringBuilder.ToString());
			writer.AddAttribute(HtmlTextWriterAttribute.Onclick, "NavigationItemchange('" + stringBuilder.ToString() + "')");
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.Write(encodeTitle ? SPHttpUtility.HtmlEncode("- " + item.Text) : ("- " + item.Text));
			writer.RenderEndTag();
		}
		else
		{
			if (!flag)
			{
				return;
			}
			if (!string.IsNullOrEmpty(navigateUrl))
			{
				if (navigateUrl.StartsWith("javascript:", StringComparison.OrdinalIgnoreCase))
				{
					if (allowScriptUrls || (allowScriptUrlItems != null && allowScriptUrlItems.ContainsKey(item)))
					{
						writer.AddAttribute(HtmlTextWriterAttribute.Href, navigateUrl, fEncode: false);
					}
				}
				else
				{
					try
					{
						writer.AddAttribute(HtmlTextWriterAttribute.Href, SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.NoEncode(navigateUrl)), fEncode: false);
					}
					catch (ArgumentException)
					{
					}
				}
			}
			if (!string.IsNullOrEmpty(item.Target))
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Target, item.Target);
			}
			writer.RenderBeginTag(HtmlTextWriterTag.A);
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "menu-item-text");
			writer.RenderBeginTag(HtmlTextWriterTag.Span);
			writer.Write(encodeTitle ? SPHttpUtility.HtmlEncode(item.Text) : item.Text);
			writer.RenderEndTag();
			writer.RenderEndTag();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override IDictionary GetDesignModeState()
	{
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
}
