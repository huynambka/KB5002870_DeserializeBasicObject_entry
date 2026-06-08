using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPMobileTimePicker : Control
{
	private int m_DayAsHours = 24;

	private int m_HourAsMinutes = 60;

	private SPMobileDateTimeField m_FieldControl;

	private SPFieldDateTime m_Field;

	private bool m_InvalidDateTime;

	private PAGETYPE m_PageType;

	private int m_MinuteMultiple = 5;

	private DropDownList m_HourSelectionListControl;

	private DropDownList m_MinuteSelectionListControl;

	public virtual SPMobileDateTimeField FieldControl
	{
		get
		{
			return m_FieldControl;
		}
		set
		{
			m_FieldControl = value;
		}
	}

	public virtual SPFieldDateTime Field
	{
		get
		{
			return m_Field;
		}
		set
		{
			m_Field = value;
		}
	}

	public bool InvalidDateTime
	{
		get
		{
			return m_InvalidDateTime;
		}
		set
		{
			m_InvalidDateTime = value;
		}
	}

	public PAGETYPE PageType
	{
		get
		{
			return m_PageType;
		}
		set
		{
			m_PageType = value;
		}
	}

	public virtual int Hour
	{
		get
		{
			int selectedIndex = HourSelectionListControl.SelectedIndex;
			if (selectedIndex == -1)
			{
				return 0;
			}
			return selectedIndex;
		}
		set
		{
			if (value < 0 || value >= m_DayAsHours)
			{
				value = 0;
			}
			HourSelectionListControl.SelectedIndex = value;
		}
	}

	public virtual int Minute
	{
		get
		{
			ListItem selectedItem = MinuteSelectionListControl.SelectedItem;
			if (selectedItem != null)
			{
				return Convert.ToInt32(selectedItem.Text, CultureInfo.InvariantCulture);
			}
			return 0;
		}
		set
		{
			if (value < 0 || value >= m_HourAsMinutes)
			{
				value = 0;
			}
			MinuteSelectionListControl.SelectedIndex = value / MinuteMultiple;
		}
	}

	public virtual int MinuteMultiple
	{
		get
		{
			return m_MinuteMultiple;
		}
		set
		{
			m_MinuteMultiple = value;
		}
	}

	protected virtual DropDownList HourSelectionListControl
	{
		get
		{
			if (m_HourSelectionListControl == null)
			{
				m_HourSelectionListControl = new DropDownList();
				SPContext context = SPContext.GetContext(Context);
				SPCalendarType calendarType = Field.CalendarType;
				DateOptions dateOptions = SPMobileUtility.GetDateOptions(context, calendarType);
				m_HourSelectionListControl.DataSource = dateOptions.GetHoursString(context.RegionalSettings.Time24, hasMinutes: false);
				m_HourSelectionListControl.DataBind();
				m_HourSelectionListControl.ID = FieldControl.InternalName + "_HourSelection";
				m_HourSelectionListControl.CssClass = "mb-list-HourSelection";
			}
			return m_HourSelectionListControl;
		}
	}

	protected virtual DropDownList MinuteSelectionListControl
	{
		get
		{
			if (m_MinuteSelectionListControl == null)
			{
				m_MinuteSelectionListControl = new DropDownList();
				m_MinuteSelectionListControl.DataSource = GetMinutesString();
				m_MinuteSelectionListControl.DataBind();
				m_MinuteSelectionListControl.ID = FieldControl.InternalName + "_MinuteSelection";
				m_MinuteSelectionListControl.CssClass = "mb-list-MinuteSelection";
			}
			return m_MinuteSelectionListControl;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		EnsureChildControls();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		if (!Page.IsPostBack && !InvalidDateTime)
		{
			SPContext context = SPContext.GetContext(Context);
			DateTime dateTime = Convert.ToDateTime(FieldControl.ItemFieldValue, new CultureInfo((int)context.RegionalSettings.LocaleId));
			Hour = dateTime.Hour;
			Minute = dateTime.Minute;
			if (FieldControl.Field.Id == SPBuiltInFieldId.EndDate && PageType == PAGETYPE.PAGE_NEWFORM)
			{
				Hour++;
			}
		}
		base.OnPreRender(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		Controls.Clear();
		Controls.Add(HourSelectionListControl);
		Controls.Add(MinuteSelectionListControl);
	}

	protected virtual string[] GetMinutesString()
	{
		int num = m_HourAsMinutes / MinuteMultiple;
		string[] array = new string[num];
		for (int i = 0; i < num; i++)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "{0:d2}", new object[1] { MinuteMultiple * i });
			array[i] = text;
		}
		return array;
	}
}
