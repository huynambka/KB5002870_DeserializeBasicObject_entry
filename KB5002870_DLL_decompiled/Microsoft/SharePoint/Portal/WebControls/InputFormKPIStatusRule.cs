using System;
using System.Globalization;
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
public class InputFormKPIStatusRule : Control, IValidator, INamingContainer
{
	private InputFormCustomValidator Validator;

	private Table goalControlTable;

	private TextBox goalTextBox;

	private TextBox warningTextBox;

	private DropDownList lowerValuesAreBetterDropDownList;

	private LiteralControl warningLiteralControl;

	private LiteralControl goalLiteralControl;

	private bool controlValid;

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

	public double GoalValue
	{
		get
		{
			EnsureChildControls();
			return double.Parse(StripAllowedCharacters(goalTextBox.Text), CultureInfo.CurrentCulture);
		}
		set
		{
			EnsureChildControls();
			goalTextBox.Text = value.ToString(CultureInfo.CurrentCulture);
		}
	}

	public double WarningValue
	{
		get
		{
			EnsureChildControls();
			return double.Parse(StripAllowedCharacters(warningTextBox.Text), CultureInfo.CurrentCulture);
		}
		set
		{
			EnsureChildControls();
			warningTextBox.Text = value.ToString(CultureInfo.CurrentCulture);
		}
	}

	public bool LowerValuesAreBetter
	{
		get
		{
			EnsureChildControls();
			return string.Compare(lowerValuesAreBetterDropDownList.SelectedValue, "true", StringComparison.OrdinalIgnoreCase) == 0;
		}
		set
		{
			EnsureChildControls();
			lowerValuesAreBetterDropDownList.SelectedValue = (value ? "true" : "false");
		}
	}

	public InputFormKPIStatusRule()
	{
		Validator = new InputFormCustomValidator();
		controlValid = true;
	}

	public void Validate()
	{
		if (ValidatorEnabled)
		{
			controlValid = false;
			EnsureChildControls();
			string text = StripAllowedCharacters(goalTextBox.Text);
			string text2 = StripAllowedCharacters(warningTextBox.Text);
			double result;
			double result2;
			if (string.IsNullOrEmpty(text))
			{
				ErrorMessage = StringResourceManager.GetString((LocStringId)2459);
				goalTextBox.Focus();
			}
			else if (string.IsNullOrEmpty(text2))
			{
				ErrorMessage = StringResourceManager.GetString((LocStringId)2460);
				warningTextBox.Focus();
			}
			else if (!double.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out result))
			{
				ErrorMessage = StringResourceManager.GetString((LocStringId)2456);
				goalTextBox.Focus();
			}
			else if (!double.TryParse(text2, NumberStyles.Number, CultureInfo.CurrentCulture, out result2))
			{
				ErrorMessage = StringResourceManager.GetString((LocStringId)2457);
				warningTextBox.Focus();
			}
			else if (LowerValuesAreBetter && result > result2)
			{
				ErrorMessage = StringResourceManager.GetString((LocStringId)2476);
				goalTextBox.Focus();
			}
			else if (!LowerValuesAreBetter && result < result2)
			{
				ErrorMessage = StringResourceManager.GetString((LocStringId)2475);
				goalTextBox.Focus();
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
		EnsureChildControls();
		if (LowerValuesAreBetter)
		{
			goalLiteralControl.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)2294));
			warningLiteralControl.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)2295));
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
		goalTextBox.ID = "GoalGoalTextBox";
		goalTextBox.MaxLength = 255;
		goalTextBox.Width = new Unit(100.0, UnitType.Pixel);
		goalTextBox.ToolTip = StringResourceManager.GetString((LocStringId)5982);
		tableCell.HorizontalAlign = HorizontalAlign.Right;
		tableCell.Controls.Add(goalTextBox);
		tableCell.Controls.Add(new LiteralControl("<span class=\"required\"> * </span>"));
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
		warningTextBox.ID = "GoalWarningTextBox";
		warningTextBox.MaxLength = 255;
		warningTextBox.Width = new Unit(100.0, UnitType.Pixel);
		warningTextBox.ToolTip = StringResourceManager.GetString((LocStringId)5993);
		tableCell.HorizontalAlign = HorizontalAlign.Right;
		tableCell.Controls.Add(warningTextBox);
		tableCell.Controls.Add(new LiteralControl("<span class=\"required\"> * </span>"));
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
		Controls.Add(new LiteralControl("<tr width=\"100%\"><td class=ms-formspacer></td><td width=\"100%\">"));
		Controls.Add(goalControlTable);
		Controls.Add(new LiteralControl("</td></tr>"));
		base.CreateChildControls();
	}

	protected override void OnInit(EventArgs e)
	{
		Page.Validators.Add(this);
		base.OnInit(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		SPPageContentManager.RegisterClientScriptBlock(Page, Page.GetType(), "KPIStatusIconRules", getLowerValuesAreBetterScript());
		base.OnLoad(e);
	}

	private string getLowerValuesAreBetterScript()
	{
		return "\r\n\r\n            function LowerValuesAreBetterClicked(e)\r\n            {\r\n                var targ;\r\n\t            if (!e) var e = window.event;\r\n\t            if (e.target) targ = e.target;\r\n\t            else if (e.srcElement) targ = e.srcElement;\r\n\t            if (targ.nodeType == 3) \r\n\t\t            targ = targ.parentNode;\r\n\r\n                var goalTextDiv = targ.ownerDocument.getElementById('GoalTextDiv');\r\n                var warningTextDiv = targ.ownerDocument.getElementById('WarningTextDiv');\r\n                if(targ.selectedIndex == 1)\r\n                {\r\n                    goalTextDiv.innerHTML = '" + SPEncode.ScriptEncode(StringResourceManager.GetString((LocStringId)2294)) + "';\r\n                    warningTextDiv.innerHTML = '" + SPEncode.ScriptEncode(StringResourceManager.GetString((LocStringId)2295)) + "';\r\n                }\r\n                else\r\n                {\r\n                    goalTextDiv.innerHTML = '" + SPEncode.ScriptEncode(StringResourceManager.GetString((LocStringId)2292)) + "';\r\n                    warningTextDiv.innerHTML = '" + SPEncode.ScriptEncode(StringResourceManager.GetString((LocStringId)2293)) + "';\r\n                }\r\n            }";
	}

	private static string StripAllowedCharacters(string userText)
	{
		if (userText.EndsWith("%", StringComparison.Ordinal))
		{
			userText = userText.Substring(0, checked(userText.Length - 1));
		}
		return userText;
	}
}
