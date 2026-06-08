using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages.Calendar;

internal static class CalendarService
{
	private const string FLD_WORKSPACE = "Workspace";

	private const string FLD_WORKSPACELINK = "WorkspaceLink";

	private const string CSS_SELECTED_DAY = "ms-picker-dayselected";

	internal static ICalendarAccessorManager GetAccessorManager(SPView view)
	{
		return CalendarAccessorManagerImpl.Create(view);
	}

	internal static CalendarQueryResponse CreateStartupResponse(ICalendarAccessor accessor, Dictionary<string, string> parameters, string viewType, string selectedDate)
	{
		CalendarQueryResponse result = default(CalendarQueryResponse);
		SPRegionalSettings regionalSettings = SPContext.Current.RegionalSettings;
		DateOptions dateOpt = CreateDateOptions(regionalSettings, (SPCalendarType)regionalSettings.CalendarType, selectedDate);
		result.Dates = GenerateDates(viewType, dateOpt);
		result.RangeJDay = GenerateRangeJDay(viewType, dateOpt);
		IEnumerable<ISPCalendarItem> items = accessor.Retrieve(selectedDate, viewType, parameters);
		result.Items = CalenadrItemSerializer.Serialize(items, dateOpt, regionalSettings.Time24);
		result.Options = 41;
		return result;
	}

	internal static CalendarQueryResponse CreateStartupResponse(string viewType, string selectedDate)
	{
		CalendarQueryResponse result = default(CalendarQueryResponse);
		SPRegionalSettings regionalSettings = SPContext.Current.RegionalSettings;
		DateOptions dateOpt = CreateDateOptions(regionalSettings, (SPCalendarType)regionalSettings.CalendarType, selectedDate);
		result.Dates = GenerateDates(viewType, dateOpt);
		result.RangeJDay = GenerateRangeJDay(viewType, dateOpt);
		result.Options = 40;
		return result;
	}

	internal static CalendarQueryResponse ExecuteQuery(SPList list, SPView view, Guid dataSoruceId, string viewType, string selectedDate, int options, Dictionary<string, string> parameters)
	{
		CalendarQueryResponse result = new CalendarQueryResponse
		{
			Options = options
		};
		SPRegionalSettings regionalSettings = SPContext.Current.RegionalSettings;
		DateOptions dateOptions = CreateDateOptions(regionalSettings, (SPCalendarType)regionalSettings.CalendarType, selectedDate);
		if ((options & 1) != 0)
		{
			result.Items = QueryItems(dateOptions, regionalSettings, view, dataSoruceId, viewType, selectedDate, parameters);
		}
		if ((options & 2) != 0)
		{
			result.Table = GenerateTable(regionalSettings, dateOptions, viewType, list);
		}
		if ((options & 4) != 0)
		{
			result.Navs = GenerateNavs(regionalSettings, dateOptions, viewType, selectedDate);
		}
		if ((options & 8) != 0)
		{
			result.Dates = GenerateDates(viewType, dateOptions);
		}
		if ((options & 0x10) != 0)
		{
			result.DatePicker = GenerateDatePicker(viewType, dateOptions, regionalSettings);
		}
		if ((options & 0x20) != 0)
		{
			result.RangeJDay = GenerateRangeJDay(viewType, dateOptions);
		}
		return result;
	}

	private static int[] GenerateRangeJDay(string viewType, DateOptions dateOpt)
	{
		CalendarRange calendarRange = CalendarRange.CreateRange(viewType, dateOpt);
		return new int[2] { calendarRange.StartJulianDay, calendarRange.EndJulianDay };
	}

	private static string GenerateDatePicker(string viewType, DateOptions dateOpt, SPRegionalSettings settings)
	{
		DatePicker datePicker = ((viewType == "month") ? new MonthPicker() : new DatePicker());
		datePicker.StartMonthOffset = 0;
		datePicker.EndMonthOffset = 0;
		datePicker.LangId = Thread.CurrentThread.CurrentUICulture.LCID;
		datePicker.DateTimeOptions = dateOpt;
		datePicker.FirstWeekOfYear = settings.FirstWeekOfYear;
		datePicker.ShowWeekNumber = settings.ShowWeeks;
		datePicker.SuppressPostbackScript = true;
		datePicker.SelectedDayStyle = "ms-picker-dayselected";
		StringBuilder stringBuilder = new StringBuilder();
		datePicker.RenderAsHtml(stringBuilder);
		return stringBuilder.ToString();
	}

