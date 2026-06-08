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
public class InputFormExcelKPIStatusRule : Control, IValidator
{
	private InputFormCustomValidator Validator;

	private Table goalControlTable;

	private TextBox goalTextBox;

	private TextBox warningTextBox;

	private DropDownList lowerValuesAreBetterDropDownList;

	private LiteralControl warningLiteralControl;

	private LiteralControl goalLiteralControl;

	private HyperLink cellPickerLink1;

	private HyperLink cellPickerLink2;

	private bool controlValid;

	private string workbookControlId;

	public bool ValidatorEnabled
	{
		get
		{
			if (ViewState["ValidatorEnabled"] == null)
			{
				ViewState["ValidatorEnabled"] = true;
				return true;
			}
			return (bool)ViewState["ValidatorEnabled"];
		}
		set
		{
			ViewState["ValidatorEnabled"] = value;
		}
	}

	public string ErrorMessage
	{
		get
		{
			return Validator.ErrorMessage;
		}
		set
		{
			Validator.ErrorMessage = value;
		}
	}

	public bool IsValid
	{
		get
		{
			if (ValidatorEnabled)
			{
				return controlValid;
			}
			return true;
		}
		set
		{
			controlValid = value;
		}
	}

	public string GoalValue
	{
		get
		{
			return goalTextBox.Text.Trim();
		}
		set
		{
			goalTextBox.Text = value;
		}
	}

	public string WarningValue
	{
		get
		{
			return warningTextBox.Text.Trim();
		}
		set
		{
			warningTextBox.Text = value;
		}
	}

