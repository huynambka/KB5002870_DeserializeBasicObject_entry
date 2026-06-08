using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Visio.Server.Internal.Resources;

namespace Microsoft.Office.Visio.Server.WebControls;

internal sealed class Toolbar : Panel, INamingContainer
{
	internal const string ToolbarBGSmallImage = "Microsoft.Office.Visio.Server.WebControls.Images.ToolbarBGSmall.png";

	internal const string ToolbarBGLargeImage = "Microsoft.Office.Visio.Server.WebControls.Images.ToolbarBGLarge.png";

	private string diagramPath = string.Empty;

	private bool showOfficeButton = true;

	private bool showRefresh = true;

	private bool showOpenInVisio = true;

	private bool showPageNavigation = true;

	private bool showZoomControl = true;

	private bool showShapeInfoButton = true;

	private bool showTitleBar;

	public string DiagramPath
	{
		get
		{
			return diagramPath;
		}
		set
		{
			diagramPath = ((value != null) ? value : string.Empty);
		}
	}

	public bool ShowOfficeButton
	{
		get
		{
			return showOfficeButton;
		}
		set
		{
			showOfficeButton = value;
		}
	}

	public bool ShowRefresh
	{
		get
		{
			return showRefresh;
		}
		set
		{
			showRefresh = value;
		}
	}

	public bool ShowOpenInVisio
	{
		get
		{
			return showOpenInVisio;
		}
		set
		{
			showOpenInVisio = value;
		}
	}

	public bool ShowPageNavigation
	{
		get
		{
			return showPageNavigation;
		}
		set
		{
			showPageNavigation = value;
		}
	}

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

	public bool ShowShapeInfoButton
	{
		get
		{
			return showShapeInfoButton;
		}
		set
		{
			showShapeInfoButton = value;
		}
	}

	public bool ShowTitleBar
	{
		get
		{
			return showTitleBar;
		}
		set
		{
			showTitleBar = value;
		}
	}

	protected override HtmlTextWriterTag TagKey => HtmlTextWriterTag.Div;

	public Toolbar()
	{
		CssClass = "VwaToolbar";
	}

	protected override void OnPreRender(EventArgs e)
	{
		EnsureID();
		if (ShowTitleBar)
		{
			CssClass += " VwaToolbarLarge";
			Controls.Add(CreateTitleBar());
		}
		else
		{
			CssClass += " VwaToolbarSmall";
		}
		HtmlTable htmlTable = new HtmlTable();
		Controls.Add(htmlTable);
		htmlTable.CellPadding = 0;
		htmlTable.CellSpacing = 0;
		htmlTable.Attributes.Add("summary", string.Empty);
		HtmlTableRow htmlTableRow = new HtmlTableRow();
		htmlTable.Rows.Add(htmlTableRow);
		if (ShowOfficeButton)
		{
			htmlTableRow.Cells.Add(CreateOfficeButton());
		}
		HtmlTableCell htmlTableCell = new HtmlTableCell();
		htmlTableRow.Cells.Add(htmlTableCell);
		htmlTableCell.Attributes.Add("class", "VwaToolbarMargin");
		if (ShowOpenInVisio)
		{
			htmlTableRow.Cells.Add(CreateButton("OpenInVisio"));
		}
		if (ShowRefresh)
		{
			htmlTableRow.Cells.Add(CreateButton("Refresh"));
		}
		if (ShowPageNavigation)
		{
			htmlTableRow.Cells.Add(CreatePageControl());
		}
		else
		{
			htmlTableRow.Cells.Add(CreatePlaceholder());
		}
		if (ShowZoomControl)
		{
			htmlTableRow.Cells.Add(CreateZoomControl());
		}
		if (ShowShapeInfoButton)
		{
			htmlTableRow.Cells.Add(CreateButton("ShapeInfo", textVisible: false));
		}
		htmlTableCell = new HtmlTableCell();
		htmlTableRow.Cells.Add(htmlTableCell);
		htmlTableCell.Attributes.Add("class", "VwaToolbarMargin");
		base.OnPreRender(e);
	}

	private static HtmlTableCell CreatePlaceholder()
	{
		HtmlTableCell htmlTableCell = new HtmlTableCell();
		try
		{
			htmlTableCell.Attributes.Add("class", "VwaToolbarPlaceholder");
			htmlTableCell.Attributes.Add("nowrap", "true");
			htmlTableCell.InnerHtml = "&nbsp;";
			HtmlTableCell result = htmlTableCell;
			htmlTableCell = null;
			return result;
		}
		finally
		{
			htmlTableCell?.Dispose();
		}
	}

