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

namespace Microsoft.SharePoint.WebPartPages;

internal sealed class SearchToolPart : ToolPart, INamingContainer
{
	private const string _addButtonId = "addBtn";

	private SearchResultTable _resultTable;

	private int _catalogs;

	private DropDownList _zoneChooser;

	private bool _browse;

	private SPLinkButton _prevButton;

	private SPLinkButton _nextButton;

	private int _page;

	private PlaceHolder _footer;

	private string _countName = "slibcount";

	private Button _downLevelButton;

	private bool _registerClickEvent;

	private GalleryPart _gallery;

	private LiteralControl _countHolder = new LiteralControl();

	private SPWebPartManager SPWebPartManager => base.WebPartManager as SPWebPartManager;

	public GalleryPart Gallery
	{
		get
		{
			return _gallery;
		}
		set
		{
			_gallery = value;
		}
	}

	public bool Browse
	{
		get
		{
			return _browse;
		}
		set
		{
			_browse = value;
		}
	}

	public WebPartZone SelectedZone
	{
		get
		{
			if (_zoneChooser == null)
			{
				return null;
			}
			return base.WebPartManager.Zones[_zoneChooser.SelectedItem.Value] as WebPartZone;
		}
	}

	public int CatalogsToSearch
	{
		get
		{
			return _catalogs;
		}
		set
		{
			_catalogs = value;
			_resultTable = null;
			Controls.Clear();
			base.ChildControlsCreated = false;
			EnsureChildControls();
			Visible = _catalogs > 0;
		}
	}

	public int ResultCount => _resultTable.DisplayedResultCount;

	public SearchResultTable ResultTable => _resultTable;

	public SearchToolPart(int catalogs)
	{
		_catalogs = catalogs;
		Visible = _catalogs > 0;
		base.PreRender += OnSearchPreRender;
		ChromeType = PartChromeType.None;
	}

