using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.PWA.GridStructs;

namespace Microsoft.Office.Project.PWA.CommonControls;

[Serializable]
public sealed class XmlGridSelectorColumn : BoundColumn, IDisposable
{
	private bool _fWebStyle;

	private HtmlInputCheckBox _cbCheckAll;

	void IDisposable.Dispose()
	{
		if (_cbCheckAll != null)
		{
			_cbCheckAll.Dispose();
		}
	}

	public XmlGridSelectorColumn(bool fWebStyle)
	{
		_fWebStyle = fWebStyle;
	}

	public override void InitializeCell(TableCell cell, int columnIndex, ListItemType itemType)
	{
		base.InitializeCell(cell, columnIndex, itemType);
		cell.EnableViewState = false;
		if (itemType == ListItemType.Item || itemType == ListItemType.AlternatingItem || itemType == ListItemType.Header)
		{
			cell.DataBinding += OnDataBindColumn;
		}
	}

	private void OnDataBindColumn(object sender, EventArgs e)
	{
		TableCell tableCell = (TableCell)sender;
		DataGridItem dataGridItem = (DataGridItem)tableCell.NamingContainer;
		XmlGridRow xmlGridRow = (XmlGridRow)dataGridItem.DataItem;
		int num = dataGridItem.DataSetIndex + 1;
		tableCell.Attributes.Add("class", "XmlGridSelectorCell");
		HtmlControl htmlControl = null;
		if (_fWebStyle)
		{
			tableCell.Attributes.Add("id", "WebStyleSelectorCell");
			tableCell.Style.Add("width", "40px");
			switch (dataGridItem.ItemType)
			{
			case ListItemType.Item:
			case ListItemType.AlternatingItem:
				if (!xmlGridRow.IsGroupHeader)
				{
					htmlControl = new HtmlInputCheckBox();
					((HtmlInputCheckBox)htmlControl).Checked = xmlGridRow.IsSelected;
					if (_cbCheckAll != null && !xmlGridRow.IsSelected)
					{
						_cbCheckAll.Checked = false;
					}
				}
				break;
			case ListItemType.Header:
				_cbCheckAll = new HtmlInputCheckBox();
				_cbCheckAll.Checked = true;
				htmlControl = _cbCheckAll;
				break;
			}
		}
		else
		{
			tableCell.Attributes.Add("id", "SelectorCell");
			htmlControl = new HtmlGenericControl("A");
		}
		if (htmlControl != null)
		{
			htmlControl.EnableViewState = false;
			htmlControl.Attributes.Add("title", (num == 0) ? PJUtility.GetLocalizedString("SHARED_SELECT_ALL") : PJUtility.GetLocalizedString("WEBCONTROLS_XMLGRIDCOLUMN_CHECKBOX_ALT"));
			htmlControl.Attributes.Add("tabIndex", "0");
			tableCell.Controls.Add(htmlControl);
		}
	}
}
