using System.Globalization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Visio.Server.Internal.Resources;

namespace Microsoft.Office.Visio.Server.WebControls15;

internal class Frame : Panel, INamingContainer
{
	protected HtmlTable titleBarControl;

	private HtmlTableRow titleRowControl;

	private HtmlTableCell titleControl;

	private bool allowResize = true;

	protected override HtmlTextWriterTag TagKey => HtmlTextWriterTag.Div;

	protected HtmlTable TitleBarControl => titleBarControl;

	protected HtmlTableRow TitleRowControl => titleRowControl;

	protected HtmlTableCell TitleControl => titleControl;

	protected bool AllowResize
	{
		get
		{
			return allowResize;
		}
		set
		{
			allowResize = value;
		}
	}

	public Frame()
	{
		CssClass = "VwaFrame";
	}

	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		EnsureID();
		Controls.Add(CreateTitleBar());
		CreateContent();
		if (AllowResize)
		{
			Controls.Add(CreateMargin("W"));
			Controls.Add(CreateMargin("N"));
			Controls.Add(CreateMargin("E"));
			Controls.Add(CreateMargin("S"));
			Controls.Add(CreateCorner("SW"));
			Controls.Add(CreateCorner("NW"));
			Controls.Add(CreateCorner("NE"));
			Controls.Add(CreateCorner("SE"));
		}
	}

	protected virtual void CreateContent()
	{
	}

	protected virtual HtmlControl CreateTitleBar()
	{
		HtmlTable htmlTable = (titleBarControl = new HtmlTable());
		htmlTable.ID = "TitleBar";
		htmlTable.Attributes.Add("class", "VwaFrameTitleBar");
		htmlTable.CellPadding = 0;
		htmlTable.CellSpacing = 0;
		htmlTable.Attributes.Add("summary", string.Empty);
		HtmlTableRow htmlTableRow = (titleRowControl = new HtmlTableRow());
		htmlTable.Rows.Add(htmlTableRow);
		titleControl = CreateTitleCell();
		htmlTableRow.Cells.Add(titleControl);
		htmlTableRow.Cells.Add(CreateCloseButton());
		return htmlTable;
	}

	private static HtmlTableCell CreateTitleCell()
	{
		HtmlTableCell htmlTableCell = new HtmlTableCell();
		try
		{
			htmlTableCell.ID = "Title";
			htmlTableCell.Attributes.Add("class", "VwaFrameTitle");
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

	private static HtmlControl CreateMargin(string direction)
	{
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
		try
		{
			htmlGenericControl.ID = string.Format(CultureInfo.InvariantCulture, "Margin{0}", new object[1] { direction });
			string value = string.Format(CultureInfo.InvariantCulture, "VwaFrameMargin VwaFrame{0}Margin", new object[1] { direction });
			htmlGenericControl.Attributes.Add("class", value);
			htmlGenericControl.InnerHtml = "&nbsp;";
			HtmlGenericControl result = htmlGenericControl;
			htmlGenericControl = null;
			return result;
		}
		finally
		{
			htmlGenericControl?.Dispose();
		}
	}

	private static HtmlControl CreateCorner(string direction)
	{
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
		try
		{
			htmlGenericControl.ID = string.Format(CultureInfo.InvariantCulture, "Corner{0}", new object[1] { direction });
			string value = string.Format(CultureInfo.InvariantCulture, "VwaFrameCorner VwaFrame{0}Corner", new object[1] { direction });
			htmlGenericControl.Attributes.Add("class", value);
			htmlGenericControl.InnerHtml = "&nbsp;";
			HtmlGenericControl result = htmlGenericControl;
			htmlGenericControl = null;
			return result;
		}
		finally
		{
			htmlGenericControl?.Dispose();
		}
	}

	private HtmlTableCell CreateCloseButton()
	{
		string src = null;
		if (Page != null && Page.ClientScript != null)
		{
			src = Page.ClientScript.GetWebResourceUrl(GetType(), "Microsoft.Office.Visio.Server.WebControls15.Images.AllImages.png");
		}
		HtmlTableCell htmlTableCell = new HtmlTableCell();
		try
		{
			htmlTableCell.Attributes.Add("class", "VwaFrameClose");
			htmlTableCell.Attributes.Add("nowrap", "true");
			HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
			htmlTableCell.Controls.Add(htmlGenericControl);
			htmlGenericControl.ID = "CloseButton";
			htmlGenericControl.Attributes.Add("class", "VwaFrameClose");
			htmlGenericControl.Attributes.Add("name", "FrameClose");
			htmlGenericControl.Attributes.Add("title", StringResourceManager.GetString("CloseButtonTooltipText"));
			htmlGenericControl.Attributes.Add("role", "button");
			HtmlImage htmlImage = new HtmlImage();
			htmlGenericControl.Controls.Add(htmlImage);
			htmlImage.Src = src;
			htmlImage.Attributes.Add("alt", "");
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
