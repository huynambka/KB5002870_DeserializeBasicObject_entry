using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal static class TimelineToolPartUtilities
{
	public static TableRow CreateLabelRow(ref Label labelControl, string visibleText, string description, bool hidden)
	{
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		labelControl = new Label();
		labelControl.Text = SPHttpUtility.HtmlEncode(visibleText);
		labelControl.ToolTip = SPHttpUtility.HtmlEncode(description);
		if (hidden)
		{
			labelControl.Visible = false;
		}
		tableCell.Controls.Add(labelControl);
		tableRow.Controls.Add(tableCell);
		return tableRow;
	}

	public static TableRow CreateDropdownRow(ref DropDownList dropDownControl, string qualifierPart, string description, string toolPartQualifier, EventHandler handler, bool hidden)
	{
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		dropDownControl = new DropDownList();
		dropDownControl.Width = Unit.Pixel(300);
		dropDownControl.ID = toolPartQualifier + qualifierPart;
		dropDownControl.ToolTip = SPHttpUtility.HtmlEncode(description);
		if (handler != null)
		{
			dropDownControl.AutoPostBack = true;
			dropDownControl.SelectedIndexChanged += handler;
		}
		if (hidden)
		{
			dropDownControl.Visible = false;
		}
		tableCell.Controls.Add(dropDownControl);
		tableRow.Controls.Add(tableCell);
		return tableRow;
	}

	public static TableRow CreateTextBoxRow(ref TextBox textBoxControl, string qualifierPart, string description, string startingValue, bool multiline, string toolPartQualifier)
	{
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		textBoxControl = new TextBox();
		textBoxControl.Width = Unit.Pixel(300);
		textBoxControl.ID = toolPartQualifier + qualifierPart;
		textBoxControl.ToolTip = SPHttpUtility.HtmlEncode(description);
		if (multiline)
		{
			textBoxControl.TextMode = TextBoxMode.MultiLine;
		}
		if (!string.IsNullOrEmpty(startingValue))
		{
			textBoxControl.Text = startingValue;
		}
		tableCell.Controls.Add(textBoxControl);
		tableRow.Controls.Add(tableCell);
		return tableRow;
	}

	public static TableRow CreateLinkButtonRow(ref LinkButton linkButton, string visibleText, string description, EventHandler handler, string id)
	{
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		linkButton = new LinkButton();
		linkButton.Text = SPHttpUtility.HtmlEncode(visibleText);
		linkButton.ToolTip = SPHttpUtility.HtmlEncode(description);
		if (handler != null)
		{
			linkButton.Click += handler;
		}
		if (id != null)
		{
			linkButton.ID = id;
		}
		tableCell.Controls.Add(linkButton);
		tableRow.Controls.Add(tableCell);
		return tableRow;
	}
}
