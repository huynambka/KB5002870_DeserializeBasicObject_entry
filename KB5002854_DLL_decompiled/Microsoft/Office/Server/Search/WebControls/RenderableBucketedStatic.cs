using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.WebControls;

internal class RenderableBucketedStatic : RenderableRankingFeature
{
	protected BucketedStatic Feature => (BucketedStatic)_rankingFeature;

	public RenderableBucketedStatic(BucketedStatic bucketedStaticFeature)
		: base(bucketedStaticFeature)
	{
	}

	public override void CreateDocPropsControls(Table tbl)
	{
		TableRow tableRow = new TableRow();
		tbl.Rows.Add(tableRow);
		TableCell tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		tableCell.Controls.Add(new LiteralControl("BucketedStatic"));
		tableCell.CssClass = "q";
		tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		tableCell.Controls.Add(new LiteralControl(Feature.Property.Name));
		string empty = string.Empty;
		empty = ((!(Feature.Property.Name == "InternalFileType")) ? Feature.Val.ToString() : (Feature.Val switch
		{
			0 => "Undefined/html", 
			1 => "Word Doc", 
			2 => "Power Point", 
			3 => "Excel", 
			4 => "Xml", 
			5 => "Text", 
			6 => "List Item", 
			7 => "Email", 
			8 => "Image", 
			9 => "Person", 
			10 => "Video", 
			11 => "SharePoint Site", 
			12 => "OneNote", 
			13 => "Publisher", 
			14 => "Visio", 
			15 => "PDF", 
			16 => "Webpage", 
			17 => "Zip", 
			18 => "Blog", 
			19 => "Discussion Board", 
			20 => "Document Library", 
			21 => "List", 
			22 => "Picture Library", 
			23 => "Picture Library Item", 
			24 => "Survey", 
			25 => "Wiki", 
			26 => "Access", 
			27 => "MicroBlog Post", 
			28 => "Community", 
			29 => "Discussion", 
			30 => "Reply", 
			_ => Feature.Val.ToString(), 
		}));
		tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		tableCell.Controls.Add(new LiteralControl(empty));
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
