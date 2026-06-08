using System;
using System.Collections;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.WebParts;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class ScheduleDataView : DataSourceView
{
	private ScheduleData _owner;

	public ScheduleDataView(ScheduleData owner, string viewName)
		: base(owner, viewName)
	{
		_owner = owner;
	}

	private IEnumerable GetScheduleFromDB()
	{
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Expected O, but got Unknown
		DateTime selectedDate = _owner.Owner.SelectedDate;
		DateTime start;
		DateTime finish;
		switch (base.Name)
		{
		case "day":
			start = selectedDate;
			finish = selectedDate.AddDays(1.0);
			break;
		case "week":
			start = selectedDate.AddDays(-1 * (int)selectedDate.DayOfWeek);
			finish = selectedDate.AddDays(7.0);
			break;
		default:
			start = selectedDate.AddDays(-1 * selectedDate.Day);
			finish = start.AddDays(DateTime.DaysInMonth(selectedDate.Year, selectedDate.Month) + 1).AddTicks(-1L);
			break;
		}
		PJContext context = _owner.Owner.GetContext();
		if (context == null)
		{
			return null;
		}
		ScheduleDataSet scheduleDataSet = context.PSI.StatusingWebService.ReadMySchedule(start, finish);
		SPCalendarItemCollection val = new SPCalendarItemCollection();
		foreach (ScheduleDataSet.ScheduleRow row in scheduleDataSet.Schedule.Rows)
		{
			ScheduleItem.ItemType category = (ScheduleItem.ItemType)row.Category;
			if (false || (category == ScheduleItem.ItemType.Task && _owner.Owner.ShowAssignments) || (category == ScheduleItem.ItemType.Project && _owner.Owner.ShowProjects))
			{
				((ArrayList)(object)val).Add((object)new ScheduleItem(row.IsTitleNull() ? string.Empty : row.Title, row.Start, row.Finish, category, row.PrimaryID, row.SecondaryID, _owner));
			}
		}
		return (IEnumerable)val;
	}

	protected override IEnumerable ExecuteSelect(DataSourceSelectArguments arguments)
	{
		return GetScheduleFromDB();
	}
}