	private static DateOptions CreateDateOptions(SPRegionalSettings settings, SPCalendarType calendarType, string selectedDate)
	{
		return new DateOptions(settings.LocaleId.ToString(CultureInfo.InvariantCulture), calendarType, SPUtility.BitsToString(settings.WorkDays, 7), settings.FirstDayOfWeek.ToString(CultureInfo.InvariantCulture), settings.AdjustHijriDays.ToString(CultureInfo.InvariantCulture), SPUtility.GetTimeSpanFromTimeZone(settings.TimeZone).ToString(), selectedDate);
	}

	private static CalendarItemsData QueryItems(DateOptions dateOpt, SPRegionalSettings settings, SPView view, Guid dataSoruceId, string viewType, string selectedDate, Dictionary<string, string> parameters)
	{
		ICalendarAccessor calendarAccessor;
		if (dataSoruceId == Guid.Empty)
		{
			calendarAccessor = new DefaultCalendarListAccessor(view);
		}
		else
		{
			ICalendarAccessorManager accessorManager = GetAccessorManager(view);
			calendarAccessor = accessorManager.GetAccessorByID(dataSoruceId);
		}
		if (parameters == null)
		{
			parameters = new Dictionary<string, string>();
			parameters["EntityType"] = "0";
		}
		IEnumerable<ISPCalendarItem> items = calendarAccessor.Retrieve(selectedDate, viewType, parameters);
		return CalenadrItemSerializer.Serialize(items, dateOpt, settings.Time24);
	}

	private static string[] GenerateDates(string viewType, DateOptions dateOpt)
	{
		List<string> list = new List<string>();
		CalendarRange calendarRange = CalendarRange.CreateRange(viewType, dateOpt);
		SimpleDate di = default(SimpleDate);
		for (int i = calendarRange.StartJulianDay; i <= calendarRange.EndJulianDay + 1; i++)
		{
			SPIntlCal.JulianDayToLocal(dateOpt.CalendarType, i, ref di, dateOpt.HijriAdjustment);
			list.Add(dateOpt.GetShortDateString(di));
		}
		return list.ToArray();
	}

	private static string[] GenerateNavs(SPRegionalSettings settings, DateOptions dateOpt, string viewType, string selectedDate)
	{
		DateOptions alternateDateOptions = null;
		SPCalendarType alternateCalendarType = SPCalendarType.None;
		if (settings.AlternateCalendarType != settings.CalendarType)
		{
			alternateCalendarType = (SPCalendarType)settings.AlternateCalendarType;
			alternateDateOptions = CreateDateOptions(settings, (SPCalendarType)settings.AlternateCalendarType, selectedDate);
		}
		SPCalendarNavigationProperty sPCalendarNavigationProperty = new SPCalendarNavigationProperty(dateOpt, alternateDateOptions, dateOpt.CalendarType, alternateCalendarType, SPResource.GetString("DirectionDirValue"), viewType, selectedDate);
		return new string[3] { sPCalendarNavigationProperty.PreviousDate, sPCalendarNavigationProperty.NextDate, sPCalendarNavigationProperty.HeaderDate };
	}

	internal static string GenerateTable(SPRegionalSettings settings, DateOptions dto, string viewType, SPList list)
	{
		AjaxCalendarTableRenderer ajaxCalendarTableRenderer = null;
		switch (viewType)
		{
		case "weekgroup":
			ajaxCalendarTableRenderer = new WeeklyGroupCalendarRenderer(dto, (SPCalendarType)settings.AlternateCalendarType);
			break;
		case "week":
		{
			WeeklyCalendarRenderer weeklyCalendarRenderer = new WeeklyCalendarRenderer(dto, (SPCalendarType)settings.AlternateCalendarType);
			weeklyCalendarRenderer.Time24 = settings.Time24;
			weeklyCalendarRenderer.WorkDayStartHour = settings.WorkDayStartHour / 60;
			weeklyCalendarRenderer.WorkDayEndHour = settings.WorkDayEndHour / 60;
			ajaxCalendarTableRenderer = weeklyCalendarRenderer;
			break;
		}
		case "day":
		{
			DailyCalendarRenderer dailyCalendarRenderer = new DailyCalendarRenderer(dto, (SPCalendarType)settings.AlternateCalendarType);
			dailyCalendarRenderer.Time24 = settings.Time24;
			dailyCalendarRenderer.WorkDayStartHour = settings.WorkDayStartHour / 60;
			dailyCalendarRenderer.WorkDayEndHour = settings.WorkDayEndHour / 60;
			ajaxCalendarTableRenderer = dailyCalendarRenderer;
			break;
		}
		case "daygroup":
		{
			DailyGroupCalendarRenderer dailyGroupCalendarRenderer = new DailyGroupCalendarRenderer(dto, (SPCalendarType)settings.AlternateCalendarType);
			dailyGroupCalendarRenderer.Time24 = settings.Time24;
			dailyGroupCalendarRenderer.WorkDayStartHour = settings.WorkDayStartHour / 60;
			dailyGroupCalendarRenderer.WorkDayEndHour = settings.WorkDayEndHour / 60;
			ajaxCalendarTableRenderer = dailyGroupCalendarRenderer;
			break;
		}
		default:
			ajaxCalendarTableRenderer = new MonthlyCalendarRenderer(dto, (SPCalendarType)settings.AlternateCalendarType);
			break;
		}
		if (SPContext.Current.Web.UIVersion < 4)
		{
			ajaxCalendarTableRenderer.V3UI = true;
		}
		if (list != null)
		{
			ajaxCalendarTableRenderer.EnablePeople = list.EnablePeopleSelector && list.DoesUserHavePermissionsForUI(SPBasePermissions.BrowseUserInfo);
			ajaxCalendarTableRenderer.EnableResource = list.EnableResourceSelector;
			ajaxCalendarTableRenderer.CanUserCreateItem = list.DoesUserHavePermissionsForUI(SPBasePermissions.AddListItems);
		}
		StringBuilder stringBuilder = new StringBuilder();
		ajaxCalendarTableRenderer.Render(stringBuilder);
		return stringBuilder.ToString();
	}

