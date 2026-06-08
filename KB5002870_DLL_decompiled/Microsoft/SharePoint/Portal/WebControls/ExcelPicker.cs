using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Serialization;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:ExcelPicker")]
public class ExcelPicker : Control
{
	private Table cellTable;

	private Button setValueButton;

	private Button setGoalButton;

	private Button setWarningButton;

	private TextBox indicatorValueTextBox;

	private TextBox indicatorGoalTextBox;

	private TextBox indicatorWarningTextBox;

	private Button okButton;

	private string ewrId;

	private string warningCell;

	private string valueCell;

	private string goalCell;

	public Button OkButton
	{
		get
		{
			return okButton;
		}
		set
		{
			okButton = value;
		}
	}

	public string EwrId
	{
		get
		{
			return ewrId;
		}
		set
		{
			ewrId = value;
		}
	}

	public string WarningCell
	{
		get
		{
			return warningCell;
		}
		set
		{
			warningCell = value;
		}
	}

	public string ValueCell
	{
		get
		{
			return valueCell;
		}
		set
		{
			valueCell = value;
		}
	}

	public string GoalCell
	{
		get
		{
			return goalCell;
		}
		set
		{
			goalCell = value;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		cellTable = new Table();
		cellTable.HorizontalAlign = HorizontalAlign.Center;
		Controls.Add(cellTable);
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		tableCell.Controls.Add(new LiteralControl(StringResourceManager.GetString((LocStringId)2355)));
		tableCell.CssClass = "ms-sectionheader";
		tableCell.ColumnSpan = 2;
		tableRow.Cells.Add(tableCell);
		cellTable.Rows.Add(tableRow);
		tableRow = new TableRow();
		tableCell = new TableCell();
		setValueButton = new Button();
		setValueButton.Text = StringResourceManager.GetString((LocStringId)2358);
		setValueButton.CausesValidation = false;
		setValueButton.UseSubmitBehavior = false;
		setValueButton.CssClass = "ms-ButtonHeightWidth";
		setValueButton.ID = "ValueButton";
		setValueButton.AccessKey = StringResourceManager.GetString((LocStringId)7958);
		tableCell.Controls.Add(setValueButton);
		tableRow.Cells.Add(tableCell);
		tableCell = new TableCell();
		indicatorValueTextBox = new TextBox();
		indicatorValueTextBox.Width = 300;
		indicatorValueTextBox.ID = "IndicatorValueTextBox";
		tableCell.Controls.Add(indicatorValueTextBox);
		tableRow.Cells.Add(tableCell);
		cellTable.Rows.Add(tableRow);
		setValueButton.OnClientClick = "SetCell('" + indicatorValueTextBox.ClientID + "');return;";
		tableRow = new TableRow();
		tableRow.Cells.Add(KPIHelper.CreateIndentCell(1));
		cellTable.Rows.Add(tableRow);
		tableRow = new TableRow();
		tableCell = new TableCell();
		tableCell.Controls.Add(new LiteralControl(StringResourceManager.GetString((LocStringId)2356)));
		tableCell.CssClass = "ms-sectionheader";
		tableCell.ColumnSpan = 2;
		tableRow.Cells.Add(tableCell);
		cellTable.Rows.Add(tableRow);
		tableRow = new TableRow();
		tableCell = new TableCell();
		setGoalButton = new Button();
		setGoalButton.Text = StringResourceManager.GetString((LocStringId)2358);
		setGoalButton.CausesValidation = false;
		setGoalButton.UseSubmitBehavior = false;
		setGoalButton.CssClass = "ms-ButtonHeightWidth";
		setGoalButton.AccessKey = StringResourceManager.GetString((LocStringId)7957);
		setGoalButton.ID = "GoalButton";
		tableCell.Controls.Add(setGoalButton);
		tableRow.Cells.Add(tableCell);
		tableCell = new TableCell();
		indicatorGoalTextBox = new TextBox();
		indicatorGoalTextBox.Width = 300;
		indicatorGoalTextBox.ID = "IndicatorGoalTextBox";
		tableCell.Controls.Add(indicatorGoalTextBox);
		tableRow.Cells.Add(tableCell);
		cellTable.Rows.Add(tableRow);
		setGoalButton.OnClientClick = "SetCell('" + indicatorGoalTextBox.ClientID + "');return;";
		tableRow = new TableRow();
		tableRow.Cells.Add(KPIHelper.CreateIndentCell(1));
		cellTable.Rows.Add(tableRow);
		tableRow = new TableRow();
		tableCell = new TableCell();
		tableCell.Controls.Add(new LiteralControl(StringResourceManager.GetString((LocStringId)2357)));
		tableCell.CssClass = "ms-sectionheader";
		tableCell.ColumnSpan = 2;
		tableRow.Cells.Add(tableCell);
		cellTable.Rows.Add(tableRow);
		tableRow = new TableRow();
		tableCell = new TableCell();
		setWarningButton = new Button();
		setWarningButton.Text = StringResourceManager.GetString((LocStringId)2358);
		setWarningButton.CausesValidation = false;
		setWarningButton.UseSubmitBehavior = false;
		setWarningButton.CssClass = "ms-ButtonHeightWidth";
		setWarningButton.ID = "WarningButton";
		setWarningButton.AccessKey = StringResourceManager.GetString((LocStringId)7959);
		tableCell.Controls.Add(setWarningButton);
		tableRow.Cells.Add(tableCell);
		tableCell = new TableCell();
		indicatorWarningTextBox = new TextBox();
		indicatorWarningTextBox.Width = 300;
		indicatorWarningTextBox.ID = "IndicatorWarningTextBox";
		tableCell.Controls.Add(indicatorWarningTextBox);
		tableRow.Cells.Add(tableCell);
		cellTable.Rows.Add(tableRow);
		setWarningButton.OnClientClick = "SetCell('" + indicatorWarningTextBox.ClientID + "');return;";
		string text = "/_layouts/ExcelPicker.js";
		SPPageContentManager.RegisterClientScriptInclude((Control)Page, Page.GetType(), "ExcelCellPickerScript", text);
		base.OnLoad(e);
		((SPSecurableObject)SPContext.Current.Web).CheckPermissions((SPBasePermissions)4096);
	}

	protected override void OnPreRender(EventArgs e)
	{
		if (okButton != null)
		{
			okButton.Text = StringResourceManager.GetString((LocStringId)2359);
			okButton.OnClientClick = "setReturnVal('" + indicatorValueTextBox.ClientID + "', '" + indicatorGoalTextBox.ClientID + "', '" + indicatorWarningTextBox.ClientID + "');return;";
			okButton.UseSubmitBehavior = false;
			okButton.CausesValidation = false;
			okButton.PostBackUrl = "";
		}
		if (indicatorWarningTextBox != null)
		{
			indicatorWarningTextBox.Text = WarningCell;
		}
		if (indicatorValueTextBox != null)
		{
			indicatorValueTextBox.Text = ValueCell;
		}
		if (indicatorGoalTextBox != null)
		{
			indicatorGoalTextBox.Text = GoalCell;
		}
		base.OnPreRender(e);
	}

	internal static Control FindControlRecursive(Control startingControl, string controlId)
	{
		Control control = null;
		if (string.Compare(startingControl.ID, controlId, StringComparison.Ordinal) == 0)
		{
			control = startingControl;
		}
		else
		{
			foreach (Control control2 in startingControl.Controls)
			{
				control = FindControlRecursive(control2, controlId);
				if (control != null)
				{
					break;
				}
			}
		}
		return control;
	}
}
