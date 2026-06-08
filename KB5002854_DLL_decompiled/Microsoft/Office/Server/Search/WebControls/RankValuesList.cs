using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Microsoft.Office.Server.Search.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class RankValuesList : WebControl
{
	internal RenderableBM25F _bm25Feature;

	protected override void CreateChildControls()
	{
		Table table = new Table();
		table.ID = "Terms";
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
		if (_bm25Feature != null)
		{
			_bm25Feature.CreateTermDetailControls(table);
		}
	}
}
