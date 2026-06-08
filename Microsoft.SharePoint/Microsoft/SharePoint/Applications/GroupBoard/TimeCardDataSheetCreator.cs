using System;
using System.Collections.Specialized;
using System.Web;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Applications.GroupBoard
{
	// Token: 0x020034DF RID: 13535
	internal sealed class TimeCardDataSheetCreator
	{
		// Token: 0x0601F8EA RID: 129258 RVA: 0x00AF5D7D File Offset: 0x00AF3F7D
		public TimeCardDataSheetCreator(SPList tcList, string query, string viewName, ITimeCard timeCard, ITimeCardRange range, bool calcDetails)
		{
			this.m_query = query;
			this.m_tcList = tcList;
			this.m_viewName = viewName;
			this.m_timeCard = timeCard;
			this.m_range = range;
			this.m_calcDetails = calcDetails;
		}

		// Token: 0x0601F8EB RID: 129259 RVA: 0x00AF5DB4 File Offset: 0x00AF3FB4
		public static TimeCardDataSheetCreator CreateCreator()
		{
			SPList timeCardList = GroupBoardUtility.TimeCardList;
			TimeCardContext timeCardContext = new TimeCardContext(HttpContext.Current.Request.Url.AbsolutePath, HttpContext.Current.Request.QueryString);
			ITimeCardSettings timeCardSettings = TimeCardSettings.Create(timeCardList.ID);
			DateOptions dateOptions = SPContext.Current.RegionalSettings.DateOptions;
			ConcreteTimeCardRange concreteTimeCardRange = new ConcreteTimeCardRange(timeCardContext.QueryDate(), dateOptions, timeCardSettings.EndOfMonth);
			TimeCardQuery timeCardQuery = new TimeCardQuery(concreteTimeCardRange.StartDate, concreteTimeCardRange.EndDate);
			TimeCard timeCard = new TimeCard(timeCardList, Holidays.CreateWithViewId(timeCardSettings.NonWorkingDaysView), timeCardSettings, timeCardQuery.Query);
			timeCard.Setup();
			return new TimeCardDataSheetCreator(timeCardList, timeCardQuery.QueryCondition, GroupBoardUtility.FormatedMonthYear(timeCardContext.QueryDate(), GroupBoardUtility.ContextRegionalSettings()), timeCard, concreteTimeCardRange, timeCardSettings.CalcDetails);
		}

		// Token: 0x0601F8EC RID: 129260 RVA: 0x00AF5E80 File Offset: 0x00AF4080
		public void FillItem()
		{
			DateTime dateTime = this.m_range.StartDate;
			while (dateTime <= this.m_range.EndDate)
			{
				if (!this.m_timeCard.ItemCreated(dateTime))
				{
					SPItem spitem = this.m_timeCard.CreateItem(dateTime);
					spitem.Update();
				}
				dateTime = dateTime.AddDays(1.0);
			}
		}

		// Token: 0x0601F8ED RID: 129261 RVA: 0x00AF5EE0 File Offset: 0x00AF40E0
		public void Create()
		{
			if (this.m_view == null)
			{
				SPView spview = this.m_tcList.Views.Add(this.m_viewName, this.Fields, this.m_query, null, null, 31U, false, false, SPViewCollection.SPViewType.Grid, true, 0);
				this.m_view = this.m_tcList.GetView(spview.ID);
			}
		}

		// Token: 0x1700A249 RID: 41545
		// (get) Token: 0x0601F8EE RID: 129262 RVA: 0x00AF5F3C File Offset: 0x00AF413C
		public SPView View
		{
			get
			{
				return this.m_view;
			}
		}

		// Token: 0x1700A24A RID: 41546
		// (get) Token: 0x0601F8EF RID: 129263 RVA: 0x00AF5F44 File Offset: 0x00AF4144
		private StringCollection Fields
		{
			get
			{
				StringCollection stringCollection = new StringCollection();
				stringCollection.Add("Date");
				stringCollection.Add("DayOfWeek");
				stringCollection.Add("Start");
				stringCollection.Add("End");
				if (this.m_calcDetails)
				{
					stringCollection.Add("Out");
					stringCollection.Add("In");
				}
				stringCollection.Add("Break");
				stringCollection.Add("Vacation");
				stringCollection.Add("NumberOfVacation");
				stringCollection.Add("ScheduledWork");
				if (this.m_calcDetails)
				{
					stringCollection.Add("Overtime");
					stringCollection.Add("NightWork");
					stringCollection.Add("HolidayWork");
					stringCollection.Add("HolidayNightWork");
					stringCollection.Add("Late");
					stringCollection.Add("LeaveEarly");
					stringCollection.Add("Oof");
				}
				stringCollection.Add("ShortComment");
				stringCollection.Add("Author");
				return stringCollection;
			}
		}

		// Token: 0x04019DF6 RID: 105974
		private string m_query;

		// Token: 0x04019DF7 RID: 105975
		private SPList m_tcList;

		// Token: 0x04019DF8 RID: 105976
		private string m_viewName;

		// Token: 0x04019DF9 RID: 105977
		private ITimeCard m_timeCard;

		// Token: 0x04019DFA RID: 105978
		private ITimeCardRange m_range;

		// Token: 0x04019DFB RID: 105979
		private SPView m_view;

		// Token: 0x04019DFC RID: 105980
		private bool m_calcDetails;
	}
}
