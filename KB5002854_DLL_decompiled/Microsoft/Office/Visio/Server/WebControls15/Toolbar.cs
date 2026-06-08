using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Visio.Server.Internal.Resources;

namespace Microsoft.Office.Visio.Server.WebControls15;

internal sealed class Toolbar : Panel, INamingContainer
{
	internal const string ToolbarBGSmallImage = "Microsoft.Office.Visio.Server.WebControls15.Images.ToolbarBGSmall.png";

	internal const string ToolbarBGLargeImage = "Microsoft.Office.Visio.Server.WebControls15.Images.ToolbarBGLarge.png";

	private string diagramPath = string.Empty;

	private string fileGuid = string.Empty;

	private bool showOfficeButton = true;

	private bool showRefresh = true;

	private bool showOpenInVisio = true;

	private bool showCommentingButton = true;

	private bool showPageNavigation = true;

	private bool showShapeInfoButton = true;

	private bool showTitleBar;

	private bool isMobileDevice;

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

	public string FileGuid
	{
		get
		{
			return fileGuid;
		}
		set
		{
			fileGuid = ((value != null) ? value : string.Empty);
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

	public bool ShowCommentingButton
	{
		get
		{
			return showCommentingButton;
		}
		set
		{
			showCommentingButton = value;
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

	public bool IsMobileDevice
	{
		get
		{
			return isMobileDevice;
		}
		set
		{
			isMobileDevice = value;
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
		if (ShowTitleBar && !IsMobileDevice)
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
		if (ShowOpenInVisio && !IsMobileDevice)
		{
			htmlTableRow.Cells.Add(CreateButtonCell("OpenInVisio"));
		}
		if (ShowRefresh)
		{
			htmlTableRow.Cells.Add(CreateButtonCell("Refresh", !IsMobileDevice, IsMobileDevice));
		}
		if (ShowShapeInfoButton && !isMobileDevice)
		{
			htmlTableRow.Cells.Add(CreateButtonCell("ShapeInfo", textVisible: true, imageVisible: false));
		}
		if (ShowCommentingButton)
		{
			HtmlTableCell htmlTableCell2 = CreateButtonCell("Commenting", !IsMobileDevice, IsMobileDevice);
			htmlTableRow.Cells.Add(htmlTableCell2);
			htmlTableCell2.Style.Add("visibility", "hidden");
		}
		htmlTableRow.Cells.Add(CreatePlaceholder());
		if (ShowPageNavigation)
		{
			htmlTableRow.Cells.Add(CreatePageControl());
		}
		htmlTableCell = new HtmlTableCell();
		htmlTableRow.Cells.Add(htmlTableCell);
		htmlTableCell.Attributes.Add("class", "VwaToolbarMargin");
		if (ShowTitleBar && !IsMobileDevice)
		{
			Controls.Add(CreateBreadcrumbs());
			Controls.Add(CreateButton("VwaClose", "VwaTitleBarButton VwaCloseButton", null, "CloseButtonTooltipText"));
		}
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

	private static HtmlControl CreateTitleBar()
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
			HtmlGenericControl htmlGenericControl = new HtmlGenericControl("span");
			htmlTableCell.Controls.Add(htmlGenericControl);
			htmlGenericControl.Attributes.Add("style", "VISIBILITY:hidden;display:none");
			htmlGenericControl.InnerText = StringResourceManager.GetString("HiddenNavigationInstruction");
			HtmlTable result = htmlTable;
			htmlTable = null;
			return result;
		}
		finally
		{
			htmlTable?.Dispose();
		}
	}

	private HtmlControl CreateBreadcrumbs()
	{
		string value = "VwaBreadcrumbs" + ((Direction == ContentDirection.RightToLeft) ? " VwaBreadcrumbsRtl" : " VwaBreadcrumbsLtr");
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
		try
		{
			htmlGenericControl.Attributes.Add("class", value);
			if (!string.IsNullOrEmpty(fileGuid))
			{
				Uri fileUrl = null;
				if (!string.IsNullOrEmpty(diagramPath))
				{
					fileUrl = new Uri(diagramPath);
				}
				string[] array;
				using (AbstractFile abstractFile = AbstractFile.Implementation.GetFile(fileUrl, null, fileGuid))
				{
					array = abstractFile.CreateBreadcrumbsInfo();
				}
				if (array != null)
				{
					htmlGenericControl.Controls.Add(CreateBreadcrumbsItem(array[0], array[1]));
					htmlGenericControl.Controls.Add(CreateBreadcrumbsCaret());
					htmlGenericControl.Controls.Add(CreateBreadcrumbsItem(array[2], array[3]));
				}
			}
			HtmlGenericControl result = htmlGenericControl;
			htmlGenericControl = null;
			return result;
		}
		finally
		{
			htmlGenericControl?.Dispose();
		}
	}

	private static HtmlControl CreateBreadcrumbsItem(string name, string hyperlink)
	{
		HtmlAnchor htmlAnchor = new HtmlAnchor();
		try
		{
			htmlAnchor.InnerText = name;
			htmlAnchor.HRef = hyperlink;
			HtmlAnchor result = htmlAnchor;
			htmlAnchor = null;
			return result;
		}
		finally
		{
			htmlAnchor?.Dispose();
		}
	}

	private HtmlControl CreateBreadcrumbsCaret()
	{
		string src = null;
		if (Page != null && Page.ClientScript != null)
		{
			src = Page.ClientScript.GetWebResourceUrl(GetType(), "Microsoft.Office.Visio.Server.WebControls15.Images.AllImages.png");
		}
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
		try
		{
			HtmlImage htmlImage = new HtmlImage();
			htmlGenericControl.Controls.Add(htmlImage);
			htmlImage.Src = src;
			htmlImage.Attributes.Add("alt", "");
			HtmlGenericControl result = htmlGenericControl;
			htmlGenericControl = null;
			return result;
		}
		finally
		{
			htmlGenericControl?.Dispose();
		}
	}

	private HtmlTableCell CreateOfficeButton()
	{
		string src = null;
		if (Page != null && Page.ClientScript != null)
		{
			src = Page.ClientScript.GetWebResourceUrl(GetType(), "Microsoft.Office.Visio.Server.WebControls15.Images.AllImages.png");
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

	private HtmlTableCell CreateButtonCell(string name, bool textVisible = true, bool imageVisible = true)
	{
		string textResourceName = (textVisible ? string.Format(CultureInfo.InvariantCulture, "{0}ButtonText", new object[1] { name }) : null);
		string tooltipTextResourceName = string.Format(CultureInfo.InvariantCulture, "{0}ButtonTooltipText", new object[1] { name });
		string value = string.Format(CultureInfo.InvariantCulture, "VwaToolbarButton {0} {1} Vwa{2}Button", new object[3]
		{
			imageVisible ? string.Empty : "VwaTbButtonNoImg",
			(Direction == ContentDirection.RightToLeft) ? "VwaTbButtonRtl" : string.Empty,
			name
		});
		HtmlTableCell htmlTableCell = new HtmlTableCell();
		try
		{
			htmlTableCell.Attributes.Add("class", value);
			htmlTableCell.Attributes.Add("nowrap", "true");
			htmlTableCell.Controls.Add(CreateButton(name, null, textResourceName, tooltipTextResourceName, imageVisible));
			HtmlTableCell result = htmlTableCell;
			htmlTableCell = null;
			return result;
		}
		finally
		{
			htmlTableCell?.Dispose();
		}
	}

	private HtmlControl CreateButton(string name, string cssClassName, string textResourceName, string tooltipTextResourceName, bool imageVisible = true)
	{
		string imageUrl = null;
		if (imageVisible && Page != null && Page.ClientScript != null)
		{
			imageUrl = Page.ClientScript.GetWebResourceUrl(GetType(), "Microsoft.Office.Visio.Server.WebControls15.Images.AllImages.png");
		}
		return Button.CreateLabeledImageButton(name, imageUrl, cssClassName, textResourceName, tooltipTextResourceName);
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
}
