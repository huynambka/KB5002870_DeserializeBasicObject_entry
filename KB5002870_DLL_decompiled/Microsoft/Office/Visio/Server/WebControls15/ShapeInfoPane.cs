using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Visio.Server.Internal.Resources;

namespace Microsoft.Office.Visio.Server.WebControls15;

internal sealed class ShapeInfoPane : Frame
{
	public ShapeInfoPane()
	{
		CssClass = "VwaFrame VwaShapeInfoPane";
	}

	protected override void CreateContent()
	{
		base.TitleBarControl.Attributes.Add("class", "VwaFrameTitleBar VwaShapeInfoTitleBar");
		base.TitleControl.InnerText = StringResourceManager.GetString("ShapeInfoPaneTitle");
		HtmlContainerControl htmlContainerControl = new HtmlGenericControl("div");
		Controls.Add(htmlContainerControl);
		htmlContainerControl.ID = "Content";
		htmlContainerControl.Attributes.Add("class", "VwaShapeInfoContent");
		HtmlContainerControl htmlContainerControl2 = new HtmlGenericControl("span");
		htmlContainerControl.Controls.Add(htmlContainerControl2);
		htmlContainerControl2.ID = "ContentInfo";
		htmlContainerControl2.Attributes.Add("class", "VwaShapeInfoContent");
		htmlContainerControl2.InnerText = StringResourceManager.GetString("ShapeInfoEmptyText");
		htmlContainerControl.Controls.Add(CreateHyperlinksPartTitle());
		htmlContainerControl.Controls.Add(CreateHyperlinksPart());
		htmlContainerControl.Controls.Add(CreateShapeDataPartTitle());
		htmlContainerControl.Controls.Add(CreateShapeDataPart());
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
	}

	private static HtmlControl CreateHyperlinksPartTitle()
	{
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
		try
		{
			htmlGenericControl.ID = "HyperlinksPartTitle";
			htmlGenericControl.Attributes.Add("class", "VwaShapeInfoPartTitle");
			htmlGenericControl.InnerText = StringResourceManager.GetString("HyperlinksPaneTitle");
			HtmlGenericControl result = htmlGenericControl;
			htmlGenericControl = null;
			return result;
		}
		finally
		{
			htmlGenericControl?.Dispose();
		}
	}

	private static HtmlControl CreateHyperlinksPart()
	{
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
		try
		{
			htmlGenericControl.ID = "HyperlinksPart";
			htmlGenericControl.Attributes.Add("class", "VwaShapeInfoPart");
			HtmlContainerControl htmlContainerControl = new HtmlGenericControl("span");
			htmlGenericControl.Controls.Add(htmlContainerControl);
			htmlContainerControl.ID = "HyperlinksPartInfo";
			htmlContainerControl.Attributes.Add("class", "VwaShapeInfoPart");
			HtmlGenericControl htmlGenericControl2 = new HtmlGenericControl("ul");
			htmlGenericControl.Controls.Add(htmlGenericControl2);
			htmlGenericControl2.ID = "HyperlinkList";
			htmlGenericControl2.Attributes.Add("class", "VwaShapeInfoHyperlinkList");
			htmlGenericControl2.Attributes.Add("title", StringResourceManager.GetString("ShapeHyperlinkListTooltipText"));
			HtmlGenericControl result = htmlGenericControl;
			htmlGenericControl = null;
			return result;
		}
		finally
		{
			htmlGenericControl?.Dispose();
		}
	}

	private static HtmlControl CreateShapeDataPartTitle()
	{
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
		try
		{
			htmlGenericControl.ID = "ShapeDataPartTitle";
			htmlGenericControl.Attributes.Add("class", "VwaShapeInfoPartTitle");
			htmlGenericControl.InnerText = StringResourceManager.GetString("ShapeDataPaneTitle");
			HtmlGenericControl result = htmlGenericControl;
			htmlGenericControl = null;
			return result;
		}
		finally
		{
			htmlGenericControl?.Dispose();
		}
	}

	private HtmlControl CreateShapeDataPart()
	{
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
		try
		{
			htmlGenericControl.ID = "ShapeDataPart";
			htmlGenericControl.Attributes.Add("class", "VwaShapeInfoPartAuto");
			HtmlContainerControl htmlContainerControl = new HtmlGenericControl("span");
			htmlGenericControl.Controls.Add(htmlContainerControl);
			htmlContainerControl.ID = "ShapeDataPartInfo";
			htmlContainerControl.Attributes.Add("class", "VwaShapeInfoPart");
			HtmlGenericControl htmlGenericControl2 = new HtmlGenericControl("table");
			htmlGenericControl.Controls.Add(htmlGenericControl2);
			htmlGenericControl2.ID = "ShapeDataTable";
			htmlGenericControl2.Attributes.Add("class", "VwaShapeInfoDataTable");
			htmlGenericControl2.Attributes.Add("cellpadding", "0");
			htmlGenericControl2.Attributes.Add("cellspacing", "0");
			htmlGenericControl2.Attributes.Add("summary", StringResourceManager.GetString("ShapeDataTableSummary"));
			htmlGenericControl2.Attributes.Add("title", StringResourceManager.GetString("ShapeDataTableTooltipText"));
			htmlGenericControl2.Style.Add("text-align", (Direction == ContentDirection.RightToLeft) ? "right" : "left");
			HtmlGenericControl htmlGenericControl3 = new HtmlGenericControl("thead");
			htmlGenericControl2.Controls.Add(htmlGenericControl3);
			HtmlGenericControl htmlGenericControl4 = new HtmlGenericControl("tr");
			htmlGenericControl3.Controls.Add(htmlGenericControl4);
			HtmlGenericControl htmlGenericControl5 = new HtmlGenericControl("th");
			htmlGenericControl4.Controls.Add(htmlGenericControl5);
			string value = ((Direction == ContentDirection.RightToLeft) ? "VwaShapeInfoDataLabel VwaShapeInfoDataLSeparator" : "VwaShapeInfoDataLabel VwaShapeInfoDataRSeparator");
			htmlGenericControl5.Attributes.Add("class", value);
			htmlGenericControl5.Attributes.Add("nowrap", "true");
			htmlGenericControl5.InnerText = StringResourceManager.GetString("ShapeDataLabelTitle");
			htmlGenericControl5.Style.Add("text-align", (Direction == ContentDirection.RightToLeft) ? "right" : "left");
			HtmlGenericControl htmlGenericControl6 = new HtmlGenericControl("th");
			htmlGenericControl4.Controls.Add(htmlGenericControl6);
			htmlGenericControl6.Attributes.Add("class", "VwaShapeInfoDataValue");
			htmlGenericControl6.Attributes.Add("nowrap", "true");
			htmlGenericControl6.InnerText = StringResourceManager.GetString("ShapeDataValueTitle");
			htmlGenericControl6.Style.Add("text-align", (Direction == ContentDirection.RightToLeft) ? "right" : "left");
			HtmlGenericControl child = new HtmlGenericControl("tbody");
			htmlGenericControl2.Controls.Add(child);
			HtmlGenericControl result = htmlGenericControl;
			htmlGenericControl = null;
			return result;
		}
		finally
		{
			htmlGenericControl?.Dispose();
		}
	}
}
