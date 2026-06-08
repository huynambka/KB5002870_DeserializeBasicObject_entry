using System.Globalization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace Microsoft.Office.Visio.Server.WebControls15;

internal class StatusBar : Panel, INamingContainer
{
	private bool showZoomControl = true;

	public bool ShowZoomControl
	{
		get
		{
			return showZoomControl;
		}
		set
		{
			showZoomControl = value;
		}
	}

	protected override HtmlTextWriterTag TagKey => HtmlTextWriterTag.Div;

	public StatusBar()
	{
		CssClass = "VwaStatusBar";
	}

	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		EnsureID();
		HtmlTable htmlTable = new HtmlTable();
		Controls.Add(htmlTable);
		htmlTable.CellPadding = 0;
		htmlTable.CellSpacing = 0;
		htmlTable.Attributes.Add("summary", string.Empty);
		htmlTable.Style.Add("text-align", (Direction == ContentDirection.RightToLeft) ? "right" : "left");
		HtmlTableRow htmlTableRow = new HtmlTableRow();
		htmlTable.Rows.Add(htmlTableRow);
		HtmlTableCell cell = CreateSection("Text");
		htmlTableRow.Cells.Add(cell);
		if (ShowZoomControl)
		{
			htmlTableRow.Cells.Add(CreateZoomControl());
		}
	}

	private static HtmlTableCell CreateSection(string name)
	{
		string value = string.Format(CultureInfo.InvariantCulture, "VwaStatusBar{0}", new object[1] { name });
		HtmlTableCell htmlTableCell = new HtmlTableCell();
		try
		{
			htmlTableCell.Attributes.Add("name", name);
			htmlTableCell.Attributes.Add("class", value);
			htmlTableCell.Attributes.Add("nowrap", "true");
			HtmlTableCell result = htmlTableCell;
			htmlTableCell = null;
			return result;
		}
		finally
		{
			htmlTableCell?.Dispose();
		}
	}

	private HtmlTableCell CreateZoomControl()
	{
		HtmlTableCell htmlTableCell = new HtmlTableCell();
		try
		{
			htmlTableCell.Attributes.Add("class", "VwaStatusBarZoom");
			htmlTableCell.Attributes.Add("nowrap", "true");
			ZoomControl zoomControl = new ZoomControl();
			htmlTableCell.Controls.Add(zoomControl);
			zoomControl.ID = "ZoomControl";
			zoomControl.Direction = Direction;
			HtmlTableCell result = htmlTableCell;
			htmlTableCell = null;
			return result;
		}
		finally
		{
			htmlTableCell?.Dispose();
		}
	}
}
