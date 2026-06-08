using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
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

	public override bool ReadOnly
	{
		get
		{
			SPRecurrenceEventType recurrenceEventType = SPMobileUtility.GetRecurrenceEventType(Item);
			if (recurrenceEventType == SPRecurrenceEventType.Event_Excp_Delete || recurrenceEventType == SPRecurrenceEventType.Event_Recurring || SPMobileUtility.NeedRecurrenceId(Item, SharePointContext))
			{
				return true;
			}
			return base.ReadOnly;
		}
	}

	protected override SPMobileFieldValidator FieldValidatorControl
	{
		get
		{
			if (m_FieldValidator == null && !ReadOnly && (PageType == PAGETYPE.PAGE_NEWFORM || PageType == PAGETYPE.PAGE_EDITFORM))
			{
				m_FieldValidator = new SPMobileDateTimeFieldValidator();
				m_FieldValidator.FieldControl = this;
				m_FieldValidator.ControlToValidate = TextBoxControl.ID;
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
				m_TimePickerControl.BreakAfter = false;
				m_TimePickerControl.PageType = PageType;
			}
			return m_TimePickerControl;
		}
	}

	protected override MobileControl CreateControlForNew()
	{
		if (Field == null)
		{
			return null;
		}
		if (ReadOnly)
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
		string format = SPResource.GetString("MobileDateFormat");
		LabelControl.Text = string.Format(CalendarCulture, format, new object[1] { DateFormatPattern });
		LabelControl.BreakAfter = true;
		Panel panel = new Panel();
		panel.BreakAfter = BreakAfter;
		panel.Controls.Add(TextBoxControl);
		panel.Controls.Add(LabelControl);
		if (TimePickerControl != null)
		{
			TimePickerControl.HourBreakAfter = false;
			TimePickerControl.MinuteBreakAfter = false;
			panel.Controls.Add(TimePickerControl);
		}
		return panel;
	}

	protected override MobileControl CreateControlForEdit()
	{
		MobileControl result = null;
		if (Item != null)
		{
			result = CreateControlForNew();
		}
		return result;
	}

	protected override MobileControl CreateControlAsLabel()
	{
		bool dateOnly = DateTimeField.DisplayFormat == SPDateTimeFieldFormatType.DateOnly;
		string text = SPMobileDateTimeCommon.FormatDate(ItemFieldValue, Web, dateOnly, CurrentCalendarType);
		LabelControl.Text = (NeedEllipsisRendering ? SPMobileUtility.GetEllipsisString(text, TextLengthLimit) : text);
		LabelControl.BreakAfter = BreakAfter;
		return LabelControl;
	}

	protected override MobileControl CreateControlForSimpleView()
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
		LinkControl.NavigateUrl = SPMobileUtility.TryAppendFilterQueryStringsFromCurrentUrl(dispFormUrl);
		return LinkControl;
	}
}
