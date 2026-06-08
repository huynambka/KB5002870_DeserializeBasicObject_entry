using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPCalendarContainer : RenderingTemplateContainer, ISPCalendarSettings
{
	private SPWeb m_Web;

	private object m_Obj;

	private string m_SelectedDate;

	private string m_ViewTypeString;

	private string m_ViewGuid;

	private string m_ListName;

	private DateOptions m_DateOptions;

	private DateOptions m_AlternateDateOptions;

	private SPContext m_spContext;

	private string m_strNewItemFormUrl;

	private string m_strDisplayItemFormUrl;

	private string m_strEditItemFormUrl;

	private string m_chromeWidth;

	private string m_chromeHeight;

	private string m_qualifier;

	private SPCalendarNavigationProperty m_navigation;

	public new object DataItem
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return m_Obj;
		}
	}

	public string ListName
	{
		get
		{
			return m_ListName;
		}
		set
		{
			m_ListName = value;
		}
	}

	public string ViewName
	{
		get
		{
			return m_ViewGuid;
		}
		set
		{
			m_ViewGuid = value;
		}
	}

	public string Url => SPAlternateUrl.ContextUri.ToString();

	public string NewItemFormUrl
	{
		get
		{
			return m_strNewItemFormUrl;
		}
		set
		{
			m_strNewItemFormUrl = value;
		}
	}

	public string EditItemFormUrl
	{
		get
		{
			return m_strEditItemFormUrl;
		}
		set
		{
			m_strEditItemFormUrl = value;
		}
	}

	public string DisplayItemFormUrl
	{
		get
		{
			return m_strDisplayItemFormUrl;
		}
		set
		{
			m_strDisplayItemFormUrl = value;
		}
	}

	public string SelectedDate
	{
		get
		{
			return m_SelectedDate;
		}
		set
		{
			m_SelectedDate = value;
		}
	}

	public string ViewType
	{
		get
		{
			return m_ViewTypeString;
		}
		set
		{
			m_ViewTypeString = value;
		}
	}

	public string Direction => SPResource.GetString("DirectionDirValue");

	public int LocaleId
	{
		get
		{
			if (m_spContext != null)
			{
				return (int)m_spContext.RegionalSettings.LocaleId;
			}
			return 1033;
		}
	}

	public TimeSpan TimeZoneSpan
	{
		get
		{
			if (m_spContext != null)
			{
				return SPUtility.GetTimeSpanFromTimeZone(m_spContext.RegionalSettings.TimeZone);
			}
			return default(TimeSpan);
		}
	}

	public SPCalendarType CalendarType
	{
		get
		{
			if (m_spContext != null)
			{
				return (SPCalendarType)m_spContext.RegionalSettings.CalendarType;
			}
			return SPCalendarType.None;
		}
	}

	public SPCalendarType AlternateCalendarType
	{
		get
		{
			if (m_spContext != null)
			{
				return (SPCalendarType)m_spContext.RegionalSettings.AlternateCalendarType;
			}
			return SPCalendarType.None;
		}
	}

	public bool Time24
	{
		get
		{
			if (m_spContext != null)
			{
				return m_spContext.RegionalSettings.Time24;
			}
			return false;
		}
	}

	public int FirstDayOfWeek
	{
		get
		{
			if (m_spContext != null)
			{
				return (int)m_spContext.RegionalSettings.FirstDayOfWeek;
			}
			return 0;
		}
	}

	public string WorkWeek
	{
		get
		{
			if (m_spContext != null)
			{
				return SPUtility.BitsToString(m_spContext.RegionalSettings.WorkDays, 7);
			}
			return "0111110";
		}
	}

	public short WorkDayStartHour => (short)((m_spContext == null) ? 8 : (m_spContext.RegionalSettings.WorkDayStartHour / 60));

	public short WorkDayEndHour => (short)((m_spContext == null) ? 17 : (m_spContext.RegionalSettings.WorkDayEndHour / 60));

	public int HijriAdjustment
	{
		get
		{
			if (m_spContext != null)
			{
				return m_spContext.RegionalSettings.AdjustHijriDays;
			}
			return 0;
		}
	}

	public string ExpandedWeeks
	{
		get
		{
			string text = SPUtility.GetExpandedWeeks(Context.Request);
			if (string.IsNullOrEmpty(text))
			{
				text = (string)Context.Items["ExpandedWeeks"];
			}
			return text;
		}
	}

	private SPCalendarNavigationProperty NavigationProperty
	{
		get
		{
			if (m_navigation == null)
			{
				m_navigation = new SPCalendarNavigationProperty(getDateOptions(), getAlternateDateOptions(), CalendarType, AlternateCalendarType, Direction, ViewType, SelectedDate);
			}
			return m_navigation;
		}
	}

	public string HeaderDate => NavigationProperty.HeaderDate;

	public string PreviousDate => SPHttpUtility.EcmaScriptStringLiteralEncode(NavigationProperty.PreviousDate);

	public string PreviousDateVisible
	{
		get
		{
			if (!string.IsNullOrEmpty(PreviousDate))
			{
				return "visible";
			}
			return "hidden";
		}
	}

	public string NextDate => SPHttpUtility.EcmaScriptStringLiteralEncode(NavigationProperty.NextDate);

	public string NextDateVisible
	{
		get
		{
			if (!string.IsNullOrEmpty(NextDate))
			{
				return "visible";
			}
			return "hidden";
		}
	}

	public string ChromeWidth
	{
		get
		{
			return m_chromeWidth;
		}
		set
		{
			m_chromeWidth = value;
		}
	}

	public string ChromeHeight
	{
		get
		{
			return m_chromeHeight;
		}
		set
		{
			m_chromeHeight = value;
		}
	}

	public string Qualifier
	{
		get
		{
			return m_qualifier;
		}
		set
		{
			m_qualifier = value;
		}
	}

	private DateOptions getDateOptions()
	{
		if (m_DateOptions == null)
		{
			m_DateOptions = new DateOptions(LocaleId.ToString(), CalendarType, WorkWeek, FirstDayOfWeek.ToString(), HijriAdjustment.ToString(), TimeZoneSpan.ToString(), SelectedDate);
		}
		return m_DateOptions;
	}

	private DateOptions getAlternateDateOptions()
	{
		if (m_AlternateDateOptions == null)
		{
			m_AlternateDateOptions = new DateOptions(LocaleId.ToString(CultureInfo.InvariantCulture), AlternateCalendarType, WorkWeek, FirstDayOfWeek.ToString(CultureInfo.InvariantCulture), HijriAdjustment.ToString(CultureInfo.InvariantCulture), TimeZoneSpan.ToString(), SelectedDate);
		}
		return m_AlternateDateOptions;
	}

	public SPCalendarContainer(object obj)
	{
		if (obj is SPWeb)
		{
			m_Web = (SPWeb)obj;
		}
		m_Obj = obj;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		m_spContext = SPContext.GetContext(Context);
	}
}
