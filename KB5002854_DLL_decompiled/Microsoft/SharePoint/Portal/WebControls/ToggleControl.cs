using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class ToggleControl<T> : WebControl where T : WebControl, new()
{
	private const string ToggleDisplayFunctionName = "MSOTlPn_ToggleDisplay";

	private const string ToggleDisplayFunctionTemplate = "javascript:MSOTlPn_ToggleDisplay('{0}', '{1}', '{2}', '{3}', '{4}','{5}');";

	private const string ExpandCollapseKeydownHandler = "onkeydown='WebPartMenuKeyboardClick(this, 13, 32, event);'";

	private const string ImageControlTemplate = "<a id=\"{5}\" href = \"#\" onkeydown='WebPartMenuKeyboardClick(this, 13, 32, event);' style='cursor:hand' onclick=\"{0}\" title=\"{1}\" >&nbsp;<img id=\"{2}\" alt=\"{3}\" border=\"0\" src=\"{4}\" />&nbsp;</a>";

	private const string AnchorControlTemplate = "<a TabIndex=\"-1\"  onkeydown='WebPartMenuKeyboardClick(this, 13, 32, event);' id=\"{0}\" style='cursor:hand' onclick=\"{1}\" title=\"{2}\" > &nbsp;{3}</a>";

	internal const string StateFieldSuffix = "_STATEFIELD";

	private LiteralControl _expandCollapseImgControl;

	private LiteralControl _expandCollapseAnchorControl;

	private bool _expanded;

	private bool _expandedWasSet;

	private bool _expandedByDefault;

	private Table _headerTable;

	private T _control;

	private string _expandCollapseCmd;

	private string _expandCollapseImgName;

	private string _expandCollapseImgAnchorName;

	private string _expandCollapseAnchorName;

	private string _altTextExpand;

	private string _altTextCollapse;

	private string _displayName;

	private string PlusImageUrl = "/_layouts/images/TPMax2.gif";

	private string MinusImageUrl = "/_layouts/images/TPMin2.gif";

	public bool ExpandedByDefault
	{
		get
		{
			return _expandedByDefault;
		}
		set
		{
			_expandedByDefault = value;
			_expanded = value;
		}
	}

	public string Title
	{
		get
		{
			return _displayName;
		}
		set
		{
			_displayName = value;
		}
	}

	private bool ExpandCollapseSupported => true;

	private string StateFieldName => _control.Attributes["id"] + "_STATEFIELD";

	internal bool Expanded
	{
		get
		{
			return _expanded;
		}
		set
		{
			if (ExpandCollapseSupported)
			{
				_expanded = value;
				_expandedWasSet = true;
			}
		}
	}

	public new ControlCollection Controls
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			EnsureChildControls();
			return _control.Controls;
		}
	}

	private void ApplyExpandedState()
	{
		string text;
		string text2;
		if (_expanded)
		{
			text = _altTextCollapse;
			text2 = MinusImageUrl;
			_control.Style["display"] = "";
		}
		else
		{
			text = _altTextExpand;
			text2 = PlusImageUrl;
			_control.Style["display"] = "none";
		}
		_expandCollapseImgControl.Text = string.Format(CultureInfo.CurrentCulture, "<a id=\"{5}\" href = \"#\" onkeydown='WebPartMenuKeyboardClick(this, 13, 32, event);' style='cursor:hand' onclick=\"{0}\" title=\"{1}\" >&nbsp;<img id=\"{2}\" alt=\"{3}\" border=\"0\" src=\"{4}\" />&nbsp;</a>", _expandCollapseCmd, SPHttpUtility.HtmlEncode(text), _expandCollapseImgName, SPHttpUtility.HtmlEncode(text), text2, _expandCollapseImgAnchorName);
		_expandCollapseAnchorControl.Text = string.Format(CultureInfo.CurrentCulture, "<a TabIndex=\"-1\"  onkeydown='WebPartMenuKeyboardClick(this, 13, 32, event);' id=\"{0}\" style='cursor:hand' onclick=\"{1}\" title=\"{2}\" > &nbsp;{3}</a>", _expandCollapseAnchorName, _expandCollapseCmd, SPHttpUtility.HtmlEncode(text), SPHttpUtility.HtmlEncode(_displayName));
	}

	protected override void CreateChildControls()
	{
		LiteralControl child = new LiteralControl("<div style=\"height:5px\"></div>");
		base.Controls.Add(child);
		Table table = new Table();
		table.CellPadding = 0;
		table.CellSpacing = 0;
		table.Width = Unit.Percentage(100.0);
		table.EnableViewState = false;
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
		htmlGenericControl.Attributes["class"] = "UserSectionTitle";
		if (ExpandCollapseSupported)
		{
			_expandCollapseImgControl = new LiteralControl();
			htmlGenericControl.Controls.Add(_expandCollapseImgControl);
			_expandCollapseAnchorControl = new LiteralControl();
			htmlGenericControl.Controls.Add(_expandCollapseAnchorControl);
		}
		else
		{
			string text = "<label><b>&nbsp;" + SPHttpUtility.HtmlEncode(_displayName) + "</b></label>";
			htmlGenericControl.Controls.Add(new LiteralControl(text));
		}
		table.Rows.Add(tableRow);
		tableRow.Cells.Add(tableCell);
		tableCell.Controls.Add(htmlGenericControl);
		_headerTable = table;
		base.Controls.Add(_headerTable);
		_control = new T();
		base.Controls.Add(_control);
	}

	protected override void OnPreRender(EventArgs e)
	{
		EnsureChildControls();
		_control.Attributes["id"] = ClientID + "tglDiv";
		if (string.IsNullOrEmpty(_displayName))
		{
			_expanded = true;
			_headerTable.Visible = false;
			if (ExpandCollapseSupported)
			{
				ApplyExpandedState();
			}
		}
		else
		{
			_headerTable.Visible = true;
			_expandedWasSet = false;
			if (ExpandCollapseSupported)
			{
				_altTextExpand = "Expand " + _displayName;
				_altTextCollapse = "Collapse " + _displayName;
				_expandCollapseAnchorName = _control.Attributes["id"] + "_ANCHOR";
				_expandCollapseImgName = _control.Attributes["id"] + "_IMAGE";
				_expandCollapseImgAnchorName = _control.Attributes["id"] + "_IMAGEANCHOR";
				_expandCollapseCmd = string.Format(CultureInfo.CurrentCulture, "javascript:MSOTlPn_ToggleDisplay('{0}', '{1}', '{2}', '{3}', '{4}','{5}');", _control.Attributes["id"], _expandCollapseImgName, _expandCollapseAnchorName, SPHttpUtility.HtmlEncode(SPHttpUtility.EcmaScriptStringLiteralEncode(_altTextExpand)), SPHttpUtility.HtmlEncode(SPHttpUtility.EcmaScriptStringLiteralEncode(_altTextCollapse)), _expandCollapseImgAnchorName);
				if (!_expandedWasSet && SPRequestParameterUtility.HasParameter(Page.Request, StateFieldName, (SPRequestParameterSource)1))
				{
					Expanded = SPRequestParameterUtility.GetValue<string>(Page.Request, StateFieldName, (SPRequestParameterSource)1) != "0";
				}
				ApplyExpandedState();
				SPPageContentManager.RegisterHiddenField(Page, StateFieldName, Expanded ? "1" : "0");
			}
		}
		base.OnPreRender(e);
	}
}
