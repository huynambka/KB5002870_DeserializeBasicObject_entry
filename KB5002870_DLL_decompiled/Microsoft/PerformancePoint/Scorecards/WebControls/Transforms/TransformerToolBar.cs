using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Microsoft.PerformancePoint.Scorecards.WebControls.Transforms;

internal sealed class TransformerToolBar : Table
{
	public enum DisplayMode
	{
		TextOnly,
		ImageAndText
	}

	private readonly List<TransformerToolBarCell> _toolBarCells = new List<TransformerToolBarCell>();

	private string _resourcePath;

	public string ResourcePath
	{
		set
		{
			_resourcePath = value;
		}
	}

	public void AddToolBarCell(TransformerToolBarCell toolBarCell)
	{
		_toolBarCells.Add(toolBarCell);
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		CellPadding = 0;
		CellSpacing = 0;
		CssClass = "ms-toolbar";
		TableRow tableRow = new TableRow();
		tableRow.Width = new Unit(100.0, UnitType.Percentage);
		foreach (TransformerToolBarCell toolBarCell in _toolBarCells)
		{
			toolBarCell.ResourcePath = _resourcePath;
			TableCell tableCell = new TableCell();
			tableCell.VerticalAlign = VerticalAlign.Middle;
			tableCell.Controls.Add(toolBarCell);
			tableRow.Cells.Add(tableCell);
			TableCell tableCell2 = new TableCell();
			tableCell2.Controls.Add(new LiteralControl("&nbsp;&nbsp;&nbsp;&nbsp;"));
			tableRow.Cells.Add(tableCell2);
		}
		TableCell tableCell3 = new TableCell();
		tableCell3.Width = new Unit(100.0, UnitType.Percentage);
		tableRow.Cells.Add(tableCell3);
		Rows.Add(tableRow);
	}
}