	public bool LowerValuesAreBetter
	{
		get
		{
			return string.Compare(lowerValuesAreBetterDropDownList.SelectedValue, "true", StringComparison.OrdinalIgnoreCase) == 0;
		}
		set
		{
			if (value)
			{
				lowerValuesAreBetterDropDownList.SelectedValue = "true";
				warningLiteralControl.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)2294));
				goalLiteralControl.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)2295));
			}
			else
			{
				lowerValuesAreBetterDropDownList.SelectedValue = "false";
			}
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

	public InputFormExcelKPIStatusRule()
	{
		Validator = new InputFormCustomValidator();
		controlValid = true;
	}

	public void Validate()
	{
		controlValid = false;
		if (ValidatorEnabled)
		{
			if (string.IsNullOrEmpty(GoalValue))
			{
				ErrorMessage = StringResourceManager.GetString((LocStringId)2459);
				goalTextBox.Focus();
			}
			else if (string.IsNullOrEmpty(WarningValue))
			{
				ErrorMessage = StringResourceManager.GetString((LocStringId)2462);
				warningTextBox.Focus();
			}
			else
			{
				controlValid = true;
			}
		}
		else
		{
			controlValid = true;
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		if (workbookControlId != null && ExcelPicker.FindControlRecursive(Page, workbookControlId) is InputFormWorkbookUrl inputFormWorkbookUrl)
		{
			string text = KPIHelper.GetAsAbsoluteUrl("_layouts/ExcelCellPicker.aspx") + "?WorkbookUrl=";
			string text2 = SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString((LocStringId)2363));
			cellPickerLink1.NavigateUrl = "javascript:popUpExcelPicker('" + inputFormWorkbookUrl.WorkbookTextBoxClientId + "','" + text2 + "','" + text + "');";
			cellPickerLink2.NavigateUrl = "javascript:popUpExcelPicker('" + inputFormWorkbookUrl.WorkbookTextBoxClientId + "','" + text2 + "','" + text + "');";
			SPPageContentManager.RegisterClientScriptBlock(Page, Page.GetType(), "GoaladdCellAddress", addCellAddress());
		}
		if (LowerValuesAreBetter)
		{
			goalLiteralControl.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)2294));
			warningLiteralControl.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)2294));
		}
		else
		{
			goalLiteralControl.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)2292));
			warningLiteralControl.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)2293));
		}
		base.OnPreRender(e);
	}

	protected override void CreateChildControls()
	{
		goalControlTable = new Table();
		goalControlTable.CellPadding = 1;
		goalControlTable.CellSpacing = 1;
		goalControlTable.CssClass = "ms-authoringcontrols";
		goalControlTable.Width = new Unit(400.0, UnitType.Pixel);
		goalControlTable.HorizontalAlign = HorizontalAlign.Left;
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		tableCell.ID = "GoalLowerValuesCheckBoxCell";
		tableCell.Controls.Add(new LiteralControl(StringResourceManager.GetString((LocStringId)2287)));
		lowerValuesAreBetterDropDownList = new DropDownList();
		lowerValuesAreBetterDropDownList.ID = "GoalLowerValuesDropDownList";
		lowerValuesAreBetterDropDownList.Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)2288), "false"));
		lowerValuesAreBetterDropDownList.Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)2289), "true"));
		lowerValuesAreBetterDropDownList.Attributes.Add("onchange", "LowerValuesAreBetterClicked(event)");
		lowerValuesAreBetterDropDownList.ToolTip = StringResourceManager.GetString((LocStringId)2335);
		tableCell.Controls.Add(lowerValuesAreBetterDropDownList);
		tableCell.ColumnSpan = 2;
		tableRow.Cells.Add(tableCell);
		goalControlTable.Rows.Add(tableRow);
		tableRow = new TableRow();
		tableCell = new TableCell();
		Image image = new Image();
		image.Height = new Unit(15.0, UnitType.Pixel);
		image.ImageUrl = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "blank.gif");
		image.GenerateEmptyAlternateText = true;
		tableCell.Controls.Add(image);
		tableCell.ColumnSpan = 2;
		tableRow.Cells.Add(tableCell);
		goalControlTable.Rows.Add(tableRow);
		tableRow = new TableRow();
		tableRow.VerticalAlign = VerticalAlign.Middle;
		tableRow.Height = new Unit(25.0, UnitType.Pixel);
		tableCell = new TableCell();
		tableCell.Controls.Add(new LiteralControl("<nobr>"));
		tableCell.Controls.Add(new LiteralControl(StringResourceManager.GetString((LocStringId)2290)));
		tableCell.Controls.Add(new LiteralControl("&nbsp;"));
		Image image2 = new Image();
		image2.ImageUrl = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "KPIDefault-0.GIF");
		image2.AlternateText = StringResourceManager.GetString((LocStringId)5999);
		image2.ImageAlign = ImageAlign.AbsMiddle;
		tableCell.Controls.Add(image2);
		tableCell.Controls.Add(new LiteralControl("&nbsp;"));
		tableCell.Controls.Add(new LiteralControl("<span id=GoalTextDiv>"));
		goalLiteralControl = new LiteralControl(StringResourceManager.GetString((LocStringId)2292));
		tableCell.Controls.Add(goalLiteralControl);
		tableCell.Controls.Add(new LiteralControl("</span></nobr>"));
		tableRow.Cells.Add(tableCell);
		tableCell = new TableCell();
		tableCell.Attributes.Add("noWrap", "noWrap");
		goalTextBox = new TextBox();
		goalTextBox.ID = "GoalCellTextBox";
		goalTextBox.MaxLength = 255;
		goalTextBox.Width = new Unit(100.0, UnitType.Pixel);
		goalTextBox.ToolTip = StringResourceManager.GetString((LocStringId)6063);
		goalTextBox.Style.Add(HtmlTextWriterStyle.VerticalAlign, "middle");
		tableCell.HorizontalAlign = HorizontalAlign.Right;
		tableCell.Controls.Add(goalTextBox);
		cellPickerLink1 = new HyperLink();
		cellPickerLink1.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)2354));
		cellPickerLink1.ImageUrl = "/_layouts/images/XlCellPicker.gif";
		cellPickerLink1.Style.Add(HtmlTextWriterStyle.VerticalAlign, "middle");
		tableCell.Controls.Add(new LiteralControl("&nbsp;"));
		tableCell.Controls.Add(cellPickerLink1);
		tableCell.Controls.Add(new LiteralControl("<span class=\"required\">&nbsp;*&nbsp;</span>"));
		tableRow.Cells.Add(tableCell);
		goalControlTable.Rows.Add(tableRow);
		tableRow = new TableRow();
		tableRow.VerticalAlign = VerticalAlign.Middle;
		tableRow.Height = new Unit(25.0, UnitType.Pixel);
		tableCell = new TableCell();
		tableCell.Controls.Add(new LiteralControl("<nobr>"));
		tableCell.Controls.Add(new LiteralControl(StringResourceManager.GetString((LocStringId)2290)));
		tableCell.Controls.Add(new LiteralControl("&nbsp;"));
		image2 = new Image();
		image2.ImageUrl = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "KPIDefault-1.GIF");
		image2.AlternateText = StringResourceManager.GetString((LocStringId)5993);
		image2.ImageAlign = ImageAlign.AbsMiddle;
		tableCell.Controls.Add(image2);
		tableCell.Controls.Add(new LiteralControl("&nbsp;"));
		tableCell.Controls.Add(new LiteralControl("<span id=WarningTextDiv>"));
		warningLiteralControl = new LiteralControl(StringResourceManager.GetString((LocStringId)2293));
		tableCell.Controls.Add(warningLiteralControl);
		tableCell.Controls.Add(new LiteralControl("</span></nobr>"));
		tableRow.Cells.Add(tableCell);
		tableCell = new TableCell();
		tableCell.Attributes.Add("noWrap", "noWrap");
		warningTextBox = new TextBox();
		warningTextBox.ID = "WarningCellTextBox";
		warningTextBox.MaxLength = 255;
		warningTextBox.Width = new Unit(100.0, UnitType.Pixel);
		TextBox textBox = warningTextBox;
		string toolTip = (goalTextBox.ToolTip = StringResourceManager.GetString((LocStringId)6063));
		textBox.ToolTip = toolTip;
		warningTextBox.Style.Add(HtmlTextWriterStyle.VerticalAlign, "middle");
		tableCell.HorizontalAlign = HorizontalAlign.Right;
		tableCell.Controls.Add(warningTextBox);
		cellPickerLink2 = new HyperLink();
		cellPickerLink2.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)2354));
		cellPickerLink2.ImageUrl = "/_layouts/images/XlCellPicker.gif";
		cellPickerLink2.Style.Add(HtmlTextWriterStyle.VerticalAlign, "middle");
		tableCell.Controls.Add(new LiteralControl("&nbsp;"));
		tableCell.Controls.Add(cellPickerLink2);
		tableCell.Controls.Add(new LiteralControl("<span class=\"required\">&nbsp;*&nbsp;</span>"));
		tableRow.Cells.Add(tableCell);
		goalControlTable.Rows.Add(tableRow);
		tableRow = new TableRow();
		tableRow.VerticalAlign = VerticalAlign.Middle;
		tableRow.Height = new Unit(25.0, UnitType.Pixel);
		tableCell = new TableCell();
		tableCell.ColumnSpan = 2;
		tableCell.Controls.Add(new LiteralControl("<nobr>"));
		tableCell.Controls.Add(new LiteralControl(StringResourceManager.GetString((LocStringId)2290)));
		tableCell.Controls.Add(new LiteralControl("&nbsp;"));
		image2 = new Image();
		image2.ImageUrl = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "KPIDefault-2.GIF");
		image2.AlternateText = StringResourceManager.GetString((LocStringId)5992);
		image2.ImageAlign = ImageAlign.AbsMiddle;
		tableCell.Controls.Add(image2);
		tableCell.Controls.Add(new LiteralControl("&nbsp;"));
		tableCell.Controls.Add(new LiteralControl(StringResourceManager.GetString((LocStringId)2296)));
		tableCell.Controls.Add(new LiteralControl("</nobr>"));
		tableRow.Cells.Add(tableCell);
		goalControlTable.Rows.Add(tableRow);
		Controls.Add(new LiteralControl("\n<!-- Excel KPI Goal control begins -->\n"));
		Controls.Add(new LiteralControl("<tr width=\"100%\"><td class=ms-formspacer></td><td width=\"100%\">"));
		Controls.Add(goalControlTable);
		Controls.Add(new LiteralControl("</td></tr>"));
		Controls.Add(new LiteralControl("\n<!-- Excel KPI Goal control ends -->\n"));
		base.CreateChildControls();
	}

	protected override void OnInit(EventArgs e)
	{
		Page.Validators.Add(this);
		EnsureChildControls();
		base.OnInit(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		SPPageContentManager.RegisterClientScriptBlock(Page, Page.GetType(), "KPIStatusIconRules", getLowerValuesAreBetterScript());
		base.OnLoad(e);
	}

	private string addCellAddress()
	{
		return "addCellId('GOAL' , '" + goalTextBox.ClientID + "');addCellId('WAR','" + warningTextBox.ClientID + "');";
	}

	private string getLowerValuesAreBetterScript()
	{
		return "\r\n\r\n            function LowerValuesAreBetterClicked(e)\r\n            {\r\n                var targ;\r\n\t            if (!e) var e = window.event;\r\n\t            if (e.target) targ = e.target;\r\n\t            else if (e.srcElement) targ = e.srcElement;\r\n\t            if (targ.nodeType == 3) \r\n\t\t            targ = targ.parentNode;\r\n\r\n                var goalTextDiv = targ.ownerDocument.getElementById('GoalTextDiv');\r\n                var warningTextDiv = targ.ownerDocument.getElementById('WarningTextDiv');\r\n                if(targ.selectedIndex == 1)\r\n                {\r\n                    goalTextDiv.innerHTML = '" + SPEncode.ScriptEncode(StringResourceManager.GetString((LocStringId)2294)) + "';\r\n                    warningTextDiv.innerHTML = '" + SPEncode.ScriptEncode(StringResourceManager.GetString((LocStringId)2295)) + "';                     \r\n                }\r\n                else    \r\n                {\r\n                    goalTextDiv.innerHTML = '" + SPEncode.ScriptEncode(StringResourceManager.GetString((LocStringId)2292)) + "';\r\n                    warningTextDiv.innerHTML = '" + SPEncode.ScriptEncode(StringResourceManager.GetString((LocStringId)2293)) + "';                     \r\n                }             \r\n            }";
	}
}
