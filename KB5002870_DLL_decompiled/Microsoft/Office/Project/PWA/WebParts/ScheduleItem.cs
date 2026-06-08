using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.WebParts;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class ScheduleItem : SPCalendarItem
{
	public enum ItemType
	{
		Task,
		Project
	}

	private ScheduleData _scheduledata;

	public ScheduleItem(string title, DateTime startdate, DateTime enddate, ItemType type, Guid primaryid, Guid secondaryid, ScheduleData scheduledata)
	{
		if (scheduledata == null)
		{
			throw new ArgumentNullException("scheduledata");
		}
		((SPCalendarItem)this).Title = title;
		((SPCalendarItem)this).StartDate = startdate;
		((SPCalendarItem)this).EndDate = enddate;
		((SPCalendarItem)this).IsAllDayEvent = startdate.Date.CompareTo(enddate.Date) != 0;
		_scheduledata = scheduledata;
		PJContext context = _scheduledata.Owner.GetContext();
		if (context != null)
		{
			switch (type)
			{
			case ItemType.Project:
				((SPCalendarItem)this).ItemID = PJUtility.FormatString("0&_projectUID={0}", primaryid.ToString());
				((SPCalendarItem)this).DisplayFormUrl = SPUrlUtility.CombineUrl(context.ServerRelativeUrl, "/ProjectDrillDown.aspx");
				break;
			case ItemType.Task:
				((SPCalendarItem)this).ItemID = PJUtility.FormatString("0&Assn={0}&Proj={1}", primaryid.ToString(), secondaryid.ToString());
				((SPCalendarItem)this).DisplayFormUrl = SPUrlUtility.CombineUrl(context.ServerRelativeUrl, "/TaskDetails.aspx");
				break;
			}
		}
	}

	public int CompareTo(object obj)
	{
		if (obj is ScheduleItem)
		{
			return CompareTo(obj);
		}
		throw new ArgumentException("ScheduleItem::CompareTo(obj) - obj is not a ScheduleItem");
	}
}
