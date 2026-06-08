using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Mobile.Controls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileDateTimeField : SPMobileBaseTextField
{
	private SPMobileDateTimeFieldValidator m_FieldValidator;

	private SPMobileTimePicker m_TimePickerControl;

	protected virtual SPFieldDateTime DateTimeField => Field as SPFieldDateTime;

	public virtual CultureInfo CalendarCulture
	{
		get
		{
			if (RegionalSettings != null)
			{
				return SPMobileDateTimeCommon.GetCalendarCulture(RegionalSettings);
			}
			return null;
		}
	}

	public virtual string DateFormatPattern
	{
		get
		{
			if (CalendarCulture == null)
			{
				return string.Empty;
			}
			DateTimeFormatInfo dateTimeFormat = CalendarCulture.DateTimeFormat;
			return SPMobileDateTimeCommon.GetDateFormatPattern(dateTimeFormat);
		}
	}

	public override object Value
	{
		get
		{
			string text = TextBoxControl.Text;
			if (string.IsNullOrEmpty(text))
			{
				return null;
			}
			object obj = SPMobileDateTimeCommon.ParseNumbers(text, (int)RegionalSettings.LocaleId, CurrentCalendarType);
			if (obj is DateTime && TimePickerControl != null)
			{
				obj = ((DateTime)obj).AddHours(TimePickerControl.Hour);
				obj = ((DateTime)obj).AddMinutes(TimePickerControl.Minute);
			}
			return obj;
		}
	}

	public override bool SPReadOnly
	{
		get
		{
			SPRecurrenceEventType recurrenceEventType = SPMobileUtility.GetRecurrenceEventType(Item);
			if (recurrenceEventType == SPRecurrenceEventType.Event_Excp_Delete || recurrenceEventType == SPRecurrenceEventType.Event_Recurring || SPMobileUtility.NeedRecurrenceId(Item, SharePointContext))
			{
				return true;
			}
			return false;
		}
	}

	protected override SPMobileFieldValidator FieldValidatorControl
	{
		get
		{
			if (m_FieldValidator == null && !SPReadOnly && (PageType == PAGETYPE.PAGE_NEWFORM || PageType == PAGETYPE.PAGE_EDITFORM))
			{
				m_FieldValidator = new SPMobileDateTimeFieldValidator();
				m_FieldValidator.FieldControl = this;
				m_FieldValidator.ControlToValidate = TextBoxControl.ID;
				m_FieldValidator.CssClass = "mb-form-field-validate";
				m_FieldValidator.Attributes.Add("style", "font-size:12px; color:red;");
				m_FieldValidator.Display = ValidatorDisplay.Dynamic;
			}
			return m_FieldValidator;
		}
	}

	internal SPCalendarType CurrentCalendarType => SPMobileDateTimeCommon.GetCalendarType(DateTimeField);

	protected virtual bool AllDayEvent
	{
		get
		{
			string fieldName = "fAllDayEvent";
			if (SPMobileUtility.IsValidField(Item, fieldName))
			{
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				return Convert.ToBoolean(ListItem[fieldName], invariantCulture);
			}
			return false;
		}
	}

	internal virtual SPMobileTimePicker TimePickerControl
	{
		get
		{
			if (m_TimePickerControl == null && DateTimeField.DisplayFormat == SPDateTimeFieldFormatType.DateTime && !AllDayEvent)
			{
				m_TimePickerControl = new SPMobileTimePicker();
				m_TimePickerControl.FieldControl = this;
				m_TimePickerControl.Field = Field as SPFieldDateTime;
				m_TimePickerControl.PageType = PageType;
			}
			return m_TimePickerControl;
		}
	}

	protected override Control CreateControlForNew()
	{
		if (Field == null)
		{
			return null;
		}
		if (SPReadOnly)
		{
			return CreateControlForDisplay();
		}
		if (!Page.IsPostBack)
		{
			object obj = ItemFieldValue;
			if (PageType == PAGETYPE.PAGE_NEWFORM)
			{
				if (SPRequestParameterUtility.HasParameter(HttpContext.Current.Request, "Date"))
				{
					obj = GroupBoardMobileUtility.GetCurrentDate();
				}
				if (Field.Id == SPBuiltInFieldId.EndDate && obj is DateTime && ItemFieldValue is DateTime)
				{
					DateTime dateTime = (DateTime)ItemFieldValue;
					DateTime dateTime2 = dateTime.AddHours(1.0);
					if (!dateTime.Date.Equals(dateTime2.Date))
					{
						obj = ((DateTime)obj).AddDays(1.0);
					}
				}
			}
			string text = SPMobileDateTimeCommon.FormatDate(obj, Web, dateOnly: true, CurrentCalendarType);
			string value = "#VALUE!";
			if (!string.IsNullOrEmpty(text) && !text.Equals(value) && obj is DateTime)
			{
				TextBoxControl.Text = SPMobileDateTimeCommon.FormatDateForEdit((DateTime)obj, RegionalSettings, CurrentCalendarType);
			}
			else if (TimePickerControl != null)
			{
				TimePickerControl.InvalidDateTime = true;
			}
		}
		TextBoxControl.Numeric = true;
		TextBoxControl.BreakAfter = true;
		string format = "(" + SPResource.GetString(CultureInfo.CurrentUICulture, "MobileDateFormat") + ")";
		LabelControl.Text = string.Format(CalendarCulture, format, new object[1] { DateFormatPattern });
		LabelControl.BreakAfter = true;
		Microsoft.SharePoint.Mobile.Controls.Panel panel = new Microsoft.SharePoint.Mobile.Controls.Panel();
		panel.BreakAfter = BreakAfter;
		panel.Controls.Add(TextBoxControl);
		SPMobilePanel sPMobilePanel = new SPMobilePanel();
		sPMobilePanel.CssClass = "mb-form-dateFormat-panel";
		sPMobilePanel.Attributes.Add("style", "font-size:12px;");
		sPMobilePanel.Controls.Add(LabelControl);
		panel.Controls.Add(sPMobilePanel);
		if (TimePickerControl != null)
		{
			panel.Controls.Add(TimePickerControl);
		}
		return panel;
	}

	protected override Control CreateControlForEdit()
	{
		Control result = null;
		if (Item != null)
		{
			result = CreateControlForNew();
		}
		return result;
	}

	protected override Microsoft.SharePoint.Mobile.Controls.Label CreateControlAsLabel()
	{
		bool dateOnly = DateTimeField.DisplayFormat == SPDateTimeFieldFormatType.DateOnly;
		string text = SPMobileDateTimeCommon.FormatDate(ItemFieldValue, Web, dateOnly, CurrentCalendarType);
		LabelControl.Text = (NeedEllipsisRendering ? SPMobileUtility.GetEllipsisString(text, TextLengthLimit) : text);
		if (!IsView)
		{
			LabelControl.BreakAfter = true;
		}
		else
		{
			switch ((SPMobilePageViewMode)SPMobileUtility.GetViewMode())
			{
			case SPMobilePageViewMode.Simple:
				LabelControl.BreakAfter = false;
				break;
			case SPMobilePageViewMode.Detail:
				LabelControl.BreakAfter = true;
				break;
			case SPMobilePageViewMode.Thumbnail:
				LabelControl.BreakAfter = true;
				break;
			default:
				LabelControl.BreakAfter = BreakAfter;
				break;
			}
		}
		return LabelControl;
	}

	protected override Control CreateControlForSimpleView()
	{
		bool dateOnly = DateTimeField.DisplayFormat == SPDateTimeFieldFormatType.DateOnly;
		string text = SPMobileDateTimeCommon.FormatDate(ItemFieldValue, Web, dateOnly, CurrentCalendarType);
		if (NeedEllipsisRendering)
		{
			text = GetEllipsisString(text);
		}
		if (string.IsNullOrEmpty(text))
		{
			text = SPResource.GetString("MobileListItemNoTitle");
		}
		string dispFormUrl = SPMobileUtility.GetDispFormUrl(View, Item, SharePointContext);
		LinkControl.Text = text;
		LinkControl.NavigateUrl = dispFormUrl;
		LinkControl.ID = "Field_" + InternalName + "_" + UniqueID.ToString(CultureInfo.InvariantCulture);
		return LinkControl;
	}
}
