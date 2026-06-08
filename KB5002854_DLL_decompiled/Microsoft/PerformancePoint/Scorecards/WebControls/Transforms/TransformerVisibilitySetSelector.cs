using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Microsoft.PerformancePoint.Scorecards.WebControls.Transforms;

internal class TransformerVisibilitySetSelector : Control
{
	private const string _consumerDefault = "__default__";

	private const string _checkBoxId = "VisibilityCheckBoxList";

	private DataTable _providerDataTable;

	private CheckBoxList _checkBoxList;

	private Panel _checkBoxPanel;

	private List<int> _visibilitySelectionsIndexes = new List<int>();

	private readonly TransformerToolBar _transformerToolBar = new TransformerToolBar();

	private TransformerToolBarCell _selectAllToolBarCell;

	private TransformerToolBarCell _selectNoneToolBarCell;

	private TransformerToolBarCell _invertSelectionsToolBarCell;

	private string _resourcePath;

	public bool IsDefined
	{
		get
		{
			if (_checkBoxList != null && _checkBoxList.SelectedItem != null)
			{
				return true;
			}
			return false;
		}
	}

	public bool IsDefaultVisibility => _checkBoxList.Items[0].Selected;

	public string ProviderParameterName
	{
		get
		{
			if (_providerDataTable == null)
			{
				return string.Empty;
			}
			return _providerDataTable.TableName;
		}
	}

	public List<string> VisibilitySelections
	{
		get
		{
			List<string> list = new List<string>();
			foreach (ListItem item in _checkBoxList.Items)
			{
				if (!(item.Value == "__default__") && item.Selected)
				{
					list.Add(item.Value);
				}
			}
			return list;
		}
	}

	public string ResourcePath
	{
		get
		{
			return _resourcePath;
		}
		set
		{
			_resourcePath = value;
		}
	}

	public void Initialize(DataTable providerDataTable, string providerKeyColumn, string providerDisplayColumn, List<string> visibilitySelections, bool isDefaultVisibility)
	{
		_providerDataTable = providerDataTable;
		if (_providerDataTable == null)
		{
			return;
		}
		int ordinal = _providerDataTable.Columns[providerKeyColumn].Ordinal;
		int ordinal2 = _providerDataTable.Columns[providerDisplayColumn].Ordinal;
		if (_providerDataTable.Columns[ordinal].DataType != typeof(string) || _providerDataTable.Columns[ordinal2].DataType != typeof(string))
		{
			return;
		}
		_transformerToolBar.ID = "ConditionalVisibilityToolBar";
		_transformerToolBar.ResourcePath = ResourcePath;
		_transformerToolBar.Width = 550;
		_selectAllToolBarCell = new SelectAllToolBarCell("ConditionalVisibilitySelectAll");
		TransformerToolBarCell selectAllToolBarCell = _selectAllToolBarCell;
		selectAllToolBarCell.OnLinkClick = (EventHandler<EventArgs>)Delegate.Combine(selectAllToolBarCell.OnLinkClick, new EventHandler<EventArgs>(OnSelectAllClick));
		_transformerToolBar.AddToolBarCell(_selectAllToolBarCell);
		_selectNoneToolBarCell = new SelectNoneToolBarCell("ConditionalVisibilitySelectNone");
		TransformerToolBarCell selectNoneToolBarCell = _selectNoneToolBarCell;
		selectNoneToolBarCell.OnLinkClick = (EventHandler<EventArgs>)Delegate.Combine(selectNoneToolBarCell.OnLinkClick, new EventHandler<EventArgs>(OnSelectNoneClick));
		_transformerToolBar.AddToolBarCell(_selectNoneToolBarCell);
		_invertSelectionsToolBarCell = new InvertSelectsToolBarCell("ConditionalVisibilityInvertSelections");
		TransformerToolBarCell invertSelectionsToolBarCell = _invertSelectionsToolBarCell;
		invertSelectionsToolBarCell.OnLinkClick = (EventHandler<EventArgs>)Delegate.Combine(invertSelectionsToolBarCell.OnLinkClick, new EventHandler<EventArgs>(OnInvertSelectionsClick));
		_transformerToolBar.AddToolBarCell(_invertSelectionsToolBarCell);
		_checkBoxList = new CheckBoxList();
		_checkBoxList.ID = "VisibilityCheckBoxList";
		_checkBoxList.BorderStyle = BorderStyle.None;
		_checkBoxList.RepeatLayout = RepeatLayout.Flow;
		_checkBoxList.Attributes.CssStyle.Add("padding-left", "5px");
		ListItem listItem = new ListItem(ClientResources.GetString("ConditionalVisibility.DefaultCaption"), "__default__");
		listItem.Selected = isDefaultVisibility;
		_checkBoxList.Items.Add(listItem);
		foreach (DataRow row in _providerDataTable.Rows)
		{
			if (row[ordinal2] != DBNull.Value && row[ordinal] != DBNull.Value)
			{
				ListItem listItem2 = new ListItem((string)row[ordinal2], (string)row[ordinal]);
				if (visibilitySelections.Contains((string)row[ordinal]))
				{
					listItem2.Selected = true;
				}
				_checkBoxList.Items.Add(listItem2);
			}
		}
		_checkBoxPanel = new Panel();
		_checkBoxPanel.Style.Add(HtmlTextWriterStyle.Overflow, "auto");
		_checkBoxPanel.Controls.Add(_checkBoxList);
	}

	private void OnSelectAllClick(object sender, EventArgs e)
	{
		foreach (ListItem item in _checkBoxList.Items)
		{
			item.Selected = true;
		}
	}

	private void OnInvertSelectionsClick(object sender, EventArgs e)
	{
		foreach (ListItem item in _checkBoxList.Items)
		{
			item.Selected = !item.Selected;
		}
	}

	private void OnSelectNoneClick(object sender, EventArgs e)
	{
		foreach (ListItem item in _checkBoxList.Items)
		{
			item.Selected = false;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (_transformerToolBar != null)
		{
			Controls.Add(_transformerToolBar);
		}
		if (_checkBoxPanel != null)
		{
			_checkBoxPanel.Width = new Unit(100.0, UnitType.Percentage);
			_checkBoxPanel.Height = new Unit(136.0, UnitType.Pixel);
			_checkBoxPanel.Style.Add(HtmlTextWriterStyle.BackgroundColor, "white");
			_checkBoxList.Width = new Unit(100.0, UnitType.Percentage);
			Controls.Add(_checkBoxPanel);
		}
	}
}
