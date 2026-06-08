using System;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages;

internal abstract class SearchResultTable : Table, INamingContainer
{
	protected const string _resultKey = "sr";

	internal const string _rowMouseDownFunctionName = "MSOGallery_OnRowMouseDown";

	internal const string _rowDragEndFunctionName = "MSOGallery_OnDragEnd";

	internal const string CellKeyDownFunctionName = "MSOGallery_OnResultKeyDown";

	internal const string _dropLocationFieldName = "MSOGallery_DropLocation";

	public const string _selectionFieldName = "MSOGallery_SelectedPart";

	protected const int _titleWeight = 12;

	protected const int _descriptionWeight = 10;

	internal const int _resultOffset = 2;

	private SearchResult[] _searchResults;

	protected int _firstResult;

	protected string _keywords;

	protected int _lcid;

	protected bool _browse;

	protected bool _moreResults;

	protected Label _errorSpan;

	protected bool _errorRowCreated;

	internal ToolPane ParentToolPane;

	private bool _refreshResults;

	private HttpCookie _eulaCookie;

	public virtual string Title
	{
		get
		{
			if (!Browse)
			{
				return WebPartPageResource.GetString("SearchResults");
			}
			return WebPartPageResource.GetString("WebPartList");
		}
	}

	public int DisplayedResultCount
	{
		get
		{
			EnsureChildControls();
			if (_searchResults != null)
			{
				return _searchResults.Length;
			}
			return 0;
		}
	}

	protected internal int FirstResultIndex
	{
		get
		{
			return _firstResult;
		}
		set
		{
			_firstResult = value;
		}
	}

	protected string Keywords
	{
		get
		{
			return _keywords;
		}
		set
		{
			_keywords = value;
		}
	}

	protected int SearchLCID
	{
		get
		{
			return _lcid;
		}
		set
		{
			_lcid = value;
		}
	}

	protected bool Browse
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

	protected internal bool MoreResults
	{
		get
		{
			return _moreResults;
		}
		set
		{
			_moreResults = value;
		}
	}

	protected string Error
	{
		get
		{
			if (_errorSpan != null)
			{
				return _errorSpan.Text;
			}
			return null;
		}
		set
		{
			if (_errorSpan == null)
			{
				CreateErrorSpan();
			}
			_errorSpan.Text = value;
			_errorSpan.Attributes["tabindex"] = "0";
			CreateErrorRow();
			((TableRow)_errorSpan.Parent.Parent).Style["display"] = "";
		}
	}

	protected bool RefreshResults
	{
		get
		{
			return _refreshResults;
		}
		set
		{
			_refreshResults = value;
		}
	}

	private HttpCookie EulaCookie
	{
		get
		{
			if (_eulaCookie == null)
			{
				_eulaCookie = Page.Request.Cookies["MSStsOnlCat"];
			}
			return _eulaCookie;
		}
	}

	public SearchResultTable()
	{
		base.PreRender += OnPreRender;
		base.Load += OnLoad;
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		CellSpacing = ((!SPWebPartManager.IsDownLevelRender(Context)) ? 5 : 0);
		CellPadding = 0;
		BorderWidth = 0;
		Width = Unit.Percentage(100.0);
	}

	protected virtual void OnPreRender(object sender, EventArgs e)
	{
		ViewState["start"] = FirstResultIndex;
		ViewState["kw"] = Keywords;
		ViewState["lcid"] = SearchLCID;
		ViewState["brs"] = Browse;
		ViewState["mr"] = MoreResults;
		CreateScript();
	}

	public int AdjustResultsIfNeeded()
	{
		int result = -1;
		if (RefreshResults || this is SearchPageParts)
		{
			result = ((!Browse) ? FindWebParts(Keywords, 10, FirstResultIndex) : BrowseWebParts(10, FirstResultIndex));
			RefreshResults = false;
		}
		return result;
	}

	public SearchResult GetResult(int index)
	{
		return _searchResults[index];
	}

	protected override void CreateChildControls()
	{
		Width = Unit.Percentage(100.0);
		LoadResultsFromViewState();
		base.CreateChildControls();
	}

