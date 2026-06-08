using System;
using System.ComponentModel;
using System.Drawing;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.DataVisualization.Charting;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[DefaultProperty("Text")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[ToolboxData("<{0}:DockingSelector runat=server></{0}:DockingSelector>")]
public class DockingSelector : WebControl
{
	private HtmlTable table;

	internal HtmlInputRadioButton rbtPositionTopNear;

	internal HtmlInputRadioButton rbtPositionTopCenter;

	internal HtmlInputRadioButton rbtPositionTopFar;

	internal HtmlInputRadioButton rbtPositionLeftNear;

	internal HtmlInputRadioButton rbtPositionLeftCenter;

	internal HtmlInputRadioButton rbtPositionLeftFar;

	internal HtmlInputRadioButton rbtPositionRightNear;

	internal HtmlInputRadioButton rbtPositionRightCenter;

	internal HtmlInputRadioButton rbtPositionRightFar;

	internal HtmlInputRadioButton rbtPositionBottomNear;

	internal HtmlInputRadioButton rbtPositionBottomCenter;

	internal HtmlInputRadioButton rbtPositionBottomFar;

	public DockingSelector()
	{
		rbtPositionTopNear = new HtmlInputRadioButton();
		rbtPositionTopCenter = new HtmlInputRadioButton();
		rbtPositionTopFar = new HtmlInputRadioButton();
		rbtPositionLeftNear = new HtmlInputRadioButton();
		rbtPositionLeftCenter = new HtmlInputRadioButton();
		rbtPositionLeftFar = new HtmlInputRadioButton();
		rbtPositionRightNear = new HtmlInputRadioButton();
		rbtPositionRightCenter = new HtmlInputRadioButton();
		rbtPositionRightFar = new HtmlInputRadioButton();
		rbtPositionBottomNear = new HtmlInputRadioButton();
		rbtPositionBottomCenter = new HtmlInputRadioButton();
		rbtPositionBottomFar = new HtmlInputRadioButton();
	}

	public void LoadUI(Legend legend)
	{
		Verify.ArgumentNotNull(legend, "legend", 0u, ULSCat.msoulscat_mosschart);
		Docking docking = (Docking)Enum.Parse(typeof(Docking), legend.Docking.ToString());
		StringAlignment alignment = legend.Alignment;
		SetAlignmentDocking(docking, alignment);
	}

	public void LoadUI(Title title)
	{
		Verify.ArgumentNotNull(title, "title", 0u, ULSCat.msoulscat_mosschart);
		Docking docking = title.Docking;
		StringAlignment alignment = Convert_ContentAlignmentIntoStringAlignment(title.Alignment, docking);
		SetAlignmentDocking(docking, alignment);
	}

	public void SaveUI(Legend legend)
	{
		Verify.ArgumentNotNull(legend, "legend", 0u, ULSCat.msoulscat_mosschart);
		Verify.ArgumentNotNull(legend, "legend", 0u, ULSCat.msoulscat_mosschart);
		legend.Docking = (Docking)Enum.Parse(typeof(Docking), GetDocking().ToString());
		legend.Alignment = GetAlignment();
	}

	public void SaveUI(Title title)
	{
		Verify.ArgumentNotNull(title, "title", 0u, ULSCat.msoulscat_mosschart);
		title.Docking = GetDocking();
		title.Alignment = Convert_StringAlignmentIntoContentAlignment(GetAlignment(), title.Docking);
	}

	private Docking GetDocking()
	{
		if (rbtPositionTopNear.Checked || rbtPositionTopCenter.Checked || rbtPositionTopFar.Checked)
		{
			return Docking.Top;
		}
		if (rbtPositionLeftNear.Checked || rbtPositionLeftCenter.Checked || rbtPositionLeftFar.Checked)
		{
			return Docking.Left;
		}
		if (rbtPositionRightNear.Checked || rbtPositionRightCenter.Checked || rbtPositionRightFar.Checked)
		{
			return Docking.Right;
		}
		if (rbtPositionBottomNear.Checked || rbtPositionBottomCenter.Checked || rbtPositionBottomFar.Checked)
		{
			return Docking.Bottom;
		}
		return Docking.Top;
	}

	private StringAlignment GetAlignment()
	{
		if (rbtPositionTopNear.Checked || rbtPositionLeftNear.Checked || rbtPositionRightNear.Checked || rbtPositionBottomNear.Checked)
		{
			return StringAlignment.Near;
		}
		if (rbtPositionTopCenter.Checked || rbtPositionLeftCenter.Checked || rbtPositionRightCenter.Checked || rbtPositionBottomCenter.Checked)
		{
			return StringAlignment.Center;
		}
		if (rbtPositionTopFar.Checked || rbtPositionLeftFar.Checked || rbtPositionRightFar.Checked || rbtPositionBottomFar.Checked)
		{
			return StringAlignment.Far;
		}
		return StringAlignment.Near;
	}

	private void SetAlignmentDocking(Docking docking, StringAlignment alignment)
	{
		EnsureChildControls();
		rbtPositionTopNear.Checked = docking == Docking.Top && alignment == StringAlignment.Near;
		rbtPositionTopCenter.Checked = docking == Docking.Top && alignment == StringAlignment.Center;
		rbtPositionTopFar.Checked = docking == Docking.Top && alignment == StringAlignment.Far;
		rbtPositionLeftNear.Checked = docking == Docking.Left && alignment == StringAlignment.Near;
		rbtPositionLeftCenter.Checked = docking == Docking.Left && alignment == StringAlignment.Center;
		rbtPositionLeftFar.Checked = docking == Docking.Left && alignment == StringAlignment.Far;
		rbtPositionRightNear.Checked = docking == Docking.Right && alignment == StringAlignment.Near;
		rbtPositionRightCenter.Checked = docking == Docking.Right && alignment == StringAlignment.Center;
		rbtPositionRightFar.Checked = docking == Docking.Right && alignment == StringAlignment.Far;
		rbtPositionBottomNear.Checked = docking == Docking.Bottom && alignment == StringAlignment.Near;
		rbtPositionBottomCenter.Checked = docking == Docking.Bottom && alignment == StringAlignment.Center;
		rbtPositionBottomFar.Checked = docking == Docking.Bottom && alignment == StringAlignment.Far;
	}

	private static void AddRadioButton(HtmlTableCell cell, HtmlInputRadioButton radioButton, string id)
	{
		radioButton.ID = id;
		radioButton.Name = cell.ClientID + "Position";
		cell.Controls.Add(radioButton);
	}

	private static ContentAlignment Convert_StringAlignmentIntoContentAlignment(StringAlignment alignment, Docking docking)
	{
		switch (alignment)
		{
		case StringAlignment.Near:
			if (docking != Docking.Left)
			{
				return ContentAlignment.MiddleLeft;
			}
			return ContentAlignment.MiddleRight;
		case StringAlignment.Far:
			if (docking != Docking.Left)
			{
				return ContentAlignment.MiddleRight;
			}
			return ContentAlignment.MiddleLeft;
		default:
			return ContentAlignment.MiddleCenter;
		}
	}

	private static StringAlignment Convert_ContentAlignmentIntoStringAlignment(ContentAlignment alignment, Docking docking)
	{
		switch (alignment)
		{
		case ContentAlignment.TopLeft:
		case ContentAlignment.MiddleLeft:
		case ContentAlignment.BottomLeft:
			if (docking != Docking.Left)
			{
				return StringAlignment.Near;
			}
			return StringAlignment.Far;
		case ContentAlignment.TopRight:
		case ContentAlignment.MiddleRight:
		case ContentAlignment.BottomRight:
			if (docking != Docking.Left)
			{
				return StringAlignment.Far;
			}
			return StringAlignment.Near;
		default:
			return StringAlignment.Center;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		table = new HtmlTable();
		table.ID = "table";
		table.CellPadding = 0;
		table.CellSpacing = 0;
		HtmlTableRow htmlTableRow = new HtmlTableRow();
		htmlTableRow.Style[HtmlTextWriterStyle.Height] = "8px";
		HtmlTableCell htmlTableCell = new HtmlTableCell();
		htmlTableCell.InnerHtml = "&nbsp;";
		htmlTableRow.Cells.Add(htmlTableCell);
		htmlTableCell = new HtmlTableCell();
		AddRadioButton(htmlTableCell, rbtPositionTopNear, "rbtPositionTopNear");
		htmlTableRow.Cells.Add(htmlTableCell);
		htmlTableCell = new HtmlTableCell();
		AddRadioButton(htmlTableCell, rbtPositionTopCenter, "rbtPositionTopCenter");
		htmlTableRow.Cells.Add(htmlTableCell);
		htmlTableCell = new HtmlTableCell();
		AddRadioButton(htmlTableCell, rbtPositionTopFar, "rbtPositionTopFar");
		htmlTableRow.Cells.Add(htmlTableCell);
		htmlTableCell = new HtmlTableCell();
		htmlTableCell.InnerHtml = "&nbsp;";
		htmlTableRow.Cells.Add(htmlTableCell);
		table.Rows.Add(htmlTableRow);
		htmlTableRow = new HtmlTableRow();
		htmlTableRow.Style[HtmlTextWriterStyle.Height] = "8px";
		htmlTableCell = new HtmlTableCell();
		AddRadioButton(htmlTableCell, rbtPositionLeftNear, "rbtPositionLeftNear");
		htmlTableRow.Cells.Add(htmlTableCell);
		htmlTableCell = new HtmlTableCell();
		htmlTableCell.InnerHtml = "&nbsp;";
		htmlTableRow.Cells.Add(htmlTableCell);
		htmlTableCell = new HtmlTableCell();
		htmlTableCell.InnerHtml = "&nbsp;";
		htmlTableRow.Cells.Add(htmlTableCell);
		htmlTableCell = new HtmlTableCell();
		htmlTableCell.InnerHtml = "&nbsp;";
		htmlTableRow.Cells.Add(htmlTableCell);
		htmlTableCell = new HtmlTableCell();
		AddRadioButton(htmlTableCell, rbtPositionRightNear, "rbtPositionRightNear");
		htmlTableRow.Cells.Add(htmlTableCell);
		table.Rows.Add(htmlTableRow);
		htmlTableRow = new HtmlTableRow();
		htmlTableRow.Style[HtmlTextWriterStyle.Height] = "8px";
		htmlTableCell = new HtmlTableCell();
		AddRadioButton(htmlTableCell, rbtPositionLeftCenter, "rbtPositionLeftCenter");
		htmlTableRow.Cells.Add(htmlTableCell);
		htmlTableCell = new HtmlTableCell();
		htmlTableCell.InnerHtml = "&nbsp;";
		htmlTableRow.Cells.Add(htmlTableCell);
		htmlTableCell = new HtmlTableCell();
		htmlTableCell.InnerHtml = "&nbsp;";
		htmlTableRow.Cells.Add(htmlTableCell);
		htmlTableCell = new HtmlTableCell();
		htmlTableCell.InnerHtml = "&nbsp;";
		htmlTableRow.Cells.Add(htmlTableCell);
		htmlTableCell = new HtmlTableCell();
		AddRadioButton(htmlTableCell, rbtPositionRightCenter, "rbtPositionRightCenter");
		htmlTableRow.Cells.Add(htmlTableCell);
		table.Rows.Add(htmlTableRow);
		htmlTableRow = new HtmlTableRow();
		htmlTableRow.Style[HtmlTextWriterStyle.Height] = "8px";
		htmlTableCell = new HtmlTableCell();
		AddRadioButton(htmlTableCell, rbtPositionLeftFar, "rbtPositionLeftFar");
		htmlTableRow.Cells.Add(htmlTableCell);
		htmlTableCell = new HtmlTableCell();
		htmlTableCell.InnerHtml = "&nbsp;";
		htmlTableRow.Cells.Add(htmlTableCell);
		htmlTableCell = new HtmlTableCell();
		htmlTableCell.InnerHtml = "&nbsp;";
		htmlTableRow.Cells.Add(htmlTableCell);
		htmlTableCell = new HtmlTableCell();
		htmlTableCell.InnerHtml = "&nbsp;";
		htmlTableRow.Cells.Add(htmlTableCell);
		htmlTableCell = new HtmlTableCell();
		AddRadioButton(htmlTableCell, rbtPositionRightFar, "rbtPositionRightFar");
		htmlTableRow.Cells.Add(htmlTableCell);
		table.Rows.Add(htmlTableRow);
		htmlTableRow = new HtmlTableRow();
		htmlTableRow.Style[HtmlTextWriterStyle.Height] = "8px";
		htmlTableCell = new HtmlTableCell();
		htmlTableCell.InnerHtml = "&nbsp;";
		htmlTableRow.Cells.Add(htmlTableCell);
		htmlTableCell = new HtmlTableCell();
		AddRadioButton(htmlTableCell, rbtPositionBottomNear, "rbtPositionBottomNear");
		htmlTableRow.Cells.Add(htmlTableCell);
		htmlTableCell = new HtmlTableCell();
		AddRadioButton(htmlTableCell, rbtPositionBottomCenter, "rbtPositionBottomCenter");
		htmlTableRow.Cells.Add(htmlTableCell);
		htmlTableCell = new HtmlTableCell();
		AddRadioButton(htmlTableCell, rbtPositionBottomFar, "rbtPositionBottomFar");
		htmlTableRow.Cells.Add(htmlTableCell);
		htmlTableCell = new HtmlTableCell();
		htmlTableCell.InnerHtml = "&nbsp;";
		htmlTableRow.Cells.Add(htmlTableCell);
		table.Rows.Add(htmlTableRow);
		Controls.Add(table);
	}
}
