using System;
using System.Drawing;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[ToolboxBitmap(typeof(Calendar))]
public class PublishingScheduleControl : TemplateBasedControl
{
	internal const string InputFormToggle = "\r\n                function InputFormToggle(obj, disabledStatus)\r\n                {\r\n                    try\r\n                    {\r\n                        if (obj.setAttribute)\r\n                            obj.setAttribute('disabled', disabledStatus);\r\n                        if (!disabledStatus && obj.removeAttribute)\r\n                            obj.removeAttribute('disabled');\r\n                    } catch(e) { }\r\n                    var objChildren = obj.childNodes;\r\n                    for(var i=0; objChildren.length > i; i++)\r\n                    {\r\n                        InputFormToggle(objChildren.item(i), disabledStatus);\r\n                    }\r\n                }\r\n                function InputFormToggleChildren(obj, disabledStatus)\r\n                {\r\n                    var objChildren = obj.childNodes;\r\n                    for(var i=0; i < objChildren.length; i++)\r\n                    {\r\n                        InputFormToggle(objChildren.item(i), disabledStatus);\r\n                    }\r\n                }";

	protected RadioButton startImmediateRadioButton;

	protected RadioButton startOnFollowingRadioButton;

	protected Control startOnFollowingRadioButtonChild;

	private bool useAsEndDate;

	protected DateTimeControl dateTimeControl;

	protected override string DefaultTemplateName
	{
		get
		{
			if (!UseAsEndDate)
			{
				return "PublishingScheduleStartDateField";
			}
			return "PublishingScheduleEndDateField";
		}
	}

	private DateTime SpecialDate
	{
		get
		{
			if (!UseAsEndDate)
			{
				return ScheduledItem.ImmediateDate;
			}
			return ScheduledItem.NeverEndDate;
		}
	}

	public bool UseAsEndDate
	{
		get
		{
			return useAsEndDate;
		}
		set
		{
			useAsEndDate = value;
		}
	}

	public DateTime Value
	{
		get
		{
			((Control)(object)this).EnsureChildControls();
			if (startImmediateRadioButton.Checked)
			{
				dateTimeControl.ClearSelection();
				return SpecialDate;
			}
			return dateTimeControl.SelectedDate;
		}
		set
		{
			CommonUtilities.ConfirmNotNull(value, "value");
			((Control)(object)this).EnsureChildControls();
			DateTime selectedDate = value;
			if (selectedDate.CompareTo(SpecialDate) == 0)
			{
				startImmediateRadioButton.Checked = true;
				dateTimeControl.Enabled = false;
			}
			else
			{
				startOnFollowingRadioButton.Checked = true;
				dateTimeControl.SelectedDate = selectedDate;
			}
		}
	}

	public bool IsSpecialDateSelected => startImmediateRadioButton.Checked;

	internal PublishingScheduleControl()
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Focus()
	{
		((Control)(object)this).EnsureChildControls();
		startImmediateRadioButton.Focus();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		((TemplateBasedControl)this).CreateChildControls();
		startImmediateRadioButton = ((Control)(object)((TemplateBasedControl)this).TemplateContainer).FindControl("startTokenRadioButton") as RadioButton;
		startImmediateRadioButton.Checked = true;
		startOnFollowingRadioButton = ((Control)(object)((TemplateBasedControl)this).TemplateContainer).FindControl("startOnFollowingRadioButton") as RadioButton;
		ref DateTimeControl reference = ref dateTimeControl;
		Control control = ((Control)(object)((TemplateBasedControl)this).TemplateContainer).FindControl("startDateTimeControl");
		reference = (DateTimeControl)(object)((control is DateTimeControl) ? control : null);
		startOnFollowingRadioButtonChild = ((Control)(object)((TemplateBasedControl)this).TemplateContainer).FindControl("startOnFollowingRadioButton_Child");
		SPContext context = SPContext.GetContext(((Control)(object)this).Context);
		InitializeCalendarControl(context, dateTimeControl, UseAsEndDate);
	}

	protected override void OnLoad(EventArgs e)
	{
		if (dateTimeControl != null && startOnFollowingRadioButton != null)
		{
			dateTimeControl.Enabled = startOnFollowingRadioButton.Checked;
		}
		((TemplateBasedControl)this).OnLoad(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Invalid comparison between Unknown and I4
		if (!startImmediateRadioButton.Checked && !startOnFollowingRadioButton.Checked)
		{
			startImmediateRadioButton.Checked = true;
		}
		if ((int)((TemplateBasedControl)this).RenderContext.FormContext.FormMode != 1)
		{
			if (!SPPageContentManager.IsClientScriptBlockRegistered(((Control)(object)this).Page, "__INPUT_FORM_TOGGLE__"))
			{
				SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), "__INPUT_FORM_TOGGLE__", "\r\n                function InputFormToggle(obj, disabledStatus)\r\n                {\r\n                    try\r\n                    {\r\n                        if (obj.setAttribute)\r\n                            obj.setAttribute('disabled', disabledStatus);\r\n                        if (!disabledStatus && obj.removeAttribute)\r\n                            obj.removeAttribute('disabled');\r\n                    } catch(e) { }\r\n                    var objChildren = obj.childNodes;\r\n                    for(var i=0; objChildren.length > i; i++)\r\n                    {\r\n                        InputFormToggle(objChildren.item(i), disabledStatus);\r\n                    }\r\n                }\r\n                function InputFormToggleChildren(obj, disabledStatus)\r\n                {\r\n                    var objChildren = obj.childNodes;\r\n                    for(var i=0; i < objChildren.length; i++)\r\n                    {\r\n                        InputFormToggle(objChildren.item(i), disabledStatus);\r\n                    }\r\n                }");
			}
			string text = "__INIT_SCHEDULE_CONTROL" + startOnFollowingRadioButtonChild.ClientID;
			SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), text, "InputFormToggleChildren(document.getElementById('" + startOnFollowingRadioButtonChild.ClientID + "'), document.getElementById('" + startImmediateRadioButton.ClientID + "').checked);");
			if (!startImmediateRadioButton.AutoPostBack)
			{
				startImmediateRadioButton.Attributes.Add("onclick", "javascript:InputFormToggleChildren(document.getElementById('" + startOnFollowingRadioButtonChild.ClientID + "'), document.getElementById('" + startImmediateRadioButton.ClientID + "').checked);");
			}
			if (!startOnFollowingRadioButton.AutoPostBack)
			{
				startOnFollowingRadioButton.Attributes.Add("onclick", "javascript:InputFormToggleChildren(document.getElementById('" + startOnFollowingRadioButtonChild.ClientID + "'), !document.getElementById('" + startOnFollowingRadioButton.ClientID + "').checked);");
			}
		}
		((Control)this).OnPreRender(e);
	}

	internal static void InitializeCalendarControl(SPContext context, DateTimeControl dateTime, bool useAsEndDate)
	{
		CommonUtilities.InitializeDatePickerControl(context, dateTime, dateOnly: false, isRequiredField: false, useAsEndDate, useTimeZoneAdjustment: false);
		((Control)(object)dateTime).Visible = true;
	}
}
