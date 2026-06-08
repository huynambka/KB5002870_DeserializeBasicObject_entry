using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.ApplicationPages.Calendar;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[EditorBrowsable(EditorBrowsableState.Never)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class OverbookField : BaseFieldControl
{
	private Button m_btnCheckOverbook;

	private Label m_lblNoBooking;

	private RecurrenceField m_RecurrenceField;

	private RecurrenceDataControl m_recurDataControl;

	private DateTimeControl m_windowStart;

	private DateTimeControl m_windowEnd;

	protected override string DefaultTemplateName => "GroupBoardOverbookField";

	public RecurrenceField RecurrenceField
	{
		get
		{
			if (m_RecurrenceField != null)
			{
				return m_RecurrenceField;
			}
			foreach (Control item in base.FieldControlCollection)
			{
				m_RecurrenceField = item as RecurrenceField;
				if (m_RecurrenceField != null)
				{
					break;
				}
			}
			return m_RecurrenceField;
		}
	}

	private bool IsRecurrence
	{
		get
		{
			RecurrenceField recurrenceField = RecurrenceField;
			recurrenceField.UpdateFieldValueInItem();
			RecurrenceDataControl recurrenceDataControl = (RecurrenceDataControl)recurrenceField.TemplateContainer.FindControl("RecurrenceDataField");
			if (recurrenceDataControl.Visible)
			{
				return true;
			}
			return false;
		}
	}

	private RecurrenceDataControl RecurrenceDataControl
	{
		get
		{
			if (m_recurDataControl == null)
			{
				RecurrenceField recurrenceField = RecurrenceField;
				m_recurDataControl = (RecurrenceDataControl)recurrenceField.TemplateContainer.FindControl("RecurrenceDataField");
			}
			return m_recurDataControl;
		}
	}

	public DateTime WindowStart
	{
		get
		{
			if (m_windowStart == null)
			{
				Control control = RecurrenceDataControl.Controls[0];
				m_windowStart = (DateTimeControl)control.FindControl("windowStart");
			}
			return m_windowStart.SelectedDate;
		}
	}

	public DateTime WindowEnd
	{
		get
		{
			if (m_windowEnd == null)
			{
				Control control = RecurrenceDataControl.Controls[0];
				m_windowEnd = (DateTimeControl)control.FindControl("windowEnd");
			}
			if (!RecurrenceDataControl.EndDateSetByUser)
			{
				return m_windowEnd.SelectedDate.AddYears(20);
			}
			return m_windowEnd.SelectedDate;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		if (base.IsInInlineEditMode)
		{
			Visible = false;
		}
		else if (base.IsFieldValueCached)
		{
			base.CreateChildControls();
		}
		else
		{
			if (Field == null)
			{
				return;
			}
			base.CreateChildControls();
			if (base.ControlMode != SPControlMode.Display)
			{
				m_btnCheckOverbook = (Button)TemplateContainer.FindControl("btnCheckOverbook");
				m_lblNoBooking = (Label)TemplateContainer.FindControl("lblNoBooking");
				if (m_btnCheckOverbook == null || m_lblNoBooking == null)
				{
					throw new ArgumentException(SPResource.GetString("InvalidControlTemplate", "btnCheckOverbook or lblNoBooking"));
				}
				m_btnCheckOverbook.Click += delegate
				{
				};
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Validate()
	{
		if (base.ControlMode == SPControlMode.Display || !base.IsValid || base.IsInInlineEditMode)
		{
			return;
		}
		base.Validate();
		if (base.IsValid)
		{
			if (IsOverbook())
			{
				base.IsValid = false;
				m_lblNoBooking.Visible = false;
				base.ErrorMessage = SPResource.GetString("OverbookResourceSchedule");
			}
			else
			{
				m_lblNoBooking.Visible = true;
			}
		}
	}

	private bool IsOverbook()
	{
		SPItem sPItem = BuildSPItem();
		if (sPItem == null)
		{
			return false;
		}
		if (base.ItemContext.FormContext.FormMode == SPControlMode.New)
		{
			return OverbookChecker.IsOverbook(base.ItemContext.List, sPItem, IsRecurrence);
		}
		string text = null;
		return OverbookChecker.IsOverbook(currentId: (base.ItemContext.RecurrenceID != null) ? base.ItemContext.RecurrenceID : base.ItemContext.ItemId.ToString(CultureInfo.InvariantCulture), list: base.ItemContext.List, target: sPItem, isTargetRecurrence: IsRecurrence);
	}

	private static DateTime GetBeginOfTargetDate(DateTime dtTarget)
	{
		DateTime dateTime = new DateTime(dtTarget.Ticks);
		dateTime = dateTime.AddHours(-dateTime.Hour);
		dateTime = dateTime.AddMinutes(-dateTime.Minute);
		return dateTime.AddSeconds(-dateTime.Second);
	}

	private SPItem BuildSPItem()
	{
		if (base.ControlMode != SPControlMode.New && base.ControlMode != SPControlMode.Edit)
		{
			return null;
		}
		if (IsRecurrence && !RecurrenceDataControl.IsValid)
		{
			return null;
		}
		ExpandedCalendarItem expandedCalendarItem = new ExpandedCalendarItem(base.Item);
		if (IsRecurrence)
		{
			RecurrenceField recurrenceField = RecurrenceField;
			recurrenceField.UpdateFieldValueInItem();
			recurrenceField.CompleteItemLoad();
			RecurrenceDataControl recurrenceDataControl = RecurrenceDataControl;
			if (recurrenceDataControl.Visible)
			{
				expandedCalendarItem["RecurrenceData"] = recurrenceDataControl.Value;
				expandedCalendarItem["EventType"] = 1;
			}
		}
		DateTimeField dateTimeField = null;
		DateTimeField dateTimeField2 = null;
		bool flag = false;
		bool flag2 = false;
		foreach (Control item in base.FieldControlCollection)
		{
			if (item is RecurrenceField)
			{
				continue;
			}
			if (item is DateTimeField dateTimeField3)
			{
				if (dateTimeField3.Field.InternalName == "EventDate")
				{
					dateTimeField = dateTimeField3;
				}
				else if (dateTimeField3.Field.InternalName == "EndDate")
				{
					dateTimeField2 = dateTimeField3;
				}
			}
			else if (item is UserField userField)
			{
				if (userField.Field.InternalName == "ParticipantsPicker")
				{
					string value = (string)userField.Value;
					expandedCalendarItem["ParticipantsPicker"] = value;
				}
			}
			else if (item is FacilitiesField facilitiesField)
			{
				if (facilitiesField.Field.InternalName == "Facilities")
				{
					SPFieldLookupValueCollection sPFieldLookupValueCollection = (SPFieldLookupValueCollection)facilitiesField.Value;
					if (sPFieldLookupValueCollection.Count == 0)
					{
						return null;
					}
					flag2 = true;
					expandedCalendarItem["Facilities"] = sPFieldLookupValueCollection;
				}
			}
			else if (item is AllDayEventField allDayEventField && (int)allDayEventField.Value == 1)
			{
				flag = true;
			}
		}
		if (!flag2)
		{
			return null;
		}
		if (dateTimeField != null && dateTimeField2 != null)
		{
			DateTime dateTime;
			DateTime dateTime2;
			if (!dateTimeField.Visible || !dateTimeField2.Visible)
			{
				dateTime = WindowStart;
				dateTime2 = WindowEnd;
			}
			else
			{
				if (dateTimeField.Value == null || dateTimeField2.Value == null)
				{
					return null;
				}
				dateTime = (DateTime)dateTimeField.Value;
				dateTime2 = (DateTime)dateTimeField2.Value;
			}
			if (flag)
			{
				dateTime = GetBeginOfTargetDate(dateTime);
				dateTime2 = GetBeginOfTargetDate(dateTime2).AddDays(1.0).AddSeconds(-1.0);
			}
			if (IsRecurrence)
			{
				SPTimeZone timeZone = base.ItemContext.RegionalSettings.TimeZone;
				DateTime dateTime3 = timeZone.UTCToLocalTime(WindowStart);
				DateTime dateTime4 = timeZone.UTCToLocalTime(WindowEnd);
				DateTime dateTime5 = new DateTime(dateTime3.Year, dateTime3.Month, dateTime3.Day, dateTime.Hour, dateTime.Minute, 0, 0, new GregorianCalendar());
				DateTime dateTime6 = new DateTime(dateTime4.Year, dateTime4.Month, dateTime4.Day, dateTime2.Hour, dateTime2.Minute, 0, 0, new GregorianCalendar());
				expandedCalendarItem["EventDate"] = dateTime5;
				expandedCalendarItem["EndDate"] = dateTime6;
			}
			else
			{
				expandedCalendarItem["EventDate"] = dateTime;
				expandedCalendarItem["EndDate"] = dateTime2;
			}
		}
		return expandedCalendarItem;
	}
}
