using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002DEF RID: 11759
	internal sealed class GalleryPart : ToolPart, INamingContainer
	{
		// Token: 0x1700941F RID: 37919
		// (get) Token: 0x0601C81F RID: 116767 RVA: 0x009BCCC9 File Offset: 0x009BAEC9
		private bool InBrowseMode
		{
			get
			{
				return base.WebPartManager.DisplayMode == WebPartManager.CatalogDisplayMode;
			}
		}

		// Token: 0x0601C820 RID: 116768 RVA: 0x009BCCE0 File Offset: 0x009BAEE0
		public GalleryPart(SearchToolPart[] searchParts)
		{
			this._searchParts = searchParts;
			foreach (SearchToolPart searchToolPart in this._searchParts)
			{
				searchToolPart.Gallery = this;
			}
			this.ChromeType = PartChromeType.None;
			base.PreRender += this.OnPreRender;
		}

		// Token: 0x0601C821 RID: 116769 RVA: 0x009BCD34 File Offset: 0x009BAF34
		private static int GetDefaultCatalog(WebPartManager webPartManager, Page page, bool inFrontPage)
		{
			int num = 0;
			int num2 = SPRequestParameterUtility.GetValue<int?>(page.Request, "MSOGallery_SelectedLibrary", SPRequestParameterSource.Form) ?? 0;
			while (num2 != 0 || num == 0)
			{
				if (num2 == 0 || num2 == 1)
				{
					num = 1;
				}
				else if (!inFrontPage && (num2 == 0 || num2 == 3))
				{
					num = 3;
				}
				else if (GalleryPart.EnableVirtualServerCatalog(page) && (num2 == 0 || num2 == 4))
				{
					num = 4;
				}
				else if (webPartManager is SPWebPartManager && ((SPWebPartManager)webPartManager).AllowGlobalCatalog && (num2 == 0 || num2 == 2))
				{
					num = 2;
				}
				if (num2 == 0)
				{
					break;
				}
				num2 = 0;
			}
			return num;
		}

		// Token: 0x0601C822 RID: 116770 RVA: 0x009BCDC4 File Offset: 0x009BAFC4
		public static SearchToolPart[] CreateSearchToolParts(WebPartManager webPartManager, Page page, bool freshStart, bool inCustomToolPane)
		{
			SearchToolPart[] array = new SearchToolPart[1];
			int num = GalleryPart.GetDefaultCatalog(webPartManager, page, inCustomToolPane);
			if (num == 0)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("NoAvailableCatalogs"));
			}
			if (!freshStart)
			{
				int? num2 = SPRequestParameterUtility.TryGetValue<int?>(page.Request, "MSOGallery_Catalog", SPRequestParameterSource.Form);
				if (num2 != null)
				{
					num = num2.Value;
				}
			}
			array[0] = new SearchToolPart(num);
			return array;
		}

		// Token: 0x0601C823 RID: 116771 RVA: 0x009BCE24 File Offset: 0x009BB024
		protected override void CreateChildControls()
		{
			SPControl.GetContextSite(this.Context);
			string text = string.Empty;
			if (base.WebPartManager is SPWebPartManager)
			{
				SPWebPartManager spwebPartManager = base.WebPartManager as SPWebPartManager;
				text = ((spwebPartManager.RootWeb == null) ? spwebPartManager.Web.Title : spwebPartManager.RootWeb.Title);
			}
			foreach (SearchToolPart searchToolPart in this._searchParts)
			{
				searchToolPart.Browse = this.InBrowseMode;
			}
			this.Controls.Add(new LiteralControl("<div class='UserGeneric' style='padding-top:4px;padding-bottom:0px'>"));
			Panel panel = new Panel();
			panel.Attributes["id"] = "MSOGallery_SearchPanel";
			LiteralControl literalControl = new LiteralControl(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("SearchText")) + "<br />");
			if (Utility.BrowserIsIE(this.Page.Request.Browser))
			{
				LiteralControl literalControl2 = literalControl;
				literalControl2.Text += "<nobr>";
			}
			panel.Controls.Add(literalControl);
			this._searchTextBox = new TextBox();
			this._searchTextBox.ID = "MSOGallery_SearchBox";
			int num = (base.ParentToolPane.InCustomToolPane ? 130 : 180);
			this._searchTextBox.Width = Unit.Pixel(Utility.IsToolPaneMaximized(this.Page) ? (num + Utility.ChangeInToolPaneWidthWhenMaximized) : num);
			this._searchTextBox.Attributes["ms-TlPnWiden"] = "true";
			this._searchTextBox.ToolTip = WebPartPageResource.GetString("SearchTextToolTip");
			this._searchTextBox.CssClass = "UserInput";
			this._searchTextBox.MaxLength = 255;
			panel.Controls.Add(this._searchTextBox);
			panel.Controls.Add(new LiteralControl("&#160;&#160;"));
			if (Utility.BrowserIsIE(this.Page.Request.Browser))
			{
				panel.Controls.Add(new LiteralControl("<input type='text' style='display:none' />"));
			}
			Button button = new Button();
			button.ID = "MSOGallery_SearchBtn";
			button.Text = WebPartPageResource.GetString("Go");
			button.Click += this.OnSearchClick;
			button.CssClass = "UserButton";
			panel.Controls.Add(button);
			LiteralControl literalControl3 = new LiteralControl("<br/><span class=\"ms-italic\">(" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("SearchAcross")) + ")</span><p></p>");
			if (Utility.BrowserIsIE(this.Page.Request.Browser))
			{
				literalControl3.Text = "</nobr>" + literalControl3.Text;
			}
			panel.Controls.Add(literalControl3);
			panel.Visible = !this.InBrowseMode;
			this.Controls.Add(panel);
			this._browsePanel = new Panel();
			this._browsePanel.Attributes["id"] = "MSOGallery_BrowsePanel";
			this._browsePanel.Controls.Add(new LiteralControl("<div class='UserSectionHead'>"));
			this._browsePanel.Controls.Add(new LiteralControl(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("BrowseIntro"))));
			this._browsePanel.Controls.Add(new LiteralControl("</div>"));
			this._browsePanel.Controls.Add(new LiteralControl("<div " + (base.ParentToolPane.InCustomToolPane ? ">" : "class='UserSectionBody'>")));
			this._browsePanel.Controls.Add(new LiteralControl("<table border='0' cellpadding='0' cellspacing='3px' " + ((base.ParentToolPane.InCustomToolPane || !Utility.BrowserIsIE60OrAbove(this.Page.Request.Browser)) ? ">" : "style='width:100%'>")));
			if (!base.ParentToolPane.InCustomToolPane)
			{
				this._pagePartsLink = this.CreateBrowseLink(WebPartPageResource.GetString("SPCatalog"), new EventHandler(this.OnPagePartsClick), "MSOGallery_Spl");
			}
			this._siteLink = this.CreateBrowseLink(WebPartPageResource.GetString("Catalog", new object[] { text }), new EventHandler(this.OnSiteClick), "MSOGallery_Wsl");
			if (GalleryPart.EnableVirtualServerCatalog(this.Page))
			{
				this._vsLink = this.CreateBrowseLink(WebPartPageResource.GetString("VirtualServerLibrary"), new EventHandler(this.OnVirtualServerClick), "MSOGallery_Vsl");
			}
			if (base.WebPartManager is SPWebPartManager && ((SPWebPartManager)base.WebPartManager).AllowGlobalCatalog)
			{
				this._awsLink = this.CreateBrowseLink(WebPartPageResource.GetString("AWSCatalog"), new EventHandler(this.OnAWSClick), "MSOGallery_Ol");
			}
			switch (GalleryPart.GetDefaultCatalog(base.WebPartManager, this.Page, base.ParentToolPane.InCustomToolPane))
			{
			case 1:
				this._defaultLink = this._siteLink;
				break;
			case 2:
				this._defaultLink = this._awsLink;
				break;
			case 3:
				this._defaultLink = this._pagePartsLink;
				break;
			case 4:
				this._defaultLink = this._vsLink;
				break;
			}
			this._browsePanel.Visible = this.InBrowseMode;
			this._browsePanel.Controls.Add(new LiteralControl("</table>"));
			this._browsePanel.Controls.Add(new LiteralControl("</div>"));
			this.Controls.Add(this._browsePanel);
			this.Controls.Add(new LiteralControl("</div>"));
			base.CreateChildControls();
		}

		// Token: 0x0601C824 RID: 116772 RVA: 0x009BD3D0 File Offset: 0x009BB5D0
		private SPLinkButton CreateBrowseLink(string caption, EventHandler onclick, string clientId)
		{
			SPLinkButton splinkButton = new SPLinkButton();
			splinkButton.EnableViewState = false;
			splinkButton.Click += onclick;
			splinkButton.ID = clientId;
			splinkButton.Attributes["ondrag"] = "javascript:return false";
			if (SPWebPartManager.IsDownLevelRender(this.Context))
			{
				splinkButton.Text = Utility.FakeHTMLEllipsis(caption, 30);
				this._browsePanel.Controls.Add(new LiteralControl(SPHttpUtility.NoEncode("<tr><td class='UserCell'><nobr>")));
				this._browsePanel.Controls.Add(splinkButton);
				this._browsePanel.Controls.Add(new LiteralControl(SPHttpUtility.NoEncode("</nobr></td></tr>")));
			}
			else
			{
				HtmlGenericControl htmlGenericControl = new HtmlGenericControl("span");
				htmlGenericControl.InnerText = caption;
				htmlGenericControl.Style["overflow"] = "hidden";
				htmlGenericControl.Style["text-overflow"] = "ellipsis";
				int num = (base.ParentToolPane.InCustomToolPane ? 135 : 170);
				if (base.ParentToolPane.ToolPaneMaximized)
				{
					num += Utility.ChangeInToolPaneWidthWhenMaximized;
				}
				htmlGenericControl.Style["width"] = num + "px";
				htmlGenericControl.Attributes[Utility.ToolpaneWidenAttribute] = "true";
				HtmlGenericControl htmlGenericControl2 = new HtmlGenericControl("span");
				splinkButton.Controls.Add(new LiteralControl(SPHttpUtility.NoEncode("<table class='UserCell' border='0' cellpadding='0' cellspacing='0' style='width:100%'><tr><td><nobr>")));
				splinkButton.Controls.Add(htmlGenericControl);
				splinkButton.Controls.Add(new LiteralControl(SPHttpUtility.NoEncode("</nobr></td><td style='width:35px'><nobr>")));
				splinkButton.Controls.Add(htmlGenericControl2);
				splinkButton.Controls.Add(new LiteralControl(SPHttpUtility.NoEncode("</nobr></td></tr></table>")));
				this._browsePanel.Controls.Add(new LiteralControl(SPHttpUtility.NoEncode("<tr><td>")));
				this._browsePanel.Controls.Add(splinkButton);
				this._browsePanel.Controls.Add(new LiteralControl(SPHttpUtility.NoEncode("</td></tr>")));
			}
			return splinkButton;
		}

		// Token: 0x0601C825 RID: 116773 RVA: 0x009BD5E0 File Offset: 0x009BB7E0
		internal void AddResultCountToLink(SPLinkButton link, int count)
		{
			string text = " (" + count.ToString(CultureInfo.InvariantCulture) + ")";
			if (!SPWebPartManager.IsDownLevelRender(this.Context))
			{
				HtmlGenericControl htmlGenericControl = (HtmlGenericControl)link.Controls[3];
				htmlGenericControl.InnerText = text;
				return;
			}
			string text2 = link.Text;
			if (text2.EndsWith(")"))
			{
				int num = text2.LastIndexOf('(');
				if (num > 0)
				{
					text2 = text2.Substring(0, num - 1);
				}
			}
			link.Text = text2 + text;
		}

		// Token: 0x0601C826 RID: 116774 RVA: 0x009BD669 File Offset: 0x009BB869
		private void OnPagePartsClick(object sender, EventArgs e)
		{
			this._catalogs = 3;
			this.SelectCatalog(sender as SPLinkButton);
			this.SearchWebParts();
		}

		// Token: 0x0601C827 RID: 116775 RVA: 0x009BD684 File Offset: 0x009BB884
		private void OnSiteClick(object sender, EventArgs e)
		{
			this._catalogs = 1;
			this.SelectCatalog(sender as SPLinkButton);
			this.SearchWebParts();
		}

		// Token: 0x0601C828 RID: 116776 RVA: 0x009BD69F File Offset: 0x009BB89F
		private void OnVirtualServerClick(object sender, EventArgs e)
		{
			this._catalogs = 4;
			this.SelectCatalog(sender as SPLinkButton);
			this.SearchWebParts();
		}

		// Token: 0x0601C829 RID: 116777 RVA: 0x009BD6BA File Offset: 0x009BB8BA
		private void OnAWSClick(object sender, EventArgs e)
		{
			this._catalogs = 2;
			this.SelectCatalog(sender as SPLinkButton);
			this.SearchWebParts();
		}

		// Token: 0x0601C82A RID: 116778 RVA: 0x009BD6D8 File Offset: 0x009BB8D8
		private void SelectCatalog(SPLinkButton link)
		{
			if (link != null)
			{
				if (!SPWebPartManager.IsDownLevelRender(this.Context))
				{
					LiteralControl literalControl = (LiteralControl)this.Controls[2].Controls[this.Controls[2].Controls.IndexOf(link) - 1];
					literalControl.Text = SPHttpUtility.NoEncode("<tr><td class='UserCellSelected'><nobr>");
				}
				else
				{
					LiteralControl literalControl2 = (LiteralControl)link.Controls[0];
					string text = (base.ParentToolPane.InCustomToolPane ? "135px" : "100%");
					literalControl2.Text = SPHttpUtility.NoEncode("<table class='UserCellSelected' border='0' cellpadding='0' cellspacing='0' style='width:" + text + "'><tr><td><nobr>");
				}
				this._selectedCatalog = true;
				this.ViewState["selcat"] = this.Controls[2].Controls.IndexOf(link);
			}
		}

		// Token: 0x0601C82B RID: 116779 RVA: 0x009BD7BC File Offset: 0x009BB9BC
		private void OnSearchClick(object sender, EventArgs e)
		{
			this._catalogs = GalleryPart.GetDefaultCatalog(base.WebPartManager, this.Page, base.ParentToolPane.InCustomToolPane);
			if (this._catalogs == 0)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("NoAvailableCatalogs"));
			}
			this.ViewState["selcat"] = null;
			string text = ((this._searchTextBox.Text.Length > 255) ? this._searchTextBox.Text.Substring(0, 255) : this._searchTextBox.Text);
			if (!this.InBrowseMode)
			{
				ULS.SendTraceTag(943284785U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Verbose, "Usage: Gallery: searchtext: \"{0}\" catalog: {1}", new object[] { text, this._catalogs });
			}
			this._browsePanel.Visible = true;
			this._useNewKeywords = true;
			this.SearchWebParts();
		}

		// Token: 0x0601C82C RID: 116780 RVA: 0x009BD8A0 File Offset: 0x009BBAA0
		private void OnPreRender(object sender, EventArgs e)
		{
			if (!this._selectedCatalog)
			{
				if (this.ViewState["selcat"] != null)
				{
					SPLinkButton splinkButton = (SPLinkButton)this.Controls[2].Controls[(int)this.ViewState["selcat"]];
					this.SelectCatalog(splinkButton);
				}
				else
				{
					this.SelectCatalog(this._defaultLink);
				}
			}
			if (this._browsePanel.Visible && !base.ParentToolPane.InCustomToolPane)
			{
				SearchToolPart searchToolPart = this._searchParts[0];
				string text = ((this.ViewState["keywords"] == null) ? null : ((string)this.ViewState["keywords"]));
				this.AddResultCountToLink(this._pagePartsLink, searchToolPart.GetLibraryResultCount(SearchCatalogView.PageParts, text));
				this.AddResultCountToLink(this._siteLink, searchToolPart.GetLibraryResultCount(SearchCatalogView.SiteCatalog, text));
				if (GalleryPart.EnableVirtualServerCatalog(this.Page))
				{
					this.AddResultCountToLink(this._vsLink, searchToolPart.GetLibraryResultCount(SearchCatalogView.VirtualServer, text));
				}
				if (base.WebPartManager is SPWebPartManager && ((SPWebPartManager)base.WebPartManager).AllowGlobalCatalog)
				{
					this.AddResultCountToLink(this._awsLink, searchToolPart.GetLibraryResultCount(SearchCatalogView.OfficeNET, text));
				}
			}
			if (!this.InBrowseMode && Utility.BrowserIsIE(this.Page.Request.Browser))
			{
				string text2 = Utility.GenerateAttachEventScript("window", "onload", "new Function(\"document.getElementById('" + this._searchTextBox.ClientID + "').focus();\")");
				SPPageContentManager.RegisterStartupScript(this.Page, typeof(GalleryPart), "MSOGallery__focus", text2);
			}
			if (this._siteLink != null && this._searchParts[0].CatalogsToSearch == 1 && this._searchParts[0].ResultTable != null)
			{
				this._siteLink.OnClientClick = string.Concat(new string[]
				{
					"javascript:document.forms['",
					base.ParentToolPane.ParentForm.ClientID,
					"'].elements['",
					((SearchSTS)this._searchParts[0].ResultTable).FilterDropDown.UniqueID,
					"'].value='MSOGallery_",
					WebPartPageResource.GetString("AllItems"),
					"';"
				});
			}
		}

		// Token: 0x0601C82D RID: 116781 RVA: 0x009BDAF4 File Offset: 0x009BBCF4
		private void SearchWebParts()
		{
			try
			{
				foreach (SearchToolPart searchToolPart in this._searchParts)
				{
					searchToolPart.ResetFilteredCount();
					searchToolPart.Browse = this.InBrowseMode;
					searchToolPart.CatalogsToSearch = this._catalogs;
					if (this.InBrowseMode)
					{
						searchToolPart.BrowseWebParts(10, 0);
					}
					else
					{
						string text = (this._useNewKeywords ? ((this._searchTextBox.Text.Length > 255) ? this._searchTextBox.Text.Substring(0, 255) : this._searchTextBox.Text) : ((this.ViewState["keywords"] == null) ? null : ((string)this.ViewState["keywords"])));
						if (this.ViewState["keywords"] != null && text != (string)this.ViewState["keywords"])
						{
							searchToolPart.ResetCachedResultCounts();
						}
						searchToolPart.FindWebParts(text, 10, 0);
						this.ViewState["keywords"] = text;
					}
				}
			}
			catch (Exception ex)
			{
				if (ex is WebPartPageUserException || ex is SPException)
				{
					base.ParentToolPane.ErrorText = ex.Message;
				}
				else
				{
					base.ParentToolPane.ErrorText = WebPartPageResource.GetString("GenericErrorText");
				}
			}
		}

		// Token: 0x0601C82E RID: 116782 RVA: 0x009BDC74 File Offset: 0x009BBE74
		internal static bool EnableVirtualServerCatalog(Page wpp)
		{
			return true;
		}

		// Token: 0x04017C49 RID: 97353
		public const int MaxResults = 10;

		// Token: 0x04017C4A RID: 97354
		public const string GalleryPrefix = "MSOGallery_";

		// Token: 0x04017C4B RID: 97355
		internal const string CatalogHiddenFieldName = "MSOGallery_Catalog";

		// Token: 0x04017C4C RID: 97356
		private TextBox _searchTextBox;

		// Token: 0x04017C4D RID: 97357
		private SearchToolPart[] _searchParts;

		// Token: 0x04017C4E RID: 97358
		private Panel _browsePanel;

		// Token: 0x04017C4F RID: 97359
		private int _catalogs;

		// Token: 0x04017C50 RID: 97360
		private bool _selectedCatalog;

		// Token: 0x04017C51 RID: 97361
		private SPLinkButton _defaultLink;

		// Token: 0x04017C52 RID: 97362
		private SPLinkButton _pagePartsLink;

		// Token: 0x04017C53 RID: 97363
		internal SPLinkButton _siteLink;

		// Token: 0x04017C54 RID: 97364
		private SPLinkButton _awsLink;

		// Token: 0x04017C55 RID: 97365
		private SPLinkButton _vsLink;

		// Token: 0x04017C56 RID: 97366
		private bool _useNewKeywords;
	}
}
