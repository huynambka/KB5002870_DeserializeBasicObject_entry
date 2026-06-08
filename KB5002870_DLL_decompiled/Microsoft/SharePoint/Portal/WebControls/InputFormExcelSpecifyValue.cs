using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class InputFormExcelSpecifyValue : Control, INamingContainer
{
	private TextBox cellAddressTextBox;

	private HyperLink cellPickerLink;

	private string workbookControlId;

	public string CellAddress
	{
		get
		{
			EnsureChildControls();
			return cellAddressTextBox.Text.Trim();
		}
		set
		{
			EnsureChildControls();
			cellAddressTextBox.Text = value;
		}
	}

	public string WorkbookControlId
	{
		get
		{
			return workbookControlId;
		}
		set
		{
			workbookControlId = value;
		}
	}

	protected override void CreateChildControls()
	{
		cellAddressTextBox = new TextBox();
		cellAddressTextBox.Width = new Unit(250.0, UnitType.Pixel);
		cellAddressTextBox.ID = "ValueCellTextBox";
		cellAddressTextBox.ToolTip = StringResourceManager.GetString((LocStringId)2355);
		cellAddressTextBox.Style.Add(HtmlTextWriterStyle.VerticalAlign, "middle");
		cellPickerLink = new HyperLink();
		cellPickerLink.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)2354));
		cellPickerLink.ImageUrl = "/_layouts/images/XlCellPicker.gif";
		cellPickerLink.Style.Add(HtmlTextWriterStyle.VerticalAlign, "middle");
		Panel panel = new Panel();
		panel.Style.Add(HtmlTextWriterStyle.PaddingBottom, "5px");
		panel.Controls.Add(cellAddressTextBox);
		panel.Controls.Add(new LiteralControl("&nbsp;"));
		panel.Controls.Add(cellPickerLink);
		panel.Controls.Add(new LiteralControl("<span class=\"required\">&nbsp;*&nbsp;</span>"));
		Panel panel2 = new Panel();
		panel2.Style.Add(HtmlTextWriterStyle.PaddingBottom, "5px");
		panel2.Controls.Add(new LiteralControl(StringResourceManager.GetString((LocStringId)2353)));
		Controls.Add(panel);
		Controls.Add(panel2);
		base.CreateChildControls();
	}

	protected override void OnPreRender(EventArgs e)
	{
		EnsureChildControls();
		SPPageContentManager.RegisterClientScriptInclude((Control)Page, typeof(ExcelPicker), "ExcelCellPickerScript", "/_layouts/ExcelPicker.js");
		if (workbookControlId != null && ExcelPicker.FindControlRecursive(Page, workbookControlId) is InputFormWorkbookUrl inputFormWorkbookUrl)
		{
			string text = KPIHelper.GetAsAbsoluteUrl("_layouts/ExcelCellPicker.aspx") + "?WorkbookUrl=";
			string text2 = SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString((LocStringId)2363));
			cellPickerLink.NavigateUrl = "javascript:popUpExcelPicker('" + inputFormWorkbookUrl.WorkbookTextBoxClientId + "','" + text2 + "','" + text + "');";
			SPPageContentManager.RegisterClientScriptBlock(Page, Page.GetType(), "ValueAddCellAddress", addCellAddress());
		}
		base.OnPreRender(e);
	}

	private string addCellAddress()
	{
		return "addCellId('VAL','" + cellAddressTextBox.ClientID + "');";
	}
}
