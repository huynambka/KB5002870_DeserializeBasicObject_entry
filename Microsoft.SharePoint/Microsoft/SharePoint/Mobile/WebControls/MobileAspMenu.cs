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

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x0200258A RID: 9610
	[ToolboxData("<{0}:AspMenu runat=\"server\" />")]
	[Designer(typeof(AspMenuDesigner))]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class MobileAspMenu : global::System.Web.UI.WebControls.Menu
	{
		// Token: 0x06017844 RID: 96324 RVA: 0x008F5898 File Offset: 0x008F3A98
		public MobileAspMenu()
		{
			this.RenderingCompatibility = new Version(3, 5);
		}

		// Token: 0x170070D7 RID: 28887
		// (get) Token: 0x06017845 RID: 96325 RVA: 0x008F58EB File Offset: 0x008F3AEB
		// (set) Token: 0x06017846 RID: 96326 RVA: 0x008F58F3 File Offset: 0x008F3AF3
		[Category("Behavior")]
		public bool CustomSelectionEnabled
		{
			get
			{
				return this.customSelectionEnabled;
			}
			set
			{
				this.customSelectionEnabled = value;
			}
		}

		// Token: 0x170070D8 RID: 28888
		// (get) Token: 0x06017847 RID: 96327 RVA: 0x008F58FC File Offset: 0x008F3AFC
		// (set) Token: 0x06017848 RID: 96328 RVA: 0x008F5904 File Offset: 0x008F3B04
		[Category("Behavior")]
		public bool SelectStaticItemsOnly
		{
			get
			{
				return this.selectStaticItemsOnly;
			}
			set
			{
				this.selectStaticItemsOnly = value;
			}
		}

		// Token: 0x170070D9 RID: 28889
		// (get) Token: 0x06017849 RID: 96329 RVA: 0x008F590D File Offset: 0x008F3B0D
		// (set) Token: 0x0601784A RID: 96330 RVA: 0x008F5915 File Offset: 0x008F3B15
		[Category("Behavior")]
		public bool PerformTargetBinding
		{
			get
			{
				return this.performTargetBinding;
			}
			set
			{
				this.performTargetBinding = value;
			}
		}

		// Token: 0x170070DA RID: 28890
		// (get) Token: 0x0601784B RID: 96331 RVA: 0x008F591E File Offset: 0x008F3B1E
		// (set) Token: 0x0601784C RID: 96332 RVA: 0x008F5926 File Offset: 0x008F3B26
		[Category("Behavior")]
		public bool UseSeparateCSS
		{
			get
			{
				return this.useSeparateCss;
			}
			set
			{
				this.useSeparateCss = value;
			}
		}

		// Token: 0x170070DB RID: 28891
		// (get) Token: 0x0601784D RID: 96333 RVA: 0x008F592F File Offset: 0x008F3B2F
		// (set) Token: 0x0601784E RID: 96334 RVA: 0x008F5937 File Offset: 0x008F3B37
		[Category("Behavior")]
		public bool EncodeTitle
		{
			get
			{
				return this.encodeTitle;
			}
			set
			{
				this.encodeTitle = value;
			}
		}

		// Token: 0x170070DC RID: 28892
		// (get) Token: 0x0601784F RID: 96335 RVA: 0x008F5940 File Offset: 0x008F3B40
		// (set) Token: 0x06017850 RID: 96336 RVA: 0x008F5948 File Offset: 0x008F3B48
		[Category("Behavior")]
		public bool RenderBlankImage
		{
			get
			{
				return this.renderBlankImage;
			}
			set
			{
				this.renderBlankImage = value;
			}
		}

		// Token: 0x170070DD RID: 28893
		// (get) Token: 0x06017851 RID: 96337 RVA: 0x008F5951 File Offset: 0x008F3B51
		// (set) Token: 0x06017852 RID: 96338 RVA: 0x008F5959 File Offset: 0x008F3B59
		[Category("Behavior")]
		public bool AllowScriptUrls
		{
			get
			{
				return this.allowScriptUrls;
			}
			set
			{
				this.allowScriptUrls = value;
			}
		}

		// Token: 0x170070DE RID: 28894
		// (get) Token: 0x06017853 RID: 96339 RVA: 0x008F5962 File Offset: 0x008F3B62
		public override string ClientID
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (this.m_idPrefix == null)
				{
					this.m_idPrefix = SPUtility.GetNewIdPrefix(this.Context);
				}
				return SPUtility.GetShortId(this.m_idPrefix, this);
			}
		}

		// Token: 0x06017854 RID: 96340 RVA: 0x008F598C File Offset: 0x008F3B8C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnMenuItemDataBound(MenuEventArgs e)
		{
			base.OnMenuItemDataBound(e);
			SiteMapNode siteMapNode = e.Item.DataItem as SiteMapNode;
			if (siteMapNode != null)
			{
				if (this.customSelectionEnabled)
				{
					this.menuItemDictionary[siteMapNode.Url] = e.Item;
					if (string.Equals(SPHttpUtility.UrlPathDecode(SPAlternateUrl.ContextUri.AbsolutePath, true), siteMapNode.Url, StringComparison.OrdinalIgnoreCase))
					{
						this.urlMatchedSelectedItem = e.Item;
					}
				}
				bool flag = false;
				if (bool.TryParse(siteMapNode["AllowScriptUrl"], out flag) && flag)
				{
					if (this.allowScriptUrlItems == null)
					{
						this.allowScriptUrlItems = new Dictionary<MenuItem, bool>();
					}
					this.allowScriptUrlItems.Add(e.Item, true);
				}
				if (this.performTargetBinding)
				{
					string text = siteMapNode["Target"];
					if (!string.IsNullOrEmpty(text))
					{
						e.Item.Target = text;
					}
				}
			}
		}

		// Token: 0x06017855 RID: 96341 RVA: 0x008F5A68 File Offset: 0x008F3C68
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			if (this.useSeparateCss)
			{
				CssRegistration.Register("menu-21.css");
			}
			this.EnsureDataBound();
			MenuItem menuItem = base.SelectedItem;
			SiteMapDataSource siteMapDataSource = this.GetDataSource() as SiteMapDataSource;
			SiteMapProvider siteMapProvider = ((siteMapDataSource != null) ? siteMapDataSource.Provider : null);
			if (menuItem == null && siteMapProvider == null)
			{
				return;
			}
			if (menuItem != null && !this.bHighlight)
			{
				menuItem.Selected = false;
				menuItem = null;
			}
			if (menuItem == null)
			{
				if (this.urlMatchedSelectedItem != null)
				{
					menuItem = this.urlMatchedSelectedItem;
				}
				else if (this.bHighlight && siteMapProvider != null && this.customSelectionEnabled)
				{
					SiteMapNode siteMapNode = siteMapProvider.CurrentNode;
					while (siteMapNode != null && !this.menuItemDictionary.TryGetValue(siteMapNode.Url, out menuItem))
					{
						string text = siteMapNode["AlternateUrl"];
						if (!string.IsNullOrEmpty(text) && this.menuItemDictionary.TryGetValue(text, out menuItem))
						{
							break;
						}
						siteMapNode = siteMapNode.ParentNode;
					}
				}
			}
			if (this.selectStaticItemsOnly)
			{
				while (menuItem != null && menuItem.Depth >= base.StaticDisplayLevels)
				{
					menuItem = menuItem.Parent;
				}
			}
			if (menuItem != null && menuItem.Selectable)
			{
				menuItem.Selected = true;
			}
		}

		// Token: 0x06017856 RID: 96342 RVA: 0x008F5B74 File Offset: 0x008F3D74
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
			this.Page.ClientScript.RegisterStartupScript(typeof(MobileAspMenu), "overrideMenu_HoverStatic", "if (typeof(overrideMenu_HoverStatic) == 'function' && typeof(Menu_HoverStatic) == 'function')\n{\n_spBodyOnLoadFunctionNames.push('enableFlyoutsAfterDelay');\nMenu_HoverStatic = overrideMenu_HoverStatic;\n}\n", true);
			try
			{
				int num;
				double num2;
				if (SPUtility.IEVersion(this.Context.Request, out num, out num2) && num <= 6)
				{
					this.Page.ClientScript.RegisterStartupScript(typeof(MobileAspMenu), "MenuHttpsWorkaround" + this.ClientID, this.ClientID + "_Data.iframeUrl='/" + SPUtility.ContextLayoutsFolder + "/images/blank.gif';", true);
				}
			}
			catch
			{
				ULS.SendTraceTag(603989U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Failed adding AspMenu workaround for SSL");
				throw;
			}
		}

		// Token: 0x06017857 RID: 96343 RVA: 0x008F5CD8 File Offset: 0x008F3ED8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			if (this.Page != null)
			{
				this.Page.VerifyRenderingInServerForm(this);
			}
			if (base.Items.Count > 0)
			{
				this.RenderBeginTag(writer);
				this.RenderContents(writer);
				this.RenderEndTag(writer);
			}
		}

		// Token: 0x06017858 RID: 96344 RVA: 0x008F5D14 File Offset: 0x008F3F14
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void RenderBeginTag(HtmlTextWriter writer)
		{
			if (!string.IsNullOrEmpty(this.ClientID))
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Id, this.ClientID);
			}
			string cssClass = this.CssClass;
			if (!string.IsNullOrEmpty(cssClass))
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Class, cssClass);
			}
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
		}

		// Token: 0x06017859 RID: 96345 RVA: 0x008F5D5C File Offset: 0x008F3F5C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void RenderEndTag(HtmlTextWriter writer)
		{
			writer.RenderEndTag();
		}

		// Token: 0x0601785A RID: 96346 RVA: 0x008F5D64 File Offset: 0x008F3F64
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void RenderContents(HtmlTextWriter writer)
		{
			this.localStaticDisplayLevels = base.StaticDisplayLevels;
			this.localDynamicDisplayLevels = base.MaximumDynamicDisplayLevels;
			this.BuildChildItems(null, writer);
		}

		// Token: 0x0601785B RID: 96347 RVA: 0x008F5D88 File Offset: 0x008F3F88
		private void BuildChildItems(MenuItem item, HtmlTextWriter writer)
		{
			MenuItemCollection menuItemCollection;
			if (item == null)
			{
				menuItemCollection = base.Items;
			}
			else
			{
				menuItemCollection = item.ChildItems;
			}
			if (menuItemCollection.Count > 0)
			{
				for (int i = 0; i < menuItemCollection.Count; i++)
				{
					this.BuildItem(menuItemCollection[i], i, writer);
				}
			}
		}

		// Token: 0x0601785C RID: 96348 RVA: 0x008F5DD3 File Offset: 0x008F3FD3
		private static void AddClass(StringBuilder classes, string newClass)
		{
			if (classes.Length > 0)
			{
				classes.Append(" ").Append(newClass);
				return;
			}
			classes.Append(newClass);
		}

		// Token: 0x0601785D RID: 96349 RVA: 0x008F5DFC File Offset: 0x008F3FFC
		private void BuildItem(MenuItem item, int itemIndex, HtmlTextWriter writer)
		{
			SiteMapDataSource siteMapDataSource = this.GetDataSource() as SiteMapDataSource;
			bool flag = (string.Compare(siteMapDataSource.SiteMapProvider, "GlobalNavigation", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(siteMapDataSource.SiteMapProvider, "GlobalNavigationSwitchableProvider", StringComparison.OrdinalIgnoreCase) == 0) && item.Depth == 0;
			if (item == null || writer == null)
			{
				return;
			}
			StringBuilder stringBuilder = new StringBuilder();
			if ((item.Depth < this.localStaticDisplayLevels && base.StaticItemTemplate != null) || (item.Depth >= this.localStaticDisplayLevels && base.DynamicItemTemplate != null))
			{
				MenuItemTemplateContainer menuItemTemplateContainer = new MenuItemTemplateContainer(itemIndex, item);
				if (item.Depth < this.localStaticDisplayLevels)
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
				this.BuildDefaultInnerItem(item, writer, stringBuilder, itemIndex);
			}
			if (item.Depth < this.localStaticDisplayLevels + this.localDynamicDisplayLevels && item.ChildItems != null && item.ChildItems.Count > 0)
			{
				if (!string.IsNullOrEmpty(item.Text) && !flag)
				{
					StringBuilder stringBuilder2 = new StringBuilder();
					stringBuilder2.AppendFormat(CultureInfo.InvariantCulture, "sub-Mobile_{0}_{1}_{2}", new object[] { siteMapDataSource.SiteMapProvider, item.Depth, itemIndex });
					writer.AddAttribute(HtmlTextWriterAttribute.Id, stringBuilder2.ToString());
					writer.AddAttribute(HtmlTextWriterAttribute.Style, "display:block");
					writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-nav-sub");
				}
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				this.BuildChildItems(item, writer);
				writer.RenderEndTag();
			}
		}

		// Token: 0x0601785E RID: 96350 RVA: 0x008F5F98 File Offset: 0x008F4198
		private void BuildDefaultInnerItem(MenuItem item, HtmlTextWriter writer, StringBuilder className, int itemIndex)
		{
			SiteMapDataSource siteMapDataSource = this.GetDataSource() as SiteMapDataSource;
			MobileAspMenu.AddClass(className, "menu-item");
			if (!string.IsNullOrEmpty(item.Target) && item.Target.Equals("_blank", StringComparison.OrdinalIgnoreCase))
			{
				MobileAspMenu.AddClass(className, "new-window");
			}
			if (!string.IsNullOrEmpty(item.ToolTip))
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Title, item.ToolTip);
			}
			string navigateUrl = item.NavigateUrl;
			bool flag = item != null && item.Enabled && (!string.IsNullOrEmpty(navigateUrl) || item.Selectable);
			bool flag2 = item.ChildItems.Count > 0;
			if (flag2)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "Mobile_{0}_{1}_{2}", new object[] { siteMapDataSource.SiteMapProvider, item.Depth, itemIndex });
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-nav-top");
				writer.AddAttribute(HtmlTextWriterAttribute.Id, stringBuilder.ToString());
				writer.AddAttribute(HtmlTextWriterAttribute.Onclick, "NavigationItemchange('" + stringBuilder.ToString() + "')");
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				writer.Write(this.encodeTitle ? SPHttpUtility.HtmlEncode("- " + item.Text) : ("- " + item.Text));
				writer.RenderEndTag();
				return;
			}
			if (flag)
			{
				if (!string.IsNullOrEmpty(navigateUrl))
				{
					if (navigateUrl.StartsWith("javascript:", StringComparison.OrdinalIgnoreCase))
					{
						if (this.allowScriptUrls || (this.allowScriptUrlItems != null && this.allowScriptUrlItems.ContainsKey(item)))
						{
							writer.AddAttribute(HtmlTextWriterAttribute.Href, navigateUrl, false);
						}
					}
					else
					{
						try
						{
							writer.AddAttribute(HtmlTextWriterAttribute.Href, SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.NoEncode(navigateUrl)), false);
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
				writer.Write(this.encodeTitle ? SPHttpUtility.HtmlEncode(item.Text) : item.Text);
				writer.RenderEndTag();
				writer.RenderEndTag();
			}
		}

		// Token: 0x0601785F RID: 96351 RVA: 0x008F61D8 File Offset: 0x008F43D8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override IDictionary GetDesignModeState()
		{
			IDictionary dictionary = new Dictionary<string, string>();
			this.CreateChildControls();
			foreach (object obj in this.Controls)
			{
				Control control = (Control)obj;
				control.DataBind();
			}
			using (StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture))
			{
				using (HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter))
				{
					CssLink.RenderSingleCssLinkFromCssRef(htmlTextWriter, SPContext.Current.Web, "menu-21.css", true);
					this.RenderBeginTag(htmlTextWriter);
					this.RenderContents(htmlTextWriter);
					this.RenderEndTag(htmlTextWriter);
					dictionary["GetDesignTimeStaticHtml"] = stringWriter.ToString();
				}
			}
			return dictionary;
		}

		// Token: 0x0400F213 RID: 61971
		private const string cssFile = "menu-21.css";

		// Token: 0x0400F214 RID: 61972
		private string m_idPrefix;

		// Token: 0x0400F215 RID: 61973
		private Dictionary<string, MenuItem> menuItemDictionary = new Dictionary<string, MenuItem>(StringComparer.OrdinalIgnoreCase);

		// Token: 0x0400F216 RID: 61974
		private bool allowScriptUrls = true;

		// Token: 0x0400F217 RID: 61975
		private Dictionary<MenuItem, bool> allowScriptUrlItems;

		// Token: 0x0400F218 RID: 61976
		private bool customSelectionEnabled = true;

		// Token: 0x0400F219 RID: 61977
		private MenuItem urlMatchedSelectedItem;

		// Token: 0x0400F21A RID: 61978
		private bool selectStaticItemsOnly = true;

		// Token: 0x0400F21B RID: 61979
		private bool performTargetBinding = true;

		// Token: 0x0400F21C RID: 61980
		private bool encodeTitle = true;

		// Token: 0x0400F21D RID: 61981
		private bool renderBlankImage;

		// Token: 0x0400F21E RID: 61982
		private bool useSeparateCss;

		// Token: 0x0400F21F RID: 61983
		private bool bHighlight;

		// Token: 0x0400F220 RID: 61984
		private int localStaticDisplayLevels;

		// Token: 0x0400F221 RID: 61985
		private int localDynamicDisplayLevels;
	}
}
