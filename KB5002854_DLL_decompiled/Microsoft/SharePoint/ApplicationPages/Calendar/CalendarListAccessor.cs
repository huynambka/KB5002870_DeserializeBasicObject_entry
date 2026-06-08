using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages.Calendar;

internal abstract class CalendarListAccessor : CalendarAccessorBase
{
	protected SPList TargetList { get; set; }

	protected SPView TargetView { get; set; }

	protected SPRegionalSettings Settings { get; set; }

	protected string FormUrl { get; set; }

	public CalendarListAccessor(Guid id)
		: base(id)
	{
	}

	public static Dictionary<string, string> GetEntityParameter(SPList list, string userIdOverride)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		if (list == null)
		{
			dictionary["EntityType"] = "0";
		}
		else
		{
			SPWeb parentWeb = list.ParentWeb;
			dictionary["EntityType"] = (list.EnablePeopleSelector ? "1" : "0");
			SPUser sPUser = parentWeb.CurrentUser;
			if (sPUser == null && string.IsNullOrEmpty(userIdOverride))
			{
				return dictionary;
			}
			if (int.TryParse(userIdOverride, out var result))
			{
				sPUser = parentWeb.AllUsers.GetByIDNoThrow(result);
			}
			if (sPUser != null)
			{
				dictionary["AccountName"] = sPUser.LoginName;
			}
		}
		return dictionary;
	}

	public override string GetFormUrl()
	{
		return FormUrl;
	}

	protected IEnumerable<SPCalendarItem> RetrieveFromObjectModel(string viewType, string selectedDate, Dictionary<string, string> parameters)
	{
		CalendarItemRetriever calendarItemRetriever = CreateItemRetriever(parameters);
		if (calendarItemRetriever == null)
		{
			return new List<SPCalendarItem>();
		}
		IEnumerable<SPItem> items = calendarItemRetriever.RetrieveItems(TargetList, TargetView, viewType, selectedDate, Settings.TimeZone, SPContext.Current.RegionalSettings.TimeZone);
		return calendarItemRetriever.ConvertItemType(items);
	}

	private CalendarItemRetriever CreateItemRetriever(Dictionary<string, string> parameters)
	{
		CalendarItemRetriever calendarItemRetriever = new CalendarItemRetriever();
		switch (parameters["EntityType"])
		{
		case "1":
		{
			if (!parameters.ContainsKey("AccountName"))
			{
				return null;
			}
			SPWeb parentWeb = TargetList.ParentWeb;
			SPUser byLoginNoThrow = parentWeb.SiteUsers.GetByLoginNoThrow(parameters["AccountName"]);
			if (byLoginNoThrow == null)
			{
				return null;
			}
			SPGroupCollection groups = byLoginNoThrow.Groups;
			groups.Undirty();
			List<int> list = new List<int>();
			list.Add(byLoginNoThrow.ID);
			foreach (SPGroup item in groups)
			{
				list.Add(item.ID);
			}
			calendarItemRetriever.SetFilterUsers(list);
			break;
		}
		case "2":
			calendarItemRetriever.SetFilterResources(new int[1] { Convert.ToInt32(parameters["Id"], CultureInfo.InvariantCulture) });
			break;
		default:
			throw SPUtility.GetStandardArgumentException("EventType");
		case "0":
			break;
		}
		return calendarItemRetriever;
	}
}
