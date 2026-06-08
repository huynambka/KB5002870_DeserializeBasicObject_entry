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

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200226C RID: 8812
	[Designer(typeof(AspMenuDesigner))]
	[ToolboxData("<{0}:AspMenu runat=\"server\" />")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class AspMenu : global::System.Web.UI.WebControls.Menu, ICallbackEventHandler
	{
		// Token: 0x06015989 RID: 88457 RVA: 0x008491C0 File Offset: 0x008473C0
		public AspMenu()
		{
			this.RenderingCompatibility = new Version(3, 5);
		}

		// Token: 0x1700669C RID: 26268
		// (get) Token: 0x0601598A RID: 88458 RVA: 0x0084922A File Offset: 0x0084742A
		// (set) Token: 0x0601598B RID: 88459 RVA: 0x00849232 File Offset: 0x00847432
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

		// Token: 0x1700669D RID: 26269
		// (get) Token: 0x0601598C RID: 88460 RVA: 0x0084923B File Offset: 0x0084743B
		// (set) Token: 0x0601598D RID: 88461 RVA: 0x00849243 File Offset: 0x00847443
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

		// Token: 0x1700669E RID: 26270
		// (get) Token: 0x0601598E RID: 88462 RVA: 0x0084924C File Offset: 0x0084744C
		// (set) Token: 0x0601598F RID: 88463 RVA: 0x00849254 File Offset: 0x00847454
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

		// Token: 0x1700669F RID: 26271
		// (get) Token: 0x06015990 RID: 88464 RVA: 0x0084925D File Offset: 0x0084745D
		// (set) Token: 0x06015991 RID: 88465 RVA: 0x00849265 File Offset: 0x00847465
		[Category("Behavior")]
		public bool UseSimpleRendering
		{
			get
			{
				return this.useSimpleRendering;
			}
			set
			{
				this.useSimpleRendering = value;
			}
		}

		// Token: 0x170066A0 RID: 26272
		// (get) Token: 0x06015992 RID: 88466 RVA: 0x0084926E File Offset: 0x0084746E
		// (set) Token: 0x06015993 RID: 88467 RVA: 0x00849276 File Offset: 0x00847476
		public bool AJAXRender
		{
			get
			{
				return this.ajaxRender;
			}
			set
			{
				this.ajaxRender = value;
			}
		}

		// Token: 0x170066A1 RID: 26273
		// (get) Token: 0x06015994 RID: 88468 RVA: 0x0084927F File Offset: 0x0084747F
		// (set) Token: 0x06015995 RID: 88469 RVA: 0x00849287 File Offset: 0x00847487
		public bool Editable
		{
			get
			{
				return this.editable;
			}
			set
			{
				this.editable = value;
			}
		}

		// Token: 0x170066A2 RID: 26274
		// (get) Token: 0x06015996 RID: 88470 RVA: 0x00849290 File Offset: 0x00847490
		// (set) Token: 0x06015997 RID: 88471 RVA: 0x00849298 File Offset: 0x00847498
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

		// Token: 0x170066A3 RID: 26275
		// (get) Token: 0x06015998 RID: 88472 RVA: 0x008492A1 File Offset: 0x008474A1
		// (set) Token: 0x06015999 RID: 88473 RVA: 0x008492A9 File Offset: 0x008474A9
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

		// Token: 0x170066A4 RID: 26276
		// (get) Token: 0x0601599A RID: 88474 RVA: 0x008492B2 File Offset: 0x008474B2
		// (set) Token: 0x0601599B RID: 88475 RVA: 0x008492BA File Offset: 0x008474BA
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

		// Token: 0x170066A5 RID: 26277
		// (get) Token: 0x0601599C RID: 88476 RVA: 0x008492C3 File Offset: 0x008474C3
		// (set) Token: 0x0601599D RID: 88477 RVA: 0x008492CB File Offset: 0x008474CB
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

		// Token: 0x170066A6 RID: 26278
		// (get) Token: 0x0601599E RID: 88478 RVA: 0x008492D4 File Offset: 0x008474D4
		// (set) Token: 0x0601599F RID: 88479 RVA: 0x008492DC File Offset: 0x008474DC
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

		// Token: 0x170066A7 RID: 26279
		// (get) Token: 0x060159A0 RID: 88480 RVA: 0x008492E5 File Offset: 0x008474E5
		// (set) Token: 0x060159A1 RID: 88481 RVA: 0x008492ED File Offset: 0x008474ED
		[Category("Important")]
		public bool AdjustForShowStartingNode
		{
			get
			{
				return this.adjustForShowStartingNode;
			}
			set
			{
				this.adjustForShowStartingNode = value;
			}
		}

		// Token: 0x170066A8 RID: 26280
		// (get) Token: 0x060159A2 RID: 88482 RVA: 0x008492F6 File Offset: 0x008474F6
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

		// Token: 0x060159A3 RID: 88483 RVA: 0x0084931D File Offset: 0x0084751D
		protected override void PerformDataBinding()
		{
			ULS.SendTraceTag(2365536U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.VerboseEx, "AspMenu.PerformDataBinding()");
			base.PerformDataBinding();
		}

		// Token: 0x060159A4 RID: 88484 RVA: 0x00849340 File Offset: 0x00847540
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
					if (siteMapNode.Url.Length > 0)
					{
						Uri uri = null;
						Uri.TryCreate(siteMapNode.Url, UriKind.RelativeOrAbsolute, out uri);
						if (uri != null)
						{
							if (SPContext.Current != null && SPContext.Current.Web != null)
							{
								if (!uri.IsAbsoluteUri && SPContext.Current.Web.Site != null)
								{
									uri = new Uri(SPContext.Current.Web.Site.MakeFullUrl(siteMapNode.Url));
								}
								Uri uri2 = new Uri(SPContext.Current.Web.Url);
								if (SPContext.Current.IsWebWelcomePage && SPUrlUtility.AbsolutePathsEqual(uri, uri2))
								{
									this.urlMatchedSelectedItem = e.Item;
								}
							}
							if (SPUrlUtility.AbsolutePathsEqual(SPAlternateUrl.ContextUri, uri))
							{
								this.urlMatchedSelectedItem = e.Item;
							}
							if (SPContext.Current != null && SPContext.IsListViewOrListFormPageApproximately && !string.IsNullOrEmpty(SPContext.Current.QueryStringRootFolderUrl))
							{
								Uri uri3 = new Uri(SPContext.Current.Web.Site.MakeFullUrl(SPContext.Current.QueryStringRootFolderUrl));
								if (SPUrlUtility.AbsolutePathsEqual(uri, uri3))
								{
									this.urlMatchedSelectedItem = e.Item;
								}
							}
						}
					}
				}
				bool flag = false;
				if (bool.TryParse(siteMapNode["AllowScriptUrl"], out flag) && flag)
				{
					if (this.allowScriptUrlItems == null)
					{
						this.allowScriptUrlItems = new Dictionary<global::System.Web.UI.WebControls.MenuItem, bool>();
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
				SPSiteMapNode spsiteMapNode = siteMapNode as SPSiteMapNode;
				if (spsiteMapNode != null && (spsiteMapNode.IsDocLib || (!SPKillSwitch.IsActivated(AspMenu.s_ListOnePageKillSwitch, "9/21/2017", "list onepage") && (spsiteMapNode.ListTemplateType == SPListTemplateType.GenericList || spsiteMapNode.ListTemplateType == SPListTemplateType.Announcements || spsiteMapNode.ListTemplateType == SPListTemplateType.Links))))
				{
					this.docLibAndGenericListDictionary[siteMapNode.Url] = new Tuple<global::System.Web.UI.WebControls.MenuItem, bool>(e.Item, spsiteMapNode.IsDocLib);
					return;
				}
				bool flag2 = false;
				bool.TryParse(siteMapNode["vti_navisdoclib"], out flag2);
				SPListTemplateType splistTemplateType = SPListTemplateType.NoListTemplate;
				Enum.TryParse<SPListTemplateType>(siteMapNode["vti_navlisttemplatetype"], out splistTemplateType);
				if (spsiteMapNode == null && DeltaPage.ClassicToModernOnePageNavigationEnabled && (flag2 || splistTemplateType == SPListTemplateType.GenericList || (!SPKillSwitch.IsActivated(AspMenu.s_ListOnePageKillSwitch, "9/21/2017", "list onepage") && (splistTemplateType == SPListTemplateType.Announcements || splistTemplateType == SPListTemplateType.Links)) || splistTemplateType == SPListTemplateType.DocumentLibrary))
				{
					this.docLibAndGenericListDictionary[siteMapNode.Url] = new Tuple<global::System.Web.UI.WebControls.MenuItem, bool>(e.Item, flag2);
				}
			}
		}

		// Token: 0x060159A5 RID: 88485 RVA: 0x00849610 File Offset: 0x00847810
		private void AdjustForProviderMaximumDepth()
		{
			SiteMapDataSource siteMapDataSource = this.GetDataSource() as SiteMapDataSource;
			if (siteMapDataSource != null)
			{
				IEditableSiteMapProvider editableSiteMapProvider = AspMenu.GetEditableSiteMapProvider(siteMapDataSource);
				if (editableSiteMapProvider != null)
				{
					int maximumSupportedNodeDepth = editableSiteMapProvider.MaximumSupportedNodeDepth;
					int num = this.StaticDisplayLevels + base.MaximumDynamicDisplayLevels;
					if (maximumSupportedNodeDepth > 0 && maximumSupportedNodeDepth < num)
					{
						int num2 = num - maximumSupportedNodeDepth;
						int num3 = Math.Min(num2, base.MaximumDynamicDisplayLevels);
						base.MaximumDynamicDisplayLevels -= num3;
						num2 -= num3;
						this.StaticDisplayLevels -= Math.Min(num2, this.StaticDisplayLevels);
					}
				}
			}
		}

		// Token: 0x060159A6 RID: 88486 RVA: 0x00849698 File Offset: 0x00847898
		private void AdjustForStartingNode()
		{
			if (this.adjustForShowStartingNode && !this.adjustForShowStartingNodePerformed)
			{
				this.adjustForShowStartingNodePerformed = true;
				SiteMapDataSource siteMapDataSource = this.GetDataSource() as SiteMapDataSource;
				if (siteMapDataSource != null && this.StaticDisplayLevels > 1 && !siteMapDataSource.ShowStartingNode)
				{
					ULS.SendTraceTag(2365537U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.VerboseEx, "AspMenu.OnPreRender(): StaticDisplayLevels property was decremented to {0} because AdjustForShowStartingNode=true (data source = {1})", new object[]
					{
						this.StaticDisplayLevels - 1,
						siteMapDataSource.ID ?? "(null)"
					});
					this.StaticDisplayLevels--;
				}
			}
		}

		// Token: 0x060159A7 RID: 88487 RVA: 0x00849730 File Offset: 0x00847930
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			this.AdjustForProviderMaximumDepth();
			this.AdjustForStartingNode();
			if (!this.useSimpleRendering)
			{
				this.OnComplexPreRender(e);
			}
			else
			{
				if (this.useSeparateCss)
				{
					CssRegistration.Register(this, "menu-21.css");
				}
				if (SPUtility.ContextCompatibilityLevel >= 15)
				{
					ScriptLink.RegisterOnDemand(this.Page, "SP.Core.js", false);
					ScriptLink.RegisterOnDemand(this.Page, "DragDrop.js", false);
					ScriptLink.RegisterOnDemand(this.Page, "quicklaunch.js", false);
				}
				else
				{
					ScriptLink.RegisterOnDemand(this.Page, "SP.js", false);
				}
				this.EnsureDataBound();
			}
			this.DetermineHighlightedItem();
			this.RegisterForLogging();
		}

		// Token: 0x060159A8 RID: 88488 RVA: 0x008497D0 File Offset: 0x008479D0
		internal void DetermineHighlightedItem()
		{
			global::System.Web.UI.WebControls.MenuItem menuItem = base.SelectedItem;
			SiteMapDataSource siteMapDataSource = this.GetDataSource() as SiteMapDataSource;
			SiteMapProvider siteMapProvider = ((siteMapDataSource != null) ? siteMapDataSource.Provider : null);
			if (menuItem == null && siteMapProvider == null)
			{
				return;
			}
			bool flag = siteMapProvider == null || siteMapProvider.GetType() != typeof(SPNavigationProvider) || siteMapDataSource.StartingNodeUrl == "sid:1002";
			if (menuItem != null && !flag)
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
				else if (flag && siteMapProvider != null && this.customSelectionEnabled)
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
				while (menuItem != null && menuItem.Depth >= this.StaticDisplayLevels)
				{
					menuItem = menuItem.Parent;
				}
			}
			if (menuItem != null && menuItem.Selectable)
			{
				menuItem.Selected = true;
			}
		}

		// Token: 0x060159A9 RID: 88489 RVA: 0x008498EC File Offset: 0x00847AEC
		private void OnComplexPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (base.Orientation == global::System.Web.UI.WebControls.Orientation.Vertical && ((string.IsNullOrEmpty(base.StaticPopOutImageUrl) && base.StaticEnableDefaultPopOutImage) || (string.IsNullOrEmpty(base.DynamicPopOutImageUrl) && base.DynamicEnableDefaultPopOutImage)))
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
			SPPageContentManager.RegisterStartupScript(this.Page, typeof(AspMenu), "overrideMenu_HoverStatic", "if (typeof(overrideMenu_HoverStatic) == 'function' && typeof(Menu_HoverStatic) == 'function')\n{\n_spBodyOnLoadFunctionNames.push('enableFlyoutsAfterDelay');\nMenu_HoverStatic = overrideMenu_HoverStatic;\n}\n");
			try
			{
				int num;
				double num2;
				if (SPUtility.IEVersion(this.Context.Request, out num, out num2) && num <= 6)
				{
					SPPageContentManager.RegisterStartupScript(this.Page, typeof(AspMenu), "MenuHttpsWorkaround" + this.ClientID, this.ClientID + "_Data.iframeUrl='/" + SPUtility.ContextLayoutsFolder + "/images/blank.gif';");
				}
			}
			catch
			{
				ULS.SendTraceTag(1920626282U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Failed adding AspMenu workaround for SSL");
			}
		}

		// Token: 0x060159AA RID: 88490 RVA: 0x00849A50 File Offset: 0x00847C50
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			if (this.Page != null)
			{
				this.Page.VerifyRenderingInServerForm(this);
			}
			this.DetermineHighlightedItem();
			bool flag = true;
			if (SPContext.Current != null && SPContext.Current.Web != null && !SPContext.Current.Web.DoesUserHavePermissions(SPBasePermissions.ViewPages))
			{
				flag = false;
			}
			if ((base.Items.Count > 0 || this.Editable) && flag)
			{
				SiteMapDataSource siteMapDataSource = this.GetDataSource() as SiteMapDataSource;
				if (siteMapDataSource != null)
				{
					HttpContext.Current.Items["IEditableSiteMapProvider_StartingNodeUrl"] = siteMapDataSource.StartingNodeUrl;
				}
				if (!this.AJAXRender)
				{
					this.RenderBeginTag(writer);
					this.RenderContents(writer);
					this.RenderEndTag(writer);
				}
				else
				{
					this.RenderContents(writer);
					ScriptManager.RegisterClientScriptBlock(this.Page, this.Page.GetType(), this.ClientID + "_JsQuickLaunchDropInitAjaxScript", this.DropInitScript, true);
				}
				HttpContext.Current.Items["IEditableSiteMapProvider_StartingNodeUrl"] = null;
			}
		}

		// Token: 0x060159AB RID: 88491 RVA: 0x00849B58 File Offset: 0x00847D58
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void RenderBeginTag(HtmlTextWriter writer)
		{
			if (!this.useSimpleRendering)
			{
				base.RenderBeginTag(writer);
				return;
			}
			if (!string.IsNullOrEmpty(this.ClientID))
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Id, this.ClientID);
			}
			string text = this.CssClass + " noindex";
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
			if (SPUtility.ContextCompatibilityLevel >= 15 && (DeltaPage.IsRenderingDelta(this.Page) || (SPContext.Current.Web != null && SPContext.Current.Web.EnableMinimalDownload)))
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Onclick, SPHttpUtility.HtmlUrlAttributeEncode("return AjaxNavigate$OnClickHook(event, this);"), false);
			}
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
		}

		// Token: 0x060159AC RID: 88492 RVA: 0x00849C90 File Offset: 0x00847E90
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void RenderEndTag(HtmlTextWriter writer)
		{
			if (!this.useSimpleRendering)
			{
				base.RenderEndTag(writer);
				return;
			}
			writer.RenderEndTag();
			if (SPUtility.ContextCompatibilityLevel < 15)
			{
				writer.RenderEndTag();
			}
			if (this.Page != null)
			{
				string text = (SPUtility.IsCompatibilityLevel15Up ? "SP.Core.js" : "SP.js");
				string text2 = string.Concat(new string[] { "ExecuteOrDelayUntilScriptLoaded(init_", this.ClientID, ", '", text, "');\n" });
				if (SPUtility.IsCompatibilityLevel15Up)
				{
					ScriptManager.RegisterStartupScript(this, base.GetType(), this.ClientID + "_JsQuickLaunchDropInitScript", this.DropInitScript, true);
					if (this.Editable)
					{
						ScriptManager.RegisterStartupScript(this, base.GetType(), this.ClientID + "_JsQuickLaunchEditInitScript", this.NavEditInitScript, true);
					}
					if (this.localDynamicDisplayLevels > 0 && this.dynamicMenuItemsRendered)
					{
						text2 = string.Concat(new string[] { "if(g_spPreFetchKeys) {{ g_spPreFetchKeys.push('", text, "');}}EnsureScriptFunc('", text, "', 'SP.UI.AspMenu', init_", this.ClientID, ");\n" });
					}
				}
				ScriptManager.RegisterStartupScript(this, base.GetType(), this.ClientID, string.Format(CultureInfo.CurrentUICulture, "var g_{0} = null; function init_{0}() {{ if (g_{0} == null) g_{0} = $create(SP.UI.AspMenu, null, null, null, $get('{0}')); }} ", new object[] { this.ClientID }) + text2, true);
			}
		}

		// Token: 0x060159AD RID: 88493 RVA: 0x00849DF8 File Offset: 0x00847FF8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void RenderContents(HtmlTextWriter writer)
		{
			if (!this.useSimpleRendering)
			{
				base.RenderContents(writer);
				return;
			}
			this.localStaticDisplayLevels = this.StaticDisplayLevels;
			this.localDynamicDisplayLevels = base.MaximumDynamicDisplayLevels;
			PageImpressionList pageImpressionList = ((this.m_loggingWebPart != null) ? this.m_loggingWebPart.AddList() : null);
			this.BuildChildItems(null, pageImpressionList, writer);
		}

		// Token: 0x060159AE RID: 88494 RVA: 0x00849E50 File Offset: 0x00848050
		private void BuildChildItems(global::System.Web.UI.WebControls.MenuItem item, PageImpressionList piList, HtmlTextWriter writer)
		{
			global::System.Web.UI.WebControls.MenuItemCollection menuItemCollection;
			if (item == null)
			{
				menuItemCollection = base.Items;
			}
			else
			{
				menuItemCollection = item.ChildItems;
			}
			if (menuItemCollection.Count > 0 || item == null)
			{
				StringBuilder stringBuilder = new StringBuilder();
				if (item == null)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Id, SPUtility.GetNewIdPrefix(this.Context) + "_RootAspMenu");
					AspMenu.AddClass(stringBuilder, "root");
					AspMenu.AddClass(stringBuilder, "ms-core-listMenu-root");
				}
				if (item == null || item.Depth + 1 < this.localStaticDisplayLevels)
				{
					AspMenu.AddClass(stringBuilder, "static");
				}
				else
				{
					AspMenu.AddClass(stringBuilder, "dynamic");
					writer.AddAttribute("aria-hidden", "true");
					this.dynamicMenuItemsRendered = true;
				}
				writer.AddAttribute(HtmlTextWriterAttribute.Class, stringBuilder.ToString());
				writer.RenderBeginTag(HtmlTextWriterTag.Ul);
				for (int i = 0; i < menuItemCollection.Count; i++)
				{
					this.BuildItem(menuItemCollection[i], i, piList, writer);
				}
				if (this.Editable && SPContext.Current != null && SPContext.Current.Web != null && SPUtility.ContextCompatibilityLevel >= 15 && item == null)
				{
					SiteMapDataSource siteMapDataSource = this.GetDataSource() as SiteMapDataSource;
					IEditableSiteMapProvider editableSiteMapProvider = AspMenu.GetEditableSiteMapProvider(siteMapDataSource);
					if (editableSiteMapProvider != null && editableSiteMapProvider.IsEditable)
					{
						writer.AddAttribute(HtmlTextWriterAttribute.Class, "static ms-verticalAlignTop ms-listMenu-editLink ms-navedit-editArea");
						writer.RenderBeginTag(HtmlTextWriterTag.Li);
						writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-navedit-editSpan");
						writer.AddAttribute(HtmlTextWriterAttribute.Id, this.ClientID + "_NavMenu_Edit");
						writer.RenderBeginTag(HtmlTextWriterTag.Span);
						string text = editableSiteMapProvider.EditLinksAlternateAction;
						if (string.IsNullOrEmpty(text))
						{
							int staticDisplayLevels = this.StaticDisplayLevels;
							text = string.Format(CultureInfo.CurrentUICulture, "g_QuickLaunchMenu = null; EnsureScriptParams('quicklaunch.js', 'QuickLaunchInitEditMode', '{0}', {1}, {2}, {3}, '{4}'); cancelDefault(event); return false;", new object[]
							{
								this.ClientID,
								(siteMapDataSource != null && siteMapDataSource.ShowStartingNode && staticDisplayLevels > 1) ? (staticDisplayLevels - 1) : staticDisplayLevels,
								base.MaximumDynamicDisplayLevels,
								(int)base.Orientation,
								SPHttpUtility.EcmaScriptStringLiteralEncode(siteMapDataSource.StartingNodeUrl)
							});
						}
						writer.AddAttribute(HtmlTextWriterAttribute.Id, this.ClientID + "_NavMenu_EditLinks");
						writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-navedit-editLinksText");
						writer.AddAttribute(HtmlTextWriterAttribute.Href, "#", false);
						writer.AddAttribute(HtmlTextWriterAttribute.Onclick, SPHttpUtility.HtmlEncode(text), false);
						writer.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "EditLinksText", new object[0])), false);
						writer.RenderBeginTag(HtmlTextWriterTag.A);
						writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-displayInlineBlock");
						writer.RenderBeginTag(HtmlTextWriterTag.Span);
						writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-navedit-editLinksIconWrapper ms-verticalAlignMiddle");
						writer.RenderBeginTag(HtmlTextWriterTag.Span);
						writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-navedit-editLinksIcon");
						writer.AddAttribute(HtmlTextWriterAttribute.Src, SPUtility.GetThemedImageUrl("/_layouts/15/images/spcommon.png?rev=43", "spcommon"));
						writer.AddAttribute(HtmlTextWriterAttribute.Alt, SPHttpUtility.HtmlEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "EditLinksText", new object[0])));
						writer.AddAttribute("role", "presentation");
						writer.RenderBeginTag(HtmlTextWriterTag.Img);
						writer.RenderEndTag();
						writer.RenderEndTag();
						writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-metadata ms-verticalAlignMiddle");
						writer.RenderBeginTag(HtmlTextWriterTag.Span);
						writer.Write(SPHttpUtility.HtmlEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "EditLinksText", new object[0])));
						writer.RenderEndTag();
						writer.RenderEndTag();
						writer.RenderEndTag();
						writer.AddAttribute(HtmlTextWriterAttribute.Id, this.ClientID + "_NavMenu_Loading");
						writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-navedit-menuLoading ms-hide");
						writer.RenderBeginTag(HtmlTextWriterTag.Span);
						writer.AddAttribute(HtmlTextWriterAttribute.Id, this.ClientID + "_NavMenu_GearsLink");
						writer.AddAttribute(HtmlTextWriterAttribute.Href, "#", false);
						writer.AddAttribute(HtmlTextWriterAttribute.Onclick, "HideGears(); return false;", false);
						writer.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "GearTooltipText", new object[0])));
						writer.RenderBeginTag(HtmlTextWriterTag.A);
						writer.AddAttribute(HtmlTextWriterAttribute.Id, this.ClientID + "_NavMenu_GearsImage");
						writer.AddAttribute(HtmlTextWriterAttribute.Src, SPUtility.GetImageUrlWithRevision(SPUtility.ContextImagesRoot + "loadingcirclests16.gif"));
						writer.AddAttribute(HtmlTextWriterAttribute.Alt, SPHttpUtility.HtmlEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "GearTooltipText", new object[0])));
						writer.RenderBeginTag(HtmlTextWriterTag.Img);
						writer.RenderEndTag();
						writer.RenderEndTag();
						writer.RenderEndTag();
						writer.AddAttribute(HtmlTextWriterAttribute.Id, this.ClientID + "_NavMenu_ErrorMsg");
						writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-navedit-errorMsg");
						writer.RenderBeginTag(HtmlTextWriterTag.Div);
						writer.RenderEndTag();
						writer.RenderEndTag();
						writer.RenderEndTag();
					}
				}
				writer.RenderEndTag();
			}
		}

		// Token: 0x060159AF RID: 88495 RVA: 0x0084A2E7 File Offset: 0x008484E7
		private static void AddClass(StringBuilder classes, string newClass)
		{
			if (classes.Length > 0)
			{
				classes.Append(" ").Append(newClass);
				return;
			}
			classes.Append(newClass);
		}

		// Token: 0x060159B0 RID: 88496 RVA: 0x0084A310 File Offset: 0x00848510
		private void BuildItem(global::System.Web.UI.WebControls.MenuItem item, int itemIndex, PageImpressionList piList, HtmlTextWriter writer)
		{
			if (item == null || writer == null)
			{
				return;
			}
			PageImpressionListItem pageImpressionListItem = null;
			if (piList != null)
			{
				pageImpressionListItem = piList.AddListItem();
			}
			StringBuilder stringBuilder = new StringBuilder();
			if (item.Depth < this.localStaticDisplayLevels)
			{
				AspMenu.AddClass(stringBuilder, "static");
			}
			else
			{
				AspMenu.AddClass(stringBuilder, "dynamic");
			}
			if (item.ChildItems.Count > 0 && item.Depth + 1 >= this.localStaticDisplayLevels)
			{
				AspMenu.AddClass(stringBuilder, "dynamic-children");
			}
			if (item.Selected)
			{
				AspMenu.AddClass(stringBuilder, "selected");
			}
			if (this.Editable && this.AJAXRender)
			{
				SiteMapNode siteMapNode = item.DataItem as SiteMapNode;
				string text = null;
				if (siteMapNode != null && !string.IsNullOrEmpty(siteMapNode.Key))
				{
					text = siteMapNode.Key;
				}
				else if (!string.IsNullOrEmpty(item.DataPath))
				{
					text = item.DataPath;
				}
				if (!string.IsNullOrEmpty(text))
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Id, text);
				}
				AspMenu.AddClass(stringBuilder, "ms-navedit-dropNode");
			}
			writer.AddAttribute(HtmlTextWriterAttribute.Class, stringBuilder.ToString());
			writer.RenderBeginTag(HtmlTextWriterTag.Li);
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
			else
			{
				Tuple<global::System.Web.UI.WebControls.MenuItem, bool> tuple;
				if (this.docLibAndGenericListDictionary.TryGetValue(item.NavigateUrl, out tuple) && tuple.Item2)
				{
					AspMenu.AddClass(stringBuilder, "ms-quicklaunch-dropNode");
				}
				this.BuildDefaultInnerItem(item, pageImpressionListItem, writer, stringBuilder, tuple != null);
			}
			if (item.Depth < this.localStaticDisplayLevels + this.localDynamicDisplayLevels && item.ChildItems != null && item.ChildItems.Count > 0)
			{
				this.BuildChildItems(item, piList, writer);
			}
			writer.RenderEndTag();
		}

		// Token: 0x060159B1 RID: 88497 RVA: 0x0084A504 File Offset: 0x00848704
		private void BuildDefaultInnerItem(global::System.Web.UI.WebControls.MenuItem item, PageImpressionListItem piListItem, HtmlTextWriter writer, StringBuilder className, bool isLibItem = false)
		{
			if (piListItem != null)
			{
				piListItem.AddField("Title", item.Text);
				piListItem.AddField("FileRef", item.NavigateUrl);
				piListItem.AddField("ID", piListItem.Position.ToString(CultureInfo.InvariantCulture));
			}
			AspMenu.AddClass(className, "menu-item");
			AspMenu.AddClass(className, "ms-core-listMenu-item");
			AspMenu.AddClass(className, "ms-displayInline");
			if (item.Selected)
			{
				AspMenu.AddClass(className, "ms-core-listMenu-selected");
			}
			if (!string.IsNullOrEmpty(item.Target) && item.Target.Equals("_blank", StringComparison.OrdinalIgnoreCase))
			{
				AspMenu.AddClass(className, "new-window");
			}
			AspMenu.AddClass(className, "ms-navedit-linkNode");
			writer.AddAttribute(HtmlTextWriterAttribute.Class, className.ToString());
			if (isLibItem && DeltaPage.ClassicToModernOnePageNavigationEnabled)
			{
				writer.AddAttribute("onepagenavigationaction", "1", false);
				SPUtility.SetThreadContextValue<bool>("ShouldDeferLoadModuleLinkControl", true);
			}
			if (!string.IsNullOrEmpty(item.ToolTip))
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Title, item.ToolTip);
			}
			string navigateUrl = item.NavigateUrl;
			bool flag = item != null && item.Enabled && (!string.IsNullOrEmpty(navigateUrl) || item.Selectable);
			if (flag)
			{
				if (!string.IsNullOrEmpty(navigateUrl))
				{
					if (navigateUrl.StartsWith("javascript:", StringComparison.OrdinalIgnoreCase))
					{
						if (this.allowScriptUrls || (this.allowScriptUrlItems != null && this.allowScriptUrlItems.ContainsKey(item)))
						{
							writer.AddAttribute("href", SPHttpUtility.HtmlEncode(navigateUrl), false);
						}
					}
					else
					{
						try
						{
							writer.AddAttribute("href", SPHttpUtility.HtmlUrlAttributeEncode(navigateUrl), false);
						}
						catch (ArgumentException)
						{
						}
					}
				}
				if (piListItem != null)
				{
					string text = string.Format(CultureInfo.InvariantCulture, "RecordClick('{0}', '{1}');", new object[]
					{
						SPHttpUtility.EcmaScriptStringLiteralEncode(PageImpressionClickType.Navigation.ToString()),
						SPHttpUtility.EcmaScriptStringLiteralEncode(piListItem.GetItemClickData())
					});
					writer.AddAttribute(HtmlTextWriterAttribute.Onclick, SPHttpUtility.HtmlEncode(text), false);
				}
				if (!string.IsNullOrEmpty(item.Target))
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Target, item.Target);
				}
				if (!string.IsNullOrEmpty(this.AccessKey) && !this.accessKeyWritten)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Accesskey, this.AccessKey);
					this.accessKeyWritten = true;
				}
				writer.RenderBeginTag(HtmlTextWriterTag.A);
			}
			else
			{
				writer.RenderBeginTag(HtmlTextWriterTag.Span);
			}
			StringBuilder stringBuilder = new StringBuilder();
			AspMenu.AddClass(stringBuilder, "additional-background ms-navedit-flyoutArrow");
			if (item.ChildItems.Count > 0 && item.Depth + 1 >= this.localStaticDisplayLevels)
			{
				AspMenu.AddClass(stringBuilder, "dynamic-children");
				writer.AddAttribute("aria-haspopup", "true");
			}
			writer.AddAttribute(HtmlTextWriterAttribute.Class, stringBuilder.ToString());
			writer.RenderBeginTag(HtmlTextWriterTag.Span);
			if (!string.IsNullOrEmpty(item.ImageUrl) || this.renderBlankImage)
			{
				StringBuilder stringBuilder2 = new StringBuilder("menu-item-image");
				if (string.IsNullOrEmpty(item.ImageUrl))
				{
					AspMenu.AddClass(stringBuilder2, "placeholder");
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
			writer.Write(this.encodeTitle ? SPHttpUtility.HtmlEncode(item.Text) : item.Text);
			writer.RenderEndTag();
			if (item.Selected)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-hidden");
				writer.RenderBeginTag(HtmlTextWriterTag.Span);
				writer.Write(SPResource.GetString("CurrentlySelected", new object[0]));
				writer.RenderEndTag();
			}
			writer.RenderEndTag();
			writer.RenderEndTag();
		}

		// Token: 0x060159B2 RID: 88498 RVA: 0x0084A8C0 File Offset: 0x00848AC0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override IDictionary GetDesignModeState()
		{
			if (!this.useSimpleRendering)
			{
				return base.GetDesignModeState();
			}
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

		// Token: 0x170066A9 RID: 26281
		// (get) Token: 0x060159B3 RID: 88499 RVA: 0x0084A9BC File Offset: 0x00848BBC
		private string DropInitScript
		{
			get
			{
				return "g_QuickLaunchControlIds.push(\"" + this.ClientID + "\");_spBodyOnLoadFunctionNames.push('QuickLaunchInitDroppable'); ";
			}
		}

		// Token: 0x060159B4 RID: 88500 RVA: 0x0084A9D4 File Offset: 0x00848BD4
		private void RegisterForLogging()
		{
			try
			{
				SPUsageManager local = SPUsageManager.Local;
				if (!(local == null) && local.LoggingEnabled)
				{
					WebPartPage webPartPage = this.Page as WebPartPage;
					if (webPartPage != null)
					{
						SiteMapDataSource siteMapDataSource = this.GetDataSource() as SiteMapDataSource;
						SiteMapProvider siteMapProvider = ((siteMapDataSource != null) ? siteMapDataSource.Provider : null);
						if (siteMapProvider != null && !(siteMapProvider.GetType() != typeof(SPNavigationProvider)))
						{
							VirtualNavigationWebPart virtualNavigationWebPart = null;
							if (VirtualNavigationWebPart.ProvisionInstance(siteMapDataSource.StartingNodeUrl, webPartPage, out virtualNavigationWebPart) && virtualNavigationWebPart != null)
							{
								this.m_loggingWebPart = virtualNavigationWebPart;
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				SPWeb web = SPContext.Current.Web;
				ULS.SendTraceTag(3287253U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Failed to register instrumentation for SPNavigationProvider on page:{0}. Exception: {1}", new object[]
				{
					(web != null) ? web.Url : " ",
					ex
				});
			}
		}

		// Token: 0x170066AA RID: 26282
		// (get) Token: 0x060159B5 RID: 88501 RVA: 0x0084AAC4 File Offset: 0x00848CC4
		private string NavEditInitScript
		{
			get
			{
				if (!this.Editable)
				{
					return string.Empty;
				}
				SiteMapDataSource siteMapDataSource = this.GetDataSource() as SiteMapDataSource;
				IEditableSiteMapProvider editableSiteMapProvider = AspMenu.GetEditableSiteMapProvider(siteMapDataSource);
				if (editableSiteMapProvider == null)
				{
					return string.Empty;
				}
				ULS.SendTraceTag(2418651U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "IEditableSiteMapProvider.IsEditable = " + editableSiteMapProvider.IsEditable.ToString());
				if (!editableSiteMapProvider.IsEditable || !string.IsNullOrEmpty(editableSiteMapProvider.EditLinksAlternateAction))
				{
					return string.Empty;
				}
				return string.Concat(new string[]
				{
					"_spBodyOnLoadFunctionNames.push('QuickLaunchInitDroppable');  function ",
					this.ClientID,
					"_Callback(data, errorHandlerName) { ",
					this.Page.ClientScript.GetCallbackEventReference(this, "data", "AspMenuHandleDataRefresh", "g_QuickLaunchMenu.Id", "errorHandlerName", true),
					"; }"
				});
			}
		}

		// Token: 0x060159B6 RID: 88502 RVA: 0x0084AB96 File Offset: 0x00848D96
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void RaiseCallbackEvent(string eventArgument)
		{
			this.callbackEventArgument = eventArgument;
		}

		// Token: 0x060159B7 RID: 88503 RVA: 0x0084ABA0 File Offset: 0x00848DA0
		private string GetCallbackErrorJson(string message)
		{
			ULS.SendTraceTag(1406689U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "AspMenu: Drag and drop operation failed: " + message);
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("Error", message);
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			return javaScriptSerializer.Serialize(dictionary);
		}

		// Token: 0x060159B8 RID: 88504 RVA: 0x0084ABE8 File Offset: 0x00848DE8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public string GetCallbackResult()
		{
			string text;
			try
			{
				text = this.GetCallbackResultWrapped();
			}
			catch (Exception ex)
			{
				text = this.GetCallbackErrorJson(SPResource.GetString(CultureInfo.CurrentUICulture, "UnexpectedErrorMessage", new object[] { ex.Message }));
			}
			return text;
		}

		// Token: 0x060159B9 RID: 88505 RVA: 0x0084AC3C File Offset: 0x00848E3C
		private string GetCallbackResultWrapped()
		{
			int num = this.callbackEventArgument.IndexOf(":", StringComparison.OrdinalIgnoreCase);
			if (num == -1)
			{
				return this.GetCallbackErrorJson(SPResource.GetString(CultureInfo.CurrentUICulture, "DragDropUnknownOperation", new object[0]));
			}
			string text = this.callbackEventArgument.Substring(0, num);
			string text2 = this.callbackEventArgument.Substring(num + 1);
			SiteMapDataSource siteMapDataSource = this.GetDataSource() as SiteMapDataSource;
			IEditableSiteMapProvider editableSiteMapProvider = AspMenu.GetEditableSiteMapProvider(siteMapDataSource);
			if (editableSiteMapProvider == null)
			{
				return this.GetCallbackErrorJson(SPResource.GetString(CultureInfo.CurrentUICulture, "SiteMapProviderNotFound", new object[0]));
			}
			if (!editableSiteMapProvider.IsEditable)
			{
				return this.GetCallbackErrorJson(SPResource.GetString(CultureInfo.CurrentUICulture, "ProviderNoDragDropSupport", new object[0]));
			}
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			bool flag = false;
			string text3;
			if ((text3 = text) != null)
			{
				if (!(text3 == "Edit"))
				{
					if (!(text3 == "Read") && !(text3 == "Save"))
					{
						goto IL_00E9;
					}
				}
				else
				{
					flag = true;
				}
				if (text.Equals("Save", StringComparison.OrdinalIgnoreCase))
				{
					EditableAspMenuState editableAspMenuState;
					try
					{
						editableAspMenuState = javaScriptSerializer.Deserialize<EditableAspMenuState>(text2);
						if (editableAspMenuState == null)
						{
							throw new ArgumentNullException(SPResource.GetString(CultureInfo.CurrentUICulture, "JSONDeserializeErrorMessage", new object[0]));
						}
					}
					catch (Exception ex)
					{
						return this.GetCallbackErrorJson(SPResource.GetString(CultureInfo.CurrentUICulture, "DragDropSaveFailed", new object[] { SPResource.GetString(CultureInfo.CurrentUICulture, "JSONDeserializeErrorMessage", new object[] { ex.Message }) }));
					}
					try
					{
						editableSiteMapProvider.SaveUpdatedMenuState(editableAspMenuState);
					}
					catch (Exception ex2)
					{
						return this.GetCallbackErrorJson(SPResource.GetString(CultureInfo.CurrentUICulture, "DragDropSaveFailed", new object[] { ex2.Message }));
					}
					ULS.SendTraceTag(1406690U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "AspMenu: Successfully saved new menu state");
				}
				Hashtable hashtable = new Hashtable();
				this.AdjustForProviderMaximumDepth();
				int num2 = -1;
				if (flag)
				{
					HttpContext.Current.Items["IEditableSiteMapProvider_IsRendering"] = true;
					if (siteMapDataSource.ShowStartingNode)
					{
						siteMapDataSource.ShowStartingNode = false;
						num2 = this.StaticDisplayLevels;
						if (this.StaticDisplayLevels > 1)
						{
							this.StaticDisplayLevels--;
						}
					}
				}
				this.AdjustForStartingNode();
				this.DataBind();
				this.AJAXRender = true;
				StringBuilder stringBuilder = new StringBuilder();
				HtmlTextWriter htmlTextWriter = new HtmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
				this.RenderControl(htmlTextWriter);
				htmlTextWriter.Flush();
				this.AJAXRender = false;
				hashtable["Html"] = stringBuilder.ToString();
				if (HttpContext.Current.Items["IEditableSiteMapProvider_RequiresDataRefresh"] as bool? == true)
				{
					hashtable["IEditableSiteMapProvider_RequiresDataRefresh"] = true;
					HttpContext.Current.Items["IEditableSiteMapProvider_RequiresDataRefresh"] = null;
				}
				SiteMapNode startingNode = this.GetStartingNode(siteMapDataSource, editableSiteMapProvider, text2);
				if (startingNode == null)
				{
					return this.GetCallbackErrorJson(SPResource.GetString(CultureInfo.CurrentUICulture, "SiteMapDataSourceStartingNodeError", new object[0]));
				}
				string key = startingNode.Key;
				int num3 = base.MaximumDynamicDisplayLevels + this.StaticDisplayLevels;
				if (num3 < base.MaximumDynamicDisplayLevels || num3 < this.StaticDisplayLevels)
				{
					num3 = int.MaxValue;
				}
				if (flag && num2 != -1)
				{
					siteMapDataSource.ShowStartingNode = true;
					this.StaticDisplayLevels = num2;
				}
				try
				{
					EditableAspMenuState menuState = editableSiteMapProvider.GetMenuState(key, num3, null);
					hashtable["Data"] = menuState;
				}
				catch (Exception ex3)
				{
					return this.GetCallbackErrorJson(SPResource.GetString(CultureInfo.CurrentUICulture, "MenuStateRenderingError", new object[] { ex3.Message }));
				}
				HttpContext.Current.Items["IEditableSiteMapProvider_IsRendering"] = null;
				return javaScriptSerializer.Serialize(hashtable);
			}
			IL_00E9:
			return this.GetCallbackErrorJson(string.Format(CultureInfo.CurrentCulture, SPResource.GetString(CultureInfo.CurrentUICulture, "DragDropUnknownOperation", new object[0]), new object[0]));
		}

		// Token: 0x060159BA RID: 88506 RVA: 0x0084B05C File Offset: 0x0084925C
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

		// Token: 0x060159BB RID: 88507 RVA: 0x0084B088 File Offset: 0x00849288
		private SiteMapNode GetStartingNode(SiteMapDataSource dataSource, IEditableSiteMapProvider editableProvider, string data)
		{
			SiteMapNode siteMapNode = null;
			HierarchicalDataSourceView data2 = this.GetData(string.Empty);
			if (data2 != null)
			{
				IHierarchicalEnumerable hierarchicalEnumerable = data2.Select();
				if (hierarchicalEnumerable != null)
				{
					using (IEnumerator enumerator = hierarchicalEnumerable.GetEnumerator())
					{
						if (enumerator.MoveNext())
						{
							object obj = enumerator.Current;
							siteMapNode = hierarchicalEnumerable.GetHierarchyData(obj) as SiteMapNode;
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

		// Token: 0x0400DF37 RID: 57143
		private const string cssFile = "menu-21.css";

		// Token: 0x0400DF38 RID: 57144
		private string m_idPrefix;

		// Token: 0x0400DF39 RID: 57145
		private Dictionary<string, global::System.Web.UI.WebControls.MenuItem> menuItemDictionary = new Dictionary<string, global::System.Web.UI.WebControls.MenuItem>(StringComparer.OrdinalIgnoreCase);

		// Token: 0x0400DF3A RID: 57146
		private Dictionary<string, Tuple<global::System.Web.UI.WebControls.MenuItem, bool>> docLibAndGenericListDictionary = new Dictionary<string, Tuple<global::System.Web.UI.WebControls.MenuItem, bool>>(StringComparer.OrdinalIgnoreCase);

		// Token: 0x0400DF3B RID: 57147
		private bool allowScriptUrls = true;

		// Token: 0x0400DF3C RID: 57148
		private Dictionary<global::System.Web.UI.WebControls.MenuItem, bool> allowScriptUrlItems;

		// Token: 0x0400DF3D RID: 57149
		private bool adjustForShowStartingNode;

		// Token: 0x0400DF3E RID: 57150
		private bool adjustForShowStartingNodePerformed;

		// Token: 0x0400DF3F RID: 57151
		private bool customSelectionEnabled = true;

		// Token: 0x0400DF40 RID: 57152
		private global::System.Web.UI.WebControls.MenuItem urlMatchedSelectedItem;

		// Token: 0x0400DF41 RID: 57153
		private bool selectStaticItemsOnly = true;

		// Token: 0x0400DF42 RID: 57154
		private bool performTargetBinding = true;

		// Token: 0x0400DF43 RID: 57155
		private bool useSimpleRendering;

		// Token: 0x0400DF44 RID: 57156
		private bool ajaxRender;

		// Token: 0x0400DF45 RID: 57157
		private bool editable = true;

		// Token: 0x0400DF46 RID: 57158
		private bool encodeTitle = true;

		// Token: 0x0400DF47 RID: 57159
		private bool renderBlankImage;

		// Token: 0x0400DF48 RID: 57160
		private bool accessKeyWritten;

		// Token: 0x0400DF49 RID: 57161
		private bool dynamicMenuItemsRendered;

		// Token: 0x0400DF4A RID: 57162
		private bool useSeparateCss;

		// Token: 0x0400DF4B RID: 57163
		private VirtualNavigationWebPart m_loggingWebPart;

		// Token: 0x0400DF4C RID: 57164
		private static readonly Guid s_ListOnePageKillSwitch = new Guid("231319CB-52CC-4B6B-86B7-547665CEB111");

		// Token: 0x0400DF4D RID: 57165
		private int localStaticDisplayLevels;

		// Token: 0x0400DF4E RID: 57166
		private int localDynamicDisplayLevels;

		// Token: 0x0400DF4F RID: 57167
		private string callbackEventArgument;
	}
}