	protected void OnLoad(object s, EventArgs e)
	{
		if (ViewState["mr"] != null)
		{
			MoreResults = (bool)ViewState["mr"];
		}
		if (ViewState["start"] != null)
		{
			FirstResultIndex = (int)ViewState["start"];
		}
		if (ViewState["kw"] != null)
		{
			Keywords = (string)ViewState["kw"];
		}
		if (ViewState["lcid"] != null)
		{
			SearchLCID = (int)ViewState["lcid"];
		}
		if (ViewState["brs"] != null)
		{
			Browse = (bool)ViewState["brs"];
		}
	}

	protected virtual void LoadResultsFromViewState()
	{
		int num = 0;
		if (ViewState["brs"] != null)
		{
			Browse = (bool)ViewState["brs"];
		}
		if (ViewState["sr"] != null && (num = (int)ViewState["sr"]) > 0)
		{
			SearchResult[] array = new SearchResult[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = CreateResult((string)ViewState["sr" + i]);
			}
			SetResults(array);
		}
		else
		{
			SetResults(null);
		}
	}

	protected void SetResults(SearchResult[] results)
	{
		int num = 0;
		Rows.Clear();
		_errorSpan = null;
		_errorRowCreated = false;
		CreateErrorRow();
		CreateHeaderRow();
		if (results != null && results.Length > 0)
		{
			foreach (SearchResult searchResult in results)
			{
				if (!SPWebPartManager.IsDownLevelRender(Context))
				{
					searchResult.Attributes["onmousedown"] = "MSOGallery_OnRowMouseDown(event, this);";
					if (!ParentToolPane.InCustomToolPane)
					{
						searchResult.Attributes["ondragend"] = "MSOGallery_OnDragEnd(this)";
					}
				}
				searchResult.Width = Unit.Percentage(100.0);
				searchResult.ID = searchResult.ID + "row" + num;
				if (!string.IsNullOrEmpty(searchResult.PreferredZoneID))
				{
					searchResult.Attributes["zoneid"] = searchResult.PreferredZoneID;
				}
				if (searchResult.DisableZoneChooser)
				{
					searchResult.Attributes["dzc"] = "1";
				}
				Rows.Add(searchResult);
				if (searchResult.ResultType != SearchResultType.Import)
				{
					ViewState["sr" + num++] = searchResult.Serialize();
				}
			}
		}
		else
		{
			CreateNoResultsRow();
		}
		ViewState["sr"] = num;
		_searchResults = results;
		if (_searchResults != null)
		{
			GenerateEula();
		}
	}

	protected void GenerateEula()
	{
		SearchAWS.AWSResult aWSResult = null;
		SearchResult[] searchResults = _searchResults;
		foreach (SearchResult searchResult in searchResults)
		{
			if (searchResult.ResultType == SearchResultType.GlobalLibraryPart && searchResult is SearchAWS.AWSResult aWSResult2)
			{
				if (!string.IsNullOrEmpty(aWSResult2.EulaUrl) && (EulaCookie == null || EulaCookie.Values[Page.Server.UrlEncode(aWSResult2.EulaUrl)] != aWSResult2.EulaVersion))
				{
					searchResult.Attributes["needeula"] = aWSResult2.EulaAssetID;
					searchResult.Attributes["eulaversion"] = aWSResult2.EulaVersion;
				}
				else
				{
					searchResult.Attributes["needeula"] = string.Empty;
					searchResult.Attributes["eulaversion"] = string.Empty;
				}
			}
		}
	}

	protected virtual void CreateHeaderRow()
	{
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		tableCell.VerticalAlign = VerticalAlign.Bottom;
		tableCell.ColumnSpan = 2;
		tableCell.Text = "<table cellpadding='0' cellspacing='0' border='0' width='100%'><tr><td valign='bottom' width='100%'><div class='UserSectionTitle ms-bold' style='margin-bottom:3px'>" + SPHttpUtility.HtmlEncode(Title) + "</div></td></tr></table>";
		tableRow.Cells.Add(tableCell);
		Rows.Add(tableRow);
	}

