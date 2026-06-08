using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023B4 RID: 9140
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class SPCalendarNavigator : SPControl
	{
		// Token: 0x060166CB RID: 91851 RVA: 0x00894D30 File Offset: 0x00892F30
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string GetDesignTimeHtml()
		{
			if (HttpContext.Current.Items["CalendarViewPresentOnPage"] == null || (int)HttpContext.Current.Items["CalendarViewPresentOnPage"] != 1)
			{
				return string.Empty;
			}
			if (HttpContext.Current.Items["CalendarViewStyleType"] != null)
			{
				this.m_ViewType = (string)HttpContext.Current.Items["CalendarViewStyleType"];
			}
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
			this.Controls.Clear();
			this.InitControl();
			this.RenderChildren(htmlTextWriter);
			return stringWriter.ToString();
		}

		// Token: 0x060166CC RID: 91852 RVA: 0x00894DDC File Offset: 0x00892FDC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.m_Web = SPControl.GetContextWeb(this.Context);
			if (this.m_Web == null)
			{
				return;
			}
			if (this.Context.Items["CalendarViewPresentOnPage"] == null || (int)this.Context.Items["CalendarViewPresentOnPage"] != 1)
			{
				return;
			}
			this.m_SelectedDate = SPUtility.GetSelectedDate(this.Context.Request, this.m_Web);
			this.m_ViewType = SPUtility.GetViewType(this.Context.Request);
			if (string.IsNullOrEmpty(this.m_ViewType))
			{
				if (string.IsNullOrEmpty((string)this.Context.Items["CalendarViewStyleType"]))
				{
					this.m_ViewType = "month";
				}
				else
				{
					this.m_ViewType = (string)this.Context.Items["CalendarViewStyleType"];
				}
			}
			this.Controls.Clear();
			this.InitControl();
		}

		// Token: 0x060166CD RID: 91853 RVA: 0x00894ED8 File Offset: 0x008930D8
		private void InitControl()
		{
			string viewType;
			if ((viewType = this.m_ViewType) != null)
			{
				if (viewType == "month" || viewType == "year")
				{
					this.initPickerControl(SPCalendarNavigator.PickerType.Month, false);
					return;
				}
				if (viewType == "week")
				{
					this.initPickerControl(SPCalendarNavigator.PickerType.Date, true);
					return;
				}
				if (viewType == "day")
				{
					this.initPickerControl(SPCalendarNavigator.PickerType.Date, false);
					return;
				}
			}
			this.initPickerControl(SPCalendarNavigator.PickerType.Date, false);
		}

		// Token: 0x060166CE RID: 91854 RVA: 0x00894F48 File Offset: 0x00893148
		private void initPickerControl(SPCalendarNavigator.PickerType type, bool bShowWeek)
		{
			SPDatePickerControl spdatePickerControl = new SPDatePickerControl();
			if (type == SPCalendarNavigator.PickerType.Month)
			{
				spdatePickerControl = new SPMonthPickerControl();
			}
			else
			{
				spdatePickerControl = new SPDatePickerControl();
			}
			spdatePickerControl.SelectedDate = this.m_SelectedDate;
			SPContext context = SPContext.GetContext(this.Context);
			spdatePickerControl.FirstDayOfWeek = (int)context.RegionalSettings.FirstDayOfWeek;
			spdatePickerControl.LocaleId = (int)context.RegionalSettings.LocaleId;
			spdatePickerControl.Calendar = (SPCalendarType)context.RegionalSettings.CalendarType;
			spdatePickerControl.HijriAdjustment = (int)context.RegionalSettings.AdjustHijriDays;
			spdatePickerControl.FirstWeekOfYear = context.RegionalSettings.FirstWeekOfYear;
			spdatePickerControl.WorkWeek = SPUtility.BitsToString(context.RegionalSettings.WorkDays, 7);
			spdatePickerControl.ShowWeekNumber = context.RegionalSettings.ShowWeeks;
			spdatePickerControl.TimeZone = SPUtility.GetTimeSpanFromTimeZone(context.RegionalSettings.TimeZone);
			spdatePickerControl.StartOffset = 0;
			spdatePickerControl.EndOffset = 0;
			this.Controls.Add(spdatePickerControl);
		}

		// Token: 0x0400E586 RID: 58758
		private string m_SelectedDate;

		// Token: 0x0400E587 RID: 58759
		private string m_ViewType;

		// Token: 0x0400E588 RID: 58760
		private SPWeb m_Web;

		// Token: 0x020023B5 RID: 9141
		private enum PickerType
		{
			// Token: 0x0400E58A RID: 58762
			Month,
			// Token: 0x0400E58B RID: 58763
			Date
		}
	}
}
