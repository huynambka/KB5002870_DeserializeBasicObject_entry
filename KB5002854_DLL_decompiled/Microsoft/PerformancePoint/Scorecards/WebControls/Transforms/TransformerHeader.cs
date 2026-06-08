using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.PerformancePoint.Scorecards.ServerCommon;

namespace Microsoft.PerformancePoint.Scorecards.WebControls.Transforms;

internal sealed class TransformerHeader : Table
{
	private const string MsbiTransfrmHeader = "ms-biTransfrmHeader";

	private string _title;

	private string _description;

	private Uri _displayImagePath;

	public string Title
	{
		set
		{
			_title = value;
		}
	}

	public string Description
	{
		set
		{
			_description = value;
		}
	}

	public Uri DisplayImagePath
	{
		set
		{
			_displayImagePath = value;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		TableRow tableRow = new TableRow();
		TableRow tableRow2 = new TableRow();
		TableCell tableCell = new TableCell();
		tableCell.RowSpan = 2;
		Image image = new Image();
		image.ImageUrl = _displayImagePath.OriginalString;
		tableCell.Controls.Add(image);
		TableCell tableCell2 = new TableCell();
		LiteralControl child = ((ServerUrl.CompatibilityLevel != 14) ? new LiteralControl(string.Format(CultureInfo.InvariantCulture, "<span class=\"{1}\">{0}</span>", new object[2] { _title, "ms-biTransfrmHeader" })) : new LiteralControl(string.Format(CultureInfo.InvariantCulture, "<span style='font-size:medium;'>{0}</span>", new object[1] { _title })));
		tableCell2.Controls.Add(child);
		tableRow.Cells.Add(tableCell);
		tableRow.Cells.Add(tableCell2);
		Rows.Add(tableRow);
		TableCell tableCell3 = new TableCell();
		tableRow2.Cells.Add(tableCell3);
		LiteralControl child2 = new LiteralControl(string.Format(CultureInfo.InvariantCulture, "<span>{0}</span>", new object[1] { _description }));
		tableCell3.Controls.Add(child2);
		Rows.Add(tableRow2);
	}
}