	internal static void ExecuteUpdate(SPList list, SPView view, string itemID, int deltaDays, int deltaTimeSlots, bool isDelete)
	{
		string recurId = null;
		bool flag = SPUtility.IsInstanceID(itemID);
		bool flag2 = SPUtility.IsExceptionID(itemID);
		if (flag)
		{
			recurId = SPUtility.GetID(itemID, SPUtility.SPItemIdType.RecurrenceInstanceId);
		}
		if (flag2)
		{
			recurId = itemID;
		}
		int id = Convert.ToInt32(SPUtility.GetID(itemID), CultureInfo.InvariantCulture);
		SPListItem sPListItem = ((!flag && !flag2) ? list.GetItemById(id) : CalendarInstanceQuery.Retrieve(list, recurId));
		try
		{
			SPSecurity.CatchAccessDeniedException = false;
			if (isDelete)
			{
				DeleteItem(sPListItem);
				return;
			}
			UpdateItem(view, sPListItem, itemID, deltaDays, deltaTimeSlots);
			CheckOverbook(list, sPListItem, itemID);
			sPListItem.Update();
		}
		catch (UnauthorizedAccessException innerEx)
		{
			throw new SPException(SPResource.GetString("AccessDenied"), innerEx);
		}
	}

	private static void CheckOverbook(SPList list, SPListItem item, string itemID)
	{
		if (item.FieldNames.Contains("Facilities"))
		{
			object value = item.GetValue("Facilities", bThrowException: false);
			if (value != null && !string.IsNullOrEmpty(value.ToString()) && OverbookChecker.IsOverbook(list, itemID, item, isTargetRecurrence: false))
			{
				throw new SPException(SPResource.GetString("OverbookResourceSchedule"));
			}
		}
	}

	private static void PrepareUpdateAllday(SPListItem item)
	{
		item["fAllDayEvent"] = 1;
		item["TimeZone"] = 0;
	}

	private static void PrepareUpdateException(SPListItem item)
	{
		item.SetExtraInfo("NewForms", "1", "NewForms#");
		item.SetExtraInfo("Modify:fRecurrence", "TRUE", "RecurrencePattern#");
		item.SetExtraInfo("Type:fRecurrence", 4.ToString(CultureInfo.InvariantCulture), "RecurrencePattern#");
	}

	private static void UpdateItem(SPView view, SPListItem item, string instanceId, int deltaDays, int deltaTimeSlots)
	{
		if (SafeFieldAccessor.GetBoolFieldValue(item, "fAllDayEvent"))
		{
			PrepareUpdateAllday(item);
		}
		PrepareUpdateWorkspace(item);
		if (SPUtility.IsInstanceID(instanceId))
		{
			item.SetExtraInfo("NewModify:fRecurrence", "TRUE", "RecurrencePattern#");
			PrepareUpdateInstance(item);
		}
		else if (SPUtility.IsExceptionID(instanceId))
		{
			PrepareUpdateException(item);
		}
		string[] array = CalendarSourceView.RetrieveDateFieldNames(view.Query);
		SPField fieldByInternalName = item.Fields.GetFieldByInternalName(array[0]);
		SPField fieldByInternalName2 = item.Fields.GetFieldByInternalName(array[1]);
		if (fieldByInternalName.Type == SPFieldType.DateTime && fieldByInternalName2.Type == SPFieldType.DateTime)
		{
			DateTime dateTime = (DateTime)item[array[0]];
			DateTime dateTime2 = (DateTime)item[array[1]];
			if (deltaDays != 0)
			{
				dateTime = dateTime.AddDays(deltaDays);
				dateTime2 = dateTime2.AddDays(deltaDays);
			}
			if (deltaTimeSlots != 0)
			{
				int num = deltaTimeSlots * 30;
				dateTime = dateTime.AddMinutes(num);
				dateTime2 = dateTime2.AddMinutes(num);
			}
			item[array[0]] = dateTime;
			item[array[1]] = dateTime2;
		}
	}