	protected override void CreateChildControls()
	{
		if (SPWebPartManager.IsDownLevelRender(Context))
		{
			if (SPWebPartManager.WebPartZones == null || SPWebPartManager.WebPartZones.Count < 1)
			{
				return;
			}
			_zoneChooser = ToolPane.CreateZoneDropdown(SPWebPartManager);
			_zoneChooser.ID = "MSOGallery_ZoneDD";
			Controls.Add(new LiteralControl("<table><tr><td><nobr>" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("AddTo")) + "</nobr></td><td>"));
			Controls.Add(_zoneChooser);
			Controls.Add(new LiteralControl("</td><td>"));
			_downLevelButton = new Button();
			_downLevelButton.Text = WebPartPageResource.GetString("Add");
			_downLevelButton.ID = "addBtn";
			_downLevelButton.CssClass = "UserButton";
			_downLevelButton.Click += base.ParentToolPane.OnApplyButtonClick;
			_downLevelButton.ToolTip = WebPartPageResource.GetString("AddToolTip");
			Controls.Add(_downLevelButton);
			_registerClickEvent = true;
			Controls.Add(new LiteralControl("</td></tr></table>"));
		}
		PlaceHolder placeHolder = new PlaceHolder();
		PlaceHolder placeHolder2 = new PlaceHolder();
		PlaceHolder placeHolder3 = new PlaceHolder();
		PlaceHolder placeHolder4 = new PlaceHolder();
		switch (CatalogsToSearch)
		{
		case 3:
			_resultTable = new SearchPageParts();
			placeHolder.Controls.Add(CreateResultPanel(_resultTable, "MSOGallery_PPPanel"));
			break;
		case 1:
			_resultTable = new SearchSTS();
			SPHttpUtility.HtmlEncode((SPWebPartManager.RootWeb == null) ? SPWebPartManager.Web.Title : SPWebPartManager.RootWeb.Title);
			placeHolder2.Controls.Add(CreateResultPanel(_resultTable, "MSOGallery_SitePanel"));
			break;
		case 2:
			if (!SPWebPartManager.AllowGlobalCatalog)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("AWSDisabled"));
			}
			_resultTable = new SearchAWS();
			placeHolder3.Controls.Add(CreateResultPanel(_resultTable, "MSOGallery_AWSPanel"));
			break;
		case 4:
			if (!GalleryPart.EnableVirtualServerCatalog(Page))
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("CannotAccessVirtualServerError"));
			}
			_resultTable = new SearchVirtualServer(base.Web);
			placeHolder4.Controls.Add(CreateResultPanel(_resultTable, "MSOGallery_VSPanel"));
			break;
		}
		Controls.Add(placeHolder);
		Controls.Add(placeHolder2);
		Controls.Add(placeHolder3);
		Controls.Add(placeHolder4);
		_footer = new PlaceHolder();
		LiteralControl child = new LiteralControl("<table cellspacing='0' cellpadding='0' border='0' style='padding-left:5;padding-right:5;border-width:0px;width:100%;'><tr><td valign='Bottom' colspan='2'><table class='UserSectionFooter' style='margin-top:3px'><tr><td width='33%'><nobr>");
		_footer.Controls.Add(child);
		_prevButton = new SPLinkButton();
		_prevButton.EnableViewState = false;
		_prevButton.ID = "MSOGallery_prev";
		_prevButton.Text = WebPartPageResource.GetString("Previous");
		_prevButton.Click += OnPrevClick;
		_prevButton.AccessKey = WebPartPageResource.GetString("PreviousAccelerator");
		_prevButton.Attributes["ondrag"] = "javascript:return false;";
		_footer.Controls.Add(_prevButton);
		LiteralControl child2 = new LiteralControl("</nobr></td><td align='center'  width='33%'><nobr>");
		LiteralControl child3 = new LiteralControl("</nobr></td><td width='33%' align='" + (Utility.IsBidiLocale(base.Web.Language) ? "left" : "right") + "'><nobr>");
		_footer.Controls.Add(child2);
		_footer.Controls.Add(_countHolder);
		_footer.Controls.Add(child3);
		_nextButton = new SPLinkButton();
		_nextButton.EnableViewState = false;
		_nextButton.ID = "MSOGallery_next";
		_nextButton.Text = WebPartPageResource.GetString("Next");
		_nextButton.Click += OnNextClick;
		_nextButton.AccessKey = WebPartPageResource.GetString("NextAccelerator");
		_nextButton.Attributes["ondrag"] = "javascript:return false;";
		_footer.Controls.Add(_nextButton);
		LiteralControl child4 = new LiteralControl("</nobr></td></tr></table></td></tr></table>");
		_footer.Controls.Add(child4);
		Controls.Add(_footer);
		base.CreateChildControls();
	}

	private void OnNextClick(object s, EventArgs e)
	{
		_page++;
	}

	private void OnPrevClick(object s, EventArgs e)
	{
		_page--;
	}

	private Control CreateResultPanel(SearchResultTable resultTable, string innerPanelID)
	{
		Panel panel = new Panel();
		panel.Attributes["id"] = innerPanelID;
		resultTable.ParentToolPane = base.ParentToolPane;
		panel.Controls.Add(resultTable);
		return panel;
	}

	public void FindWebParts(string keywords, int maxResults, int startAt)
	{
		EnsureChildControls();
		int num = _resultTable.FindWebParts(keywords, maxResults, startAt);
		if (CatalogsToSearch != 1)
		{
			ViewState[_countName + CatalogsToSearch] = num;
		}
		else
		{
			ViewState[_countName + CatalogsToSearch] = ((SearchSTS)_resultTable).UnfilteredCount;
			ViewState["filteredCount"] = num;
		}
		ViewState["dosearch"] = true;
	}

	public void BrowseWebParts(int maxResults, int startAt)
	{
		EnsureChildControls();
		int num = _resultTable.BrowseWebParts(maxResults, startAt);
		if (CatalogsToSearch != 1)
		{
			ViewState[_countName + CatalogsToSearch] = num;
		}
		else
		{
			ViewState[_countName + CatalogsToSearch] = ((SearchSTS)_resultTable).UnfilteredCount;
			ViewState["filteredCount"] = num;
		}
		ViewState["dosearch"] = true;
	}

	public sealed override void ApplyChanges()
	{
		AddSelectedWebParts();
	}

	private void AddSelectedWebParts()
	{
		try
		{
			EnsureChildControls();
			WebPartZone zone = (SPWebPartManager.IsDownLevelRender(Context) ? SelectedZone : base.ParentToolPane.SelectedZone);
			_resultTable.AddSelectedParts(zone, (SPWebPartManager)base.WebPartManager);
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
				base.ParentToolPane.ErrorText += ex.Message;
			}
			else
			{
				base.ParentToolPane.ErrorText += WebPartPageResource.GetString("GenericErrorText");
			}
		}
	}

	public override void RenderControl(HtmlTextWriter writer)
	{
		if (SPWebPartManager.IsDownLevelRender(Context) && _registerClickEvent)
		{
			string value = ((CatalogsToSearch != 2) ? ("javascript:this.disabled='true';" + Page.ClientScript.GetPostBackEventReference(_downLevelButton, "Click", registerForEventValidation: true) + ";") : ("javascript:if(MSOTlPn_EulaDisplay()){this.disabled='true';" + Page.ClientScript.GetPostBackEventReference(_downLevelButton, "Click", registerForEventValidation: true) + ";return true;}return false;"));
			_downLevelButton.Attributes["onclick"] = value;
		}
		base.RenderControl(writer);
	}

	private void OnSearchPreRender(object s, EventArgs e)
	{
		_resultTable.Visible = true;
		_footer.Visible = true;
		SPPageContentManager.RegisterHiddenField(Page, "MSOGallery_Catalog", SPHttpUtility.NoEncode(CatalogsToSearch.ToString()));
		if (CatalogsToSearch == 1)
		{
			SPPageContentManager.RegisterHiddenField(Page, "MSOGallery_FilterVisible", SPHttpUtility.NoEncode(SPRequestParameterUtility.GetValue<string>(Page.Request, "MSOGallery_FilterVisible", SPRequestParameterSource.Form)));
		}
		PerformFirstSearch();
		if (_page != 0)
		{
			int num = 0;
			if (_page < 0)
			{
				num = _resultTable.PreviousPage();
			}
			else if (_page > 0)
			{
				num = _resultTable.NextPage();
			}
			if (CatalogsToSearch == 1)
			{
				ViewState[_countName + CatalogsToSearch] = ((SearchSTS)_resultTable).UnfilteredCount;
			}
			else
			{
				ViewState[_countName + CatalogsToSearch] = num;
			}
		}
		int num2 = _resultTable.AdjustResultsIfNeeded();
		if (num2 != -1)
		{
			ViewState["filteredCount"] = num2;
		}
		else if (ViewState[_countName + CatalogsToSearch] != null && ViewState["filteredCount"] == null)
		{
			ViewState["filteredCount"] = (int)ViewState[_countName + CatalogsToSearch];
		}
		if (_resultTable.FirstResultIndex < 1)
		{
			_prevButton.Visible = false;
		}
		if (!_resultTable.MoreResults)
		{
			_nextButton.Visible = false;
		}
		if (num2 == -1 && ViewState["filteredCount"] != null)
		{
			num2 = (int)ViewState["filteredCount"];
		}
		if (num2 > 0)
		{
			_countHolder.Text = WebPartPageResource.GetString("ResultCount", _resultTable.FirstResultIndex + 1, Math.Min(_resultTable.FirstResultIndex + 10, num2), num2);
		}
		if (Browse && CatalogsToSearch == 1 && !base.ParentToolPane.InCustomToolPane)
		{
			Gallery.AddResultCountToLink(Gallery._siteLink, (int)ViewState[_countName + 1]);
		}
		if (SPWebPartManager.IsDownLevelRender(Context))
		{
			Control control = FindControl("addBtn");
			_zoneChooser.Enabled = ResultCount > 0;
			((Button)control).Enabled = ResultCount > 0;
		}
		else
		{
			base.ParentToolPane.ZoneChooser.Enabled = ResultCount > 0;
		}
	}

	private void PerformFirstSearch()
	{
		EnsureChildControls();
		if (ViewState["dosearch"] == null || !(bool)ViewState["dosearch"])
		{
			if (Browse)
			{
				BrowseWebParts(10, 0);
				return;
			}
			_resultTable.Visible = false;
			_footer.Visible = false;
		}
	}

	public int GetLibraryResultCount(SearchCatalogView catalog, string keywords)
	{
		if (!Browse && (ViewState["dosearch"] == null || !(bool)ViewState["dosearch"]) && ((ViewState["keywords"] != null && string.Compare(keywords, (string)ViewState["keywords"], ignoreCase: false, CultureInfo.CurrentUICulture) != 0) || (ViewState["keywords"] == null && keywords != null && keywords.Length > 0)))
		{
			ViewState[_countName + 1] = null;
			ViewState[_countName + 2] = null;
			ViewState[_countName + 4] = null;
		}
		PerformFirstSearch();
		if (!base.ParentToolPane.InCustomToolPane && catalog == SearchCatalogView.PageParts)
		{
			SearchPageParts searchPageParts = null;
			try
			{
				searchPageParts = new SearchPageParts();
				Controls.Add(searchPageParts);
				return Browse ? searchPageParts.BrowseWebParts(0, 0) : searchPageParts.FindWebParts(keywords, 0, 0);
			}
			catch (Exception)
			{
				return 0;
			}
			finally
			{
				Controls.Remove(searchPageParts);
			}
		}
		if (CatalogsToSearch != 1 && ViewState[_countName + 1] == null)
		{
			SearchSTS searchSTS = null;
			try
			{
				searchSTS = new SearchSTS();
				Controls.Add(searchSTS);
				if (Browse)
				{
					searchSTS.BrowseWebParts(0, 0);
				}
				else
				{
					searchSTS.FindWebParts(keywords, 0, 0);
				}
				ViewState[_countName + 1] = searchSTS.UnfilteredCount;
			}
			catch (Exception)
			{
				ViewState[_countName + 1] = 0;
			}
			finally
			{
				Controls.Remove(searchSTS);
			}
		}
		if (CatalogsToSearch != 4)
		{
			SearchVirtualServer searchVirtualServer = null;
			try
			{
				searchVirtualServer = new SearchVirtualServer(SPWebPartManager.Web);
				Controls.Add(searchVirtualServer);
				ViewState[_countName + 4] = (Browse ? searchVirtualServer.BrowseWebParts(0, 0) : searchVirtualServer.FindWebParts(keywords, 0, 0));
			}
			catch (Exception)
			{
				ViewState[_countName + 4] = 0;
			}
			finally
			{
				Controls.Remove(searchVirtualServer);
			}
		}
		if (SPWebPartManager.AllowGlobalCatalog && CatalogsToSearch != 2 && ViewState[_countName + 2] == null)
		{
			SearchAWS searchAWS = null;
			try
			{
				searchAWS = new SearchAWS();
				Controls.Add(searchAWS);
				ViewState[_countName + 2] = (Browse ? searchAWS.BrowseWebParts(0, 0) : searchAWS.FindWebParts(keywords, 0, 0));
			}
			catch (Exception)
			{
				ViewState[_countName + 2] = 0;
			}
			finally
			{
				Controls.Remove(searchAWS);
			}
		}
		if (!Browse)
		{
			ViewState["keywords"] = keywords;
		}
		object obj = ViewState[_countName + (int)catalog];
		if (obj == null)
		{
			return 0;
		}
		return (int)obj;
	}

	public void ResetFilteredCount()
	{
		ViewState["filteredCount"] = null;
	}

	public void ResetCachedResultCounts()
	{
		ViewState[_countName + 1] = null;
		ViewState[_countName + 2] = null;
		ViewState[_countName + 4] = null;
	}
}
