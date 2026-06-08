using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPCalendarNavigator : SPControl
{
	private enum PickerType
	{
		Month,
		Date
	}

	private string m_SelectedDate;

	private string m_ViewType;

	private SPWeb m_Web;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string GetDesignTimeHtml()
	{
		if (HttpContext.Current.Items["CalendarViewPresentOnPage"] == null || (int)HttpContext.Current.Items["CalendarViewPresentOnPage"] != 1)
		{
			return string.Empty;
		}
		if (HttpContext.Current.Items["CalendarViewStyleType"] != null)
		{
			m_ViewType = (string)HttpContext.Current.Items["CalendarViewStyleType"];
		}
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		HtmlTextWriter writer = new HtmlTextWriter(stringWriter);
		Controls.Clear();
		InitControl();
		RenderChildren(writer);
		return stringWriter.ToString();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		m_Web = SPControl.GetContextWeb(Context);
		if (m_Web == null || Context.Items["CalendarViewPresentOnPage"] == null || (int)Context.Items["CalendarViewPresentOnPage"] != 1)
		{
			return;
		}
		m_SelectedDate = SPUtility.GetSelectedDate(Context.Request, m_Web);
		m_ViewType = SPUtility.GetViewType(Context.Request);
		if (string.IsNullOrEmpty(m_ViewType))
		{
			if (string.IsNullOrEmpty((string)Context.Items["CalendarViewStyleType"]))
			{
				m_ViewType = "month";
			}
			else
			{
				m_ViewType = (string)Context.Items["CalendarViewStyleType"];
			}
		}
		Controls.Clear();
		InitControl();
	}

	private void InitControl()
	{
		switch (m_ViewType)
		{
		case "month":
		case "year":
			initPickerControl(PickerType.Month, bShowWeek: false);
			break;
		case "week":
			initPickerControl(PickerType.Date, bShowWeek: true);
			break;
		case "day":
			initPickerControl(PickerType.Date, bShowWeek: false);
			break;
		default:
			initPickerControl(PickerType.Date, bShowWeek: false);
			break;
		}
	}

	private void initPickerControl(PickerType type, bool bShowWeek)
	{
		SPDatePickerControl sPDatePickerControl = new SPDatePickerControl();
		sPDatePickerControl = ((type != PickerType.Month) ? new SPDatePickerControl() : new SPMonthPickerControl());
		sPDatePickerControl.SelectedDate = m_SelectedDate;
		SPContext context = SPContext.GetContext(Context);
		sPDatePickerControl.FirstDayOfWeek = (int)context.RegionalSettings.FirstDayOfWeek;
		sPDatePickerControl.LocaleId = (int)context.RegionalSettings.LocaleId;
		sPDatePickerControl.Calendar = (SPCalendarType)context.RegionalSettings.CalendarType;
		sPDatePickerControl.HijriAdjustment = context.RegionalSettings.AdjustHijriDays;
		sPDatePickerControl.FirstWeekOfYear = context.RegionalSettings.FirstWeekOfYear;
		sPDatePickerControl.WorkWeek = SPUtility.BitsToString(context.RegionalSettings.WorkDays, 7);
		sPDatePickerControl.ShowWeekNumber = context.RegionalSettings.ShowWeeks;
		sPDatePickerControl.TimeZone = SPUtility.GetTimeSpanFromTimeZone(context.RegionalSettings.TimeZone);
		sPDatePickerControl.StartOffset = 0;
		sPDatePickerControl.EndOffset = 0;
		Controls.Add(sPDatePickerControl);
	}
}
