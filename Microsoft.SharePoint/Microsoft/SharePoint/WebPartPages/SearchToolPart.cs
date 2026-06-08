using System;
using System.Globalization;
using System.IO;
using System.Security;
using System.Security.Policy;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002ECD RID: 11981
	internal sealed class SearchToolPart : ToolPart, INamingContainer
	{
		// Token: 0x170095E2 RID: 38370
		// (get) Token: 0x0601CF86 RID: 118662 RVA: 0x009E8764 File Offset: 0x009E6964
		private SPWebPartManager SPWebPartManager
		{
			get
			{
				return base.WebPartManager as SPWebPartManager;
			}
		}

		// Token: 0x170095E3 RID: 38371
		// (get) Token: 0x0601CF87 RID: 118663 RVA: 0x009E8771 File Offset: 0x009E6971
		// (set) Token: 0x0601CF88 RID: 118664 RVA: 0x009E8779 File Offset: 0x009E6979
		public GalleryPart Gallery
		{
			get
			{
				return this._gallery;
			}
			set
			{
				this._gallery = value;
			}
		}

		// Token: 0x170095E4 RID: 38372
		// (get) Token: 0x0601CF89 RID: 118665 RVA: 0x009E8782 File Offset: 0x009E6982
		// (set) Token: 0x0601CF8A RID: 118666 RVA: 0x009E878A File Offset: 0x009E698A
		public bool Browse
		{
			get
			{
				return this._browse;
			}
			set
			{
				this._browse = value;
			}
		}

		// Token: 0x170095E5 RID: 38373
		// (get) Token: 0x0601CF8B RID: 118667 RVA: 0x009E8793 File Offset: 0x009E6993
		public WebPartZone SelectedZone
		{
			get
			{
				if (this._zoneChooser == null)
				{
					return null;
				}
				return base.WebPartManager.Zones[this._zoneChooser.SelectedItem.Value] as WebPartZone;
			}
		}

		// Token: 0x170095E6 RID: 38374
		// (get) Token: 0x0601CF8C RID: 118668 RVA: 0x009E87C4 File Offset: 0x009E69C4
		// (set) Token: 0x0601CF8D RID: 118669 RVA: 0x009E87CC File Offset: 0x009E69CC
		public int CatalogsToSearch
		{
			get
			{
				return this._catalogs;
			}
			set
			{
				this._catalogs = value;
				this._resultTable = null;
				this.Controls.Clear();
				base.ChildControlsCreated = false;
				this.EnsureChildControls();
				this.Visible = this._catalogs > 0;
			}
		}

		// Token: 0x170095E7 RID: 38375
		// (get) Token: 0x0601CF8E RID: 118670 RVA: 0x009E8803 File Offset: 0x009E6A03
		public int ResultCount
		{
			get
			{
				return this._resultTable.DisplayedResultCount;
			}
		}

		// Token: 0x170095E8 RID: 38376
		// (get) Token: 0x0601CF8F RID: 118671 RVA: 0x009E8810 File Offset: 0x009E6A10
		public SearchResultTable ResultTable
		{
			get
			{
				return this._resultTable;
			}
		}

		// Token: 0x0601CF90 RID: 118672 RVA: 0x009E8818 File Offset: 0x009E6A18
		public SearchToolPart(int catalogs)
		{
			this._catalogs = catalogs;
			this.Visible = this._catalogs > 0;
			base.PreRender += this.OnSearchPreRender;
			this.ChromeType = PartChromeType.None;
		}

		// Token: 0x0601CF91 RID: 118673 RVA: 0x009E8870 File Offset: 0x009E6A70
		protected override void CreateChildControls()
		{
			if (SPWebPartManager.IsDownLevelRender(this.Context))
			{
				if (this.SPWebPartManager.WebPartZones == null || this.SPWebPartManager.WebPartZones.Count < 1)
				{
					return;
				}
				this._zoneChooser = ToolPane.CreateZoneDropdown(this.SPWebPartManager);
				this._zoneChooser.ID = "MSOGallery_ZoneDD";
				this.Controls.Add(new LiteralControl("<table><tr><td><nobr>" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("AddTo")) + "</nobr></td><td>"));
				this.Controls.Add(this._zoneChooser);
				this.Controls.Add(new LiteralControl("</td><td>"));
				this._downLevelButton = new Button();
				this._downLevelButton.Text = WebPartPageResource.GetString("Add");
				this._downLevelButton.ID = "addBtn";
				this._downLevelButton.CssClass = "UserButton";
				this._downLevelButton.Click += base.ParentToolPane.OnApplyButtonClick;
				this._downLevelButton.ToolTip = WebPartPageResource.GetString("AddToolTip");
				this.Controls.Add(this._downLevelButton);
				this._registerClickEvent = true;
				this.Controls.Add(new LiteralControl("</td></tr></table>"));
			}
			PlaceHolder placeHolder = new PlaceHolder();
			PlaceHolder placeHolder2 = new PlaceHolder();
			PlaceHolder placeHolder3 = new PlaceHolder();
			PlaceHolder placeHolder4 = new PlaceHolder();
			switch (this.CatalogsToSearch)
			{
			case 1:
				this._resultTable = new SearchSTS();
				SPHttpUtility.HtmlEncode((this.SPWebPartManager.RootWeb == null) ? this.SPWebPartManager.Web.Title : this.SPWebPartManager.RootWeb.Title);
				placeHolder2.Controls.Add(this.CreateResultPanel(this._resultTable, "MSOGallery_SitePanel"));
				break;
			case 2:
				if (!this.SPWebPartManager.AllowGlobalCatalog)
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("AWSDisabled"));
				}
				this._resultTable = new SearchAWS();
				placeHolder3.Controls.Add(this.CreateResultPanel(this._resultTable, "MSOGallery_AWSPanel"));
				break;
			case 3:
				this._resultTable = new SearchPageParts();
				placeHolder.Controls.Add(this.CreateResultPanel(this._resultTable, "MSOGallery_PPPanel"));
				break;
			case 4:
				if (!GalleryPart.EnableVirtualServerCatalog(this.Page))
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("CannotAccessVirtualServerError"));
				}
				this._resultTable = new SearchVirtualServer(base.Web);
				placeHolder4.Controls.Add(this.CreateResultPanel(this._resultTable, "MSOGallery_VSPanel"));
				break;
			}
			this.Controls.Add(placeHolder);
			this.Controls.Add(placeHolder2);
			this.Controls.Add(placeHolder3);
			this.Controls.Add(placeHolder4);
			this._footer = new PlaceHolder();
			LiteralControl literalControl = new LiteralControl("<table cellspacing='0' cellpadding='0' border='0' style='padding-left:5;padding-right:5;border-width:0px;width:100%;'><tr><td valign='Bottom' colspan='2'><table class='UserSectionFooter' style='margin-top:3px'><tr><td width='33%'><nobr>");
			this._footer.Controls.Add(literalControl);
			this._prevButton = new SPLinkButton();
			this._prevButton.EnableViewState = false;
			this._prevButton.ID = "MSOGallery_prev";
			this._prevButton.Text = WebPartPageResource.GetString("Previous");
			this._prevButton.Click += this.OnPrevClick;
			this._prevButton.AccessKey = WebPartPageResource.GetString("PreviousAccelerator");
			this._prevButton.Attributes["ondrag"] = "javascript:return false;";
			this._footer.Controls.Add(this._prevButton);
			LiteralControl literalControl2 = new LiteralControl("</nobr></td><td align='center'  width='33%'><nobr>");
			LiteralControl literalControl3 = new LiteralControl("</nobr></td><td width='33%' align='" + (Utility.IsBidiLocale(base.Web.Language) ? "left" : "right") + "'><nobr>");
			this._footer.Controls.Add(literalControl2);
			this._footer.Controls.Add(this._countHolder);
			this._footer.Controls.Add(literalControl3);
			this._nextButton = new SPLinkButton();
			this._nextButton.EnableViewState = false;
			this._nextButton.ID = "MSOGallery_next";
			this._nextButton.Text = WebPartPageResource.GetString("Next");
			this._nextButton.Click += this.OnNextClick;
			this._nextButton.AccessKey = WebPartPageResource.GetString("NextAccelerator");
			this._nextButton.Attributes["ondrag"] = "javascript:return false;";
			this._footer.Controls.Add(this._nextButton);
			LiteralControl literalControl4 = new LiteralControl("</nobr></td></tr></table></td></tr></table>");
			this._footer.Controls.Add(literalControl4);
			this.Controls.Add(this._footer);
			base.CreateChildControls();
		}

		// Token: 0x0601CF92 RID: 118674 RVA: 0x009E8D54 File Offset: 0x009E6F54
		private void OnNextClick(object s, EventArgs e)
		{
			this._page++;
		}

		// Token: 0x0601CF93 RID: 118675 RVA: 0x009E8D64 File Offset: 0x009E6F64
		private void OnPrevClick(object s, EventArgs e)
		{
			this._page--;
		}

		// Token: 0x0601CF94 RID: 118676 RVA: 0x009E8D74 File Offset: 0x009E6F74
		private Control CreateResultPanel(SearchResultTable resultTable, string innerPanelID)
		{
			Panel panel = new Panel();
			panel.Attributes["id"] = innerPanelID;
			resultTable.ParentToolPane = base.ParentToolPane;
			panel.Controls.Add(resultTable);
			return panel;
		}

		// Token: 0x0601CF95 RID: 118677 RVA: 0x009E8DB4 File Offset: 0x009E6FB4
		public void FindWebParts(string keywords, int maxResults, int startAt)
		{
			this.EnsureChildControls();
			int num = this._resultTable.FindWebParts(keywords, maxResults, startAt);
			if (this.CatalogsToSearch != 1)
			{
				this.ViewState[this._countName + this.CatalogsToSearch] = num;
			}
			else
			{
				this.ViewState[this._countName + this.CatalogsToSearch] = ((SearchSTS)this._resultTable).UnfilteredCount;
				this.ViewState["filteredCount"] = num;
			}
			this.ViewState["dosearch"] = true;
		}

		// Token: 0x0601CF96 RID: 118678 RVA: 0x009E8E6C File Offset: 0x009E706C
		public void BrowseWebParts(int maxResults, int startAt)
		{
			this.EnsureChildControls();
			int num = this._resultTable.BrowseWebParts(maxResults, startAt);
			if (this.CatalogsToSearch != 1)
			{
				this.ViewState[this._countName + this.CatalogsToSearch] = num;
			}
			else
			{
				this.ViewState[this._countName + this.CatalogsToSearch] = ((SearchSTS)this._resultTable).UnfilteredCount;
				this.ViewState["filteredCount"] = num;
			}
			this.ViewState["dosearch"] = true;
		}

		// Token: 0x0601CF97 RID: 118679 RVA: 0x009E8F21 File Offset: 0x009E7121
		public sealed override void ApplyChanges()
		{
			this.AddSelectedWebParts();
		}

		// Token: 0x0601CF98 RID: 118680 RVA: 0x009E8F2C File Offset: 0x009E712C
		private void AddSelectedWebParts()
		{
			try
			{
				this.EnsureChildControls();
				WebPartZone webPartZone;
				if (!SPWebPartManager.IsDownLevelRender(this.Context))
				{
					webPartZone = base.ParentToolPane.SelectedZone;
				}
				else
				{
					webPartZone = this.SelectedZone;
				}
				this._resultTable.AddSelectedParts(webPartZone, (SPWebPartManager)base.WebPartManager);
			}
			catch (Exception ex)
			{
				base.ParentToolPane.ErrorText = WebPartPageResource.GetString("WebPartAdderError") + "  ";
				if (ex is SecurityException || ex is PolicyException)
				{
					throw;
				}
				if (ex is WebPartPageUserException || ex is SPException || ex is FileLoadException)
				{
					ToolPane parentToolPane = base.ParentToolPane;
					parentToolPane.ErrorText += ex.Message;
				}
				else
				{
					ToolPane parentToolPane2 = base.ParentToolPane;
					parentToolPane2.ErrorText += WebPartPageResource.GetString("GenericErrorText");
				}
			}
		}

		// Token: 0x0601CF99 RID: 118681 RVA: 0x009E9018 File Offset: 0x009E7218
		public override void RenderControl(HtmlTextWriter writer)
		{
			if (SPWebPartManager.IsDownLevelRender(this.Context) && this._registerClickEvent)
			{
				string text;
				if (this.CatalogsToSearch == 2)
				{
					text = "javascript:if(MSOTlPn_EulaDisplay()){this.disabled='true';" + this.Page.ClientScript.GetPostBackEventReference(this._downLevelButton, "Click", true) + ";return true;}return false;";
				}
				else
				{
					text = "javascript:this.disabled='true';" + this.Page.ClientScript.GetPostBackEventReference(this._downLevelButton, "Click", true) + ";";
				}
				this._downLevelButton.Attributes["onclick"] = text;
			}
			base.RenderControl(writer);
		}

		// Token: 0x0601CF9A RID: 118682 RVA: 0x009E90C0 File Offset: 0x009E72C0
		private void OnSearchPreRender(object s, EventArgs e)
		{
			this._resultTable.Visible = true;
			this._footer.Visible = true;
			SPPageContentManager.RegisterHiddenField(this.Page, "MSOGallery_Catalog", SPHttpUtility.NoEncode(this.CatalogsToSearch.ToString()));
			if (this.CatalogsToSearch == 1)
			{
				SPPageContentManager.RegisterHiddenField(this.Page, "MSOGallery_FilterVisible", SPHttpUtility.NoEncode(SPRequestParameterUtility.GetValue<string>(this.Page.Request, "MSOGallery_FilterVisible", SPRequestParameterSource.Form)));
			}
			this.PerformFirstSearch();
			if (this._page != 0)
			{
				int num = 0;
				if (this._page < 0)
				{
					num = this._resultTable.PreviousPage();
				}
				else if (this._page > 0)
				{
					num = this._resultTable.NextPage();
				}
				if (this.CatalogsToSearch == 1)
				{
					this.ViewState[this._countName + this.CatalogsToSearch] = ((SearchSTS)this._resultTable).UnfilteredCount;
				}
				else
				{
					this.ViewState[this._countName + this.CatalogsToSearch] = num;
				}
			}
			int num2 = this._resultTable.AdjustResultsIfNeeded();
			if (num2 != -1)
			{
				this.ViewState["filteredCount"] = num2;
			}
			else if (this.ViewState[this._countName + this.CatalogsToSearch] != null && this.ViewState["filteredCount"] == null)
			{
				this.ViewState["filteredCount"] = (int)this.ViewState[this._countName + this.CatalogsToSearch];
			}
			if (this._resultTable.FirstResultIndex < 1)
			{
				this._prevButton.Visible = false;
			}
			if (!this._resultTable.MoreResults)
			{
				this._nextButton.Visible = false;
			}
			if (num2 == -1 && this.ViewState["filteredCount"] != null)
			{
				num2 = (int)this.ViewState["filteredCount"];
			}
			if (num2 > 0)
			{
				this._countHolder.Text = WebPartPageResource.GetString("ResultCount", new object[]
				{
					this._resultTable.FirstResultIndex + 1,
					Math.Min(this._resultTable.FirstResultIndex + 10, num2),
					num2
				});
			}
			if (this.Browse && this.CatalogsToSearch == 1 && !base.ParentToolPane.InCustomToolPane)
			{
				this.Gallery.AddResultCountToLink(this.Gallery._siteLink, (int)this.ViewState[this._countName + 1]);
			}
			if (SPWebPartManager.IsDownLevelRender(this.Context))
			{
				Control control = this.FindControl("addBtn");
				this._zoneChooser.Enabled = this.ResultCount > 0;
				((Button)control).Enabled = this.ResultCount > 0;
				return;
			}
			base.ParentToolPane.ZoneChooser.Enabled = this.ResultCount > 0;
		}

		// Token: 0x0601CF9B RID: 118683 RVA: 0x009E93EC File Offset: 0x009E75EC
		private void PerformFirstSearch()
		{
			this.EnsureChildControls();
			if (this.ViewState["dosearch"] == null || !(bool)this.ViewState["dosearch"])
			{
				if (this.Browse)
				{
					this.BrowseWebParts(10, 0);
					return;
				}
				this._resultTable.Visible = false;
				this._footer.Visible = false;
			}
		}

		// Token: 0x0601CF9C RID: 118684 RVA: 0x009E9454 File Offset: 0x009E7654
		public int GetLibraryResultCount(SearchCatalogView catalog, string keywords)
		{
			if (!this.Browse && (this.ViewState["dosearch"] == null || !(bool)this.ViewState["dosearch"]) && ((this.ViewState["keywords"] != null && string.Compare(keywords, (string)this.ViewState["keywords"], false, CultureInfo.CurrentUICulture) != 0) || (this.ViewState["keywords"] == null && keywords != null && keywords.Length > 0)))
			{
				this.ViewState[this._countName + 1] = null;
				this.ViewState[this._countName + 2] = null;
				this.ViewState[this._countName + 4] = null;
			}
			this.PerformFirstSearch();
			if (!base.ParentToolPane.InCustomToolPane && catalog == SearchCatalogView.PageParts)
			{
				SearchPageParts searchPageParts = null;
				try
				{
					searchPageParts = new SearchPageParts();
					this.Controls.Add(searchPageParts);
					return this.Browse ? searchPageParts.BrowseWebParts(0, 0) : searchPageParts.FindWebParts(keywords, 0, 0);
				}
				catch (Exception)
				{
					return 0;
				}
				finally
				{
					this.Controls.Remove(searchPageParts);
				}
			}
			if (this.CatalogsToSearch != 1 && this.ViewState[this._countName + 1] == null)
			{
				SearchSTS searchSTS = null;
				try
				{
					searchSTS = new SearchSTS();
					this.Controls.Add(searchSTS);
					if (this.Browse)
					{
						searchSTS.BrowseWebParts(0, 0);
					}
					else
					{
						searchSTS.FindWebParts(keywords, 0, 0);
					}
					this.ViewState[this._countName + 1] = searchSTS.UnfilteredCount;
				}
				catch (Exception)
				{
					this.ViewState[this._countName + 1] = 0;
				}
				finally
				{
					this.Controls.Remove(searchSTS);
				}
			}
			if (this.CatalogsToSearch != 4)
			{
				SearchVirtualServer searchVirtualServer = null;
				try
				{
					searchVirtualServer = new SearchVirtualServer(this.SPWebPartManager.Web);
					this.Controls.Add(searchVirtualServer);
					this.ViewState[this._countName + 4] = (this.Browse ? searchVirtualServer.BrowseWebParts(0, 0) : searchVirtualServer.FindWebParts(keywords, 0, 0));
				}
				catch (Exception)
				{
					this.ViewState[this._countName + 4] = 0;
				}
				finally
				{
					this.Controls.Remove(searchVirtualServer);
				}
			}
			if (this.SPWebPartManager.AllowGlobalCatalog && this.CatalogsToSearch != 2 && this.ViewState[this._countName + 2] == null)
			{
				SearchAWS searchAWS = null;
				try
				{
					searchAWS = new SearchAWS();
					this.Controls.Add(searchAWS);
					this.ViewState[this._countName + 2] = (this.Browse ? searchAWS.BrowseWebParts(0, 0) : searchAWS.FindWebParts(keywords, 0, 0));
				}
				catch (Exception)
				{
					this.ViewState[this._countName + 2] = 0;
				}
				finally
				{
					this.Controls.Remove(searchAWS);
				}
			}
			if (!this.Browse)
			{
				this.ViewState["keywords"] = keywords;
			}
			object obj = this.ViewState[this._countName + (int)catalog];
			if (obj == null)
			{
				return 0;
			}
			return (int)obj;
		}

		// Token: 0x0601CF9D RID: 118685 RVA: 0x009E986C File Offset: 0x009E7A6C
		public void ResetFilteredCount()
		{
			this.ViewState["filteredCount"] = null;
		}

		// Token: 0x0601CF9E RID: 118686 RVA: 0x009E9880 File Offset: 0x009E7A80
		public void ResetCachedResultCounts()
		{
			this.ViewState[this._countName + 1] = null;
			this.ViewState[this._countName + 2] = null;
			this.ViewState[this._countName + 4] = null;
		}

		// Token: 0x040181C5 RID: 98757
		private const string _addButtonId = "addBtn";

		// Token: 0x040181C6 RID: 98758
		private SearchResultTable _resultTable;

		// Token: 0x040181C7 RID: 98759
		private int _catalogs;

		// Token: 0x040181C8 RID: 98760
		private DropDownList _zoneChooser;

		// Token: 0x040181C9 RID: 98761
		private bool _browse;

		// Token: 0x040181CA RID: 98762
		private SPLinkButton _prevButton;

		// Token: 0x040181CB RID: 98763
		private SPLinkButton _nextButton;

		// Token: 0x040181CC RID: 98764
		private int _page;

		// Token: 0x040181CD RID: 98765
		private PlaceHolder _footer;

		// Token: 0x040181CE RID: 98766
		private string _countName = "slibcount";

		// Token: 0x040181CF RID: 98767
		private Button _downLevelButton;

		// Token: 0x040181D0 RID: 98768
		private bool _registerClickEvent;

		// Token: 0x040181D1 RID: 98769
		private GalleryPart _gallery;

		// Token: 0x040181D2 RID: 98770
		private LiteralControl _countHolder = new LiteralControl();
	}
}
