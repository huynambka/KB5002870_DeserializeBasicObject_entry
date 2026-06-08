using System;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class DocProps : WebControl
{
	internal string _Path = string.Empty;

	internal string _Title = string.Empty;

	internal string _Language = string.Empty;

	internal int _iExternalDocId = -1;

	internal int _iInternalDocId = -1;

	internal float _Score;

	internal float _OriginalScore;

	internal string _ModelType = string.Empty;

	internal Guid _ModelId = Guid.Empty;

	protected override void CreateChildControls()
	{
		Table table = new Table();
		table.ID = "DocProps";
		table.Attributes.Add("cellSpacing", "0");
		table.Attributes.Add("cellPadding", "3");
		table.Attributes.Add("width", "100%");
		table.BorderWidth = 0;
		Controls.Add(table);
		TableRow tableRow = new TableRow();
		table.Rows.Add(tableRow);
		TableCell tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		tableCell.Attributes.Add("class", "ch");
		tableCell.Attributes.Add("bgColor", "#ccddee");
		tableCell.Controls.Add(new LiteralControl("<FONT size=\"-1\">"));
		if (_Path.Length > 0)
		{
			tableRow = new TableRow();
			table.Rows.Add(tableRow);
			tableCell = new TableCell();
			tableRow.Cells.Add(tableCell);
			tableCell.Controls.Add(new LiteralControl("URL"));
			tableCell.CssClass = "q";
			tableCell = new TableCell();
			tableRow.Cells.Add(tableCell);
			tableCell.Controls.Add(new LiteralControl(SPHttpUtility.HtmlEncode(_Path)));
		}
		if (_Title.Length > 0)
		{
			tableRow = new TableRow();
			table.Rows.Add(tableRow);
			tableCell = new TableCell();
			tableRow.Cells.Add(tableCell);
			tableCell.Controls.Add(new LiteralControl("Title"));
			tableCell.CssClass = "q";
			tableCell = new TableCell();
			tableRow.Cells.Add(tableCell);
			tableCell.Controls.Add(new LiteralControl(SPHttpUtility.HtmlEncode(_Title)));
		}
		if (_Language.Length > 0)
		{
			tableRow = new TableRow();
			table.Rows.Add(tableRow);
			tableCell = new TableCell();
			tableRow.Cells.Add(tableCell);
			tableCell.Controls.Add(new LiteralControl("Language"));
			tableCell.CssClass = "q";
			tableCell = new TableCell();
			tableRow.Cells.Add(tableCell);
			tableCell.Controls.Add(new LiteralControl(SPHttpUtility.HtmlEncode(_Language)));
		}
		tableRow = new TableRow();
		table.Rows.Add(tableRow);
		tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		tableCell.Controls.Add(new LiteralControl("External DocId"));
		tableCell.CssClass = "q";
		tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		tableCell.Controls.Add(new LiteralControl(_iExternalDocId.ToString()));
		tableRow = new TableRow();
		table.Rows.Add(tableRow);
		tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		tableCell.Controls.Add(new LiteralControl("Internal DocId"));
		tableCell.CssClass = "q";
		tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		tableCell.Controls.Add(new LiteralControl(_iInternalDocId.ToString()));
		tableRow = new TableRow();
		table.Rows.Add(tableRow);
		tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		tableCell.Controls.Add(new LiteralControl("Normalized Rank"));
		tableCell.CssClass = "q";
		tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		tableCell.Controls.Add(new LiteralControl(_Score.ToString()));
		tableRow = new TableRow();
		table.Rows.Add(tableRow);
		tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		tableCell.Controls.Add(new LiteralControl("OriginalScore"));
		tableCell.CssClass = "q";
		tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		tableCell.Controls.Add(new LiteralControl(_OriginalScore.ToString()));
		tableRow = new TableRow();
		table.Rows.Add(tableRow);
		tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		tableCell.Controls.Add(new LiteralControl("Ranking Model Type"));
		tableCell.CssClass = "q";
		tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		tableCell.Controls.Add(new LiteralControl(_ModelType.ToString()));
		tableRow = new TableRow();
		table.Rows.Add(tableRow);
		tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		tableCell.Controls.Add(new LiteralControl("Ranking Model ID"));
		tableCell.CssClass = "q";
		tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		tableCell.Controls.Add(new LiteralControl(SPHttpUtility.HtmlEncode(_ModelId.ToString())));
	}
}
