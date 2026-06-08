using System;
using System.Collections.Specialized;
using System.Web;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Applications.GroupBoard;

internal sealed class TimeCardDataSheetCreator
{
	private string m_query;

	private SPList m_tcList;

	private string m_viewName;

	private ITimeCard m_timeCard;

	private ITimeCardRange m_range;

	private SPView m_view;

	private bool m_calcDetails;

	public SPView View => m_view;

	private StringCollection Fields
	{
		get
		{
			StringCollection stringCollection = new StringCollection();
			stringCollection.Add("Date");
			stringCollection.Add("DayOfWeek");
			stringCollection.Add("Start");
			stringCollection.Add("End");
			if (m_calcDetails)
			{
				stringCollection.Add("Out");
				stringCollection.Add("In");
			}
			stringCollection.Add("Break");
			stringCollection.Add("Vacation");
			stringCollection.Add("NumberOfVacation");
			stringCollection.Add("ScheduledWork");
			if (m_calcDetails)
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

	public TimeCardDataSheetCreator(SPList tcList, string query, string viewName, ITimeCard timeCard, ITimeCardRange range, bool calcDetails)
	{
		m_query = query;
		m_tcList = tcList;
		m_viewName = viewName;
		m_timeCard = timeCard;
		m_range = range;
		m_calcDetails = calcDetails;
	}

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

	public void FillItem()
	{
		DateTime dateTime = m_range.StartDate;
		while (dateTime <= m_range.EndDate)
		{
			if (!m_timeCard.ItemCreated(dateTime))
			{
				SPItem sPItem = m_timeCard.CreateItem(dateTime);
				sPItem.Update();
			}
			dateTime = dateTime.AddDays(1.0);
		}
	}

	public void Create()
	{
		if (m_view == null)
		{
			SPView sPView = m_tcList.Views.Add(m_viewName, Fields, m_query, null, null, 31u, bPaged: false, bMakeViewDefault: false, SPViewCollection.SPViewType.Grid, bPersonalView: true, 0);
			m_view = m_tcList.GetView(sPView.ID);
		}
	}
}