	private static void PrepareUpdateWorkspace(SPListItem item)
	{
		if (item.FieldNames.Contains("Workspace") && item.FieldNames.Contains("WorkspaceLink") && SafeFieldAccessor.GetBoolFieldValue(item, "WorkspaceLink"))
		{
			string stringFieldValue = SafeFieldAccessor.GetStringFieldValue(item, "Workspace");
			if (!string.IsNullOrEmpty(stringFieldValue))
			{
				item.SetExtraInfo("Workspace", stringFieldValue, "CPLink#");
			}
		}
	}

	private static void DeleteItem(SPListItem item)
	{
		if (SafeFieldAccessor.GetBoolFieldValue(item, "fAllDayEvent"))
		{
			PrepareUpdateAllday(item);
		}
		PrepareUpdateWorkspace(item);
		if (item.IsExceptionId)
		{
			item["EventType"] = 3;
			item["Title"] = SPResource.GetString("TitlePrefixForDeletedException") + item["Title"];
			item.Update();
		}
		else if (item.IsInstanceId)
		{
			item.SetExtraInfo("DeletedException:fRecurrence", "TRUE", "RecurrencePattern#");
			string text = SPResource.GetString("TitlePrefixForDeletedException");
			text += (string)item["Title"];
			item["Title"] = text;
			PrepareUpdateInstance(item);
			item.Update();
		}
		else if (item.ParentList.ParentWeb.Site.WebApplication.RecycleBinEnabled && !item.ListItems.HasExternalDataSource)
		{
			item.Recycle();
		}
		else
		{
			item.Delete();
		}
	}

	private static void PrepareUpdateInstance(SPListItem item)
	{
		item.SetExtraInfo("NewForms", "1", "NewForms#");
		item.SetExtraInfo("Type:fRecurrence", 5.ToString(CultureInfo.InvariantCulture), "RecurrencePattern#");
		HashSet<string> hashSet = new HashSet<string>();
		hashSet.Add("ContentTypeId");
		hashSet.Add("RecurrenceData");
		hashSet.Add("UID");
		hashSet.Add("TimeZone");
		hashSet.Add("owshiddenversion");
		HashSet<string> hashSet2 = hashSet;
		string[] fieldNames = item.FieldNames;
		foreach (string text in fieldNames)
		{
			SPField fieldByInternalName = item.Fields.GetFieldByInternalName(text, bThrowException: false);
			if (fieldByInternalName != null && !fieldByInternalName.Hidden && fieldByInternalName.Type != SPFieldType.Attachments && !fieldByInternalName.ReadOnlyField && !hashSet2.Contains(text))
			{
				hashSet2.Add(text);
			}
		}
		foreach (string item2 in hashSet2)
		{
			object value = item.GetValue(item2, bThrowException: false);
			if (value != null)
			{
				item[item2] = value;
			}
		}
		_ = item.ID;
		DateTime date = SPUtility.CreateDateTimeFromISO8601DateTimeString(item.RecurrenceID.Substring(item.RecurrenceID.LastIndexOf('.') + 1));
		item["RecurrenceID"] = SPContext.Current.RegionalSettings.TimeZone.UTCToLocalTime(date);
	}

	internal static CalendarResolveResponse ExecuteResolve(int groupId)
	{
		CalendarResolveResponse result = default(CalendarResolveResponse);
		SPWeb web = SPContext.Current.Web;
		SPGroup byID = web.SiteGroups.GetByID(groupId);
		if (!byID.CanCurrentUserViewMembership)
		{
			throw new SPException(SPResource.GetString("GroupMemberAccessDenied"));
		}
		int count = byID.Users.Count;
		result.Entities = new UserEntity[count];
		for (int i = 0; i < count; i++)
		{
			UserEntity userEntity = new UserEntity
			{
				DisplayName = byID.Users[i].Name,
				AccountName = byID.Users[i].LoginName,
				Email = byID.Users[i].Email,
				Id = byID.Users[i].ID.ToString(CultureInfo.InvariantCulture)
			};
			result.Entities[i] = userEntity;
		}
		return result;
	}
}
