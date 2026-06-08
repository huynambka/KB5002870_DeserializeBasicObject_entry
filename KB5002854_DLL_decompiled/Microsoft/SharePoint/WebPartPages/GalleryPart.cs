using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages;

internal sealed class GalleryPart : ToolPart, INamingContainer
{
	public const int MaxResults = 10;

	public const string GalleryPrefix = "MSOGallery_";

	internal const string CatalogHiddenFieldName = "MSOGallery_Catalog";

	private TextBox _searchTextBox;

	private SearchToolPart[] _searchParts;

	private Panel _browsePanel;

	private int _catalogs;

	private bool _selectedCatalog;

	private SPLinkButton _defaultLink;

	private SPLinkButton _pagePartsLink;

	internal SPLinkButton _siteLink;

	private SPLinkButton _awsLink;

	private SPLinkButton _vsLink;

	private bool _useNewKeywords;

	private bool InBrowseMode => base.WebPartManager.DisplayMode == WebPartManager.CatalogDisplayMode;

	public GalleryPart(SearchToolPart[] searchParts)
	{
		_searchParts = searchParts;
		SearchToolPart[] searchParts2 = _searchParts;
		foreach (SearchToolPart searchToolPart in searchParts2)
		{
			searchToolPart.Gallery = this;
		}
		ChromeType = PartChromeType.None;
		base.PreRender += OnPreRender;
	}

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
			else if (EnableVirtualServerCatalog(page) && (num2 == 0 || num2 == 4))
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

	public static SearchToolPart[] CreateSearchToolParts(WebPartManager webPartManager, Page page, bool freshStart, bool inCustomToolPane)
	{
		SearchToolPart[] array = new SearchToolPart[1];
		int num = GetDefaultCatalog(webPartManager, page, inCustomToolPane);
		if (num == 0)
		{
			throw new WebPartPageUserException(WebPartPageResource.GetString("NoAvailableCatalogs"));
		}
		if (!freshStart)
		{
			int? num2 = SPRequestParameterUtility.TryGetValue<int?>(page.Request, "MSOGallery_Catalog", SPRequestParameterSource.Form);
			if (num2.HasValue)
			{
				num = num2.Value;
			}
		}
		array[0] = new SearchToolPart(num);
		return array;
	}