	protected void CreateErrorRow()
	{
		if (!_errorRowCreated)
		{
			TableRow tableRow = new TableRow();
			tableRow.Style["display"] = "none";
			TableCell tableCell = new TableCell();
			tableCell.CssClass = "ms-ToolPaneError";
			tableCell.ColumnSpan = 2;
			tableRow.Cells.Add(tableCell);
			if (_errorSpan == null)
			{
				CreateErrorSpan();
			}
			tableCell.Controls.Add(_errorSpan);
			Rows.Add(tableRow);
			_errorRowCreated = true;
		}
	}

	protected void CreateNoResultsRow()
	{
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		tableCell.ColumnSpan = 2;
		if (Browse)
		{
			tableCell.Text = WebPartPageResource.GetString("NoPartsToBrowse");
		}
		else
		{
			tableCell.Text = WebPartPageResource.GetString("NoResultsFound");
		}
		tableRow.Cells.Add(tableCell);
		Rows.Add(tableRow);
	}

	protected void CreateErrorSpan()
	{
		_errorSpan = new Label();
		_errorSpan.EnableViewState = false;
	}

	public void AddSelectedParts(WebPartZone zone, SPWebPartManager manager)
	{
		EnsureChildControls();
		TableRow tableRow = null;
		if (!SPWebPartManager.IsDownLevelRender(Context))
		{
			foreach (TableRow row in Rows)
			{
				if (row.ClientID == SPRequestParameterUtility.GetValue<string>(Page.Request, "MSOGallery_SelectedPart", SPRequestParameterSource.Form))
				{
					tableRow = row;
					break;
				}
			}
		}
		else if (SPRequestParameterUtility.GetValue<string>(Page.Request, "MSOGallery_SelectButtons", SPRequestParameterSource.Form) != null)
		{
			int value = SPRequestParameterUtility.GetValue<int?>(Page.Request, "MSOGallery_SelectButtons", SPRequestParameterSource.Form).Value;
			tableRow = Rows[value] as SearchResult;
		}
		if (tableRow == null)
		{
			throw new WebPartPageUserException(WebPartPageResource.GetString("WebPartNotInResultSet"));
		}
		if (zone == null && !ParentToolPane.InCustomToolPane)
		{
			return;
		}
		int count = manager.WebParts.Count;
		if (count >= Utility.ConfigSettings.MaxZoneParts)
		{
			string text = WebPartPageResource.GetString("TooManyWebParts");
			ULSEvent.eventULS6630.Send(manager.FullUrl.ToString(), text);
			throw new WebPartPageUserException(text);
		}
		int num = Rows.GetRowIndex(tableRow) - 2;
		if (SPWebPartManager.IsDownLevelRender(Context) && !_searchResults[num].EulaAccepted())
		{
			throw new WebPartPageUserException(WebPartPageResource.GetString("MustAcceptEULA"));
		}
		System.Web.UI.WebControls.WebParts.WebPart webPart = LoadWebPart(_searchResults[num]);
		if (webPart == null)
		{
			throw new WebPartPageUserException(WebPartPageResource.GetString("CantAddWebpart"));
		}
		int zoneIndex = 0;
		if (zone != null)
		{
			zoneIndex = DetermineDestinationZoneIndex(zone, manager);
		}
		ULS.SendTraceTag(943285813u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Usage: Gallery: webpart {0} is getting added to page from \"{1}\" catalog", WSSProps.GetStorageKey(webPart, manager.AttachedProperties).ToString(), _searchResults[num].ResultType.ToString());
		SPLayoutProperties sPLayoutProperties = new SPLayoutProperties(manager, webPart);
		if (ParentToolPane.InCustomToolPane)
		{
			if (webPart is ListViewWebPart listViewWebPart)
			{
				listViewWebPart.SetupViewSchema(useSummary: false);
			}
			else if (webPart is XsltListViewWebPart { SPList: var sPList } xsltListViewWebPart)
			{
				SPView sPView = sPList.DefaultView;
				if (sPView == null || string.IsNullOrEmpty(sPView.ListViewXml))
				{
					foreach (SPView view in sPList.Views)
					{
						if (!string.IsNullOrEmpty(view.ListViewXml))
						{
							sPView = view;
							break;
						}
					}
				}
				if (sPView != null && !string.IsNullOrEmpty(sPView.ListViewXml) && string.IsNullOrEmpty(xsltListViewWebPart.XmlDefinition))
				{
					xsltListViewWebPart.XmlDefinition = sPView.ListViewXml;
				}
				xsltListViewWebPart.view = sPView;
			}
			ParentToolPane.FrontPageGalleryPart = webPart;
		}
		else if (_searchResults[num].ResultType != SearchResultType.PagePart)
		{
			SPSupersetWebPart superset = new SPSupersetWebPart(webPart, zone.ID, zoneIndex);
			manager.AddWebPartInternal(superset);
		}
		else if (_searchResults[num].ResultType == SearchResultType.PagePart)
		{
			if (webPart.IsClosed)
			{
				if (zone != null && manager.GetEffectiveAllowZoneChange(webPart))
				{
					sPLayoutProperties.SetZoneID(zone.ID, validate: true);
				}
				if (zone != null)
				{
					sPLayoutProperties.ZoneIndex = manager.MakeSpaceForWebPart(webPart, zoneIndex, zone.ID, storeInPendingChangesList: false);
				}
				sPLayoutProperties.SetIsClosed(isClosed: false, validate: true);
				manager.WPSaveIsIncludedToStore(sPLayoutProperties);
				manager.OpenClosedPart(webPart, zone, zoneIndex);
				int num2 = ((_searchResults.Length != 1) ? ((int)ViewState["start"]) : ((int)ViewState["start"] - 10));
				if (num2 < 0)
				{
					num2 = 0;
				}
				manager.RemoveFromClosedWebParts(webPart);
				if (Browse)
				{
					BrowseWebParts(10, num2);
				}
				else
				{
					FindWebParts((string)ViewState["kw"], 10, num2);
				}
				RefreshResults = true;
			}
			else
			{
				Error = WebPartPageResource.GetString("AddTwiceError");
			}
		}
		if (num < _searchResults.Length && num >= 0)
		{
			SearchResult searchResult = _searchResults[num];
			if (zone != null && searchResult != null && searchResult.ResultType == SearchResultType.PagePart)
			{
			}
		}
	}

