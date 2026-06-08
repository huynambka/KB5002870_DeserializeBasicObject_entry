using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class OutlookWebAccessToolPart : ToolPart
{
	private bool m_exchange2000mode;

	private OWAPartBase baseWebPart;

	protected TextBox txbServerUrl;

	protected DropDownList ddlView;

	protected TextBox txbMailbox;

	protected TextBox txbFolder;

	public OutlookWebAccessToolPart(bool exchange2000mode)
	{
		m_exchange2000mode = exchange2000mode;
	}

	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public override void ApplyChanges()
	{
		baseWebPart.OWAServerAddressRoot = txbServerUrl.Text;
		baseWebPart.MailboxName = txbMailbox.Text;
		if (!m_exchange2000mode)
		{
			baseWebPart.ViewName = ddlView.SelectedValue;
		}
		if (m_exchange2000mode)
		{
			baseWebPart.ExchangeFolderName = txbFolder.Text;
		}
		((ToolPart)this).ApplyChanges();
	}

	protected override void OnInit(EventArgs e)
	{
		((Part)(object)this).Title = StringResourceManager.GetString((LocStringId)4568);
		baseWebPart = ((ToolPart)this).ParentToolPane.SelectedWebPart as OWAPartBase;
		((ToolPart)this).OnInit(e);
	}

	protected override void CreateChildControls()
	{
		Table table = new Table();
		table.Attributes.Add("padding-top", "2px");
		table.CellSpacing = 0;
		table.BorderWidth = new Unit(0);
		table.Width = new Unit(100.0, UnitType.Percentage);
		((Control)(object)this).Controls.Add(table);
		txbServerUrl = new TextBox();
		txbMailbox = new TextBox();
		txbFolder = new TextBox();
		ddlView = new DropDownList();
		table.Rows.Add(CreateOneFieldRow(txbServerUrl, StringResourceManager.GetString((LocStringId)4560), StringResourceManager.GetString((LocStringId)4561)));
		table.Rows.Add(CreateOneFieldRow(txbMailbox, StringResourceManager.GetString((LocStringId)4564), StringResourceManager.GetString((LocStringId)4565)));
		if (m_exchange2000mode)
		{
			table.Rows.Add(CreateOneFieldRow(txbFolder, StringResourceManager.GetString((LocStringId)4562), StringResourceManager.GetString((LocStringId)4563)));
		}
		if (!m_exchange2000mode)
		{
			table.Rows.Add(CreateOneFieldRow(ddlView, StringResourceManager.GetString((LocStringId)4566), StringResourceManager.GetString((LocStringId)4567)));
		}
		PopulateTextBox(txbServerUrl, baseWebPart.OWAServerAddressRoot);
		PopulateTextBox(txbMailbox, baseWebPart.MailboxName);
		PopulateTextBox(txbFolder, baseWebPart.ExchangeFolderName);
		PopulateViewDropDownList(ddlView, baseWebPart.ExchangeFolderName, baseWebPart.ViewName);
		((Control)this).CreateChildControls();
	}

	private static void PopulateTextBox(TextBox textBox, string textValue)
	{
		textBox.Text = textValue;
	}

	private static void PopulateViewDropDownList(DropDownList dropDownList, string folderName, string selectedView)
	{
		dropDownList.Items.Clear();
		if (folderName.Equals("calendar"))
		{
			dropDownList.Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)4577), "Daily"));
			dropDownList.Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)4578), "Weekly"));
		}
		else if (folderName.Equals("inbox"))
		{
			dropDownList.Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)4579), "Two Line"));
			dropDownList.Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)4580), "Messages"));
			dropDownList.Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)4582), "By Sender"));
			dropDownList.Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)4583), "By Subject"));
			dropDownList.Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)4585), "By Conversation Topic"));
		}
		else if (folderName.Equals("tasks"))
		{
			dropDownList.Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)4584), "By Due Date"));
			dropDownList.Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)4583), "By Subject"));
		}
		else if (folderName.Equals("contacts"))
		{
			dropDownList.Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)4586), "Phone List"));
			dropDownList.Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)4579), "Two Line"));
		}
		ListItem listItem = dropDownList.Items.FindByValue(selectedView);
		if (listItem != null)
		{
			listItem.Selected = true;
		}
	}

	private static TableRow CreateOneFieldRow(WebControl editControl, string labelText, string labelHoverText)
	{
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		tableCell.Controls.Add(CreateOneFieldLabel(editControl, labelText, labelHoverText));
		tableCell.Controls.Add(CreateOneFieldEditControl(editControl));
		return tableRow;
	}

	private static Control CreateOneFieldEditControl(WebControl editControl)
	{
		Panel panel = new Panel();
		panel.CssClass = "UserSectionBody";
		Panel panel2 = new Panel();
		panel2.CssClass = "UserControlGroup";
		editControl.CssClass = "UserInput";
		editControl.Attributes.Add("ms-TlPnWiden", "true");
		editControl.Width = new Unit(176.0, UnitType.Pixel);
		panel.Controls.Add(panel2);
		panel2.Controls.Add(editControl);
		return panel;
	}

	private static Control CreateOneFieldLabel(WebControl editControl, string labelText, string labelHoverText)
	{
		LiteralControl literalControl = new LiteralControl();
		literalControl.Text = "<div class=\"UserSectionHead\"><LABEL FOR=\"" + HttpEncodingUtility.HtmlAttributeEncode(editControl.ClientID) + "\" TITLE=\"" + HttpEncodingUtility.HtmlAttributeEncode(labelHoverText) + "\">" + HttpEncodingUtility.HtmlAttributeEncode(labelText) + "</LABEL></div>";
		return literalControl;
	}
}
