using System.Collections;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class AdminGridView : SPGridView
{
	private string _emptyDataText;

	public string EmptyDataText
	{
		get
		{
			return _emptyDataText;
		}
		set
		{
			_emptyDataText = value;
		}
	}

	protected override int CreateChildControls(IEnumerable dataSource, bool dataBinding)
	{
		int num = ((SPGridView)this).CreateChildControls(dataSource, dataBinding);
		if (num == 0)
		{
			((CompositeDataBoundControl)this).Controls.Clear();
			Table table = new Table();
			table.Width = Unit.Percentage(100.0);
			table.ID = ((Control)(object)this).ID;
			GridViewRow gridViewRow = ((SPGridView)this).CreateRow(-1, -1, DataControlRowType.Header, DataControlRowState.Normal);
			gridViewRow.CssClass = "ms-vh2-nofilter-notextalign ms-vh2-gridview";
			table.CellSpacing = 0;
			gridViewRow.HorizontalAlign = HorizontalAlign.Left;
			DataControlField[] array = new DataControlField[((GridView)(object)this).Columns.Count];
			((GridView)(object)this).Columns.CopyTo(array, 0);
			((GridView)(object)this).InitializeRow(gridViewRow, array);
			table.Rows.Add(gridViewRow);
			gridViewRow = new GridViewRow(-1, -1, DataControlRowType.DataRow, DataControlRowState.Normal);
			TableCell tableCell = new TableCell();
			tableCell.ColumnSpan = ((GridView)(object)this).Columns.Count;
			tableCell.Width = Unit.Percentage(100.0);
			tableCell.CssClass = "ms-descriptiontext";
			tableCell.Controls.Add(new LiteralControl(_emptyDataText));
			gridViewRow.Cells.Add(tableCell);
			table.Rows.Add(gridViewRow);
			((Control)(object)this).Controls.Add(table);
			((GridView)this).EmptyDataText = "";
		}
		return num;
	}
}
