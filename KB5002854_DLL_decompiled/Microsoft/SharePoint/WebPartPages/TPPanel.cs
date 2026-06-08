using System;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

internal sealed class TPPanel : Panel
{
	private const string ToggleDisplayFunctionName = "MSOTlPn_ToggleDisplay";

	private const string ToggleDisplayFunctionTemplate = "javascript:MSOTlPn_ToggleDisplay('{0}', '{1}', '{2}', '{3}', '{4}','{5}'); return false;";

	private const string ExpandCollapseKeydownHandler = "onkeydown='WebPartMenuKeyboardClick(this, 13, 32, event);'";

	private const string ImageControlTemplate = "<a id=\"{5}\" href=\"#\" onkeydown='WebPartMenuKeyboardClick(this, 13, 32, event);' style='cursor:hand' onclick=\"{0}\" title=\"{1}\" >&#160;<img id=\"{2}\" alt=\"{3}\" border=\"0\" src=\"{4}\" />&#160;</a>";

	private const string AnchorControlTemplate = "<a tabindex=\"-1\"  onkeydown='WebPartMenuKeyboardClick(this, 13, 32, event);' id=\"{0}\" style='cursor:hand' onclick=\"{1}\" title=\"{2}\" > &#160;{3}</a>";

	internal const string StateFieldSuffix = "_STATEFIELD";

	internal const string Nbsp = "&#160;";

	private static readonly Unit TableWidth = Unit.Percentage(100.0);

	private LiteralControl _expandCollapseImgControl;

	private LiteralControl _expandCollapseAnchorControl;

	private bool _expanded;

	private bool _expandedWasSet;

	public bool ExpandedByDefault;

	private WebControl _control;

	private string _expandCollapseCmd;

	private string _expandCollapseImgName;

	private string _expandCollapseImgAnchorName;

	private string _expandCollapseAnchorName;

	private string _altTextExpand;

	private string _altTextCollapse;

	private string _displayName;

	private string PlusImageUrl = Utility.MakeLayoutsRootServerRelative("images/TPMax2.gif");

	private string MinusImageUrl = Utility.MakeLayoutsRootServerRelative("images/TPMin2.gif");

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

	private bool ExpandCollapseSupported => true;

	private void ApplyExpandedState()
	{
		if (ExpandCollapseSupported)
		{
			string valueToEncode;
			string valueToEncode2;
			if (_expanded)
			{
				valueToEncode = _altTextCollapse;
				valueToEncode2 = MinusImageUrl;
				_control.Style["display"] = "";
			}
			else
			{
				valueToEncode = _altTextExpand;
				valueToEncode2 = PlusImageUrl;
				_control.Style["display"] = "none";
			}
			_expandCollapseImgControl.Text = string.Format("<a id=\"{5}\" href=\"#\" onkeydown='WebPartMenuKeyboardClick(this, 13, 32, event);' style='cursor:hand' onclick=\"{0}\" title=\"{1}\" >&#160;<img id=\"{2}\" alt=\"{3}\" border=\"0\" src=\"{4}\" />&#160;</a>", _expandCollapseCmd, SPHttpUtility.HtmlEncode(valueToEncode), _expandCollapseImgName, SPHttpUtility.HtmlEncode(valueToEncode), SPHttpUtility.NoEncode(valueToEncode2), _expandCollapseImgAnchorName);
			_expandCollapseAnchorControl.Text = $"<a tabindex=\"-1\"  onkeydown='WebPartMenuKeyboardClick(this, 13, 32, event);' id=\"{_expandCollapseAnchorName}\" style='cursor:hand' onclick=\"{_expandCollapseCmd}\" title=\"{SPHttpUtility.HtmlEncode(valueToEncode)}\" > &#160;{SPHttpUtility.HtmlEncode(_displayName)}</a>";
		}
	}

	public TPPanel(string displayName, WebControl control, bool expandedByDefault)
	{
		_control = control;
		_displayName = displayName;
		ExpandedByDefault = expandedByDefault;
		_expanded = ExpandedByDefault;
		if (ExpandCollapseSupported)
		{
			base.PreRender += TPPanelPreRender;
			_altTextExpand = WebPartPageResource.GetStringTemp("ExpandPanel", _displayName);
			_altTextCollapse = WebPartPageResource.GetStringTemp("CollapsePanel", _displayName);
			_expandCollapseAnchorName = _control.Attributes["id"] + "_ANCHOR";
			_expandCollapseImgName = _control.Attributes["id"] + "_IMAGE";
			_expandCollapseImgAnchorName = _control.Attributes["id"] + "_IMAGEANCHOR";
			_expandCollapseCmd = string.Format("javascript:MSOTlPn_ToggleDisplay('{0}', '{1}', '{2}', '{3}', '{4}','{5}'); return false;", _control.Attributes["id"], _expandCollapseImgName, _expandCollapseAnchorName, SPHttpUtility.EcmaScriptStringLiteralEncode(_altTextExpand), SPHttpUtility.EcmaScriptStringLiteralEncode(_altTextCollapse), _expandCollapseImgAnchorName);
		}
		EnsureChildControls();
	}

	protected override void CreateChildControls()
	{
		Table table = new Table();
		table.CellPadding = 0;
		table.CellSpacing = 0;
		table.Width = TableWidth;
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
			htmlGenericControl.Controls.Add(new LiteralControl("<label><b>&nbsp;" + SPHttpUtility.HtmlEncode(_displayName) + "</b></label>"));
		}
		table.Rows.Add(tableRow);
		tableRow.Cells.Add(tableCell);
		tableCell.Controls.Add(htmlGenericControl);
		Controls.Add(table);
		Controls.Add(_control);
	}

	private void TPPanelPreRender(object sender, EventArgs eventArgs)
	{
		if (!_expandedWasSet && SPRequestParameterUtility.GetValue<string>(Page.Request, StateFieldName, SPRequestParameterSource.Form) != null)
		{
			Expanded = SPRequestParameterUtility.GetValue<string>(Page.Request, StateFieldName, SPRequestParameterSource.Form) != "0";
		}
		ApplyExpandedState();
		Page.ClientScript.RegisterHiddenField(StateFieldName, Expanded ? "1" : "0");
		_expandedWasSet = false;
	}
}