	protected override void CreateChildControls()
	{
		SPControl.GetContextSite(Context);
		string text = string.Empty;
		if (base.WebPartManager is SPWebPartManager)
		{
			SPWebPartManager sPWebPartManager = base.WebPartManager as SPWebPartManager;
			text = ((sPWebPartManager.RootWeb == null) ? sPWebPartManager.Web.Title : sPWebPartManager.RootWeb.Title);
		}
		SearchToolPart[] searchParts = _searchParts;
		foreach (SearchToolPart searchToolPart in searchParts)
		{
			searchToolPart.Browse = InBrowseMode;
		}
		Controls.Add(new LiteralControl("<div class='UserGeneric' style='padding-top:4px;padding-bottom:0px'>"));
		Panel panel = new Panel();
		panel.Attributes["id"] = "MSOGallery_SearchPanel";
		LiteralControl literalControl = new LiteralControl(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("SearchText")) + "<br />");
		if (Utility.BrowserIsIE(Page.Request.Browser))
		{
			literalControl.Text += "<nobr>";
		}
		panel.Controls.Add(literalControl);
		_searchTextBox = new TextBox();
		_searchTextBox.ID = "MSOGallery_SearchBox";
		int num = (base.ParentToolPane.InCustomToolPane ? 130 : 180);
		_searchTextBox.Width = Unit.Pixel(Utility.IsToolPaneMaximized(Page) ? (num + Utility.ChangeInToolPaneWidthWhenMaximized) : num);
		_searchTextBox.Attributes["ms-TlPnWiden"] = "true";
		_searchTextBox.ToolTip = WebPartPageResource.GetString("SearchTextToolTip");
		_searchTextBox.CssClass = "UserInput";
		_searchTextBox.MaxLength = 255;
		panel.Controls.Add(_searchTextBox);
		panel.Controls.Add(new LiteralControl("&#160;&#160;"));
		if (Utility.BrowserIsIE(Page.Request.Browser))
		{
			panel.Controls.Add(new LiteralControl("<input type='text' style='display:none' />"));
		}
		Button button = new Button();
		button.ID = "MSOGallery_SearchBtn";
		button.Text = WebPartPageResource.GetString("Go");
		button.Click += OnSearchClick;
		button.CssClass = "UserButton";
		panel.Controls.Add(button);
		LiteralControl literalControl2 = new LiteralControl("<br/><span class=\"ms-italic\">(" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("SearchAcross")) + ")</span><p></p>");
		if (Utility.BrowserIsIE(Page.Request.Browser))
		{
			literalControl2.Text = "</nobr>" + literalControl2.Text;
		}
		panel.Controls.Add(literalControl2);
		panel.Visible = !InBrowseMode;
		Controls.Add(panel);
		_browsePanel = new Panel();
		_browsePanel.Attributes["id"] = "MSOGallery_BrowsePanel";
		_browsePanel.Controls.Add(new LiteralControl("<div class='UserSectionHead'>"));
		_browsePanel.Controls.Add(new LiteralControl(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("BrowseIntro"))));
		_browsePanel.Controls.Add(new LiteralControl("</div>"));
		_browsePanel.Controls.Add(new LiteralControl("<div " + (base.ParentToolPane.InCustomToolPane ? ">" : "class='UserSectionBody'>")));
		_browsePanel.Controls.Add(new LiteralControl("<table border='0' cellpadding='0' cellspacing='3px' " + ((base.ParentToolPane.InCustomToolPane || !Utility.BrowserIsIE60OrAbove(Page.Request.Browser)) ? ">" : "style='width:100%'>")));
		if (!base.ParentToolPane.InCustomToolPane)
		{
			_pagePartsLink = CreateBrowseLink(WebPartPageResource.GetString("SPCatalog"), OnPagePartsClick, "MSOGallery_Spl");
		}
		_siteLink = CreateBrowseLink(WebPartPageResource.GetString("Catalog", text), OnSiteClick, "MSOGallery_Wsl");
		if (EnableVirtualServerCatalog(Page))
		{
			_vsLink = CreateBrowseLink(WebPartPageResource.GetString("VirtualServerLibrary"), OnVirtualServerClick, "MSOGallery_Vsl");
		}
		if (base.WebPartManager is SPWebPartManager && ((SPWebPartManager)base.WebPartManager).AllowGlobalCatalog)
		{
			_awsLink = CreateBrowseLink(WebPartPageResource.GetString("AWSCatalog"), OnAWSClick, "MSOGallery_Ol");
		}
		switch (GetDefaultCatalog(base.WebPartManager, Page, base.ParentToolPane.InCustomToolPane))
		{
		case 1:
			_defaultLink = _siteLink;
			break;
		case 2:
			_defaultLink = _awsLink;
			break;
		case 3:
			_defaultLink = _pagePartsLink;
			break;
		case 4:
			_defaultLink = _vsLink;
			break;
		}
		_browsePanel.Visible = InBrowseMode;
		_browsePanel.Controls.Add(new LiteralControl("</table>"));
		_browsePanel.Controls.Add(new LiteralControl("</div>"));
		Controls.Add(_browsePanel);
		Controls.Add(new LiteralControl("</div>"));
		base.CreateChildControls();
	}

	private SPLinkButton CreateBrowseLink(string caption, EventHandler onclick, string clientId)
	{
		SPLinkButton sPLinkButton = new SPLinkButton();
		sPLinkButton.EnableViewState = false;
		sPLinkButton.Click += onclick;
		sPLinkButton.ID = clientId;
		sPLinkButton.Attributes["ondrag"] = "javascript:return false";
		if (SPWebPartManager.IsDownLevelRender(Context))
		{
			sPLinkButton.Text = Utility.FakeHTMLEllipsis(caption, 30);
			_browsePanel.Controls.Add(new LiteralControl(SPHttpUtility.NoEncode("<tr><td class='UserCell'><nobr>")));
			_browsePanel.Controls.Add(sPLinkButton);
			_browsePanel.Controls.Add(new LiteralControl(SPHttpUtility.NoEncode("</nobr></td></tr>")));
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
			HtmlGenericControl child = new HtmlGenericControl("span");
			sPLinkButton.Controls.Add(new LiteralControl(SPHttpUtility.NoEncode("<table class='UserCell' border='0' cellpadding='0' cellspacing='0' style='width:100%'><tr><td><nobr>")));
			sPLinkButton.Controls.Add(htmlGenericControl);
			sPLinkButton.Controls.Add(new LiteralControl(SPHttpUtility.NoEncode("</nobr></td><td style='width:35px'><nobr>")));
			sPLinkButton.Controls.Add(child);
			sPLinkButton.Controls.Add(new LiteralControl(SPHttpUtility.NoEncode("</nobr></td></tr></table>")));
			_browsePanel.Controls.Add(new LiteralControl(SPHttpUtility.NoEncode("<tr><td>")));
			_browsePanel.Controls.Add(sPLinkButton);
			_browsePanel.Controls.Add(new LiteralControl(SPHttpUtility.NoEncode("</td></tr>")));
		}
		return sPLinkButton;
	}

	internal void AddResultCountToLink(SPLinkButton link, int count)
	{
		string text = " (" + count.ToString(CultureInfo.InvariantCulture) + ")";
		if (!SPWebPartManager.IsDownLevelRender(Context))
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

	private void OnPagePartsClick(object sender, EventArgs e)
	{
		_catalogs = 3;
		SelectCatalog(sender as SPLinkButton);
		SearchWebParts();
	}

	private void OnSiteClick(object sender, EventArgs e)
	{
		_catalogs = 1;
		SelectCatalog(sender as SPLinkButton);
		SearchWebParts();
	}

	private void OnVirtualServerClick(object sender, EventArgs e)
	{
		_catalogs = 4;
		SelectCatalog(sender as SPLinkButton);
		SearchWebParts();
	}

	private void OnAWSClick(object sender, EventArgs e)
	{
		_catalogs = 2;
		SelectCatalog(sender as SPLinkButton);
		SearchWebParts();
	}

	private void SelectCatalog(SPLinkButton link)
	{
		if (link != null)
		{
			if (!SPWebPartManager.IsDownLevelRender(Context))
			{
				LiteralControl literalControl = (LiteralControl)Controls[2].Controls[Controls[2].Controls.IndexOf(link) - 1];
				literalControl.Text = SPHttpUtility.NoEncode("<tr><td class='UserCellSelected'><nobr>");
			}
			else
			{
				LiteralControl literalControl2 = (LiteralControl)link.Controls[0];
				string text = (base.ParentToolPane.InCustomToolPane ? "135px" : "100%");
				literalControl2.Text = SPHttpUtility.NoEncode("<table class='UserCellSelected' border='0' cellpadding='0' cellspacing='0' style='width:" + text + "'><tr><td><nobr>");
			}
			_selectedCatalog = true;
			ViewState["selcat"] = Controls[2].Controls.IndexOf(link);
		}
	}

	private void OnSearchClick(object sender, EventArgs e)
	{
		_catalogs = GetDefaultCatalog(base.WebPartManager, Page, base.ParentToolPane.InCustomToolPane);
		if (_catalogs == 0)
		{
			throw new WebPartPageUserException(WebPartPageResource.GetString("NoAvailableCatalogs"));
		}
		ViewState["selcat"] = null;
		string text = ((_searchTextBox.Text.Length > 255) ? _searchTextBox.Text.Substring(0, 255) : _searchTextBox.Text);
		if (!InBrowseMode)
		{
			ULS.SendTraceTag(943284785u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Verbose, "Usage: Gallery: searchtext: \"{0}\" catalog: {1}", text, _catalogs);
		}
		_browsePanel.Visible = true;
		_useNewKeywords = true;
		SearchWebParts();
	}

	private void OnPreRender(object sender, EventArgs e)
	{
		if (!_selectedCatalog)
		{
			if (ViewState["selcat"] != null)
			{
				SPLinkButton link = (SPLinkButton)Controls[2].Controls[(int)ViewState["selcat"]];
				SelectCatalog(link);
			}
			else
			{
				SelectCatalog(_defaultLink);
			}
		}
		if (_browsePanel.Visible && !base.ParentToolPane.InCustomToolPane)
		{
			SearchToolPart searchToolPart = _searchParts[0];
			string keywords = ((ViewState["keywords"] == null) ? null : ((string)ViewState["keywords"]));
			AddResultCountToLink(_pagePartsLink, searchToolPart.GetLibraryResultCount(SearchCatalogView.PageParts, keywords));
			AddResultCountToLink(_siteLink, searchToolPart.GetLibraryResultCount(SearchCatalogView.SiteCatalog, keywords));
			if (EnableVirtualServerCatalog(Page))
			{
				AddResultCountToLink(_vsLink, searchToolPart.GetLibraryResultCount(SearchCatalogView.VirtualServer, keywords));
			}
			if (base.WebPartManager is SPWebPartManager && ((SPWebPartManager)base.WebPartManager).AllowGlobalCatalog)
			{
				AddResultCountToLink(_awsLink, searchToolPart.GetLibraryResultCount(SearchCatalogView.OfficeNET, keywords));
			}
		}
		if (!InBrowseMode && Utility.BrowserIsIE(Page.Request.Browser))
		{
			string script = Utility.GenerateAttachEventScript("window", "onload", "new Function(\"document.getElementById('" + _searchTextBox.ClientID + "').focus();\")");
			SPPageContentManager.RegisterStartupScript(Page, typeof(GalleryPart), "MSOGallery__focus", script);
		}
		if (_siteLink != null && _searchParts[0].CatalogsToSearch == 1 && _searchParts[0].ResultTable != null)
		{
			_siteLink.OnClientClick = "javascript:document.forms['" + base.ParentToolPane.ParentForm.ClientID + "'].elements['" + ((SearchSTS)_searchParts[0].ResultTable).FilterDropDown.UniqueID + "'].value='MSOGallery_" + WebPartPageResource.GetString("AllItems") + "';";
		}
	}

	private void SearchWebParts()
	{
		try
		{
			SearchToolPart[] searchParts = _searchParts;
			foreach (SearchToolPart searchToolPart in searchParts)
			{
				searchToolPart.ResetFilteredCount();
				searchToolPart.Browse = InBrowseMode;
				searchToolPart.CatalogsToSearch = _catalogs;
				if (InBrowseMode)
				{
					searchToolPart.BrowseWebParts(10, 0);
					continue;
				}
				string text = ((!_useNewKeywords) ? ((ViewState["keywords"] == null) ? null : ((string)ViewState["keywords"])) : ((_searchTextBox.Text.Length > 255) ? _searchTextBox.Text.Substring(0, 255) : _searchTextBox.Text));
				if (ViewState["keywords"] != null && text != (string)ViewState["keywords"])
				{
					searchToolPart.ResetCachedResultCounts();
				}
				searchToolPart.FindWebParts(text, 10, 0);
				ViewState["keywords"] = text;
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

	internal static bool EnableVirtualServerCatalog(Page wpp)
	{
		return true;
	}
}
