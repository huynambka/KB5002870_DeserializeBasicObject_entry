using System;
using System.Drawing;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Internal.Charting.UI.WebControls.Helpers;
using Microsoft.Office.Server.Internal.Charting.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Internal.Charting.UI.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class ColorList : UserControl
{
	private string cssClass = "";

	private string editBoxColorId = "";

	private string divFrameColorId = "";

	private string selectedColor = "";

	private Table tableContainer;

	private string resourcePath = "";

	private string imageId = "";

	private Color selectionBackColor = SystemColors.Highlight;

	private Color selectionForeColor = SystemColors.HighlightText;

	public string CssClass
	{
		get
		{
			return cssClass;
		}
		set
		{
			cssClass = value;
		}
	}

	public string EditBoxColorId
	{
		get
		{
			return editBoxColorId;
		}
		set
		{
			editBoxColorId = value;
		}
	}

	public string DivFrameColorId
	{
		get
		{
			return divFrameColorId;
		}
		set
		{
			divFrameColorId = value;
		}
	}

	public string SelectedColor
	{
		get
		{
			return selectedColor;
		}
		set
		{
			selectedColor = value;
		}
	}

	public string ResourcePath
	{
		get
		{
			return resourcePath;
		}
		set
		{
			resourcePath = value;
		}
	}

	public string ImageId
	{
		get
		{
			return imageId;
		}
		set
		{
			imageId = value;
		}
	}

	public Color SelectionBackColor
	{
		get
		{
			return selectionBackColor;
		}
		set
		{
			selectionBackColor = value;
		}
	}

	public Color SelectionForeColor
	{
		get
		{
			return selectionForeColor;
		}
		set
		{
			selectionForeColor = value;
		}
	}

	protected void Page_Init(object sender, EventArgs e)
	{
		EnableViewState = false;
	}

	protected void Page_Load(object sender, EventArgs e)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		Controls.Clear();
		tableContainer = new Table();
		tableContainer.CssClass = CssClass;
		Color[] predefinedColorsOrder = ColorImageGenerator.PredefinedColorsOrder;
		tableContainer.Width = new Unit(172);
		tableContainer.Rows.Clear();
		Controls.Add(tableContainer);
		Color[] array = predefinedColorsOrder;
		for (int i = 0; i < array.Length; i++)
		{
			Color color = array[i];
			TableRow tableRow = new TableRow();
			tableContainer.Rows.Add(tableRow);
			TableCell tableCell = new TableCell();
			tableCell.Width = new Unit(22);
			tableCell.BackColor = color;
			tableCell.BorderWidth = new Unit(2);
			tableCell.BorderColor = Color.White;
			tableRow.Cells.Add(tableCell);
			tableCell = new TableCell();
			tableCell.Text = SPHttpUtility.HtmlEncode((color != Color.Empty) ? color.Name : "Empty");
			tableCell.Style["cursor"] = "default";
			tableRow.Cells.Add(tableCell);
			tableRow.Attributes["onmouseover"] = string.Format(CultureInfo.InvariantCulture, JavaScriptUtil.GetJScriptFunctionCallFormatString("changeColorSelection", 6), tableContainer.ClientID, ToHtmlColor(tableRow.BackColor), ToHtmlColor(tableRow.ForeColor), ToHtmlColor(selectionBackColor), ToHtmlColor(selectionForeColor), tableCell.Text);
			string value = "updateColor('" + SPHttpUtility.EcmaScriptStringLiteralEncode(EditBoxColorId) + "', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(DivFrameColorId) + "', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(tableRow.Cells[1].Text) + "', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(ImageId) + "', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(ResourcePath) + "');";
			tableRow.Attributes["onclick"] = value;
			if (tableCell.Text == SelectedColor)
			{
				tableRow.BackColor = selectionBackColor;
				tableRow.ForeColor = selectionForeColor;
			}
		}
	}

	private static string ToHtmlColor(Color color)
	{
		if (color == Color.Empty)
		{
			return "";
		}
		return string.Format(CultureInfo.InvariantCulture, "#{0:X2}{1:X2}{2:X2}", new object[3] { color.R, color.G, color.B }).ToLower(CultureInfo.InvariantCulture);
	}
}