	private HtmlControl CreateTitleBar()
	{
		HtmlTable htmlTable = new HtmlTable();
		try
		{
			htmlTable.CellPadding = 0;
			htmlTable.CellSpacing = 0;
			htmlTable.Attributes.Add("summary", string.Empty);
			HtmlTableRow htmlTableRow = new HtmlTableRow();
			htmlTable.Rows.Add(htmlTableRow);
			HtmlTableCell htmlTableCell = new HtmlTableCell();
			htmlTableRow.Cells.Add(htmlTableCell);
			htmlTableCell.Attributes.Add("class", "VwaTitle");
			htmlTableCell.Attributes.Add("nowrap", "true");
			htmlTableCell.InnerText = StringResourceManager.GetString("VisioWebAccess");
			htmlTableRow.Cells.Add(CreateButton("VwaClose", "VwaTitleBarButton VwaCloseButton", null, "CloseButtonTooltipText"));
			HtmlTable result = htmlTable;
			htmlTable = null;
			return result;
		}
		finally
		{
			htmlTable?.Dispose();
		}
	}

	private HtmlTableCell CreateOfficeButton()
	{
		string src = null;
		if (Page != null && Page.ClientScript != null)
		{
			src = Page.ClientScript.GetWebResourceUrl(GetType(), "Microsoft.Office.Visio.Server.WebControls.Images.AllImages.png");
		}
		HtmlTableCell htmlTableCell = new HtmlTableCell("td");
		try
		{
			htmlTableCell.Attributes.Add("class", "VwaOfficeButton");
			HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
			htmlTableCell.Controls.Add(htmlGenericControl);
			htmlGenericControl.ID = "OfficeButton";
			htmlGenericControl.Attributes.Add("class", "VwaOfficeButton");
			HtmlImage htmlImage = new HtmlImage();
			htmlGenericControl.Controls.Add(htmlImage);
			htmlImage.Src = src;
			HtmlTableCell result = htmlTableCell;
			htmlTableCell = null;
			return result;
		}
		finally
		{
			htmlTableCell?.Dispose();
		}
	}

	private HtmlTableCell CreateButton(string name, bool textVisible = true)
	{
		string textResourceName = (textVisible ? string.Format(CultureInfo.InvariantCulture, "{0}ButtonText", new object[1] { name }) : null);
		string tooltipTextResourceName = string.Format(CultureInfo.InvariantCulture, "{0}ButtonTooltipText", new object[1] { name });
		string cssClassName = string.Format(CultureInfo.InvariantCulture, "VwaToolbarButton Vwa{0}Button", new object[1] { name });
		return CreateButton(name, cssClassName, textResourceName, tooltipTextResourceName);
	}

	private HtmlTableCell CreateButton(string name, string cssClassName, string textResourceName, string tooltipTextResourceName)
	{
		string src = null;
		if (Page != null && Page.ClientScript != null)
		{
			src = Page.ClientScript.GetWebResourceUrl(GetType(), "Microsoft.Office.Visio.Server.WebControls.Images.AllImages.png");
		}
		HtmlTableCell htmlTableCell = new HtmlTableCell();
		try
		{
			htmlTableCell.Attributes.Add("class", cssClassName);
			htmlTableCell.Attributes.Add("nowrap", "true");
			HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
			htmlTableCell.Controls.Add(htmlGenericControl);
			htmlGenericControl.ID = string.Format(CultureInfo.InvariantCulture, "{0}Button", new object[1] { name });
			htmlGenericControl.Attributes.Add("class", cssClassName);
			htmlGenericControl.Attributes.Add("name", name);
			htmlGenericControl.Attributes.Add("title", StringResourceManager.GetString(tooltipTextResourceName));
			HtmlImage htmlImage = new HtmlImage();
			htmlGenericControl.Controls.Add(htmlImage);
			htmlImage.Src = src;
			htmlImage.Attributes.Add("unselectable", "on");
			if (textResourceName != null)
			{
				HtmlGenericControl htmlGenericControl2 = new HtmlGenericControl("span");
				htmlGenericControl.Controls.Add(htmlGenericControl2);
				htmlGenericControl2.InnerText = StringResourceManager.GetString(textResourceName);
				htmlGenericControl2.Attributes.Add("unselectable", "on");
			}
			HtmlTableCell result = htmlTableCell;
			htmlTableCell = null;
			return result;
		}
		finally
		{
			htmlTableCell?.Dispose();
		}
	}

	private HtmlTableCell CreatePageControl()
	{
		HtmlTableCell htmlTableCell = new HtmlTableCell();
		try
		{
			htmlTableCell.Attributes.Add("class", "VwaToolbarPageControl");
			htmlTableCell.Attributes.Add("nowrap", "true");
			PageControl pageControl = new PageControl();
			htmlTableCell.Controls.Add(pageControl);
			pageControl.ID = "PageControl";
			pageControl.Direction = Direction;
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
			htmlTableCell.Attributes.Add("class", "VwaToolbarZoom");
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
