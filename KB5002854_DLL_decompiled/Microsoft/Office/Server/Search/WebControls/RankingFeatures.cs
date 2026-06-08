using System.Collections.Generic;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Microsoft.Office.Server.Search.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class RankingFeatures : WebControl
{
	internal List<RenderableRankingFeature> _RankingFeatures;

	protected override void CreateChildControls()
	{
		Table table = new Table();
		table.ID = "DocRankProps";
		table.Attributes.Add("cellSpacing", "0");
		table.Attributes.Add("cellPadding", "3");
		table.Attributes.Add("width", "100%");
		table.BorderWidth = 0;
		Controls.Add(table);
		TableRow tableRow = new TableRow();
		table.Rows.Add(tableRow);
		TableCell tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		tableCell.Controls.Add(new LiteralControl("<B>Feature</B>"));
		tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		tableCell.Controls.Add(new LiteralControl("<B>Property</B>"));
		tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		tableCell.Controls.Add(new LiteralControl("<B>Value</B>"));
		tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		tableCell.Controls.Add(new LiteralControl("<B>Transformed</B>"));
		tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		tableCell.Controls.Add(new LiteralControl("<B>Normalized</B>"));
		tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		tableCell.Controls.Add(new LiteralControl("<B>MinSpan Len</B>"));
		tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		tableCell.Controls.Add(new LiteralControl("<B>Span Count</B>"));
		tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		tableCell.Controls.Add(new LiteralControl("<B>Span Terms</B>"));
		tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		tableCell.Controls.Add(new LiteralControl("<B>Rarest Term</B>"));
		tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		tableCell.Controls.Add(new LiteralControl(string.Empty));
		if (_RankingFeatures == null)
		{
			return;
		}
		int num = _RankingFeatures[0].HNWeights.Length;
		for (int i = 0; i < num; i++)
		{
			tableCell = new TableCell();
			tableRow.Cells.Add(tableCell);
			tableCell.Controls.Add(new LiteralControl("<B>Node " + i + "</B>"));
		}
		foreach (RenderableRankingFeature rankingFeature in _RankingFeatures)
		{
			rankingFeature.CreateDocPropsControls(table);
		}
	}
}
