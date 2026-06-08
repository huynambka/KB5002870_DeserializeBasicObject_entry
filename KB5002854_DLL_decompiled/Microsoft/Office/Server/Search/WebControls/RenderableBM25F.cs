using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.WebControls;

internal class RenderableBM25F : RenderableRankingFeature
{
	protected BM25 Feature => (BM25)_rankingFeature;

	public RenderableBM25F(BM25 bm25RankingFeature)
		: base(bm25RankingFeature)
	{
	}

	public void CreateTermDetailControls(Table tbl)
	{
		TableRow tableRow = new TableRow();
		tbl.Rows.Add(tableRow);
		TableCell tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		tableCell.Controls.Add(new LiteralControl(""));
		foreach (QueryTerm term in Feature.Terms)
		{
			tableCell = new TableCell();
			tableRow.Cells.Add(tableCell);
			tableCell.Controls.Add(new LiteralControl("<B>" + SPHttpUtility.HtmlEncode(term.TermName) + "</B>"));
		}
		tableRow = new TableRow();
		tbl.Rows.Add(tableRow);
		tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		tableCell.Controls.Add(new LiteralControl("n"));
		tableCell.CssClass = "q";
		foreach (QueryTerm term2 in Feature.Terms)
		{
			tableCell = new TableCell();
			tableRow.Cells.Add(tableCell);
			tableCell.Controls.Add(new LiteralControl(term2.n.ToString()));
		}
		tableRow = new TableRow();
		tbl.Rows.Add(tableRow);
		tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		tableCell.Controls.Add(new LiteralControl("BM25 Weight"));
		tableCell.CssClass = "q";
		foreach (QueryTerm term3 in Feature.Terms)
		{
			tableCell = new TableCell();
			tableRow.Cells.Add(tableCell);
			tableCell.Controls.Add(new LiteralControl(term3.RW.ToString()));
		}
		tableRow = new TableRow();
		tbl.Rows.Add(tableRow);
		tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		tableCell.Controls.Add(new LiteralControl("N"));
		tableCell.CssClass = "q";
		foreach (QueryTerm term4 in Feature.Terms)
		{
			tableCell = new TableCell();
			tableRow.Cells.Add(tableCell);
			tableCell.Controls.Add(new LiteralControl(term4.N.ToString()));
		}
		tableRow = new TableRow();
		tbl.Rows.Add(tableRow);
		tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		tableCell.Controls.Add(new LiteralControl("Weighted TF"));
		tableCell.CssClass = "q";
		foreach (QueryTerm term5 in Feature.Terms)
		{
			tableCell = new TableCell();
			tableRow.Cells.Add(tableCell);
			tableCell.Controls.Add(new LiteralControl(term5.TFW.ToString()));
		}
		tableRow = new TableRow();
		tbl.Rows.Add(tableRow);
		tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		tableCell.Controls.Add(new LiteralControl("Term Score"));
		tableCell.CssClass = "q";
		foreach (QueryTerm term6 in Feature.Terms)
		{
			tableCell = new TableCell();
			tableRow.Cells.Add(tableCell);
			tableCell.Controls.Add(new LiteralControl(term6.Score.ToString()));
		}
	}

	public void CreatePropDetailControls(Table tbl)
	{
		TableRow tableRow = new TableRow();
		tbl.Rows.Add(tableRow);
		TableCell tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		tableCell.Controls.Add(new LiteralControl("<B>Term</B>"));
		tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		tableCell.Controls.Add(new LiteralControl("<B>Property</B>"));
		tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		tableCell.Controls.Add(new LiteralControl("<B>Weight</B>"));
		tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		tableCell.Controls.Add(new LiteralControl("<B>B</B>"));
		tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		tableCell.Controls.Add(new LiteralControl("<B>Original TF</B>"));
		tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		tableCell.Controls.Add(new LiteralControl("<B>Weighted TF</B>"));
		tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		tableCell.Controls.Add(new LiteralControl("<B>Length</B>"));
		tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		tableCell.Controls.Add(new LiteralControl("<B>AVDL</B>"));
		tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		tableCell.Controls.Add(new LiteralControl("<B>DL/AVDL</B>"));
		tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		tableCell.Controls.Add(new LiteralControl("<B>DL Factor</B>"));
		tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		tableCell.Controls.Add(new LiteralControl("<B>Normalized TF</B>"));
		foreach (QueryTerm term in Feature.Terms)
		{
			foreach (Pid pid in term.Pids)
			{
				tableRow = new TableRow();
				tbl.Rows.Add(tableRow);
				tableCell = new TableCell();
				tableRow.Cells.Add(tableCell);
				tableCell.Controls.Add(new LiteralControl(SPHttpUtility.HtmlEncode(term.TermName)));
				tableCell = new TableCell();
				tableRow.Cells.Add(tableCell);
				tableCell.Controls.Add(new LiteralControl(pid.Name));
				tableCell = new TableCell();
				tableRow.Cells.Add(tableCell);
				tableCell.Controls.Add(new LiteralControl(pid.Weight.ToString()));
				tableCell = new TableCell();
				tableRow.Cells.Add(tableCell);
				tableCell.Controls.Add(new LiteralControl(pid.B.ToString()));
				tableCell = new TableCell();
				tableRow.Cells.Add(tableCell);
				tableCell.Controls.Add(new LiteralControl(pid.TF.ToString()));
				tableCell = new TableCell();
				tableRow.Cells.Add(tableCell);
				tableCell.Controls.Add(new LiteralControl(pid.TFW.ToString()));
				tableCell = new TableCell();
				tableRow.Cells.Add(tableCell);
				tableCell.Controls.Add(new LiteralControl(pid.DL.ToString()));
				tableCell = new TableCell();
				tableRow.Cells.Add(tableCell);
				tableCell.Controls.Add(new LiteralControl(pid.AVDL.ToString()));
				tableCell = new TableCell();
				tableRow.Cells.Add(tableCell);
				tableCell.Controls.Add(new LiteralControl(pid.DLAvdl.ToString()));
				tableCell = new TableCell();
				tableRow.Cells.Add(tableCell);
				tableCell.Controls.Add(new LiteralControl(pid.DLNorm.ToString()));
				tableCell = new TableCell();
				tableRow.Cells.Add(tableCell);
				tableCell.Controls.Add(new LiteralControl(pid.TFNorm.ToString()));
			}
		}
	}

	public override void CreateDocPropsControls(Table tbl)
	{
		TableRow tableRow = new TableRow();
		tbl.Rows.Add(tableRow);
		TableCell tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		tableCell.Controls.Add(new LiteralControl("BM25"));
		tableCell.CssClass = "q";
		tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		tableCell.Controls.Add(new LiteralControl(string.Empty));
		tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		tableCell.Controls.Add(new LiteralControl(Feature.Score.ToString()));
		tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		tableCell.Controls.Add(new LiteralControl(string.Empty));
		tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		tableCell.Controls.Add(new LiteralControl(string.Empty));
		tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		tableCell.Controls.Add(new LiteralControl(string.Empty));
		tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		tableCell.Controls.Add(new LiteralControl(string.Empty));
		tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		tableCell.Controls.Add(new LiteralControl(string.Empty));
		tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		tableCell.Controls.Add(new LiteralControl(string.Empty));
		CreateHNControls(tableRow);
	}
}
