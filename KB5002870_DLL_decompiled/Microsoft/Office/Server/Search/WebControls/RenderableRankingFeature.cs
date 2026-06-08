using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.WebControls;

internal abstract class RenderableRankingFeature
{
	protected RankingFeature _rankingFeature;

	public float[] HNWeights => _rankingFeature.HNWeights;

	public RenderableRankingFeature(RankingFeature rankingFeature)
	{
		_rankingFeature = rankingFeature;
	}

	public abstract void CreateDocPropsControls(Table tbl);

	protected void CreateHNControls(TableRow tr)
	{
		TableCell tableCell = new TableCell();
		tr.Cells.Add(tableCell);
		tableCell.Controls.Add(new LiteralControl(string.Empty));
		for (int i = 0; i < _rankingFeature.HNWeights.Length; i++)
		{
			tableCell = new TableCell();
			tr.Cells.Add(tableCell);
			tableCell.Controls.Add(new LiteralControl(_rankingFeature.HNWeights[i].ToString()));
		}
	}
}
