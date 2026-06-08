using System;
using System.Threading;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

internal abstract class SearchResult : TableRow, IComparable, INamingContainer
{
	protected string _title;

	protected string _infoLink;

	protected SearchResultType _resultType;

	protected int _score;

	protected string _description;

	protected PlaceHolder _titleLinePlaceHolder;

	protected string _zoneID;

	protected string _partImageLink = Utility.MakeLayoutsRootServerRelative("images/webpart.gif");

	protected RadioButton _selectOption;

	protected bool _disableZoneChooser;

	public string Title
	{
		get
		{
			return _title;
		}
		set
		{
			_title = value;
		}
	}

	public string InfoLink
	{
		get
		{
			return _infoLink;
		}
		set
		{
			_infoLink = value;
		}
	}

	public SearchResultType ResultType => _resultType;

	public int Score
	{
		get
		{
			return _score;
		}
		set
		{
			_score = value;
		}
	}

	public string Description
	{
		get
		{
			return _description;
		}
		set
		{
			_description = value;
		}
	}

	public string PreferredZoneID
	{
		get
		{
			return _zoneID;
		}
		set
		{
			_zoneID = value;
		}
	}

	public string PartImageLink
	{
		get
		{
			return _partImageLink;
		}
		set
		{
			_partImageLink = value;
		}
	}

	public bool Selected => _selectOption.Checked;

	public bool DisableZoneChooser
	{
		get
		{
			return _disableZoneChooser;
		}
		set
		{
			_disableZoneChooser = value;
		}
	}

	public SearchResult()
	{
		base.Style["display"] = "block";
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		CssClass = "UserGenericText";
	}

	public virtual int CompareTo(object obj)
	{
		if (!(obj is SearchResult searchResult))
		{
			throw new ArgumentException(WebPartPageResource.GetString("InvalidInstanceOfSearchResultError"), "obj");
		}
		int num = searchResult.Score - Score;
		if (num == 0)
		{
			num = string.Compare(Title, searchResult.Title, ignoreCase: true, Thread.CurrentThread.CurrentUICulture);
		}
		return num;
	}

	public virtual bool EulaAccepted()
	{
		return true;
	}

	public abstract string Serialize();

	protected override void CreateChildControls()
	{
		SearchResultTable searchResultTable = Parent as SearchResultTable;
		if (Title == null || Title.Length == 0)
		{
			Title = WebPartPageResource.GetString("Untitled");
		}
		int rowIndex = ((Table)Parent).Rows.GetRowIndex(this);
		bool flag = SPWebPartManager.IsDownLevelRender(Context);
		if (flag)
		{
			TableCell tableCell = new TableCell();
			Cells.Add(tableCell);
			string text = string.Empty;
			if (rowIndex == 2)
			{
				text = " checked='true' ";
			}
			tableCell.Text = "<input type='radio' id='MSOGallery_SelectButtons' name='MSOGallery_SelectButtons' value='" + rowIndex + "'" + text + " parentrow='" + ClientID + "'/>";
		}
		else
		{
			TableCell tableCell2 = new TableCell();
			if (!searchResultTable.ParentToolPane.InCustomToolPane)
			{
				tableCell2.Attributes["onmousedown"] = "MSOGallery_OnRowMouseDown(event, this.parentNode);MSOLayout_MoveWebPartStart(event, this.parentNode,'" + SPHttpUtility.EcmaScriptStringLiteralEncode(Title) + "',true);";
			}
			string empty = string.Empty;
			tableCell2.Style["cursor"] = "move";
			empty = Title + " - " + WebPartPageResource.GetString("DragSearchResult");
			tableCell2.Text = "<img id='MSOGallery_wpimg" + rowIndex + "' width='16px' height='16px' align='absmiddle' alt='" + WebPartPageResource.GetString("WebPartIcon") + "' title='" + SPHttpUtility.HtmlEncode(empty) + "' src='" + SPHttpUtility.HtmlEncode(_partImageLink) + "'>";
			Cells.Add(tableCell2);
		}
		TableCell tableCell3 = new TableCell();
		tableCell3.Width = Unit.Percentage(100.0);
		tableCell3.CssClass = "UserCell";
		if (!flag)
		{
			tableCell3.Style["cursor"] = "hand";
			if (!searchResultTable.ParentToolPane.InCustomToolPane)
			{
				tableCell3.Attributes["onmousedown"] = "MSOGallery_OnRowMouseDown(event, this.parentNode);MSOLayout_MoveWebPartStart(event, this.parentNode,'" + SPHttpUtility.EcmaScriptStringLiteralEncode(Title) + "',true);";
			}
			else
			{
				tableCell3.Attributes["onmousedown"] = "MSOGallery_OnRowMouseDown(event, this.parentNode);window.external.beginDrag('MSOGallery_wpimg" + rowIndex + "');document.all['MSOGallery_wpimg" + rowIndex + "'].dragDrop();";
			}
		}
		Label label = new Label();
		label.Attributes["tabindex"] = "0";
		if (!flag)
		{
			label.Attributes["onkeydown"] = "MSOGallery_OnResultKeyDown(this);";
		}
		if (Description != null)
		{
			label.Attributes["title"] = Description.Trim();
		}
		string valueToEncode = Title;
		if (!Utility.BrowserIsIE60OrAbove(Page.Request.Browser))
		{
			valueToEncode = Utility.FakeHTMLEllipsis(Title, 19);
		}
		if (Utility.BrowserIsIE60OrAbove(Page.Request.Browser))
		{
			int num = (searchResultTable.ParentToolPane.InCustomToolPane ? 130 : 210);
			if (searchResultTable.ParentToolPane.ToolPaneMaximized)
			{
				num += Utility.ChangeInToolPaneWidthWhenMaximized;
			}
			label.Text = "<span ms-TlPnWiden='true' style='height:1.2em; width:" + num + "px; text-overflow:ellipsis; overflow:hidden'><NOBR>" + SPHttpUtility.HtmlEncode(valueToEncode) + "</NOBR></span>";
		}
		else if (SPWebPartManager.IsIE50UpRender(Context))
		{
			int num2 = (searchResultTable.ParentToolPane.InCustomToolPane ? 130 : 210);
			if (searchResultTable.ParentToolPane.ToolPaneMaximized)
			{
				num2 += Utility.ChangeInToolPaneWidthWhenMaximized;
			}
			label.Text = "<span ms-TlPnWiden='true' style='height:1.2em; width:" + num2 + "px;'><NOBR>" + SPHttpUtility.HtmlEncode(valueToEncode) + "</NOBR></span>";
		}
		else
		{
			label.Text = SPHttpUtility.HtmlEncode(valueToEncode);
		}
		tableCell3.Controls.Add(label);
		_titleLinePlaceHolder = new PlaceHolder();
		tableCell3.Controls.Add(_titleLinePlaceHolder);
		if (!string.IsNullOrEmpty(InfoLink))
		{
			tableCell3.Controls.Add(new LiteralControl("<a href='" + SPHttpUtility.HtmlEncode(InfoLink) + "'>" + WebPartPageResource.GetString("Discuss") + "</a>"));
		}
		Cells.Add(tableCell3);
		base.CreateChildControls();
	}
}
