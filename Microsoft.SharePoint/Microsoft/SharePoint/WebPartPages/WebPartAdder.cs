using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ClientSideComponent;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F91 RID: 12177
	[ToolboxData("<{0}:WebPartAdder runat=\"server\"></{0}:WebPartAdder>")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class WebPartAdder : WebControl, ICallbackEventHandler, IPostBackEventHandler
	{
		// Token: 0x170097CE RID: 38862
		// (get) Token: 0x0601D7F5 RID: 120821 RVA: 0x00A27BFF File Offset: 0x00A25DFF
		[TypeConverter(typeof(WebPartAdder.SelectorCollectionTypeConverter))]
		public WebPartAdder.SelectorCollection Included
		{
			get
			{
				return this.included;
			}
		}

		// Token: 0x170097CF RID: 38863
		// (get) Token: 0x0601D7F6 RID: 120822 RVA: 0x00A27C07 File Offset: 0x00A25E07
		[TypeConverter(typeof(WebPartAdder.SelectorCollectionTypeConverter))]
		public WebPartAdder.SelectorCollection Recommended
		{
			get
			{
				return this.recommended;
			}
		}

		// Token: 0x170097D0 RID: 38864
		// (get) Token: 0x0601D7F7 RID: 120823 RVA: 0x00A27C0F File Offset: 0x00A25E0F
		// (set) Token: 0x0601D7F8 RID: 120824 RVA: 0x00A27C17 File Offset: 0x00A25E17
		public bool AllowWebPartImport
		{
			get
			{
				return this.allowImport;
			}
			set
			{
				this.allowImport = value;
			}
		}

		// Token: 0x170097D1 RID: 38865
		// (get) Token: 0x0601D7F9 RID: 120825 RVA: 0x00A27C20 File Offset: 0x00A25E20
		// (set) Token: 0x0601D7FA RID: 120826 RVA: 0x00A27C28 File Offset: 0x00A25E28
		public bool RecommendSiteTemplate
		{
			get
			{
				return this.recommendSiteTemplate;
			}
			set
			{
				this.recommendSiteTemplate = value;
			}
		}

		// Token: 0x170097D2 RID: 38866
		// (get) Token: 0x0601D7FB RID: 120827 RVA: 0x00A27C31 File Offset: 0x00A25E31
		// (set) Token: 0x0601D7FC RID: 120828 RVA: 0x00A27C39 File Offset: 0x00A25E39
		public bool ShowClosedWebParts
		{
			get
			{
				return this.showClosedParts;
			}
			set
			{
				this.showClosedParts = value;
			}
		}

		// Token: 0x170097D3 RID: 38867
		// (get) Token: 0x0601D7FD RID: 120829 RVA: 0x00A27C42 File Offset: 0x00A25E42
		// (set) Token: 0x0601D7FE RID: 120830 RVA: 0x00A27C4A File Offset: 0x00A25E4A
		public bool ShowListsAndLibraries
		{
			get
			{
				return this.showListsAndLibraries;
			}
			set
			{
				this.showListsAndLibraries = value;
			}
		}

		// Token: 0x170097D4 RID: 38868
		// (get) Token: 0x0601D7FF RID: 120831 RVA: 0x00A27C53 File Offset: 0x00A25E53
		// (set) Token: 0x0601D800 RID: 120832 RVA: 0x00A27C5B File Offset: 0x00A25E5B
		public bool ShowSiteGalleryWebParts
		{
			get
			{
				return this.showGalleryParts;
			}
			set
			{
				this.showGalleryParts = value;
			}
		}

		// Token: 0x170097D5 RID: 38869
		// (get) Token: 0x0601D801 RID: 120833 RVA: 0x00A27C64 File Offset: 0x00A25E64
		// (set) Token: 0x0601D802 RID: 120834 RVA: 0x00A27C6C File Offset: 0x00A25E6C
		public bool ShowServerGalleryWebParts
		{
			get
			{
				return this.showServerParts;
			}
			set
			{
				this.showServerParts = value;
			}
		}

		// Token: 0x0601D803 RID: 120835 RVA: 0x00A27C75 File Offset: 0x00A25E75
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			this.Page.Items[typeof(WebPartAdder)] = this;
		}

		// Token: 0x0601D804 RID: 120836 RVA: 0x00A27C99 File Offset: 0x00A25E99
		internal static WebPartAdder GetCurrent(Page page)
		{
			if (page == null)
			{
				return null;
			}
			return page.Items[typeof(WebPartAdder)] as WebPartAdder;
		}

		// Token: 0x0601D805 RID: 120837 RVA: 0x00A27CBC File Offset: 0x00A25EBC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			ScriptLink.RegisterOnDemand(this, this.Page, "WPAdderClass", "wpadder.js", false);
			if (this.IsActive)
			{
				SPWebPartManager.RegisterOWSScript(this, this.Page, SPContext.Current.Web);
				Utility.RegisterBrowserScriptFile(this, this.Page);
				foreach (string text in new string[] { "selCat", "selItem", "selTab", "selZone", "layout", "visible", "catColVisible", "wpVal" })
				{
					string text2 = this.ClientID + "_" + text;
					if (text != "wpVal")
					{
						ScriptManager.RegisterHiddenField(DeltaPage.FilterControl(this), text2, SPRequestParameterUtility.GetValue<string>(this.Page.Request, text2, SPRequestParameterSource.Form));
					}
					else
					{
						ScriptManager.RegisterHiddenField(DeltaPage.FilterControl(this), text2, "");
					}
				}
				if (this.AllowWebPartImport)
				{
					this.Page.Form.Enctype = "multipart/form-data";
					this.ReadUploadedFiles();
				}
				string text3 = "\r\nvar _spExternalApplicationRegistrationInformation = new Object();\r\n_spExternalApplicationRegistrationInformation.dialogUrl = '{0}';\r\n_spExternalApplicationRegistrationInformation.dialogWidth = {1};\r\n_spExternalApplicationRegistrationInformation.dialogHeight = {2};\r\n";
				SPExternalApplicationProvider provider = SPExternalApplicationProvider.Provider;
				SPExternalApplicationRegistrationInformation registrationInformation = provider.GetRegistrationInformation(SPContext.Current.Web);
				SPPageContentManager.RegisterStartupScript(this.Page, typeof(SPExternalApplicationRegistrationInformation), "_spExternalApplicationRegistrationInformation", string.Format(CultureInfo.InvariantCulture, text3, new object[]
				{
					SPHttpUtility.EcmaScriptStringLiteralEncode(registrationInformation.HyperlinkUrl),
					registrationInformation.DialogWidth,
					registrationInformation.DialogHeight
				}));
			}
		}

		// Token: 0x0601D806 RID: 120838 RVA: 0x00A27E72 File Offset: 0x00A26072
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			base.Render(writer);
			if (this.IsActive && !SPUtility.ExcludedFromPartialRendering(this.Page, this))
			{
				this.RenderJavascript();
				this.RenderHtmlSkeleton(writer);
			}
		}

		// Token: 0x0601D807 RID: 120839 RVA: 0x00A27EA0 File Offset: 0x00A260A0
		internal static string GetWebPartGalleryItemIdForList(SPList list)
		{
			if (list == null)
			{
				throw new ArgumentNullException("list");
			}
			return SPHttpUtility.UrlKeyValueEncode(list.ParentWeb.ID.ToString()) + "=" + SPHttpUtility.UrlKeyValueEncode(list.ID.ToString());
		}

		// Token: 0x170097D6 RID: 38870
		// (get) Token: 0x0601D808 RID: 120840 RVA: 0x00A27EFE File Offset: 0x00A260FE
		// (set) Token: 0x0601D809 RID: 120841 RVA: 0x00A27F06 File Offset: 0x00A26106
		private string ErrorMessage
		{
			get
			{
				return this.errorMessage;
			}
			set
			{
				this.errorMessage = value;
			}
		}

		// Token: 0x170097D7 RID: 38871
		// (get) Token: 0x0601D80A RID: 120842 RVA: 0x00A27F10 File Offset: 0x00A26110
		private bool HasImportedItems
		{
			get
			{
				foreach (WebPartGallerySource webPartGallerySource in this.Sources)
				{
					WebPartAdder.UploadedFileProvider uploadedFileProvider = webPartGallerySource as WebPartAdder.UploadedFileProvider;
					if (uploadedFileProvider != null)
					{
						return uploadedFileProvider.GetItems().Length != 0;
					}
				}
				return false;
			}
		}

		// Token: 0x170097D8 RID: 38872
		// (get) Token: 0x0601D80B RID: 120843 RVA: 0x00A27F74 File Offset: 0x00A26174
		private bool IsActive
		{
			get
			{
				if (this.WebPartManager != null && this.WebPartManager.InDesignMode)
				{
					foreach (object obj in this.WebPartManager.Zones)
					{
						WebPartZoneBase webPartZoneBase = (WebPartZoneBase)obj;
						if (this.IsEditableZone(webPartZoneBase))
						{
							return true;
						}
					}
				}
				return this.ContainsWebPartsInRichContent;
			}
		}

		// Token: 0x170097D9 RID: 38873
		// (get) Token: 0x0601D80C RID: 120844 RVA: 0x00A27FF8 File Offset: 0x00A261F8
		internal bool ContainsWebPartsInRichContent
		{
			get
			{
				if (!this.m_containsWebPartsInRichContentSet)
				{
					string text = SPContext.Current.Web.ServerRelativeUrl;
					if (text.EndsWith("/", StringComparison.OrdinalIgnoreCase))
					{
						text = text.Substring(0, text.Length - 1);
					}
					try
					{
						ArrayList fieldControlCollection = SPContext.Current.FormContext.FieldControlCollection;
						foreach (object obj in fieldControlCollection)
						{
							BaseFieldControl baseFieldControl = obj as BaseFieldControl;
							if (baseFieldControl != null && baseFieldControl.WpcmEnabled && SPControlMode.Display != baseFieldControl.ControlMode)
							{
								this.m_containsWebPartsInRichContent = true;
								break;
							}
						}
					}
					catch (HttpException)
					{
					}
					this.m_containsWebPartsInRichContentSet = true;
				}
				return this.m_containsWebPartsInRichContent;
			}
		}

		// Token: 0x170097DA RID: 38874
		// (get) Token: 0x0601D80D RID: 120845 RVA: 0x00A280D4 File Offset: 0x00A262D4
		private List<WebPartGalleryItem> Items
		{
			get
			{
				if (this.items == null)
				{
					this.items = new List<WebPartGalleryItem>();
					foreach (WebPartGallerySource webPartGallerySource in this.Sources)
					{
						this.items.AddRange(WebPartAdder.GetItems(webPartGallerySource));
					}
					this.items.Sort(WebPartAdder.ItemComparer.SortByTitle);
				}
				return this.items;
			}
		}

		// Token: 0x170097DB RID: 38875
		// (get) Token: 0x0601D80E RID: 120846 RVA: 0x00A28154 File Offset: 0x00A26354
		private ICollection<WebPartGallerySource> Sources
		{
			get
			{
				if (this.sources == null)
				{
					this.sources = new List<WebPartGallerySource>();
					this.AddSources(this.sources);
				}
				return this.sources;
			}
		}

		// Token: 0x170097DC RID: 38876
		// (get) Token: 0x0601D80F RID: 120847 RVA: 0x00A2817B File Offset: 0x00A2637B
		private string UploadId
		{
			get
			{
				return this.ClientID + "_upload";
			}
		}

		// Token: 0x170097DD RID: 38877
		// (get) Token: 0x0601D810 RID: 120848 RVA: 0x00A2818D File Offset: 0x00A2638D
		private WebPartAdder.UploadedItem[] UploadedFiles
		{
			get
			{
				this.ReadUploadedFiles();
				return this.ViewState["UploadedFiles"] as WebPartAdder.UploadedItem[];
			}
		}

		// Token: 0x170097DE RID: 38878
		// (get) Token: 0x0601D811 RID: 120849 RVA: 0x00A281AA File Offset: 0x00A263AA
		private SPWebPartManager WebPartManager
		{
			get
			{
				if (this.Page != null)
				{
					return (SPWebPartManager)global::System.Web.UI.WebControls.WebParts.WebPartManager.GetCurrentWebPartManager(this.Page);
				}
				return null;
			}
		}

		// Token: 0x0601D812 RID: 120850 RVA: 0x00A281C8 File Offset: 0x00A263C8
		private void AddSources(ICollection<WebPartGallerySource> webpartgallerysources)
		{
			if (SPContext.Current == null || this.WebPartManager == null)
			{
				return;
			}
			if (this.ShowSiteGalleryWebParts)
			{
				string text = WebPartAdder.invalidSelectorChars.Replace(SPContext.Current.Web.WebTemplate, "");
				WebPartAdder.Selector[] array;
				if (this.RecommendSiteTemplate && !string.IsNullOrEmpty(text))
				{
					array = new WebPartAdder.Selector[this.Recommended.Count + 1];
					this.Recommended.CopyTo(array, 1);
					array[0] = WebPartAdder.Selector.Parse(text);
				}
				else
				{
					array = this.Recommended.ToArray();
				}
				webpartgallerysources.Add(new WebPartAdder.SiteWebPartGalleryProvider(this.Page, this.Included.ToArray(), array));
			}
			if (this.ShowListsAndLibraries)
			{
				webpartgallerysources.Add(new WebPartAdder.ListsAndLibrariesProvider(this.Page));
			}
			if (this.ShowServerGalleryWebParts)
			{
				webpartgallerysources.Add(new WebPartAdder.ServerWebPartProvider(this.Page));
			}
			if (this.ShowClosedWebParts)
			{
				webpartgallerysources.Add(new WebPartAdder.ClosedWebPartProvider(this.Page, this.WebPartManager));
			}
			if (this.UploadedFiles != null)
			{
				webpartgallerysources.Add(new WebPartAdder.UploadedFileProvider(this.Page, this.UploadedFiles));
			}
			if (this.WebPartManager != null && this.WebPartManager.Web != null)
			{
				webpartgallerysources.Add(new WebPartAdder.SPAppsWebPartGalleryProvider(this.Page, this.WebPartManager.Web));
			}
			foreach (WebPartAdderExtensionElement webPartAdderExtensionElement in SPElementProvider.QueryForElements<WebPartAdderExtensionElement>(SPContext.Current.Web))
			{
				WebPartGallerySource webPartGallerySource = webPartAdderExtensionElement.Instantiate(this.Page);
				if (webPartGallerySource != null)
				{
					webpartgallerysources.Add(webPartGallerySource);
				}
			}
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPPPLATClientSideWebPartsOnClassicPages) || SPClientSideFrameworkFlights.IsDebuggingEnabled() || SPClientSideFrameworkFlights.IsTenantDevSite())
			{
				webpartgallerysources.Add(new WebPartAdder.ClientSideWebPartProvider(this.Page));
			}
		}

		// Token: 0x0601D813 RID: 120851 RVA: 0x00A283B0 File Offset: 0x00A265B0
		private WebPartGalleryItem GetItem(string compositeId)
		{
			string text;
			string text2;
			if (!WebPartAdder.SplitId(compositeId, out text, out text2))
			{
				return null;
			}
			return this.GetItem(text, text2);
		}

		// Token: 0x0601D814 RID: 120852 RVA: 0x00A283D4 File Offset: 0x00A265D4
		private WebPartGalleryItem GetItem(string sourceId, string itemId)
		{
			WebPartGallerySource source = this.GetSource(sourceId);
			foreach (WebPartGalleryItem webPartGalleryItem in this.Items)
			{
				if (webPartGalleryItem.Source == source && string.Equals(webPartGalleryItem.Id, itemId, StringComparison.Ordinal))
				{
					return webPartGalleryItem;
				}
			}
			return null;
		}

		// Token: 0x0601D815 RID: 120853 RVA: 0x00A28448 File Offset: 0x00A26648
		private string GetPostBackEventReference(string jsExpression)
		{
			string text = this.UniqueID.Replace(':', '$');
			return string.Concat(new string[] { "__doPostBack('", text, "',String(", jsExpression, "))" });
		}

		// Token: 0x0601D816 RID: 120854 RVA: 0x00A28494 File Offset: 0x00A26694
		private WebPartGallerySource GetSource(string sourceId)
		{
			foreach (WebPartGallerySource webPartGallerySource in this.Sources)
			{
				if (string.Equals(sourceId, webPartGallerySource.Id, StringComparison.Ordinal))
				{
					return webPartGallerySource;
				}
			}
			return null;
		}

		// Token: 0x0601D817 RID: 120855 RVA: 0x00A284F0 File Offset: 0x00A266F0
		private void InvalidateItemsFromSource(WebPartGallerySource source)
		{
			if (this.items != null)
			{
				List<WebPartGalleryItem> list = new List<WebPartGalleryItem>(this.items.Count);
				foreach (WebPartGalleryItem webPartGalleryItem in this.items)
				{
					if (webPartGalleryItem.Source != source)
					{
						list.Add(webPartGalleryItem);
					}
				}
				list.AddRange(WebPartAdder.GetItems(source));
				list.Sort(WebPartAdder.ItemComparer.SortByTitle);
				this.items = list;
			}
		}

		// Token: 0x0601D818 RID: 120856 RVA: 0x00A28584 File Offset: 0x00A26784
		private void ReadUploadedFiles()
		{
			if (!this.readUploadedFiles)
			{
				HttpPostedFile httpPostedFile = HttpContext.Current.Request.Files[this.UploadId];
				if (httpPostedFile != null && httpPostedFile.ContentLength > 0)
				{
					using (StreamReader streamReader = new StreamReader(httpPostedFile.InputStream))
					{
						string text = streamReader.ReadToEnd();
						if (!WebPartAdder.IsWebPartXml(text))
						{
							this.ErrorMessage = WebPartAdder.Text("CanNotParseDWP");
						}
						else
						{
							WebPartAdder.UploadedItem[] array = this.ViewState["UploadedFiles"] as WebPartAdder.UploadedItem[];
							WebPartAdder.UploadedItem[] array2 = new WebPartAdder.UploadedItem[(array == null) ? 1 : (array.Length + 1)];
							if (array != null)
							{
								Array.Copy(array, array2, array.Length);
							}
							array2[array2.Length - 1] = new WebPartAdder.UploadedItem(httpPostedFile.FileName, text);
							this.fileWasUploaded = true;
							this.ViewState["UploadedFiles"] = array2;
						}
					}
				}
				this.readUploadedFiles = true;
			}
		}

		// Token: 0x0601D819 RID: 120857 RVA: 0x00A28688 File Offset: 0x00A26888
		private void RenderRibbonMap(StringBuilder scriptBuilder)
		{
			scriptBuilder.Append("{");
			scriptBuilder.Append("insertExistingList:'");
			scriptBuilder.Append(WebPartAdder.EcmaScriptEncode(WebPartAdder.Text(true, true, "WebPartAdder_ListsAndLibraries")));
			scriptBuilder.Append("'");
			if (this.RibbonCmdToItemId.Count > 0)
			{
				for (int i = 0; i < this.RibbonCmdToItemId.Count - 1; i += 2)
				{
					scriptBuilder.Append(",");
					scriptBuilder.Append(this.RibbonCmdToItemId[i]);
					scriptBuilder.Append(":'");
					scriptBuilder.Append(this.RibbonCmdToItemId[i + 1]);
					scriptBuilder.Append("'");
				}
			}
			scriptBuilder.Append("}");
		}

		// Token: 0x0601D81A RID: 120858 RVA: 0x00A28750 File Offset: 0x00A26950
		private void RenderHtmlSkeleton(HtmlTextWriter writer)
		{
			string contextImagesRoot = SPUtility.ContextImagesRoot;
			string text;
			string text2;
			if (SPRegionalSettings.IsRightToLeftLocale(CultureInfo.CurrentUICulture.LCID))
			{
				text = "Left";
				text2 = "Right";
			}
			else
			{
				text = "Right";
				text2 = "Left";
			}
			string imageUrlWithRevision = SPUtility.GetImageUrlWithRevision(contextImagesRoot + "blank.gif");
			string text3 = string.Empty;
			string text4 = string.Empty;
			if (!SPKillSwitch.IsActivated(WebPartAdder.WebPartGalleryAccessibilityKillSwitch, "4/16/2017", "Fix for O15:3629250"))
			{
				string empty = string.Empty;
				text3 = " onkeydown=\"return WPAdder.pageTransitionFromKeyboard(event)\" role=\"button\" aria-label=\"{0}\" ";
				text4 = " role=\"navigation\" aria-label=\"{0}\" ";
			}
			writer.Write(string.Concat(new string[]
			{
				"<div id=\"wpadder_foofoo\" style=\"font-size:9pt\" class=\"ms-hide ms-rtefocus-invalid\"><button accesskey=\"w\" onclick=\"WPAdder.show();return false\">Click to add a Web Part</button></div>\r\n                <table id=\"",
				SPHttpUtility.NoEncode(this.ClientID),
				"_tbl\" class=\"ms-wpadder ms-rtefocus-invalid\" cellspacing=\"0\" cellpadding=\"0\" width=\"100%\" style=\"position:absolute;visibility:hidden;display:none\">\r\n                <tr>\r\n                  <td/><td id=\"wpadder_categorysectionhead\"><div class=\"ms-wpadder-sectionhead\">",
				WebPartAdder.Text("WebPartAdder_Section_Categories"),
				"</div></td>\r\n                  <td/><td><div class=\"ms-wpadder-sectionhead\">",
				WebPartAdder.Text(true, true, "WebPartAdder_Section_Webparts"),
				"</div></td>\r\n                  <td/><td><div class=\"ms-wpadder-sectionhead\">",
				WebPartAdder.Text(true, true, "WebPartAdder_Section_About"),
				"</div></td><td/>\r\n                </tr>\r\n                <tr>\r\n                <td class=\"ms-wpadder-leftPad\" style=\"width:4px\"><img src=\"",
				imageUrlWithRevision,
				"\" alt=\"\" /></td>\r\n                <td class=\"ms-wpadder-cell ms-wpadder-categoryColumn\" style=\"width:1px\">\r\n                <div class=\"ms-wpadder-categories\" tabindex=\"0\" ",
				string.Format(text4, WebPartAdder.Text("WebPartAdder_Section_Categories")),
				" accesskey=\"",
				WebPartAdder.Text("WebPartAdder_NavAccessKey"),
				"\" onfocus=\"WPAdder._resetSearch()\" onkeydown=\"return WPAdder._handleCategoryKeydown(event)\" onkeypress=\"return WPAdder._handleCategoryKeypress(event)\"></div>\r\n                <div class=\"ms-wpadder-upload\">\r\n                <table cellpadding=\"0\" cellspacing=\"0\" width=\"100%\">\r\n                <tr>\r\n                <td class=\"ms-alignleft\" style=\"white-space:nowrap\" valign=\"top\">",
				WebPartAdder.Text("WebPartAdder_Upload"),
				"<span>&nbsp;<a href=\"#\" onclick=\"WPAdder._showUpload();return false\"><img src=\"",
				contextImagesRoot,
				"dlmenu.gif\" align=\"absmiddle\" alt=\"",
				WebPartAdder.Text("WebPartAdder_Upload"),
				"\" /></a></span>\r\n                </td>\r\n                <td class=\"ms-alignright\" style=\"width:1px\" valign=\"top\"><a style=\"display:none\" href=\"#\" onclick=\"WPAdder._hideUpload();return false\"><img src=\"",
				contextImagesRoot,
				"closea.gif\" alt=\"",
				WebPartAdder.Text("Close"),
				"\" /></a></td>\r\n                </tr>\r\n                <tr><td colspan=\"2\">\r\n                <div style=\"display:none;white-space:nowrap\">\r\n                <input type=\"file\" size=\"10\" name=\"",
				SPHttpUtility.NoEncode(this.UploadId),
				"\"/>&nbsp;<button onclick=\"WPAdder._uploadFile(event)\">",
				WebPartAdder.Text("Upload"),
				"</button>\r\n                </div>\r\n                </td></tr>\r\n                </table>\r\n                </div>\r\n                </td>\r\n                <td class=\"ms-wpadder-spacing\"><img src=\"",
				imageUrlWithRevision,
				"\" alt=\"\" /></td>\r\n                <td class=\"ms-wpadder-cell ms-wpadder-itemColumn\" style=\"width:1px\">\r\n                <table class=\"ms-wpadder-itemTable\" tabindex=\"0\" ",
				string.Format(text4, WebPartAdder.Text("WebPartAdder_Section_Webparts")),
				" accesskey=\"",
				WebPartAdder.Text("WebPartAdder_NavAccessKey"),
				"\" onfocus=\"WPAdder._resetSearch()\" onkeydown=\"return WPAdder._handleItemKeydown(event)\" onkeypress=\"return WPAdder._handleItemKeypress(event)\" cellspacing=\"0\" cellpadding=\"0\" height=\"100%\">\r\n                <tr><td class=\"ms-wpadder-cell ms-wpadder-itemCell\">\r\n                <div class=\"ms-wpadder-items\"></div>\r\n                </td></tr>\r\n                <tr style=\"height:1px\"><td>\r\n                <table class=\"ms-wpadder-navArea\" cellspacing=\"0\" cellpadding=\"0\" width=\"100%\">\r\n                <tr>\r\n                <td class=\"ms-alignleft\" ",
				string.Format(text3, WebPartAdder.Text("Previous")),
				"><img src=\"",
				contextImagesRoot,
				"Arr",
				text2,
				"I.gif\" onclick=\"WPAdder.previousPage()\" alt=\"",
				WebPartAdder.Text("Previous"),
				"\" role=\"button\" /></td>\r\n                <td class=\"ms-alignright\" ",
				string.Format(text3, WebPartAdder.Text("Next")),
				"><img src=\"",
				contextImagesRoot,
				"Arr",
				text,
				"I.gif\" onclick=\"WPAdder.nextPage()\" alt=\"",
				WebPartAdder.Text("Next"),
				"\" role=\"button\" /></td>\r\n                </tr>\r\n                </table>\r\n                </td></tr>\r\n                </table>\r\n                </td>\r\n                <td class=\"ms-wpadder-spacing\"><img src=\"",
				imageUrlWithRevision,
				"\" alt=\"\" /></td>\r\n                <td class=\"ms-wpadder-cell ms-wpadder-descriptionColumn\">\r\n                <table cellspacing=\"0\" cellpadding=\"0\" width=\"100%\" height=\"100%\">\r\n                <tr style=\"height:1px\"><td><div class=\"ms-wpadder-wpname\"></div></td></tr>\r\n                <tr><td class=\"\">\r\n                <div style=\"padding:0px;margin:0px;border:none;height:100%\">\r\n                <div class=\"ms-wpadder-descriptionArea\" style=\"overflow:auto\">\r\n                <div class=\"ms-WPBody\"><center>\r\n                ",
				WebPartAdder.Text("LoadingText"),
				"<br/><img src=\"",
				SPHttpUtility.NoEncode(contextImagesRoot + "crperspc.gif"),
				"\" alt=\"\" />\r\n                </center></div>\r\n                </div>\r\n                </div>\r\n                </td></tr>\r\n                <tr style=\"height:1px\"><td class=\"ms-wpadder-zoneArea\">",
				WebPartAdder.Text(true, true, "WebPartAdder_AddToZone"),
				"<select accesskey=\"",
				WebPartAdder.Text("WebPartAdder_NavAccessKey"),
				"\" onkeypress=\"WPAdder._handleZoneKeypress(event)\"></select>\r\n                </td></tr>\r\n                </table>\r\n                </td>\r\n                <td class=\"ms-wpadder-leftpad ms-wpadder-cell\"></td>\r\n                </tr>\r\n                <tr class=\"ms-wpadder-bottomPad\" colspan=\"7\">\r\n                <td colspan=\"7\"/>\r\n                <div class=\"ms-wpadder-buttonArea ms-wpadder-zoneArea\">\r\n                    <button style=\"width:100px\" onclick=\"WPAdder.addSelectedItemToPage();return false\">&nbsp;",
				WebPartAdder.Text("WebPartAdder_Add"),
				"&nbsp;</button>\r\n                    <button style=\"width:100px\" onclick=\"WPAdder.hide();return false;return false\">&nbsp;",
				WebPartAdder.Text("Cancel"),
				"&nbsp;</button>\r\n                </div></td>\r\n                </tr>\r\n                </table>"
			}));
		}

		// Token: 0x0601D81B RID: 120859 RVA: 0x00A28AF0 File Offset: 0x00A26CF0
		private void RenderItems(StringBuilder scriptBuilder, StringBuilder hasher)
		{
			Dictionary<string, List<WebPartGalleryItem>> dictionary = new Dictionary<string, List<WebPartGalleryItem>>(StringComparer.CurrentCultureIgnoreCase);
			foreach (WebPartGalleryItem webPartGalleryItem in this.Items)
			{
				string category = WebPartAdder.GetCategory(webPartGalleryItem);
				List<WebPartGalleryItem> list;
				if (!dictionary.TryGetValue(category, out list))
				{
					list = (dictionary[category] = new List<WebPartGalleryItem>());
				}
				list.Add(webPartGalleryItem);
			}
			scriptBuilder.Append("new Array(\n");
			bool flag = false;
			string text = WebPartAdder.Text(false, "WebPartAdder_ImportedWebParts");
			List<WebPartGalleryItem> list2;
			if (dictionary.TryGetValue(text, out list2))
			{
				WebPartAdder.RenderCategory(scriptBuilder, text, SPUtility.ContextImagesRoot + "ofolder.gif", list2, hasher, this.RibbonCmdToItemId);
				dictionary.Remove(text);
				flag = true;
			}
			List<WebPartGalleryItem> list3 = this.Items.FindAll((WebPartGalleryItem item) => item.IsRecommended);
			if (list3.Count != 0)
			{
				if (flag)
				{
					scriptBuilder.Append(",\n");
				}
				flag = true;
				WebPartAdder.RenderCategory(scriptBuilder, WebPartAdder.Text(false, "WebPartAdder_RecommendedItems"), SPUtility.ContextImagesRoot + "starfolder.gif", list3, hasher, this.RibbonCmdToItemId);
			}
			Dictionary<string, string> dictionary2 = new Dictionary<string, string>(1);
			dictionary2[WebPartAdder.Text(false, true, "WebPartAdder_ListsAndLibraries")] = SPUtility.ContextImagesRoot + "llfolder.gif";
			List<string> list4 = new List<string>(dictionary.Keys);
			list4.Sort(StringComparer.CurrentCultureIgnoreCase);
			WebPartAdder.MoveToFront(list4, WebPartAdder.Text(false, true, "WebPartAdder_ListsAndLibraries"));
			WebPartAdder.MoveToBack(list4, new string[]
			{
				WebPartAdder.Text(false, "WebPartAdder_UncategorizedItems"),
				WebPartAdder.Text(false, true, "WebPartAdder_ClosedWebParts")
			});
			foreach (string text2 in list4)
			{
				if (flag)
				{
					scriptBuilder.Append(",\n");
				}
				flag = true;
				string text3;
				if (!dictionary2.TryGetValue(text2, out text3))
				{
					text3 = SPUtility.ContextImagesRoot + "ofolder.gif";
				}
				WebPartAdder.RenderCategory(scriptBuilder, text2, text3, dictionary[text2], hasher, this.RibbonCmdToItemId);
			}
			scriptBuilder.Append("\n)");
		}

		// Token: 0x0601D81C RID: 120860 RVA: 0x00A28D48 File Offset: 0x00A26F48
		private void RenderJavascript()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("if ('undefined' != typeof(WPAdder) && WPAdder) { DetachEvent('resize', WPAdder._onResizeDelegate); }\n");
			stringBuilder.Append("var WPAdder;\n");
			stringBuilder.Append("var WPAdderLoading = false;\n");
			stringBuilder.Append("function WPAdderCallback" + this.ClientID + "(arg, handler, context){");
			stringBuilder.Append(this.Page.ClientScript.GetCallbackEventReference(this, "arg", "handler", "context", true));
			stringBuilder.Append("; }");
			stringBuilder.Append("function loadWPAdderCallback() {\n");
			stringBuilder.Append("if (WPAdderLoading) return;\nelse WPAdderLoading = true;\n");
			stringBuilder.Append("WPAdderCallback" + this.ClientID);
			stringBuilder.Append("(\r\n                'categories',\r\n                function(strResult, context){\r\n                    var result = eval(strResult);\r\n                    var categories = result.categories;\r\n                    var ribbonMap = result.ribbonMap;\r\n                    var hash = result.hash;");
			stringBuilder.Append("WPAdder = new _WPAdder('" + WebPartAdder.EcmaScriptEncode(this.ClientID) + "',\n");
			stringBuilder.Append("categories");
			stringBuilder.Append(",\n");
			this.RenderZones(stringBuilder);
			stringBuilder.Append(",\nfunction(arg) { ");
			stringBuilder.Append(this.GetPostBackEventReference("arg"));
			stringBuilder.Append("; },\n");
			stringBuilder.Append("WPAdderCallback" + this.ClientID);
			stringBuilder.Append(",ribbonMap");
			stringBuilder.Append(");\n");
			string text = "WPAdder.initialize(hash, " + (this.AllowWebPartImport ? "true" : "false") + ");";
			if (this.fileWasUploaded && this.HasImportedItems)
			{
				text += "WPAdder.selectCategory(0);";
			}
			if (!string.IsNullOrEmpty(this.ErrorMessage))
			{
				text = text + "WPAdder.showError('" + WebPartAdder.EcmaScriptEncode(this.ErrorMessage) + "');";
			}
			stringBuilder.Append(text);
			stringBuilder.Append("if (window.RefreshCommandUI) RefreshCommandUI();\n");
			stringBuilder.Append("}, null);");
			stringBuilder.Append("}\n");
			SPPageContentManager.RegisterStartupScript(DeltaPage.FilterControl(this), typeof(WebPartAdder), "WebPartAdderInitScript", stringBuilder.ToString());
		}

		// Token: 0x0601D81D RID: 120861 RVA: 0x00A28F58 File Offset: 0x00A27158
		private void RenderZones(StringBuilder scriptBuilder)
		{
			scriptBuilder.Append("new Array(");
			bool flag = false;
			if (this.ContainsWebPartsInRichContent)
			{
				flag = true;
				scriptBuilder.Append("'");
				scriptBuilder.Append(WebPartAdder.EcmaScriptAndHtmlEncode("wpz"));
				scriptBuilder.Append("', '");
				scriptBuilder.Append(WebPartAdder.EcmaScriptAndHtmlEncode(SPResource.GetString("RichContentWebPartZone", new object[0])));
				scriptBuilder.Append("', true");
			}
			if (this.WebPartManager.InDesignMode)
			{
				foreach (object obj in this.WebPartManager.Zones)
				{
					WebPartZoneBase webPartZoneBase = (WebPartZoneBase)obj;
					if (this.IsEditableZone(webPartZoneBase))
					{
						if (flag)
						{
							scriptBuilder.Append(", ");
						}
						else
						{
							flag = true;
						}
						scriptBuilder.Append("'");
						scriptBuilder.Append(WebPartAdder.EcmaScriptAndHtmlEncode(webPartZoneBase.ID));
						scriptBuilder.Append("', '");
						scriptBuilder.Append(WebPartAdder.EcmaScriptAndHtmlEncode(webPartZoneBase.DisplayTitle));
						scriptBuilder.Append("', false");
					}
				}
			}
			scriptBuilder.Append(")");
		}

		// Token: 0x0601D81E RID: 120862 RVA: 0x00A29098 File Offset: 0x00A27298
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		string ICallbackEventHandler.GetCallbackResult()
		{
			string text = string.Empty;
			if (this.callbackArgument == "categories")
			{
				StringBuilder stringBuilder = new StringBuilder(2048);
				StringBuilder stringBuilder2 = new StringBuilder(2048);
				this.RenderItems(stringBuilder2, stringBuilder);
				string text2 = stringBuilder.ToString().GetHashCode().ToString(CultureInfo.InvariantCulture);
				StringBuilder stringBuilder3 = new StringBuilder(2048);
				stringBuilder3.Append("({hash:'");
				stringBuilder3.Append(WebPartAdder.EcmaScriptEncode(text2));
				stringBuilder3.Append("',categories:");
				stringBuilder3.Append(stringBuilder2.ToString());
				stringBuilder3.Append(",ribbonMap:");
				this.RenderRibbonMap(stringBuilder3);
				stringBuilder3.Append("})");
				text = stringBuilder3.ToString();
			}
			return text;
		}

		// Token: 0x0601D81F RID: 120863 RVA: 0x00A29165 File Offset: 0x00A27365
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		void ICallbackEventHandler.RaiseCallbackEvent(string eventArgument)
		{
			this.callbackArgument = eventArgument;
		}

		// Token: 0x0601D820 RID: 120864 RVA: 0x00A29170 File Offset: 0x00A27370
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
		{
			if (eventArgument != null && eventArgument.StartsWith("addItem&", StringComparison.Ordinal))
			{
				string[] array = WebPartAdder.SplitEventArguments(eventArgument);
				if (array.Length == 4 || array.Length == 5)
				{
					string text = "";
					if (array.Length == 5 && SPUtility.IsGuid(array[4]))
					{
						text = Utility.StorageKeyToID(new Guid(array[4]));
						if (this.WebPartManager.WebParts[text] != null)
						{
							text = null;
						}
					}
					WebPartZoneBase webPartZoneBase = this.WebPartManager.Zones[array[1]];
					if (webPartZoneBase != null)
					{
						int num;
						if (!int.TryParse(array[2], out num))
						{
							num = 0;
						}
						if (num < 0)
						{
							num = 0;
						}
						num = this.WebPartManager.DetermineZoneIndexFromDroppedPartLocation(num, webPartZoneBase.ID);
						WebPartGalleryItem item = this.GetItem(array[3]);
						if (item != null)
						{
							Exception ex = null;
							try
							{
								item.WebPartContent = SPRequestParameterUtility.GetValue<string>(this.Page.Request, this.ClientID + "_wpVal", SPRequestParameterSource.Form);
								item.Source.AddItemToPage(webPartZoneBase, num, item, text);
								if (item.Source.InvalidateAfterAdd)
								{
									this.InvalidateItemsFromSource(item.Source);
								}
							}
							catch (FileNotFoundException ex2)
							{
								this.ErrorMessage = WebPartAdder.Text("WebPartAdder_ItemRemoved");
								ex = ex2;
							}
							catch (Exception ex3)
							{
								Exception ex4;
								this.ErrorMessage = SPUtility.GetErrorMessageFromException(ex3, false, WebPartAdder.Text("WebPartAdder_ItemCannotBeAdded"), out ex4);
								ex = ex3;
							}
							if (ex != null)
							{
								ULS.SendTraceTag(1953198445U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "{0}", new object[] { WebPartAdder.Text(false, false, "WebPartAdder_ItemCannotBeAddedULS", new object[]
								{
									WebPartAdder.GetErrorTitle(item),
									ex
								}) });
								if (this.Page != null)
								{
									string text2 = "alert(\"" + WebPartAdder.EcmaScriptEncode(this.ErrorMessage) + "\");";
									SPPageContentManager.RegisterStartupScript(this.Page, base.GetType(), "PopUp", text2);
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x0601D821 RID: 120865 RVA: 0x00A29374 File Offset: 0x00A27574
		private static string EcmaScriptEncode(string str)
		{
			if (string.IsNullOrEmpty(str))
			{
				return string.Empty;
			}
			return SPHttpUtility.EcmaScriptStringLiteralEncode(str);
		}

		// Token: 0x0601D822 RID: 120866 RVA: 0x00A2938A File Offset: 0x00A2758A
		private static string EcmaScriptAndHtmlEncode(string str)
		{
			if (string.IsNullOrEmpty(str))
			{
				return string.Empty;
			}
			return SPHttpUtility.HtmlEncode(SPHttpUtility.EcmaScriptStringLiteralEncode(str));
		}

		// Token: 0x0601D823 RID: 120867 RVA: 0x00A293A8 File Offset: 0x00A275A8
		private static string GetCategory(WebPartGalleryItem item)
		{
			string category = item.Category;
			if (!string.IsNullOrEmpty(category))
			{
				return category;
			}
			return WebPartAdder.Text(false, "WebPartAdder_UncategorizedItems");
		}

		// Token: 0x0601D824 RID: 120868 RVA: 0x00A293D4 File Offset: 0x00A275D4
		private static string GetDescription(WebPartGalleryItem item)
		{
			string description = item.Description;
			if (!string.IsNullOrEmpty(description))
			{
				return description;
			}
			return string.Empty;
		}

		// Token: 0x0601D825 RID: 120869 RVA: 0x00A293F8 File Offset: 0x00A275F8
		private static string GetIconUrl(WebPartGalleryItem item)
		{
			string iconUrl = item.IconUrl;
			if (!string.IsNullOrEmpty(iconUrl))
			{
				return iconUrl;
			}
			return SPUtility.ContextImagesRoot + "webpart.gif";
		}

		// Token: 0x0601D826 RID: 120870 RVA: 0x00A29425 File Offset: 0x00A27625
		private static string GetErrorTitle(WebPartGalleryItem item)
		{
			return "[" + WebPartAdder.GetCategory(item) + "] " + WebPartAdder.GetTitle(item);
		}

		// Token: 0x0601D827 RID: 120871 RVA: 0x00A29444 File Offset: 0x00A27644
		private static WebPartGalleryItem[] GetItems(WebPartGallerySource source)
		{
			WebPartGalleryItem[] array = null;
			try
			{
				array = source.GetItems();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1953198446U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "{0}", new object[] { WebPartAdder.Text(false, true, "WebPartAdder_ItemRetrievalError", new object[]
				{
					source.GetType().FullName,
					ex
				}) });
			}
			if (array != null)
			{
				return array;
			}
			return new WebPartGalleryItem[0];
		}

		// Token: 0x0601D828 RID: 120872 RVA: 0x00A294C4 File Offset: 0x00A276C4
		private static string GetTitle(WebPartGalleryItem item)
		{
			string title = item.Title;
			if (!string.IsNullOrEmpty(title))
			{
				return title;
			}
			return WebPartAdder.Text(false, "Untitled");
		}

		// Token: 0x0601D829 RID: 120873 RVA: 0x00A294F0 File Offset: 0x00A276F0
		private static bool IsWebPartXml(string str)
		{
			try
			{
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(str)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				if (string.Equals(xmlDocument.DocumentElement.LocalName, "WebPart", StringComparison.Ordinal) && string.Equals(xmlDocument.DocumentElement.NamespaceURI, "http://schemas.microsoft.com/WebPart/v2", StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
				if (string.Equals(xmlDocument.DocumentElement.LocalName, "webParts", StringComparison.Ordinal))
				{
					XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
					xmlNamespaceManager.AddNamespace("wp", "http://schemas.microsoft.com/WebPart/v3");
					if (xmlDocument.DocumentElement.SelectSingleNode("wp:webPart", xmlNamespaceManager) != null)
					{
						return true;
					}
				}
			}
			catch
			{
			}
			return false;
		}

		// Token: 0x0601D82A RID: 120874 RVA: 0x00A295CC File Offset: 0x00A277CC
		private bool IsEditableZone(WebPartZoneBase zone)
		{
			WebPartZone webPartZone = zone as WebPartZone;
			return zone.Enabled && zone.Visible && zone.AllowLayoutChange && (webPartZone == null || (webPartZone.AllowCustomization && this.WebPartManager.CustomizationMode) || (webPartZone.AllowPersonalization && this.WebPartManager.PersonalizationMode));
		}

		// Token: 0x0601D82B RID: 120875 RVA: 0x00A2962C File Offset: 0x00A2782C
		private static void MoveToFront(List<string> list, string item)
		{
			int num = list.IndexOf(item);
			if (num > 0)
			{
				list.RemoveAt(num);
				list.Insert(0, item);
			}
		}

		// Token: 0x0601D82C RID: 120876 RVA: 0x00A29654 File Offset: 0x00A27854
		private static void MoveToBack(List<string> list, params string[] items)
		{
			foreach (string text in items)
			{
				int num = list.IndexOf(text);
				if (num != -1 && num < list.Count - 1)
				{
					list.RemoveAt(num);
					list.Add(text);
				}
			}
		}

		// Token: 0x0601D82D RID: 120877 RVA: 0x00A2969A File Offset: 0x00A2789A
		private static string JoinIds(string sourceId, string itemId)
		{
			return SPHttpUtility.UrlKeyValueEncode(sourceId) + "=" + SPHttpUtility.UrlKeyValueEncode(itemId);
		}

		// Token: 0x0601D82E RID: 120878 RVA: 0x00A296B4 File Offset: 0x00A278B4
		private static bool SplitId(string compositeId, out string sourceId, out string itemId)
		{
			int num = compositeId.IndexOf('=');
			if (num == -1)
			{
				string text;
				itemId = (text = null);
				sourceId = text;
			}
			else
			{
				sourceId = SPHttpUtility.UrlKeyValueDecode(compositeId.Substring(0, num));
				itemId = SPHttpUtility.UrlKeyValueDecode(compositeId.Substring(num + 1));
			}
			return sourceId != null;
		}

		// Token: 0x0601D82F RID: 120879 RVA: 0x00A29700 File Offset: 0x00A27900
		private static void RenderCategory(StringBuilder scriptBuilder, string category, string icon, IEnumerable<WebPartGalleryItem> items, StringBuilder hasher, List<string> RibbonCmdToItemId)
		{
			scriptBuilder.Append("  new _WPAdder_category('");
			scriptBuilder.Append(WebPartAdder.EcmaScriptAndHtmlEncode(category));
			scriptBuilder.Append("', '");
			scriptBuilder.Append(WebPartAdder.EcmaScriptEncode(icon));
			scriptBuilder.Append("', new Array(\n");
			int num = 0;
			bool flag = false;
			foreach (WebPartGalleryItem webPartGalleryItem in items)
			{
				if (flag)
				{
					scriptBuilder.Append(",\n");
				}
				else
				{
					flag = true;
				}
				scriptBuilder.Append("    new _WPAdder_item('");
				string text = WebPartAdder.EcmaScriptEncode(WebPartAdder.JoinIds(webPartGalleryItem.Source.Id, webPartGalleryItem.Id));
				scriptBuilder.Append(text);
				scriptBuilder.Append("', '");
				scriptBuilder.Append(WebPartAdder.EcmaScriptAndHtmlEncode(WebPartAdder.GetTitle(webPartGalleryItem)));
				scriptBuilder.Append("', '");
				scriptBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(WebPartAdder.GetDescription(webPartGalleryItem), false)));
				scriptBuilder.Append("', '");
				scriptBuilder.Append(WebPartAdder.EcmaScriptEncode(WebPartAdder.GetIconUrl(webPartGalleryItem)));
				if (!string.IsNullOrEmpty(webPartGalleryItem.RibbonCommand))
				{
					RibbonCmdToItemId.Add(webPartGalleryItem.RibbonCommand);
					RibbonCmdToItemId.Add(text);
				}
				if (string.IsNullOrEmpty(webPartGalleryItem.OnClientAdd))
				{
					scriptBuilder.Append("', null");
				}
				else
				{
					scriptBuilder.Append("', '");
					scriptBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(webPartGalleryItem.OnClientAdd));
					scriptBuilder.Append("'");
				}
				scriptBuilder.Append(", '");
				scriptBuilder.Append(webPartGalleryItem.V3PickerKey);
				if (string.IsNullOrEmpty(webPartGalleryItem.ListTemplate))
				{
					scriptBuilder.Append("', null");
				}
				else
				{
					scriptBuilder.Append("', '");
					scriptBuilder.Append(webPartGalleryItem.ListTemplate);
					scriptBuilder.Append("'");
				}
				scriptBuilder.Append(")");
				hasher.Append(WebPartAdder.GetTitle(webPartGalleryItem));
				num++;
			}
			scriptBuilder.Append("))");
			hasher.Append(num.ToString(CultureInfo.InvariantCulture));
		}

		// Token: 0x0601D830 RID: 120880 RVA: 0x00A2993C File Offset: 0x00A27B3C
		private static string[] SplitEventArguments(string eventArgument)
		{
			string[] array = eventArgument.Split(new char[] { '&' });
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = SPHttpUtility.UrlKeyValueDecode(array[i]);
			}
			return array;
		}

		// Token: 0x0601D831 RID: 120881 RVA: 0x00A29977 File Offset: 0x00A27B77
		private static string Text(string stringId)
		{
			return WebPartAdder.Text(true, stringId);
		}

		// Token: 0x0601D832 RID: 120882 RVA: 0x00A29980 File Offset: 0x00A27B80
		private static string Text(bool htmlEscape, string stringId)
		{
			return WebPartAdder.Text(htmlEscape, false, stringId);
		}

		// Token: 0x0601D833 RID: 120883 RVA: 0x00A2998C File Offset: 0x00A27B8C
		private static string Text(bool htmlEscape, bool versioned, string stringId)
		{
			string text;
			if (versioned)
			{
				text = WebPartPageResource.GetVersionedString15(stringId, null);
			}
			else
			{
				text = WebPartPageResource.GetString(stringId, null);
			}
			if (!htmlEscape)
			{
				return text;
			}
			return SPHttpUtility.HtmlEncode(text);
		}

		// Token: 0x0601D834 RID: 120884 RVA: 0x00A299BC File Offset: 0x00A27BBC
		private static string Text(bool htmlEscape, bool version, string formatStringId, params object[] args)
		{
			string text = WebPartAdder.Text(false, version, formatStringId);
			if (text == null)
			{
				return null;
			}
			string text2 = string.Format(CultureInfo.CurrentCulture, text, args);
			if (!htmlEscape)
			{
				return text2;
			}
			return SPHttpUtility.HtmlEncode(text2);
		}

		// Token: 0x04018B43 RID: 101187
		private const string DefaultAppIcon = "SPStoreFrontAppDefault.16x16x32.png";

		// Token: 0x04018B44 RID: 101188
		private const string DefaultItemIcon = "webpart.gif";

		// Token: 0x04018B45 RID: 101189
		private const string DefaultCategoryIcon = "ofolder.gif";

		// Token: 0x04018B46 RID: 101190
		private const string RecommendedItemsIcon = "starfolder.gif";

		// Token: 0x04018B47 RID: 101191
		private const string ListsAndLibrariesIcon = "llfolder.gif";

		// Token: 0x04018B48 RID: 101192
		private const string LoadingProgressImage = "crperspc.gif";

		// Token: 0x04018B49 RID: 101193
		private static readonly Guid WebPartGalleryAccessibilityKillSwitch = new Guid("{84AD2230-87CF-4078-BBDB-0C30774557E7}");

		// Token: 0x04018B4A RID: 101194
		private static readonly Guid SupportPreconfiguredEntriesKillSwitch = new Guid("{E5865BBA-D29D-42B1-8F49-C93AA1147D39}");

		// Token: 0x04018B4B RID: 101195
		private bool m_containsWebPartsInRichContent;

		// Token: 0x04018B4C RID: 101196
		private bool m_containsWebPartsInRichContentSet;

		// Token: 0x04018B4D RID: 101197
		private List<string> RibbonCmdToItemId = new List<string>();

		// Token: 0x04018B4E RID: 101198
		private readonly WebPartAdder.SelectorCollection included = new WebPartAdder.SelectorCollection();

		// Token: 0x04018B4F RID: 101199
		private readonly WebPartAdder.SelectorCollection recommended = new WebPartAdder.SelectorCollection();

		// Token: 0x04018B50 RID: 101200
		private List<WebPartGallerySource> sources;

		// Token: 0x04018B51 RID: 101201
		private List<WebPartGalleryItem> items;

		// Token: 0x04018B52 RID: 101202
		private string callbackArgument;

		// Token: 0x04018B53 RID: 101203
		private string errorMessage;

		// Token: 0x04018B54 RID: 101204
		private bool showClosedParts = true;

		// Token: 0x04018B55 RID: 101205
		private bool showListsAndLibraries = true;

		// Token: 0x04018B56 RID: 101206
		private bool showGalleryParts = true;

		// Token: 0x04018B57 RID: 101207
		private bool showServerParts = true;

		// Token: 0x04018B58 RID: 101208
		private bool recommendSiteTemplate = true;

		// Token: 0x04018B59 RID: 101209
		private bool allowImport = true;

		// Token: 0x04018B5A RID: 101210
		private bool readUploadedFiles;

		// Token: 0x04018B5B RID: 101211
		private bool fileWasUploaded;

		// Token: 0x04018B5C RID: 101212
		private static readonly Regex invalidSelectorChars = new Regex("[,!:\\s]+", RegexOptions.Compiled | RegexOptions.Singleline);

		// Token: 0x02002F92 RID: 12178
		public struct Selector
		{
			// Token: 0x0601D838 RID: 120888 RVA: 0x00A29A80 File Offset: 0x00A27C80
			[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
			public Selector(bool negated, string major, string minor)
			{
				if (string.IsNullOrEmpty(major) || WebPartAdder.invalidSelectorChars.IsMatch(major) || (!string.IsNullOrEmpty(minor) && WebPartAdder.invalidSelectorChars.IsMatch(minor)))
				{
					throw new ArgumentException(WebPartAdder.Text(false, false, "WebPartAdder_InvalidSelector", new object[] { (negated ? "!" : null) + "NULL:" + minor }));
				}
				this.major = major;
				this.minor = (string.IsNullOrEmpty(minor) ? null : minor);
				this.negated = negated;
			}

			// Token: 0x170097DF RID: 38879
			// (get) Token: 0x0601D839 RID: 120889 RVA: 0x00A29B0A File Offset: 0x00A27D0A
			public bool Negated
			{
				get
				{
					return this.negated;
				}
			}

			// Token: 0x170097E0 RID: 38880
			// (get) Token: 0x0601D83A RID: 120890 RVA: 0x00A29B12 File Offset: 0x00A27D12
			public string Major
			{
				get
				{
					return this.major;
				}
			}

			// Token: 0x170097E1 RID: 38881
			// (get) Token: 0x0601D83B RID: 120891 RVA: 0x00A29B1A File Offset: 0x00A27D1A
			public string MajorPlusMinor
			{
				get
				{
					if (this.Minor != null)
					{
						return this.Major + ":" + this.Minor;
					}
					return this.Major;
				}
			}

			// Token: 0x170097E2 RID: 38882
			// (get) Token: 0x0601D83C RID: 120892 RVA: 0x00A29B41 File Offset: 0x00A27D41
			public string Minor
			{
				get
				{
					return this.minor;
				}
			}

			// Token: 0x0601D83D RID: 120893 RVA: 0x00A29B49 File Offset: 0x00A27D49
			public override bool Equals(object obj)
			{
				return obj is WebPartAdder.Selector && this == (WebPartAdder.Selector)obj;
			}

			// Token: 0x0601D83E RID: 120894 RVA: 0x00A29B66 File Offset: 0x00A27D66
			public override int GetHashCode()
			{
				return this.ToString().GetHashCode();
			}

			// Token: 0x0601D83F RID: 120895 RVA: 0x00A29B79 File Offset: 0x00A27D79
			public bool PositivelyMatches(WebPartAdder.Selector other)
			{
				return !other.Negated && string.Equals(this.Major, other.Major, StringComparison.Ordinal) && (this.Minor == null || string.Equals(this.Minor, other.Minor, StringComparison.Ordinal));
			}

			// Token: 0x0601D840 RID: 120896 RVA: 0x00A29BB8 File Offset: 0x00A27DB8
			public bool NegativelyMatches(WebPartAdder.Selector other)
			{
				return this.Negated && this.PositivelyMatches(other);
			}

			// Token: 0x0601D841 RID: 120897 RVA: 0x00A29BCC File Offset: 0x00A27DCC
			public override string ToString()
			{
				string majorPlusMinor = this.MajorPlusMinor;
				if (!this.Negated)
				{
					return majorPlusMinor;
				}
				return "!" + majorPlusMinor;
			}

			// Token: 0x0601D842 RID: 120898 RVA: 0x00A29BF5 File Offset: 0x00A27DF5
			public static bool operator ==(WebPartAdder.Selector a, WebPartAdder.Selector b)
			{
				return a.Negated == b.Negated && string.Equals(a.Major, b.Major, StringComparison.Ordinal) && string.Equals(a.Minor, b.Minor, StringComparison.Ordinal);
			}

			// Token: 0x0601D843 RID: 120899 RVA: 0x00A29C33 File Offset: 0x00A27E33
			public static bool operator !=(WebPartAdder.Selector a, WebPartAdder.Selector b)
			{
				return !(a == b);
			}

			// Token: 0x0601D844 RID: 120900 RVA: 0x00A29C40 File Offset: 0x00A27E40
			public static WebPartAdder.Selector Parse(string selectorString)
			{
				if (selectorString == null)
				{
					throw new ArgumentNullException("selectorString");
				}
				WebPartAdder.Selector selector;
				if (!WebPartAdder.Selector.TryParse(selectorString, out selector))
				{
					throw new FormatException();
				}
				return selector;
			}

			// Token: 0x0601D845 RID: 120901 RVA: 0x00A29C6C File Offset: 0x00A27E6C
			public static bool TryParse(string selectorString, out WebPartAdder.Selector selector)
			{
				Match match = WebPartAdder.Selector.selectorRe.Match(selectorString);
				if (match.Success)
				{
					selector = new WebPartAdder.Selector(match.Groups["not"].Success, match.Groups["major"].Value, match.Groups["minor"].Value);
					return true;
				}
				selector = default(WebPartAdder.Selector);
				return false;
			}

			// Token: 0x04018B5E RID: 101214
			private readonly string major;

			// Token: 0x04018B5F RID: 101215
			private readonly string minor;

			// Token: 0x04018B60 RID: 101216
			private readonly bool negated;

			// Token: 0x04018B61 RID: 101217
			private static readonly Regex selectorRe = new Regex("^\\s*(?<not>!)?\\s*(?<major>[^,!:\\s]+)\\s*(?::\\s*(?<minor>[^,!:\\s]+)\\s*)?$", RegexOptions.Compiled | RegexOptions.Singleline);
		}

		// Token: 0x02002F93 RID: 12179
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		public sealed class SelectorCollection : Collection<WebPartAdder.Selector>
		{
			// Token: 0x0601D847 RID: 120903 RVA: 0x00A29CF4 File Offset: 0x00A27EF4
			public void Add(string selectorString)
			{
				base.Add(WebPartAdder.SelectorCollection.ParseItem(selectorString));
			}

			// Token: 0x0601D848 RID: 120904 RVA: 0x00A29D02 File Offset: 0x00A27F02
			public bool Remove(string selectorString)
			{
				return base.Remove(WebPartAdder.SelectorCollection.ParseItem(selectorString));
			}

			// Token: 0x0601D849 RID: 120905 RVA: 0x00A29D10 File Offset: 0x00A27F10
			public WebPartAdder.Selector[] ToArray()
			{
				WebPartAdder.Selector[] array = new WebPartAdder.Selector[base.Count];
				base.CopyTo(array, 0);
				return array;
			}

			// Token: 0x0601D84A RID: 120906 RVA: 0x00A29D32 File Offset: 0x00A27F32
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			protected override void InsertItem(int index, WebPartAdder.Selector item)
			{
				WebPartAdder.SelectorCollection.ValidateItem(item);
				base.InsertItem(index, item);
			}

			// Token: 0x0601D84B RID: 120907 RVA: 0x00A29D42 File Offset: 0x00A27F42
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			protected override void SetItem(int index, WebPartAdder.Selector item)
			{
				WebPartAdder.SelectorCollection.ValidateItem(item);
				base.SetItem(index, item);
			}

			// Token: 0x0601D84C RID: 120908 RVA: 0x00A29D54 File Offset: 0x00A27F54
			private static WebPartAdder.Selector ParseItem(string selectorString)
			{
				WebPartAdder.Selector selector;
				if (!WebPartAdder.Selector.TryParse(selectorString, out selector))
				{
					throw new FormatException(WebPartAdder.Text(false, false, "WebPartAdder_InvalidSelector", new object[] { selectorString }));
				}
				return selector;
			}

			// Token: 0x0601D84D RID: 120909 RVA: 0x00A29D8C File Offset: 0x00A27F8C
			private static void ValidateItem(WebPartAdder.Selector item)
			{
				if (item.Major == null)
				{
					throw new ArgumentException(WebPartAdder.Text(false, false, "WebPartAdder_InvalidSelector", new object[] { "" }));
				}
			}
		}

		// Token: 0x02002F94 RID: 12180
		private sealed class SelectorCollectionTypeConverter : TypeConverter
		{
			// Token: 0x0601D84F RID: 120911 RVA: 0x00A29DCC File Offset: 0x00A27FCC
			public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
			{
				return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
			}

			// Token: 0x0601D850 RID: 120912 RVA: 0x00A29DEC File Offset: 0x00A27FEC
			public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
			{
				string text = value as string;
				if (text != null)
				{
					WebPartAdder.SelectorCollection selectorCollection = new WebPartAdder.SelectorCollection();
					foreach (string text2 in text.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
					{
						selectorCollection.Add(WebPartAdder.Selector.Parse(text2));
					}
					return selectorCollection;
				}
				return base.ConvertFrom(context, culture, value);
			}

			// Token: 0x0601D851 RID: 120913 RVA: 0x00A29E4F File Offset: 0x00A2804F
			public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
			{
				return destinationType == typeof(string) || base.CanConvertTo(context, destinationType);
			}

			// Token: 0x0601D852 RID: 120914 RVA: 0x00A29E70 File Offset: 0x00A28070
			public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
			{
				WebPartAdder.SelectorCollection selectorCollection = value as WebPartAdder.SelectorCollection;
				if (selectorCollection != null && destinationType == typeof(string))
				{
					StringBuilder stringBuilder = new StringBuilder();
					bool flag = false;
					foreach (WebPartAdder.Selector selector in selectorCollection)
					{
						if (flag)
						{
							stringBuilder.Append(',');
						}
						else
						{
							flag = true;
						}
						stringBuilder.Append(selector.ToString());
					}
					return stringBuilder.ToString();
				}
				return base.ConvertTo(context, culture, value, destinationType);
			}
		}

		// Token: 0x02002F95 RID: 12181
		private sealed class ItemComparer : IComparer<WebPartGalleryItem>
		{
			// Token: 0x0601D854 RID: 120916 RVA: 0x00A29F1C File Offset: 0x00A2811C
			private ItemComparer()
			{
			}

			// Token: 0x0601D855 RID: 120917 RVA: 0x00A29F24 File Offset: 0x00A28124
			public int Compare(WebPartGalleryItem a, WebPartGalleryItem b)
			{
				return string.Compare(a.Title, b.Title, StringComparison.CurrentCultureIgnoreCase);
			}

			// Token: 0x04018B62 RID: 101218
			public static readonly IComparer<WebPartGalleryItem> SortByTitle = new WebPartAdder.ItemComparer();
		}

		// Token: 0x02002F96 RID: 12182
		private sealed class ClosedWebPartProvider : WebPartGallerySourceBase
		{
			// Token: 0x0601D857 RID: 120919 RVA: 0x00A29F44 File Offset: 0x00A28144
			public ClosedWebPartProvider(Page page, SPWebPartManager manager)
				: base(page)
			{
				if (manager == null)
				{
					throw new ArgumentNullException("manager");
				}
				this.manager = manager;
			}

			// Token: 0x170097E3 RID: 38883
			// (get) Token: 0x0601D858 RID: 120920 RVA: 0x00A29F62 File Offset: 0x00A28162
			public override bool InvalidateAfterAdd
			{
				get
				{
					return true;
				}
			}

			// Token: 0x0601D859 RID: 120921 RVA: 0x00A29F68 File Offset: 0x00A28168
			protected override void AddItemToPage(WebPartZoneBase zone, int zoneIndex, WebPart webPart)
			{
				SPLayoutProperties splayoutProperties = new SPLayoutProperties(this.manager, webPart);
				if (this.manager.GetEffectiveAllowZoneChange(webPart))
				{
					splayoutProperties.SetZoneID(zone.ID, true);
				}
				splayoutProperties.ZoneIndex = this.manager.MakeSpaceForWebPart(webPart, zoneIndex, zone.ID, false);
				splayoutProperties.SetIsClosed(false, true);
				this.manager.WPSaveIsIncludedToStore(splayoutProperties);
				this.manager.OpenClosedPart(webPart, zone, zoneIndex);
				this.manager.RemoveFromClosedWebParts(webPart);
			}

			// Token: 0x0601D85A RID: 120922 RVA: 0x00A29FE8 File Offset: 0x00A281E8
			protected override WebPartGalleryItemBase[] GetItemsCore()
			{
				List<WebPartGalleryItemBase> list = new List<WebPartGalleryItemBase>();
				foreach (object obj in this.manager.ClosedWebParts)
				{
					WebPart webPart = (WebPart)obj;
					list.Add(new WebPartAdder.ClosedWebPartProvider.ClosedWebPartItem(this, base.Page, webPart));
				}
				return list.ToArray();
			}

			// Token: 0x04018B63 RID: 101219
			private readonly SPWebPartManager manager;

			// Token: 0x02002F97 RID: 12183
			private sealed class ClosedWebPartItem : WebPartGalleryItemBase
			{
				// Token: 0x0601D85B RID: 120923 RVA: 0x00A2A060 File Offset: 0x00A28260
				public ClosedWebPartItem(WebPartGallerySource source, Page page, WebPart part)
					: base(source, page)
				{
					if (part == null)
					{
						throw new ArgumentNullException("part");
					}
					this.part = part;
				}

				// Token: 0x170097E4 RID: 38884
				// (get) Token: 0x0601D85C RID: 120924 RVA: 0x00A2A07F File Offset: 0x00A2827F
				public override string Category
				{
					get
					{
						return WebPartAdder.Text(false, true, "WebPartAdder_ClosedWebParts");
					}
				}

				// Token: 0x170097E5 RID: 38885
				// (get) Token: 0x0601D85D RID: 120925 RVA: 0x00A2A090 File Offset: 0x00A28290
				public override string Description
				{
					get
					{
						string description = this.part.Description;
						if (!string.IsNullOrEmpty(description))
						{
							return description;
						}
						return WebPartAdder.Text(false, true, "WebPartAdder_ClosedDescription");
					}
				}

				// Token: 0x170097E6 RID: 38886
				// (get) Token: 0x0601D85E RID: 120926 RVA: 0x00A2A0BF File Offset: 0x00A282BF
				public override string IconUrl
				{
					get
					{
						return this.part.CatalogIconImageUrl;
					}
				}

				// Token: 0x170097E7 RID: 38887
				// (get) Token: 0x0601D85F RID: 120927 RVA: 0x00A2A0CC File Offset: 0x00A282CC
				public override string Id
				{
					get
					{
						return this.part.ID;
					}
				}

				// Token: 0x170097E8 RID: 38888
				// (get) Token: 0x0601D860 RID: 120928 RVA: 0x00A2A0D9 File Offset: 0x00A282D9
				public override bool IsRecommended
				{
					get
					{
						return false;
					}
				}

				// Token: 0x170097E9 RID: 38889
				// (get) Token: 0x0601D861 RID: 120929 RVA: 0x00A2A0DC File Offset: 0x00A282DC
				public override bool IsSafeAgainstScript
				{
					get
					{
						return true;
					}
				}

				// Token: 0x170097EA RID: 38890
				// (get) Token: 0x0601D862 RID: 120930 RVA: 0x00A2A0DF File Offset: 0x00A282DF
				public override string Title
				{
					get
					{
						return this.part.Title;
					}
				}

				// Token: 0x0601D863 RID: 120931 RVA: 0x00A2A0EC File Offset: 0x00A282EC
				public override WebPart Instantiate()
				{
					return this.part;
				}

				// Token: 0x04018B64 RID: 101220
				private readonly WebPart part;
			}
		}

		// Token: 0x02002F98 RID: 12184
		private sealed class ListsAndLibrariesProvider : WebPartGallerySourceBase
		{
			// Token: 0x0601D864 RID: 120932 RVA: 0x00A2A0F4 File Offset: 0x00A282F4
			public ListsAndLibrariesProvider(Page page)
				: base(page)
			{
			}

			// Token: 0x170097EB RID: 38891
			// (get) Token: 0x0601D865 RID: 120933 RVA: 0x00A2A100 File Offset: 0x00A28300
			public override string Id
			{
				get
				{
					return SPContext.Current.Web.ID.ToString();
				}
			}

			// Token: 0x0601D866 RID: 120934 RVA: 0x00A2A12C File Offset: 0x00A2832C
			protected override WebPartGalleryItemBase[] GetItemsCore()
			{
				List<WebPartGalleryItemBase> list = new List<WebPartGalleryItemBase>();
				foreach (object obj in SPContext.Current.Web.Lists)
				{
					SPList splist = (SPList)obj;
					if (WebPartAdder.ListsAndLibrariesProvider.ShouldShowList(splist))
					{
						list.Add(new WebPartAdder.ListsAndLibrariesProvider.ListsAndLibrariesItem(this, base.Page, splist));
					}
				}
				return list.ToArray();
			}

			// Token: 0x0601D867 RID: 120935 RVA: 0x00A2A1B0 File Offset: 0x00A283B0
			private static bool ShouldShowList(SPList list)
			{
				if (list.Hidden)
				{
					return false;
				}
				SPDocumentLibrary spdocumentLibrary = list as SPDocumentLibrary;
				return spdocumentLibrary == null || !spdocumentLibrary.IsCatalog;
			}

			// Token: 0x02002F99 RID: 12185
			private sealed class ListsAndLibrariesItem : WebPartGalleryItemBase
			{
				// Token: 0x0601D868 RID: 120936 RVA: 0x00A2A1DC File Offset: 0x00A283DC
				public ListsAndLibrariesItem(WebPartGallerySource source, Page page, SPList list)
					: base(source, page)
				{
					this.list = list;
					this.description = list.Description;
				}

				// Token: 0x170097EC RID: 38892
				// (get) Token: 0x0601D869 RID: 120937 RVA: 0x00A2A1F9 File Offset: 0x00A283F9
				public override string Category
				{
					get
					{
						return WebPartAdder.Text(false, true, "WebPartAdder_ListsAndLibraries");
					}
				}

				// Token: 0x170097ED RID: 38893
				// (get) Token: 0x0601D86A RID: 120938 RVA: 0x00A2A207 File Offset: 0x00A28407
				public override string Description
				{
					get
					{
						return this.description;
					}
				}

				// Token: 0x170097EE RID: 38894
				// (get) Token: 0x0601D86B RID: 120939 RVA: 0x00A2A20F File Offset: 0x00A2840F
				public override string IconUrl
				{
					get
					{
						return this.list.ImageUrl;
					}
				}

				// Token: 0x170097EF RID: 38895
				// (get) Token: 0x0601D86C RID: 120940 RVA: 0x00A2A21C File Offset: 0x00A2841C
				public override string Id
				{
					get
					{
						return this.list.ID.ToString();
					}
				}

				// Token: 0x170097F0 RID: 38896
				// (get) Token: 0x0601D86D RID: 120941 RVA: 0x00A2A242 File Offset: 0x00A28442
				public override bool IsRecommended
				{
					get
					{
						return false;
					}
				}

				// Token: 0x170097F1 RID: 38897
				// (get) Token: 0x0601D86E RID: 120942 RVA: 0x00A2A245 File Offset: 0x00A28445
				public override bool IsSafeAgainstScript
				{
					get
					{
						return true;
					}
				}

				// Token: 0x170097F2 RID: 38898
				// (get) Token: 0x0601D86F RID: 120943 RVA: 0x00A2A248 File Offset: 0x00A28448
				public override string V3PickerKey
				{
					get
					{
						return this.list.ListViewWebPartKey;
					}
				}

				// Token: 0x170097F3 RID: 38899
				// (get) Token: 0x0601D870 RID: 120944 RVA: 0x00A2A255 File Offset: 0x00A28455
				internal override string ListTemplate
				{
					get
					{
						return this.list.BaseTemplate.ToString();
					}
				}

				// Token: 0x170097F4 RID: 38900
				// (get) Token: 0x0601D871 RID: 120945 RVA: 0x00A2A26C File Offset: 0x00A2846C
				public override string Title
				{
					get
					{
						return this.list.Title;
					}
				}

				// Token: 0x0601D872 RID: 120946 RVA: 0x00A2A279 File Offset: 0x00A28479
				public override WebPart Instantiate()
				{
					return SearchSTS.CreateWebPartFromList(this.list, this.list.ParentWeb);
				}

				// Token: 0x04018B65 RID: 101221
				private readonly SPList list;

				// Token: 0x04018B66 RID: 101222
				private readonly string description;
			}
		}

		// Token: 0x02002F9A RID: 12186
		private sealed class ServerWebPartProvider : WebPartGallerySourceBase
		{
			// Token: 0x0601D873 RID: 120947 RVA: 0x00A2A291 File Offset: 0x00A28491
			public ServerWebPartProvider(Page page)
				: base(page)
			{
			}

			// Token: 0x0601D874 RID: 120948 RVA: 0x00A2A318 File Offset: 0x00A28518
			protected override WebPartGalleryItemBase[] GetItemsCore()
			{
				List<WebPartGalleryItemBase> items = new List<WebPartGalleryItemBase>();
				SPWeb web = SPContext.Current.Web;
				string wpFolder = Path.Combine(SPAssemblyLoader.FindWebApplicationPath(web.Site), "wpcatalog");
				FileIOPermission fileIOPermission = new FileIOPermission(PermissionState.None);
				fileIOPermission.AllLocalFiles = FileIOPermissionAccess.Read;
				try
				{
					fileIOPermission.Assert();
					try
					{
						if (Directory.Exists(wpFolder))
						{
							Microsoft.SharePoint.Utilities.SecurityContext.RunAsProcess(delegate
							{
								foreach (string text in WebPartAdder.ServerWebPartProvider.GetFiles(wpFolder, web.LanguageCulture))
								{
									WebPartGalleryItemBase webPartGalleryItemBase = this.CreateItem(text);
									if (webPartGalleryItemBase != null)
									{
										items.Add(webPartGalleryItemBase);
									}
								}
							});
						}
					}
					finally
					{
						CodeAccessPermission.RevertAssert();
					}
				}
				catch (SecurityException)
				{
				}
				return items.ToArray();
			}

			// Token: 0x0601D875 RID: 120949 RVA: 0x00A2A3DC File Offset: 0x00A285DC
			private WebPartGalleryItemBase CreateItem(string file)
			{
				WebPartGalleryItemBase webPartGalleryItemBase;
				try
				{
					XmlDocument xmlDocument = new XmlDocument();
					using (XmlTextReader xmlTextReader = new XmlTextReader(file))
					{
						xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
						xmlDocument.Load(xmlTextReader);
					}
					webPartGalleryItemBase = new WebPartAdder.ServerWebPartProvider.ServerWebPartItem(this, base.Page, xmlDocument, file);
				}
				catch (FileNotFoundException)
				{
					webPartGalleryItemBase = null;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1953198439U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "{0}", new object[] { WebPartAdder.Text(false, false, "WebPartAdder_InvalidWebPartData", new object[] { file, ex }) });
					webPartGalleryItemBase = null;
				}
				return webPartGalleryItemBase;
			}

			// Token: 0x0601D876 RID: 120950 RVA: 0x00A2A498 File Offset: 0x00A28698
			private static IEnumerable<string> GetFiles(string wpFolder, CultureInfo culture)
			{
				List<string> list = new List<string>();
				list.AddRange(Directory.GetFiles(wpFolder, "*.dwp"));
				list.AddRange(Directory.GetFiles(wpFolder, "*.webpart"));
				if (culture != null && !culture.Equals(CultureInfo.InvariantCulture))
				{
					foreach (string text in Directory.GetDirectories(wpFolder))
					{
						CultureInfo cultureInfo;
						try
						{
							cultureInfo = CultureInfo.GetCultureInfo(new DirectoryInfo(text).Name);
						}
						catch (ArgumentException)
						{
							ULS.SendTraceTag(1953198440U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "{0}", new object[] { WebPartAdder.Text(false, false, "WebPartAdder_InvalidDirectoryCulture", new object[] { text }) });
							cultureInfo = null;
						}
						if (cultureInfo != null && WebPartAdder.ServerWebPartProvider.IsCultureMatch(cultureInfo, culture))
						{
							list.AddRange(Directory.GetFiles(text, "*.dwp"));
							list.AddRange(Directory.GetFiles(text, "*.webpart"));
						}
					}
				}
				return list;
			}

			// Token: 0x0601D877 RID: 120951 RVA: 0x00A2A5A0 File Offset: 0x00A287A0
			private static bool IsCultureMatch(CultureInfo a, CultureInfo b)
			{
				while (!a.Equals(b))
				{
					b = b.Parent;
					if (b.Equals(CultureInfo.InvariantCulture))
					{
						return false;
					}
				}
				return true;
			}

			// Token: 0x02002F9C RID: 12188
			private sealed class ServerWebPartItem : WebPartGalleryXmlItemBase
			{
				// Token: 0x0601D87F RID: 120959 RVA: 0x00A2A7E2 File Offset: 0x00A289E2
				public ServerWebPartItem(WebPartGallerySource source, Page page, XmlDocument doc, string path)
					: base(source, page, doc)
				{
					this.path = path;
				}

				// Token: 0x170097F9 RID: 38905
				// (get) Token: 0x0601D880 RID: 120960 RVA: 0x00A2A7F5 File Offset: 0x00A289F5
				public override string Category
				{
					get
					{
						return WebPartAdder.Text(false, "WebPartAdder_UncategorizedItems");
					}
				}

				// Token: 0x170097FA RID: 38906
				// (get) Token: 0x0601D881 RID: 120961 RVA: 0x00A2A802 File Offset: 0x00A28A02
				public override string Id
				{
					get
					{
						return this.path.ToLowerInvariant();
					}
				}

				// Token: 0x170097FB RID: 38907
				// (get) Token: 0x0601D882 RID: 120962 RVA: 0x00A2A80F File Offset: 0x00A28A0F
				public override string V3PickerKey
				{
					get
					{
						return "virtualserverwp:" + this.path.Replace('\\', '/') + ";" + SPHttpUtility.UrlKeyValueEncode(this.Title);
					}
				}

				// Token: 0x04018B6B RID: 101227
				private readonly string path;
			}
		}

		// Token: 0x02002F9D RID: 12189
		private sealed class SiteWebPartGalleryProvider : WebPartGallerySourceBase
		{
			// Token: 0x0601D883 RID: 120963 RVA: 0x00A2A83A File Offset: 0x00A28A3A
			public SiteWebPartGalleryProvider(Page page, WebPartAdder.Selector[] included, WebPartAdder.Selector[] recommended)
				: base(page)
			{
				this.included = ((included == null || included.Length == 0) ? null : included);
				this.recommended = ((recommended == null || recommended.Length == 0) ? null : recommended);
			}

			// Token: 0x170097FC RID: 38908
			// (get) Token: 0x0601D884 RID: 120964 RVA: 0x00A2A868 File Offset: 0x00A28A68
			public override string Id
			{
				get
				{
					if (this.Catalog != null)
					{
						return this.Catalog.ID.ToString();
					}
					return base.Id;
				}
			}

			// Token: 0x0601D885 RID: 120965 RVA: 0x00A2A8A0 File Offset: 0x00A28AA0
			protected override WebPartGalleryItemBase[] GetItemsCore()
			{
				List<WebPartGalleryItemBase> list = new List<WebPartGalleryItemBase>();
				using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
				{
					SPWebApplication spwebApplication = null;
					SPSite spsite = null;
					if (SPContext.Current != null && SPContext.Current.Site != null)
					{
						spsite = SPContext.Current.Site;
						spwebApplication = SPContext.Current.Site.WebApplication;
					}
					try
					{
						if (this.Catalog != null)
						{
							SPQuery spquery = new SPQuery();
							spquery.ViewFields = "<FieldRef Name=\"Title\"></FieldRef><FieldRef Name=\"WebPartDescription\"></FieldRef><FieldRef Name=\"WebPartPartImageLarge\"></FieldRef><FieldRef Name=\"WebPartAssembly\"></FieldRef><FieldRef Name=\"WebPartTypeName\"></FieldRef><FieldRef Name=\"QuickAddGroups\"></FieldRef><FieldRef Name=\"EncodedAbsUrl\"></FieldRef><FieldRef Name=\"Group\"></FieldRef>";
							foreach (object obj in this.Catalog.GetItems(spquery))
							{
								SPListItem splistItem = (SPListItem)obj;
								WebPartAdder.Selector[] itemSelectors = WebPartAdder.SiteWebPartGalleryProvider.GetItemSelectors(splistItem);
								if (this.ShouldShowItem(itemSelectors))
								{
									string text = splistItem.Properties["WebPartTypeName"] as string;
									if (spsite == null || spwebApplication == null || spsite.CompatibilityLevel < 15 || string.IsNullOrEmpty(text) || spwebApplication.IsUserLicensedForEntity(text))
									{
										WebPartGalleryItemBase webPartGalleryItemBase = this.CreateItem(splistItem, itemSelectors);
										if (webPartGalleryItemBase != null && webPartGalleryItemBase.IsSafeToAdd())
										{
											list.Add(webPartGalleryItemBase);
										}
										else if (webPartGalleryItemBase != null)
										{
											ULS.SendTraceTag(6374148U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Filter out Webpart name:{0} Id:{1} to not show in Webpart ribbon.", new object[] { webPartGalleryItemBase.Title, webPartGalleryItemBase.Id });
										}
										else
										{
											ULS.SendTraceTag(6374149U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, "Error: Fail to create WebPartGalleryItem for webpart: {0}.", new object[] { text });
										}
									}
								}
							}
						}
					}
					catch (UnauthorizedAccessException)
					{
					}
				}
				return list.ToArray();
			}

			// Token: 0x170097FD RID: 38909
			// (get) Token: 0x0601D886 RID: 120966 RVA: 0x00A2AA98 File Offset: 0x00A28C98
			private SPDocumentLibrary Catalog
			{
				get
				{
					if (!this.catalogRetrieved)
					{
						this.catalogRetrieved = true;
						using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
						{
							try
							{
								this.catalog = (SPDocumentLibrary)SPContext.Current.Site.GetCatalog(SPListTemplateType.WebPartCatalog);
							}
							catch (UnauthorizedAccessException)
							{
							}
						}
					}
					return this.catalog;
				}
			}

			// Token: 0x0601D887 RID: 120967 RVA: 0x00A2AB0C File Offset: 0x00A28D0C
			private WebPartGalleryItemBase CreateItem(SPListItem listItem, WebPartAdder.Selector[] selectors)
			{
				bool flag = false;
				if (this.recommended != null && selectors.Length != 0)
				{
					foreach (WebPartAdder.Selector selector in this.recommended)
					{
						foreach (WebPartAdder.Selector selector2 in selectors)
						{
							if (selector.PositivelyMatches(selector2))
							{
								flag = true;
								goto IL_006C;
							}
						}
					}
				}
				WebPartGalleryItemBase webPartGalleryItemBase;
				try
				{
					IL_006C:
					webPartGalleryItemBase = new WebPartAdder.SiteWebPartGalleryProvider.SiteWebPartGalleryItem(this, base.Page, listItem, flag);
				}
				catch
				{
					webPartGalleryItemBase = null;
				}
				return webPartGalleryItemBase;
			}

			// Token: 0x0601D888 RID: 120968 RVA: 0x00A2ABAC File Offset: 0x00A28DAC
			private bool ShouldShowItem(WebPartAdder.Selector[] selectors)
			{
				if (this.included != null)
				{
					bool flag = false;
					bool flag2 = false;
					foreach (WebPartAdder.Selector selector in this.included)
					{
						if (!selector.Negated)
						{
							flag = true;
						}
						foreach (WebPartAdder.Selector selector2 in selectors)
						{
							if (selector.PositivelyMatches(selector2))
							{
								if (selector.Negated)
								{
									return false;
								}
								flag2 = true;
							}
							else if (selector2.NegativelyMatches(selector))
							{
								return false;
							}
						}
					}
					if (flag && !flag2)
					{
						return false;
					}
				}
				return true;
			}

			// Token: 0x0601D889 RID: 120969 RVA: 0x00A2AC5C File Offset: 0x00A28E5C
			private static WebPartAdder.Selector[] GetItemSelectors(SPListItem item)
			{
				string text = item.GetValue("QuickAddGroups") as string;
				if (!string.IsNullOrEmpty(text))
				{
					return WebPartAdder.SiteWebPartGalleryProvider.ParseSelectors(text.Split(new string[] { ";#" }, StringSplitOptions.RemoveEmptyEntries));
				}
				return new WebPartAdder.Selector[0];
			}

			// Token: 0x0601D88A RID: 120970 RVA: 0x00A2ACA8 File Offset: 0x00A28EA8
			private static WebPartAdder.Selector[] ParseSelectors(string[] selectorStrings)
			{
				List<WebPartAdder.Selector> list = new List<WebPartAdder.Selector>(selectorStrings.Length);
				foreach (string text in selectorStrings)
				{
					WebPartAdder.Selector selector;
					if (WebPartAdder.Selector.TryParse(text, out selector))
					{
						list.Add(selector);
					}
				}
				return list.ToArray();
			}

			// Token: 0x04018B6C RID: 101228
			private const string Fields = "<FieldRef Name=\"Title\"></FieldRef><FieldRef Name=\"WebPartDescription\"></FieldRef><FieldRef Name=\"WebPartPartImageLarge\"></FieldRef><FieldRef Name=\"WebPartAssembly\"></FieldRef><FieldRef Name=\"WebPartTypeName\"></FieldRef><FieldRef Name=\"QuickAddGroups\"></FieldRef><FieldRef Name=\"EncodedAbsUrl\"></FieldRef><FieldRef Name=\"Group\"></FieldRef>";

			// Token: 0x04018B6D RID: 101229
			private readonly WebPartAdder.Selector[] included;

			// Token: 0x04018B6E RID: 101230
			private readonly WebPartAdder.Selector[] recommended;

			// Token: 0x04018B6F RID: 101231
			private SPDocumentLibrary catalog;

			// Token: 0x04018B70 RID: 101232
			private bool catalogRetrieved;

			// Token: 0x02002F9E RID: 12190
			private sealed class SiteWebPartGalleryItem : WebPartGalleryItemBase
			{
				// Token: 0x0601D88B RID: 120971 RVA: 0x00A2ACF0 File Offset: 0x00A28EF0
				public SiteWebPartGalleryItem(WebPartGallerySource source, Page page, SPListItem item, bool isRecommended)
					: base(source, page)
				{
					this.category = SPUtility.GetLocalizedString(item.GetValue("Group") as string, null, (uint)CultureInfo.CurrentUICulture.LCID);
					this.description = SPUtility.GetLocalizedString(item.GetValue("WebPartDescription") as string, null, (uint)CultureInfo.CurrentUICulture.LCID);
					this.id = item.UniqueId.ToString();
					this.title = SPUtility.GetLocalizedString(item.GetValue("Title") as string, null, (uint)CultureInfo.CurrentUICulture.LCID);
					this.iconUrl = WebPartAdder.SiteWebPartGalleryProvider.SiteWebPartGalleryItem.GetIconUrl(item);
					this.dwpUrl = item.GetValue("EncodedAbsUrl") as string;
					this.recommended = isRecommended;
					this.assemblyFullName = item.GetValue("WebPartAssembly") as string;
					this.typeName = item.GetValue("WebPartTypeName") as string;
					if (string.IsNullOrEmpty(this.dwpUrl))
					{
						string text = WebPartAdder.Text(false, false, "WebPartAdder_InvalidDwpUrl", new object[] { this.title, "", "" });
						ULS.SendTraceTag(1953198441U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "{0}", new object[] { text });
						throw new ArgumentException(text, "item");
					}
					this.dwpUrl = SPHttpUtility.UrlKeyValueDecode(this.dwpUrl);
					Uri uri;
					if (string.IsNullOrEmpty(this.title) && Uri.TryCreate(this.dwpUrl, UriKind.RelativeOrAbsolute, out uri) && !string.IsNullOrEmpty(uri.AbsolutePath))
					{
						this.title = Path.GetFileName(uri.AbsolutePath);
					}
				}

				// Token: 0x170097FE RID: 38910
				// (get) Token: 0x0601D88C RID: 120972 RVA: 0x00A2AE9F File Offset: 0x00A2909F
				public override string Category
				{
					get
					{
						return this.category;
					}
				}

				// Token: 0x170097FF RID: 38911
				// (get) Token: 0x0601D88D RID: 120973 RVA: 0x00A2AEA7 File Offset: 0x00A290A7
				public override string Description
				{
					get
					{
						return this.description;
					}
				}

				// Token: 0x17009800 RID: 38912
				// (get) Token: 0x0601D88E RID: 120974 RVA: 0x00A2AEAF File Offset: 0x00A290AF
				public override string IconUrl
				{
					get
					{
						return this.iconUrl;
					}
				}

				// Token: 0x17009801 RID: 38913
				// (get) Token: 0x0601D88F RID: 120975 RVA: 0x00A2AEB7 File Offset: 0x00A290B7
				public override string Id
				{
					get
					{
						return this.id;
					}
				}

				// Token: 0x17009802 RID: 38914
				// (get) Token: 0x0601D890 RID: 120976 RVA: 0x00A2AEBF File Offset: 0x00A290BF
				public override bool IsRecommended
				{
					get
					{
						return this.recommended;
					}
				}

				// Token: 0x17009803 RID: 38915
				// (get) Token: 0x0601D891 RID: 120977 RVA: 0x00A2AEC7 File Offset: 0x00A290C7
				public override bool IsSafeAgainstScript
				{
					get
					{
						return true;
					}
				}

				// Token: 0x17009804 RID: 38916
				// (get) Token: 0x0601D892 RID: 120978 RVA: 0x00A2AECA File Offset: 0x00A290CA
				public override string V3PickerKey
				{
					get
					{
						return SPHttpUtility.UrlKeyValueEncode(this.dwpUrl) + ";" + SPHttpUtility.UrlKeyValueEncode(this.Title);
					}
				}

				// Token: 0x17009805 RID: 38917
				// (get) Token: 0x0601D893 RID: 120979 RVA: 0x00A2AEEC File Offset: 0x00A290EC
				public override string Title
				{
					get
					{
						return this.title;
					}
				}

				// Token: 0x17009806 RID: 38918
				// (get) Token: 0x0601D894 RID: 120980 RVA: 0x00A2AEF4 File Offset: 0x00A290F4
				public override string RibbonCommand
				{
					get
					{
						string text = this.dwpUrl.Substring(this.dwpUrl.LastIndexOf("/") + 1).ToLowerInvariant();
						string text2 = null;
						string text3;
						if ((text3 = text) != null)
						{
							if (!(text3 == "mscontenteditor.dwp"))
							{
								if (!(text3 == "msimage.dwp"))
								{
									if (text3 == "silverlight.webpart")
									{
										text2 = "insertSilverlightWebPart";
									}
								}
								else
								{
									text2 = "insertImageWebPart";
								}
							}
							else
							{
								text2 = "insertTextWebPart";
							}
						}
						return text2;
					}
				}

				// Token: 0x17009807 RID: 38919
				// (get) Token: 0x0601D895 RID: 120981 RVA: 0x00A2AF6C File Offset: 0x00A2916C
				public override string OnClientAdd
				{
					get
					{
						string text = this.dwpUrl.Substring(this.dwpUrl.LastIndexOf("/") + 1).ToLowerInvariant();
						if (text == "silverlight.webpart")
						{
							return "AddSilverlightWebPart";
						}
						return null;
					}
				}

				// Token: 0x0601D896 RID: 120982 RVA: 0x00A2AFB0 File Offset: 0x00A291B0
				public override WebPart Instantiate()
				{
					string fileAsString;
					try
					{
						fileAsString = SPContext.Current.Site.RootWeb.GetFileAsString(this.dwpUrl);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1953198442U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "{0}", new object[] { WebPartAdder.Text(false, false, "WebPartAdder_InvalidDwpUrl", new object[] { this.title, this.dwpUrl, ex }) });
						throw;
					}
					WebPart webPart = base.InstantiateFromXml(fileAsString);
					if (!string.IsNullOrEmpty(this.WebPartContent))
					{
						if (webPart is ContentEditorWebPart)
						{
							ContentEditorWebPart contentEditorWebPart = webPart as ContentEditorWebPart;
							XmlDocument xmlDocument = new XmlDocument();
							xmlDocument.LoadXml("<Content></Content>");
							xmlDocument.DocumentElement.InnerText = this.WebPartContent;
							contentEditorWebPart.Content = xmlDocument.DocumentElement;
							webPart.ChromeType = PartChromeType.None;
						}
						else if (webPart is SilverlightWebPart)
						{
							SilverlightWebPart silverlightWebPart = webPart as SilverlightWebPart;
							if (this.WebPartContent.StartsWith("<"))
							{
								SPExternalApplication spexternalApplication = null;
								try
								{
									spexternalApplication = SPExternalApplication.ParseFromXml(this.WebPartContent);
								}
								catch (Exception)
								{
									throw new SPExternalApplicationRegistrationException(SPResource.GetString("InvalidApplicationXml", new object[0]));
								}
								silverlightWebPart.ApplicationXml = SPExternalApplication.RemoveWebPartProperties(this.WebPartContent);
								WebPartAdder.SiteWebPartGalleryProvider.SiteWebPartGalleryItem.SetSilverlightWebPartPropsFromApplicationInfo(silverlightWebPart, spexternalApplication);
							}
							else
							{
								SPExternalApplication defaultValues = SPExternalApplication.GetDefaultValues();
								silverlightWebPart.Url = this.WebPartContent;
								WebPartAdder.SiteWebPartGalleryProvider.SiteWebPartGalleryItem.SetSilverlightWebPartPropsFromApplicationInfo(silverlightWebPart, defaultValues);
							}
						}
					}
					return webPart;
				}

				// Token: 0x0601D897 RID: 120983 RVA: 0x00A2B138 File Offset: 0x00A29338
				private static void SetSilverlightWebPartPropsFromApplicationInfo(SilverlightWebPart slwp, SPExternalApplication appInfo)
				{
					if (!string.IsNullOrEmpty(appInfo.Title))
					{
						slwp.Title = appInfo.Title;
					}
					if (!string.IsNullOrEmpty(appInfo.Description))
					{
						slwp.Description = appInfo.Description;
					}
					Unit height = appInfo.Height;
					if (height == Unit.Empty)
					{
						height = new Unit(SPResource.GetString("SilverlightWebPartDefaultHeight", new object[0]), CultureInfo.InvariantCulture);
					}
					slwp.Height = height;
					Unit width = appInfo.Width;
					if (width == Unit.Empty)
					{
						width = new Unit(SPResource.GetString("SilverlightWebPartDefaultWidth", new object[0]), CultureInfo.InvariantCulture);
					}
					slwp.Width = width;
					slwp.HelpUrl = appInfo.HelpUrl;
					slwp.HelpMode = appInfo.HelpMode;
					slwp.Direction = appInfo.Direction;
					slwp.WindowlessMode = appInfo.WindowlessMode;
					slwp.MinRuntimeVersion = appInfo.MinRuntimeVersion;
				}

				// Token: 0x0601D898 RID: 120984 RVA: 0x00A2B224 File Offset: 0x00A29424
				private static string GetIconUrl(SPListItem item)
				{
					string text = item.GetValue("WebPartPartImageLarge") as string;
					string text2 = null;
					if (!string.IsNullOrEmpty(text))
					{
						try
						{
							string text3 = item.GetValue("WebPartAssembly") as string;
							string text4 = item.GetValue("WebPartTypeName") as string;
							text2 = Utility.ReplaceClassResourcePathTokens(text, text3, text4);
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(1953198443U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "{0}", new object[] { WebPartAdder.Text(false, true, "WebPartAdder_InvalidIconUrl", new object[]
							{
								item.GetValue("Title"),
								text,
								ex
							}) });
						}
					}
					return text2;
				}

				// Token: 0x0601D899 RID: 120985 RVA: 0x00A2B2E8 File Offset: 0x00A294E8
				internal override bool IsSafeToAdd()
				{
					if (this.SafeControlCheckEnabled && !string.IsNullOrWhiteSpace(this.assemblyFullName) && !string.IsNullOrWhiteSpace(this.typeName))
					{
						SPWeb currentWeb = this.CurrentWeb;
						string text = null;
						Type type = this.LoadWebpartType(this.assemblyFullName, this.typeName);
						if (type == null)
						{
							ULS.SendTraceTag(6374150U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "Warnning: Fail to load the Type for webpart {0} in assembly {1}. Did not apply webpart filter.", new object[] { this.typeName, this.assemblyFullName });
							return true;
						}
						if (!currentWeb.SafeControls.IsSafeControl(currentWeb.IsAppWeb, type, out text))
						{
							ULS.SendTraceTag(6374151U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "Warnning: Webpart {0} is unsafe, Assembly: {1} IsAppWeb: {2} It's supposed to not show in Webpart adder.", new object[]
							{
								this.typeName,
								this.assemblyFullName,
								currentWeb.IsAppWeb.ToString()
							});
							return true;
						}
						if (!currentWeb.AllowContributorsToEditScriptableParts && !currentWeb.DoesUserHavePermissions(SPBasePermissions.AddAndCustomizePages) && !currentWeb.SafeControls.SafeAgainstScript(type, out text))
						{
							return false;
						}
					}
					return true;
				}

				// Token: 0x0601D89A RID: 120986 RVA: 0x00A2B400 File Offset: 0x00A29600
				private Type LoadWebpartType(string assemblyName, string typeName)
				{
					Assembly assembly = null;
					if (string.IsNullOrEmpty(assemblyName) || string.IsNullOrEmpty(typeName))
					{
						ULS.SendTraceTag(6374152U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Invalid assembly name = {0} or Type Name = {1} are passed when try to load Type.", new object[] { assemblyName, typeName });
						return null;
					}
					try
					{
						assembly = (this.SafeControlCheckEnabled ? SPAssemblyLoader.LoadForObjectModel(this.CurrentWeb.Site, this.assemblyFullName) : SPAssemblyLoader.Load(this.assemblyFullName));
					}
					catch
					{
						ULS.SendTraceTag(6374153U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "SPAssemblyLoader cannot load assembly {0}.", new object[] { this.assemblyFullName });
					}
					return WebPartImporter.GetTypeForObjectModel(assembly, typeName, this.CurrentWeb, this.SafeControlCheckEnabled);
				}

				// Token: 0x04018B71 RID: 101233
				private readonly string category;

				// Token: 0x04018B72 RID: 101234
				private readonly string description;

				// Token: 0x04018B73 RID: 101235
				private readonly string id;

				// Token: 0x04018B74 RID: 101236
				private readonly string title;

				// Token: 0x04018B75 RID: 101237
				private readonly string iconUrl;

				// Token: 0x04018B76 RID: 101238
				private readonly string dwpUrl;

				// Token: 0x04018B77 RID: 101239
				private readonly string assemblyFullName;

				// Token: 0x04018B78 RID: 101240
				private readonly string typeName;

				// Token: 0x04018B79 RID: 101241
				private readonly bool recommended;
			}
		}

		// Token: 0x02002F9F RID: 12191
		internal sealed class SPAppsWebPartGalleryProvider : WebPartGallerySourceBase
		{
			// Token: 0x0601D89B RID: 120987 RVA: 0x00A2B4C4 File Offset: 0x00A296C4
			public SPAppsWebPartGalleryProvider(Page page, SPWeb web)
				: base(page)
			{
				this.m_web = web;
			}

			// Token: 0x0601D89C RID: 120988 RVA: 0x00A2B4D4 File Offset: 0x00A296D4
			protected override WebPartGalleryItemBase[] GetItemsCore()
			{
				SPWeb web = this.m_web;
				List<WebPartGalleryItemBase> list = new List<WebPartGalleryItemBase>();
				if (web.Site.UserSolutionActivated)
				{
					using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, web))
					{
						using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetSolutionWebPartData(new Guid?(web.Site.ID), new Guid?(web.ID), new int?(1)))
						{
							using (SqlDataReader sqlDataReader = web.Site.SqlSession.ExecuteReader(spsqlCommand))
							{
								while (sqlDataReader.Read())
								{
									Guid guid = sqlDataReader.GetGuid(1);
									Guid? guid2 = (sqlDataReader.IsDBNull(2) ? null : new Guid?(sqlDataReader.GetGuid(2)));
									if (!sqlDataReader.IsDBNull(5))
									{
										long num = sqlDataReader.GetBytes(5, 0L, null, 0, 0);
										if (0L < num)
										{
											byte[] array = new byte[num];
											num = sqlDataReader.GetBytes(5, 0L, array, 0, (int)num);
											SPUserSolutionWebPartData spuserSolutionWebPartData = new SPUserSolutionWebPartData(array);
											List<SPUserSolutionWebPartData.WebPartItem> webPartItems = spuserSolutionWebPartData.GetWebPartItems();
											if (webPartItems != null)
											{
												foreach (SPUserSolutionWebPartData.WebPartItem webPartItem in webPartItems)
												{
													Guid featureId = webPartItem.FeatureId;
													if (!Guid.Empty.Equals(featureId))
													{
														SPFeature spfeature = this.m_web.Features[featureId];
														if (spfeature != null && spfeature.IsFeatureFromSolution(guid, guid2, SPSolutionLevel.Active, false))
														{
															list.Add(new WebPartAdder.SPAppsWebPartGalleryProvider.SPAppsWebPartItem(this, base.Page, webPartItem, guid, guid2));
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
				return list.ToArray();
			}

			// Token: 0x04018B7A RID: 101242
			private SPWeb m_web;

			// Token: 0x02002FA0 RID: 12192
			internal sealed class SPAppsWebPartItem : WebPartGalleryItemBase
			{
				// Token: 0x0601D89D RID: 120989 RVA: 0x00A2B6F4 File Offset: 0x00A298F4
				public SPAppsWebPartItem(WebPartAdder.SPAppsWebPartGalleryProvider source, Page page, SPUserSolutionWebPartData.WebPartItem webPartItem, Guid productId, Guid? productWebId)
					: base(source, page)
				{
					if (productWebId == null)
					{
						throw SPUtility.GetStandardArgumentNullException("productWebId");
					}
					this.m_webPartItem = webPartItem;
					this.m_productId = productId;
					this.m_productWebId = productWebId;
					string webPartFile = webPartItem.GetWebPartFile();
					this.m_id = this.m_productId.ToString("D") + webPartItem.FeatureId + webPartFile.GetHashCode();
				}

				// Token: 0x0601D89E RID: 120990 RVA: 0x00A2B76C File Offset: 0x00A2996C
				public override WebPart Instantiate()
				{
					string webPartFile = this.m_webPartItem.GetWebPartFile();
					WebPart webPart = base.InstantiateFromXml(webPartFile);
					ClientWebPart clientWebPart = webPart as ClientWebPart;
					if (clientWebPart != null)
					{
						clientWebPart.ProductWebId = this.m_productWebId.Value;
						return clientWebPart;
					}
					return webPart;
				}

				// Token: 0x0601D89F RID: 120991 RVA: 0x00A2B7AC File Offset: 0x00A299AC
				internal ClientWebPart StandaloneInstantiate()
				{
					string webPartFile = this.m_webPartItem.GetWebPartFile();
					XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(webPartFile));
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					SPWebPartManager spwebPartManager = new SPWebPartManager();
					WebPartImporter webPartImporter = WebPartImporter.Import(spwebPartManager, xmlTextReader, true, spwebPartManager.Web);
					WebPart importedWebPart = webPartImporter.ImportedWebPart;
					return importedWebPart as ClientWebPart;
				}

				// Token: 0x17009808 RID: 38920
				// (get) Token: 0x0601D8A0 RID: 120992 RVA: 0x00A2B7FC File Offset: 0x00A299FC
				public override string Category
				{
					get
					{
						return WebPartAdder.Text(false, true, "WebPartAdder_ListsAndLibraries");
					}
				}

				// Token: 0x17009809 RID: 38921
				// (get) Token: 0x0601D8A1 RID: 120993 RVA: 0x00A2B80A File Offset: 0x00A29A0A
				public override string Title
				{
					get
					{
						return this.m_webPartItem.Title;
					}
				}

				// Token: 0x1700980A RID: 38922
				// (get) Token: 0x0601D8A2 RID: 120994 RVA: 0x00A2B817 File Offset: 0x00A29A17
				public override string Description
				{
					get
					{
						return this.m_webPartItem.Description;
					}
				}

				// Token: 0x1700980B RID: 38923
				// (get) Token: 0x0601D8A3 RID: 120995 RVA: 0x00A2B824 File Offset: 0x00A29A24
				public override string IconUrl
				{
					get
					{
						if (SPUtility.ContextCompatibilityLevel >= 15)
						{
							return SPUtility.GetImageUrlWithRevision(SPUtility.ContextImagesRoot + "SPStoreFrontAppDefault.16x16x32.png");
						}
						return "";
					}
				}

				// Token: 0x1700980C RID: 38924
				// (get) Token: 0x0601D8A4 RID: 120996 RVA: 0x00A2B849 File Offset: 0x00A29A49
				public override string Id
				{
					get
					{
						return this.m_id;
					}
				}

				// Token: 0x1700980D RID: 38925
				// (get) Token: 0x0601D8A5 RID: 120997 RVA: 0x00A2B851 File Offset: 0x00A29A51
				public override bool IsRecommended
				{
					get
					{
						return false;
					}
				}

				// Token: 0x1700980E RID: 38926
				// (get) Token: 0x0601D8A6 RID: 120998 RVA: 0x00A2B854 File Offset: 0x00A29A54
				public override bool IsSafeAgainstScript
				{
					get
					{
						return true;
					}
				}

				// Token: 0x1700980F RID: 38927
				// (get) Token: 0x0601D8A7 RID: 120999 RVA: 0x00A2B857 File Offset: 0x00A29A57
				internal string Name
				{
					get
					{
						return this.m_webPartItem.Name;
					}
				}

				// Token: 0x17009810 RID: 38928
				// (get) Token: 0x0601D8A8 RID: 121000 RVA: 0x00A2B864 File Offset: 0x00A29A64
				internal Guid ProductId
				{
					get
					{
						return this.m_productId;
					}
				}

				// Token: 0x17009811 RID: 38929
				// (get) Token: 0x0601D8A9 RID: 121001 RVA: 0x00A2B86C File Offset: 0x00A29A6C
				internal Guid FeatureId
				{
					get
					{
						return this.m_webPartItem.FeatureId;
					}
				}

				// Token: 0x17009812 RID: 38930
				// (get) Token: 0x0601D8AA RID: 121002 RVA: 0x00A2B879 File Offset: 0x00A29A79
				internal Guid ComponentId
				{
					get
					{
						return ClientWebPartComponentIdGenerator.GenerateComponentId(this);
					}
				}

				// Token: 0x04018B7B RID: 101243
				private SPUserSolutionWebPartData.WebPartItem m_webPartItem;

				// Token: 0x04018B7C RID: 101244
				private Guid m_productId;

				// Token: 0x04018B7D RID: 101245
				private Guid? m_productWebId;

				// Token: 0x04018B7E RID: 101246
				private string m_id;
			}
		}

		// Token: 0x02002FA1 RID: 12193
		private sealed class UploadedFileProvider : WebPartGallerySourceBase
		{
			// Token: 0x0601D8AB RID: 121003 RVA: 0x00A2B881 File Offset: 0x00A29A81
			public UploadedFileProvider(Page page, WebPartAdder.UploadedItem[] uploadedItems)
				: base(page)
			{
				if (uploadedItems == null || uploadedItems.Length == 0)
				{
					throw new ArgumentException();
				}
				this.uploadedItems = uploadedItems;
			}

			// Token: 0x0601D8AC RID: 121004 RVA: 0x00A2B8A0 File Offset: 0x00A29AA0
			protected override WebPartGalleryItemBase[] GetItemsCore()
			{
				List<WebPartGalleryItemBase> list = new List<WebPartGalleryItemBase>();
				for (int i = 0; i < this.uploadedItems.Length; i++)
				{
					XmlDocument xmlDocument = new XmlDocument();
					using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(this.uploadedItems[i].Content)))
					{
						xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
						xmlDocument.Load(xmlTextReader);
					}
					list.Add(new WebPartAdder.UploadedFileProvider.UploadedWebPartItem(this, base.Page, xmlDocument, this.uploadedItems[i].Filename, i));
				}
				return list.ToArray();
			}

			// Token: 0x04018B7F RID: 101247
			private readonly WebPartAdder.UploadedItem[] uploadedItems;

			// Token: 0x02002FA2 RID: 12194
			private sealed class UploadedWebPartItem : WebPartGalleryXmlItemBase
			{
				// Token: 0x0601D8AD RID: 121005 RVA: 0x00A2B940 File Offset: 0x00A29B40
				public UploadedWebPartItem(WebPartGallerySource source, Page page, XmlDocument doc, string path, int index)
					: base(source, page, doc)
				{
					this.index = index;
					this.Page = page;
					this.title = base.Title;
					if (string.IsNullOrEmpty(this.title) && !string.IsNullOrEmpty(path))
					{
						this.title = Path.GetFileName(path);
					}
				}

				// Token: 0x17009813 RID: 38931
				// (get) Token: 0x0601D8AE RID: 121006 RVA: 0x00A2B994 File Offset: 0x00A29B94
				public override string Category
				{
					get
					{
						return WebPartAdder.Text(false, "WebPartAdder_ImportedWebParts");
					}
				}

				// Token: 0x17009814 RID: 38932
				// (get) Token: 0x0601D8AF RID: 121007 RVA: 0x00A2B9A4 File Offset: 0x00A29BA4
				public override string Id
				{
					get
					{
						return this.index.ToString(CultureInfo.InvariantCulture);
					}
				}

				// Token: 0x17009815 RID: 38933
				// (get) Token: 0x0601D8B0 RID: 121008 RVA: 0x00A2B9C4 File Offset: 0x00A29BC4
				public override string Title
				{
					get
					{
						return this.title;
					}
				}

				// Token: 0x0601D8B1 RID: 121009 RVA: 0x00A2B9CC File Offset: 0x00A29BCC
				public override WebPart Instantiate()
				{
					WebPart webPart = base.Instantiate();
					if (this.Page != null)
					{
						SPWeb web = SPContext.Current.Web;
						WebPartManager currentWebPartManager = global::System.Web.UI.WebControls.WebParts.WebPartManager.GetCurrentWebPartManager(this.Page);
						SPWebPartManager spwebPartManager = currentWebPartManager as SPWebPartManager;
						if (spwebPartManager != null && !SPWebPartManager.CanUserScript(web))
						{
							spwebPartManager.SafeForScriptingManager.ProcessAllowContributorScriptPropertiesRollback(webPart);
						}
					}
					return webPart;
				}

				// Token: 0x17009816 RID: 38934
				// (get) Token: 0x0601D8B2 RID: 121010 RVA: 0x00A2BA1F File Offset: 0x00A29C1F
				// (set) Token: 0x0601D8B3 RID: 121011 RVA: 0x00A2BA27 File Offset: 0x00A29C27
				private Page Page { get; set; }

				// Token: 0x04018B80 RID: 101248
				private readonly string title;

				// Token: 0x04018B81 RID: 101249
				private readonly int index;
			}
		}

		// Token: 0x02002FA3 RID: 12195
		private sealed class ClientSideWebPartProvider : WebPartGallerySourceBase
		{
			// Token: 0x0601D8B4 RID: 121012 RVA: 0x00A2BA30 File Offset: 0x00A29C30
			public ClientSideWebPartProvider(Page page)
				: base(page)
			{
			}

			// Token: 0x0601D8B5 RID: 121013 RVA: 0x00A2BA3C File Offset: 0x00A29C3C
			protected override WebPartGalleryItemBase[] GetItemsCore()
			{
				List<WebPartGalleryItemBase> list = new List<WebPartGalleryItemBase>();
				if (SPContext.Current != null && SPContext.Current.Web != null)
				{
					bool flag = true;
					if (!SPKillSwitch.IsActivated(WebPartAdder.ClientSideWebPartProvider.FlightFirstPartyWebPartsOnClassicPages, "1/23/2017", "Flight first party web parts on classic pages"))
					{
						flag = VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPPPLATFirstPartyClientSideWebPartsOnClassicPages) || SPClientSideFrameworkFlights.IsDebuggingEnabled();
					}
					IClientSideComponentManifestReader clientSideComponentManifestReader;
					if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SppplatClientSideFrameworkRacerEnabled))
					{
						clientSideComponentManifestReader = RacerUtility.Instantiate<IClientSideComponentManifestReader>(WebPartAdder.ClientSideWebPartProvider.ClientSideComponentManifestReaderClassName, "ClientSideWebPartProvider.GetItemsCore");
					}
					else
					{
						clientSideComponentManifestReader = new SPClientSideComponentManifestReader();
					}
					IList<SPClientSideComponentQueryResult> clientSideWebParts = clientSideComponentManifestReader.GetClientSideWebParts(SPContext.Current.Web, false, true, flag);
					foreach (SPClientSideComponentQueryResult spclientSideComponentQueryResult in clientSideWebParts)
					{
						SPClientSideWebPartManifest spclientSideWebPartManifest = spclientSideComponentQueryResult.ManifestObject as SPClientSideWebPartManifest;
						if (spclientSideWebPartManifest != null && !spclientSideWebPartManifest.DisabledOnClassicSharePoint)
						{
							int num = 0;
							foreach (SPClientSideWebPartManifestEntry spclientSideWebPartManifestEntry in spclientSideWebPartManifest.PreConfiguredEntries)
							{
								try
								{
									SPWebPartData spwebPartData = WebPartAdder.ClientSideWebPartProvider.BuildWebPartData(spclientSideWebPartManifest, spclientSideWebPartManifestEntry);
									XmlDocument xmlDocument = WebPartAdder.ClientSideWebPartProvider.BuildWebPartXmlDocument(spwebPartData, spclientSideWebPartManifestEntry);
									string localizedProperty = WebPartAdder.ClientSideWebPartProvider.GetLocalizedProperty(JsonConvert.SerializeObject(spclientSideWebPartManifestEntry.Group));
									list.Add(new WebPartAdder.ClientSideWebPartProvider.ClientSideWebPartItem(this, base.Page, xmlDocument, localizedProperty, num));
								}
								catch (Exception ex)
								{
									ULS.SendTraceTag(20795922U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, "[ClientSideWebPartProvider.GetItemsCore] Webpart with id '{0}' and entry name '{1}' failed with error: {2}", new object[]
									{
										spclientSideWebPartManifest.Id,
										spclientSideWebPartManifestEntry.Title["default"],
										ex
									});
								}
								num++;
							}
						}
					}
				}
				return list.ToArray();
			}

			// Token: 0x0601D8B6 RID: 121014 RVA: 0x00A2BC08 File Offset: 0x00A29E08
			private static SPWebPartData BuildWebPartData(SPClientSideWebPartManifest manifest, SPClientSideWebPartManifestEntry entry)
			{
				return new SPWebPartData
				{
					Id = manifest.Id,
					Title = WebPartAdder.ClientSideWebPartProvider.GetLocalizedProperty(JsonConvert.SerializeObject(entry.Title)),
					Description = WebPartAdder.ClientSideWebPartProvider.GetLocalizedProperty(JsonConvert.SerializeObject(entry.Description)),
					Version = manifest.Version,
					Properties = entry.Properties
				};
			}

			// Token: 0x0601D8B7 RID: 121015 RVA: 0x00A2BC6C File Offset: 0x00A29E6C
			private static XmlDocument BuildWebPartXmlDocument(SPWebPartData webPartData, SPClientSideWebPartManifestEntry webPartManifestEntry)
			{
				string text;
				if (!SPKillSwitch.IsActivated(WebPartAdder.ClientSideWebPartProvider.WebPartPersistanceToHtmlKillSwitch, "1/16/2017  ", "Enable web part persistance to html"))
				{
					text = SPClientSideWebPartDataConverter.ToHtml(webPartData);
				}
				else
				{
					text = SPHttpUtility.EcmaScriptStringLiteralEncode(JsonConvert.SerializeObject(webPartData));
				}
				if (!string.IsNullOrWhiteSpace(text))
				{
					XmlDocument xmlDocument = new XmlDocument();
					xmlDocument.LoadXml(string.Format(CultureInfo.InvariantCulture, "<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n<webParts>\r\n  <webPart xmlns=\"http://schemas.microsoft.com/WebPart/v3\">\r\n    <metaData>\r\n      <type name=\"Microsoft.SharePoint.WebPartPages.ClientSideWebPart, Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c\" />\r\n      <importErrorMessage>Cannot Import WebPart</importErrorMessage>\r\n    </metaData>\r\n    <data>\r\n      <properties>\r\n        <property name=\"Title\" type=\"string\">{0}</property>\r\n        <property name=\"Description\" type=\"string\">{1}</property>\r\n        <property name=\"IconUrl\" type=\"string\">{2}</property>\r\n        <property name=\"ClientSideWebPartId\">{3}</property>\r\n        <property name=\"ClientSideWebPartData\" type=\"string\">{4}</property>\r\n      </properties>\r\n    </data>\r\n  </webPart>\r\n</webParts>", new object[]
					{
						SecurityElement.Escape(webPartData.Title),
						SecurityElement.Escape(webPartData.Description),
						WebPartAdder.ClientSideWebPartProvider.GetCategoryItemIconUrl(webPartManifestEntry),
						SecurityElement.Escape(webPartData.Id),
						SecurityElement.Escape(text)
					}));
					return xmlDocument;
				}
				ULS.SendTraceTag(21291798U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, "[WebPartAdder::BuildWebPartXmlDocument] Web part data is null. Perhaps failed to convert web part data to json/html. Id = {0}, Data json = {1}.", new object[]
				{
					webPartData.Id,
					JsonConvert.SerializeObject(webPartData)
				});
				return null;
			}

			// Token: 0x0601D8B8 RID: 121016 RVA: 0x00A2BD40 File Offset: 0x00A29F40
			private static string GetCategoryItemIconUrl(SPClientSideWebPartManifestEntry webPartManifestEntry)
			{
				if (!string.IsNullOrEmpty(webPartManifestEntry.OfficeFabricIconFontName))
				{
					return "officeFabricIconFontName::" + webPartManifestEntry.OfficeFabricIconFontName;
				}
				if (!string.IsNullOrEmpty(webPartManifestEntry.IconImageUrl))
				{
					return webPartManifestEntry.IconImageUrl;
				}
				return SPUtility.ContextImagesRoot + "webpart.gif";
			}

			// Token: 0x0601D8B9 RID: 121017 RVA: 0x00A2BD90 File Offset: 0x00A29F90
			private static string GetLocalizedProperty(string jsonFormattedLocales)
			{
				string text = string.Empty;
				JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
				Dictionary<string, string> dictionary = (Dictionary<string, string>)javaScriptSerializer.Deserialize(jsonFormattedLocales, typeof(Dictionary<string, string>));
				if (dictionary != null)
				{
					if (dictionary.ContainsKey(CultureInfo.CurrentUICulture.Name))
					{
						text = dictionary[CultureInfo.CurrentUICulture.Name];
					}
					else if (dictionary.ContainsKey("default"))
					{
						text = dictionary["default"];
					}
					else
					{
						ULS.SendTraceTag(20795923U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, "Webpart encountered with no localization defaults");
					}
				}
				return text;
			}

			// Token: 0x04018B83 RID: 101251
			private const string ClientSideWebPartXmlFormatString = "<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n<webParts>\r\n  <webPart xmlns=\"http://schemas.microsoft.com/WebPart/v3\">\r\n    <metaData>\r\n      <type name=\"Microsoft.SharePoint.WebPartPages.ClientSideWebPart, Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c\" />\r\n      <importErrorMessage>Cannot Import WebPart</importErrorMessage>\r\n    </metaData>\r\n    <data>\r\n      <properties>\r\n        <property name=\"Title\" type=\"string\">{0}</property>\r\n        <property name=\"Description\" type=\"string\">{1}</property>\r\n        <property name=\"IconUrl\" type=\"string\">{2}</property>\r\n        <property name=\"ClientSideWebPartId\">{3}</property>\r\n        <property name=\"ClientSideWebPartData\" type=\"string\">{4}</property>\r\n      </properties>\r\n    </data>\r\n  </webPart>\r\n</webParts>";

			// Token: 0x04018B84 RID: 101252
			private const string DefaultLanguageKey = "default";

			// Token: 0x04018B85 RID: 101253
			private static readonly string ClientSideComponentManifestReaderClassName = "SPClientSideComponentManifestReader";

			// Token: 0x04018B86 RID: 101254
			private static Guid WebPartPersistanceToHtmlKillSwitch = new Guid("{CF5D8FCA-2080-4c8c-ACA2-410CD0A866CE}");

			// Token: 0x04018B87 RID: 101255
			private static readonly Guid FlightFirstPartyWebPartsOnClassicPages = new Guid("{2B3846E2-952E-4fb4-B1DB-D6DA61FF67F1}");

			// Token: 0x02002FA4 RID: 12196
			private class ClientSideWebPartItem : WebPartGalleryXmlItemBase
			{
				// Token: 0x0601D8BB RID: 121019 RVA: 0x00A2BE44 File Offset: 0x00A2A044
				public ClientSideWebPartItem(WebPartGallerySource source, Page page, XmlDocument doc, string category, int entryId)
					: base(source, page, doc)
				{
					if (string.IsNullOrEmpty(this.id))
					{
						throw new ArgumentNullException("ClientSideWebPartId");
					}
					this.m_category = category;
					if (!SPKillSwitch.IsActivated(WebPartAdder.SupportPreconfiguredEntriesKillSwitch, "5/18/2017", "Support preconfigured entries in classic pages"))
					{
						this.entryIdAsString = "-" + entryId.ToString();
						return;
					}
					this.entryIdAsString = string.Empty;
				}

				// Token: 0x0601D8BC RID: 121020 RVA: 0x00A2BEB4 File Offset: 0x00A2A0B4
				protected override void ProcessWebPartProperty(string name, string innerText)
				{
					base.ProcessWebPartProperty(name, innerText);
					if (name != null)
					{
						if (name == "ClientSideWebPartId")
						{
							this.id = innerText;
							return;
						}
						if (!(name == "IconUrl"))
						{
							return;
						}
						this.icon = innerText;
					}
				}

				// Token: 0x17009817 RID: 38935
				// (get) Token: 0x0601D8BD RID: 121021 RVA: 0x00A2BEF8 File Offset: 0x00A2A0F8
				public override string Category
				{
					get
					{
						return this.m_category;
					}
				}

				// Token: 0x17009818 RID: 38936
				// (get) Token: 0x0601D8BE RID: 121022 RVA: 0x00A2BF00 File Offset: 0x00A2A100
				public override string Id
				{
					get
					{
						return this.id + this.entryIdAsString;
					}
				}

				// Token: 0x17009819 RID: 38937
				// (get) Token: 0x0601D8BF RID: 121023 RVA: 0x00A2BF13 File Offset: 0x00A2A113
				public override string IconUrl
				{
					get
					{
						return this.icon;
					}
				}

				// Token: 0x04018B88 RID: 101256
				private string id;

				// Token: 0x04018B89 RID: 101257
				private string entryIdAsString;

				// Token: 0x04018B8A RID: 101258
				private string icon;

				// Token: 0x04018B8B RID: 101259
				private string m_category;
			}
		}

		// Token: 0x02002FA5 RID: 12197
		[Serializable]
		private struct UploadedItem
		{
			// Token: 0x0601D8C0 RID: 121024 RVA: 0x00A2BF1B File Offset: 0x00A2A11B
			public UploadedItem(string filename, string content)
			{
				this.Filename = filename;
				this.Content = content;
			}

			// Token: 0x04018B8C RID: 101260
			public string Filename;

			// Token: 0x04018B8D RID: 101261
			public string Content;
		}
	}
}
