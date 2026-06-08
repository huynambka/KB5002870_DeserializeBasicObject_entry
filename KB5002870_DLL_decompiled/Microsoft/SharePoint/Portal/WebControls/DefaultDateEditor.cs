using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class DefaultDateEditor : FilterPropertyEditorControl<DateFilterWebPart>
{
	private DateTimeControl defaultDatePicker;

	private DateOffsetChooser dateOffsetChooser;

	private RadioButton noneButton;

	private RadioButton specificDateButton;

	private RadioButton offsetDateButton;

	private Panel specificDatePanel;

	private Panel offsetDatePanel;

	private CustomValidator validator;

	public DefaultDateEditor()
		: base(LocStringId.Filters_DefaultValueLabel)
	{
	}

	protected override void CreateChildControls()
	{
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Expected O, but got Unknown
		string groupName = ClientID + "DefaultTypeGroup";
		noneButton = new RadioButton();
		noneButton.Text = SPHttpUtility.NoEncode(WCUtil.Text(LocStringId.DateFilterToolPart_NoDefaultDate));
		noneButton.GroupName = groupName;
		specificDateButton = new RadioButton();
		specificDateButton.Text = SPHttpUtility.NoEncode(WCUtil.Text(LocStringId.DateFilterToolPart_SpecificDefaultDate));
		specificDateButton.GroupName = groupName;
		offsetDateButton = new RadioButton();
		offsetDateButton.Text = SPHttpUtility.NoEncode(WCUtil.Text(LocStringId.DateFilterToolPart_OffsetDefaultDate));
		offsetDateButton.GroupName = groupName;
		defaultDatePicker = new DateTimeControl();
		((Control)(object)defaultDatePicker).ID = "DefaultDateTime";
		defaultDatePicker.DateOnly = true;
		DateFilterWebPart.InitializeDatePicker(defaultDatePicker);
		dateOffsetChooser = new DateOffsetChooser();
		specificDatePanel = new Panel();
		specificDatePanel.ID = "SpecificDatePanel";
		specificDatePanel.Controls.Add((Control)(object)defaultDatePicker);
		offsetDatePanel = new Panel();
		offsetDatePanel.ID = "OffsetDatePanel";
		offsetDatePanel.Controls.Add(dateOffsetChooser);
		Panel panel = new Panel();
		panel.Controls.Add(noneButton);
		panel.Controls.Add(new LiteralControl("<br />"));
		panel.Controls.Add(specificDateButton);
		panel.Controls.Add(specificDatePanel);
		panel.Controls.Add(offsetDateButton);
		panel.Controls.Add(offsetDatePanel);
		Controls.Add(panel);
		validator = CustomPropertyEditorControlBase.CreateCustomValidator();
		validator.ServerValidate += validator_ServerValidate;
		Controls.Add(validator);
		base.CreateChildControls();
	}

	private void validator_ServerValidate(object source, ServerValidateEventArgs args)
	{
		if (!specificDateButton.Checked)
		{
			return;
		}
		defaultDatePicker.Validate();
		if (defaultDatePicker.IsValid)
		{
			defaultDatePicker.IsValid = !defaultDatePicker.IsDateEmpty;
			if (defaultDatePicker.IsDateEmpty)
			{
				defaultDatePicker.SelectedDate = DateTime.MinValue;
			}
		}
		args.IsValid = defaultDatePicker.IsValid;
	}

	public override void SyncChanges()
	{
		EnsureChildControls();
		noneButton.Checked = base.AssociatedWebPart.DefaultValueKind == DateFilterDefaultValueKind.None;
		specificDateButton.Checked = base.AssociatedWebPart.DefaultValueKind == DateFilterDefaultValueKind.Specific;
		offsetDateButton.Checked = base.AssociatedWebPart.DefaultValueKind == DateFilterDefaultValueKind.Offset;
		defaultDatePicker.SelectedDate = base.AssociatedWebPart.SpecificDefaultValue;
		dateOffsetChooser.OffsetDays = base.AssociatedWebPart.OffsetDefaultValue;
	}

	public override void ApplyChanges()
	{
		base.ApplyChanges();
		EnsureChildControls();
		if (noneButton.Checked)
		{
			base.AssociatedWebPart.DefaultValueKind = DateFilterDefaultValueKind.None;
		}
		else if (specificDateButton.Checked)
		{
			base.AssociatedWebPart.DefaultValueKind = DateFilterDefaultValueKind.Specific;
			base.AssociatedWebPart.SpecificDefaultValue = defaultDatePicker.SelectedDate;
		}
		else
		{
			base.AssociatedWebPart.DefaultValueKind = DateFilterDefaultValueKind.Offset;
			base.AssociatedWebPart.OffsetDefaultValue = dateOffsetChooser.OffsetDays;
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		EnsureChildControls();
		string text = ClientID + "_EnablePanels";
		string text2 = "\r\nfunction " + text + "()\r\n{\r\n    var useSpecificDate = document.getElementById('" + specificDateButton.ClientID + "').checked;\r\n    var useOffsetDate   = document.getElementById('" + offsetDateButton.ClientID + "').checked;\r\n    " + ClientID + "_setDisabled(document.getElementById('" + specificDatePanel.ClientID + "'),!useSpecificDate);\r\n    " + ClientID + "_setDisabled(document.getElementById('" + offsetDatePanel.ClientID + "'),!useOffsetDate);\r\n    if(useSpecificDate) EnableDateTimeControl('" + ((Control)(object)defaultDatePicker).ID + "');\r\n    else DisableDateTimeControl('" + ((Control)(object)defaultDatePicker).ID + "');\r\n}\r\n\r\nfunction " + ClientID + "_setDisabled(control, disabled)\r\n{\r\n    if(control.disabled != null) control.disabled = disabled;\r\n    for(var i=0; i<control.childNodes.length; i++)\r\n    {\r\n        var child = control.childNodes.item(i);\r\n        if(child.readOnly != null) child.readOnly = disabled;\r\n        " + ClientID + "_setDisabled(child, disabled);\r\n    }\r\n}";
		SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "EnablePanels", text2);
		SPPageContentManager.RegisterStartupScript(Page, GetType(), "Startup", text + "();");
		noneButton.Attributes.Add("onclick", text + "()");
		specificDateButton.Attributes.Add("onclick", text + "()");
		offsetDateButton.Attributes.Add("onclick", text + "()");
		base.OnPreRender(e);
	}
}