	protected virtual void CreateScript()
	{
		if (!SPWebPartManager.IsIE50UpRender(Context) && !SPWebPartManager.IsFF30UpRender(Context))
		{
			return;
		}
		string valueToEncode = "";
		if (DisplayedResultCount > 0)
		{
			valueToEncode = Rows[2].ClientID;
		}
		SPPageContentManager.RegisterHiddenField(Page, "MSOGallery_SelectedPart", SPHttpUtility.NoEncode(valueToEncode));
		SPPageContentManager.RegisterHiddenField(Page, "MSOGallery_DropLocation", "");
		if (!SPPageContentManager.IsClientScriptBlockRegistered(Page, typeof(SearchResultTable), "MSOGallery_SelectScript"))
		{
			ScriptBuilder scriptBuilder = new ScriptBuilder(includeScriptTags: false);
			scriptBuilder.AddStatement("var zoneChooserID = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(ParentToolPane.ZoneChooserID) + "';");
			scriptBuilder.AddStatement("var dropd = document.getElementById(zoneChooserID);");
			scriptBuilder.AddStatement("if (document.forms[MSOWebPartPageFormName].MSOGallery_SelectedPart.value != ''){");
			if (!SPWebPartManager.IsDownLevelRender(Context))
			{
				scriptBuilder.AddStatement("var oldPartCell = getFirstChild(document.getElementById(document.forms[MSOWebPartPageFormName].MSOGallery_SelectedPart.value)).nextSibling;");
				scriptBuilder.AddStatement("oldPartCell.className = 'UserCellSelected';");
				scriptBuilder.AddStatement("oldPartCell.style.cursor= 'pointer';");
			}
			scriptBuilder.AddStatement("document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(ParentToolPane.AddButtonID) + "').disabled = false;");
			scriptBuilder.AddStatement("var obj = document.getElementById(document.forms[MSOWebPartPageFormName].MSOGallery_SelectedPart.value);");
			scriptBuilder.AddStatement("if (obj.dzc!=null) dropd.disabled = true;");
			scriptBuilder.AddStatement("else dropd.disabled = false;");
			scriptBuilder.AddStatement("if (obj.zoneid != null)");
			scriptBuilder.AddStatement("for (i=0; i<dropd.options.length; i++) {");
			scriptBuilder.AddStatement("if (dropd.options[i].value == obj.zoneid)");
			scriptBuilder.AddStatement("dropd.options[i].selected = true;}}");
			scriptBuilder.AddStatement("else {document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(ParentToolPane.AddButtonID) + "').disabled = true;");
			scriptBuilder.AddStatement("dropd.disabled = true;}");
			SPPageContentManager.RegisterStartupScript(Page, typeof(SearchResultTable), "MSOGallery_SelectScript", scriptBuilder.ScriptText);
		}
		if (SPPageContentManager.IsClientScriptBlockRegistered(Page, typeof(SearchResultTable), "MSOGallery_ResultScript"))
		{
			return;
		}
		ScriptBuilder scriptBuilder2 = new ScriptBuilder(includeScriptTags: false);
		ScriptBuilder.ScriptFunction scriptFunction = scriptBuilder2.AddFunction("MSOGallery_OnRowMouseDown");
		scriptFunction.AddParameter("e");
		scriptFunction.AddParameter("obj");
		scriptFunction.AddStatement("ev = (e)? e: window.event");
		scriptFunction.AddStatement("var dropd = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(ParentToolPane.ZoneChooserID) + "');");
		scriptFunction.AddStatement("if (document.forms[MSOWebPartPageFormName].MSOGallery_SelectedPart.value != ''){");
		scriptFunction.AddStatement("var selectedPartCell = getFirstChild(document.getElementById(document.forms[MSOWebPartPageFormName].MSOGallery_SelectedPart.value)).nextSibling;");
		scriptFunction.AddStatement("selectedPartCell.className = 'UserCell';");
		scriptFunction.AddStatement("selectedPartCell.style.cursor= 'pointer';}");
		scriptFunction.AddStatement("else { dropd.disabled = false;}");
		scriptFunction.AddStatement("document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(ParentToolPane.AddButtonID) + "').disabled = false;");
		scriptFunction.AddStatement("document.forms[MSOWebPartPageFormName].MSOGallery_SelectedPart.value = obj.id;");
		scriptFunction.AddStatement("var partNameCell = getFirstChild(obj).nextSibling;");
		scriptFunction.AddStatement("partNameCell.className ='UserCellSelected';");
		scriptFunction.AddStatement("partNameCell.style.cursor ='pointer';");
		scriptFunction.AddStatement("if (obj.dzc!=null) dropd.disabled = true;");
		scriptFunction.AddStatement("else dropd.disabled = false;");
		scriptFunction.AddStatement("if (obj.zoneid != null && MSOLayout_iBar.style.display != 'inline')");
		scriptFunction.AddStatement("for (i=0; i<dropd.options.length; i++) {");
		scriptFunction.AddStatement("if (dropd.options[i].value == obj.zoneid)");
		scriptFunction.AddStatement("dropd.options[i].selected = true;}");
		ScriptBuilder.ScriptFunction scriptFunction2 = scriptBuilder2.AddFunction("MSOGallery_OnResultKeyDown");
		scriptFunction2.AddParameter("obj");
		scriptFunction.AddStatement("ev = (e)? e: window.event");
		scriptFunction2.AddStatement("if (ev.keyCode == 32) {");
		scriptFunction2.AddStatement("MSOGallery_OnRowMouseDown(ev, obj.parentNode.parentNode);");
		scriptFunction2.AddStatement("ev.cancelBubble = true; }");
		ScriptBuilder.ScriptFunction scriptFunction3 = scriptBuilder2.AddFunction("MSOGallery_OnDragEnd");
		scriptFunction3.AddParameter("obj");
		if (!ParentToolPane.InCustomToolPane)
		{
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				scriptFunction3.AddStatement("if (MSOLayout_iBar.getAttribute('goodDrop') != 'true') {MSOLayout_iBar.style.display = 'none'; return;}");
				scriptFunction3.AddStatement("MSOLayout_iBar.setAttribute('goodDrop', 'false');");
				scriptFunction3.AddStatement("document.forms[MSOWebPartPageFormName].MSOGallery_DropLocation.value = MSOLayout_cellToDrop;");
			}
			else
			{
				scriptFunction3.AddStatement("if (MSOLayout_iBar.goodDrop != 'true') {MSOLayout_iBar.style.display = 'none'; return;}");
				scriptFunction3.AddStatement("MSOLayout_iBar.goodDrop = 'false';");
				scriptFunction3.AddStatement("document.forms[MSOWebPartPageFormName].MSOGallery_DropLocation.value = MSOLayout_cellToDrop +','+MSOLayout_rowToDrop;");
			}
			scriptFunction3.AddStatement("document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(ParentToolPane.AddButtonID) + "').click();");
			scriptFunction3.AddStatement("document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(ParentToolPane.AddButtonID) + "').disabled = true;");
		}
		SPPageContentManager.RegisterClientScriptBlock(Page, typeof(SearchResultTable), "MSOGallery_ResultScript", scriptBuilder2.ScriptText);
	}

	protected int SearchText(string text, string pattern)
	{
		if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(pattern))
		{
			return 0;
		}
		int num = 0;
		int[] array = PatternPrefix(pattern);
		int num2 = -1;
		for (int i = 0; i < text.Length; i++)
		{
			while (num2 > -1 && pattern[num2 + 1] != text[i])
			{
				num2 = array[num2];
			}
			if (pattern[num2 + 1] == text[i])
			{
				num2++;
			}
			if (num2 == pattern.Length - 1)
			{
				num++;
				num2 = array[num2];
			}
		}
		return num;
	}

	private static int[] PatternPrefix(string pattern)
	{
		int num = -1;
		int[] array = new int[pattern.Length];
		array[0] = -1;
		for (int i = 1; i < pattern.Length; i++)
		{
			while (num > -1 && pattern[num + 1] != pattern[i])
			{
				num = array[num];
			}
			if (pattern[num + 1] == pattern[i])
			{
				num++;
			}
			array[i] = num;
		}
		return array;
	}

	protected int DetermineDestinationZoneIndex(WebPartZone zone, SPWebPartManager manager)
	{
		int num = 0;
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			num = SPRequestParameterUtility.TryGetValue<int?>(Page.Request, "MSOGallery_DropLocation", SPRequestParameterSource.Form) ?? 0;
		}
		else
		{
			System.Web.UI.WebControls.Orientation layoutOrientation = zone.LayoutOrientation;
			try
			{
				string value = SPRequestParameterUtility.GetValue<string>(Page.Request, "MSOGallery_DropLocation", SPRequestParameterSource.Form);
				string[] array = value.Split(',');
				switch (layoutOrientation)
				{
				case System.Web.UI.WebControls.Orientation.Horizontal:
					num = int.Parse(array[0], CultureInfo.InvariantCulture);
					break;
				case System.Web.UI.WebControls.Orientation.Vertical:
					num = int.Parse(array[1], CultureInfo.InvariantCulture);
					break;
				}
			}
			catch (Exception)
			{
				num = 0;
			}
			num--;
			if (num < 0)
			{
				num = 0;
			}
		}
		return manager.DetermineZoneIndexFromDroppedPartLocation(num, zone.ID);
	}

	public int NextPage()
	{
		if ((bool)ViewState["brs"])
		{
			return BrowseWebParts(10, (int)ViewState["start"] + 10);
		}
		return FindWebParts((string)ViewState["kw"], 10, (int)ViewState["start"] + 10);
	}

	public int PreviousPage()
	{
		if ((bool)ViewState["brs"])
		{
			return BrowseWebParts(10, Math.Max(0, (int)ViewState["start"] - 10));
		}
		return FindWebParts((string)ViewState["kw"], 10, Math.Max(0, (int)ViewState["start"] - 10));
	}

	public abstract int BrowseWebParts(int maxResults, int startAt);

	public abstract int FindWebParts(string keywords, int maxResults, int startAt);

	protected abstract SearchResult CreateResult(string str);

	public abstract System.Web.UI.WebControls.WebParts.WebPart LoadWebPart(SearchResult result);
}
