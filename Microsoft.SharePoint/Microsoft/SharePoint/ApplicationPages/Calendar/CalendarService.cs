using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages.Calendar
{
	// Token: 0x02000D77 RID: 3447
	internal static class CalendarService
	{
		// Token: 0x0600948C RID: 38028 RVA: 0x003FB4CE File Offset: 0x003F96CE
		internal static ICalendarAccessorManager GetAccessorManager(SPView view)
		{
			return CalendarAccessorManagerImpl.Create(view);
		}

		// Token: 0x0600948D RID: 38029 RVA: 0x003FB4D8 File Offset: 0x003F96D8
		internal static CalendarQueryResponse CreateStartupResponse(ICalendarAccessor accessor, Dictionary<string, string> parameters, string viewType, string selectedDate)
		{
			CalendarQueryResponse calendarQueryResponse = default(CalendarQueryResponse);
			SPRegionalSettings regionalSettings = SPContext.Current.RegionalSettings;
			DateOptions dateOptions = CalendarService.CreateDateOptions(regionalSettings, (SPCalendarType)regionalSettings.CalendarType, selectedDate);
			calendarQueryResponse.Dates = CalendarService.GenerateDates(viewType, dateOptions);
			calendarQueryResponse.RangeJDay = CalendarService.GenerateRangeJDay(viewType, dateOptions);
			IEnumerable<ISPCalendarItem> enumerable = accessor.Retrieve(selectedDate, viewType, parameters);
			calendarQueryResponse.Items = CalenadrItemSerializer.Serialize(enumerable, dateOptions, regionalSettings.Time24);
			calendarQueryResponse.Options = 41;
			return calendarQueryResponse;
		}

		// Token: 0x0600948E RID: 38030 RVA: 0x003FB54C File Offset: 0x003F974C
		internal static CalendarQueryResponse CreateStartupResponse(string viewType, string selectedDate)
		{
			CalendarQueryResponse calendarQueryResponse = default(CalendarQueryResponse);
			SPRegionalSettings regionalSettings = SPContext.Current.RegionalSettings;
			DateOptions dateOptions = CalendarService.CreateDateOptions(regionalSettings, (SPCalendarType)regionalSettings.CalendarType, selectedDate);
			calendarQueryResponse.Dates = CalendarService.GenerateDates(viewType, dateOptions);
			calendarQueryResponse.RangeJDay = CalendarService.GenerateRangeJDay(viewType, dateOptions);
			calendarQueryResponse.Options = 40;
			return calendarQueryResponse;
		}

		// Token: 0x0600948F RID: 38031 RVA: 0x003FB5A0 File Offset: 0x003F97A0
		internal static CalendarQueryResponse ExecuteQuery(SPList list, SPView view, Guid dataSoruceId, string viewType, string selectedDate, int options, Dictionary<string, string> parameters)
		{
			CalendarQueryResponse calendarQueryResponse = default(CalendarQueryResponse);
			calendarQueryResponse.Options = options;
			SPRegionalSettings regionalSettings = SPContext.Current.RegionalSettings;
			DateOptions dateOptions = CalendarService.CreateDateOptions(regionalSettings, (SPCalendarType)regionalSettings.CalendarType, selectedDate);
			if ((options & 1) != 0)
			{
				calendarQueryResponse.Items = CalendarService.QueryItems(dateOptions, regionalSettings, view, dataSoruceId, viewType, selectedDate, parameters);
			}
			if ((options & 2) != 0)
			{
				calendarQueryResponse.Table = CalendarService.GenerateTable(regionalSettings, dateOptions, viewType, list);
			}
			if ((options & 4) != 0)
			{
				calendarQueryResponse.Navs = CalendarService.GenerateNavs(regionalSettings, dateOptions, viewType, selectedDate);
			}
			if ((options & 8) != 0)
			{
				calendarQueryResponse.Dates = CalendarService.GenerateDates(viewType, dateOptions);
			}
			if ((options & 16) != 0)
			{
				calendarQueryResponse.DatePicker = CalendarService.GenerateDatePicker(viewType, dateOptions, regionalSettings);
			}
			if ((options & 32) != 0)
			{
				calendarQueryResponse.RangeJDay = CalendarService.GenerateRangeJDay(viewType, dateOptions);
			}
			return calendarQueryResponse;
		}

		// Token: 0x06009490 RID: 38032 RVA: 0x003FB660 File Offset: 0x003F9860
		private static int[] GenerateRangeJDay(string viewType, DateOptions dateOpt)
		{
			CalendarRange calendarRange = CalendarRange.CreateRange(viewType, dateOpt);
			return new int[] { calendarRange.StartJulianDay, calendarRange.EndJulianDay };
		}

		// Token: 0x06009491 RID: 38033 RVA: 0x003FB690 File Offset: 0x003F9890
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

		// Token: 0x06009492 RID: 38034 RVA: 0x003FB720 File Offset: 0x003F9920
		private static DateOptions CreateDateOptions(SPRegionalSettings settings, SPCalendarType calendarType, string selectedDate)
		{
			return new DateOptions(settings.LocaleId.ToString(CultureInfo.InvariantCulture), calendarType, SPUtility.BitsToString(settings.WorkDays, 7), settings.FirstDayOfWeek.ToString(CultureInfo.InvariantCulture), settings.AdjustHijriDays.ToString(CultureInfo.InvariantCulture), SPUtility.GetTimeSpanFromTimeZone(settings.TimeZone).ToString(), selectedDate);
		}

		// Token: 0x06009493 RID: 38035 RVA: 0x003FB794 File Offset: 0x003F9994
		private static CalendarItemsData QueryItems(DateOptions dateOpt, SPRegionalSettings settings, SPView view, Guid dataSoruceId, string viewType, string selectedDate, Dictionary<string, string> parameters)
		{
			ICalendarAccessor calendarAccessor;
			if (dataSoruceId == Guid.Empty)
			{
				calendarAccessor = new DefaultCalendarListAccessor(view);
			}
			else
			{
				ICalendarAccessorManager accessorManager = CalendarService.GetAccessorManager(view);
				calendarAccessor = accessorManager.GetAccessorByID(dataSoruceId);
			}
			if (parameters == null)
			{
				parameters = new Dictionary<string, string>();
				parameters["EntityType"] = "0";
			}
			IEnumerable<ISPCalendarItem> enumerable = calendarAccessor.Retrieve(selectedDate, viewType, parameters);
			return CalenadrItemSerializer.Serialize(enumerable, dateOpt, settings.Time24);
		}

		// Token: 0x06009494 RID: 38036 RVA: 0x003FB7FC File Offset: 0x003F99FC
		private static string[] GenerateDates(string viewType, DateOptions dateOpt)
		{
			List<string> list = new List<string>();
			CalendarRange calendarRange = CalendarRange.CreateRange(viewType, dateOpt);
			SimpleDate simpleDate = default(SimpleDate);
			for (int i = calendarRange.StartJulianDay; i <= calendarRange.EndJulianDay + 1; i++)
			{
				SPIntlCal.JulianDayToLocal(dateOpt.CalendarType, i, ref simpleDate, dateOpt.HijriAdjustment);
				list.Add(dateOpt.GetShortDateString(simpleDate));
			}
			return list.ToArray();
		}

		// Token: 0x06009495 RID: 38037 RVA: 0x003FB860 File Offset: 0x003F9A60
		private static string[] GenerateNavs(SPRegionalSettings settings, DateOptions dateOpt, string viewType, string selectedDate)
		{
			DateOptions dateOptions = null;
			SPCalendarType spcalendarType = SPCalendarType.None;
			if (settings.AlternateCalendarType != settings.CalendarType)
			{
				spcalendarType = (SPCalendarType)settings.AlternateCalendarType;
				dateOptions = CalendarService.CreateDateOptions(settings, (SPCalendarType)settings.AlternateCalendarType, selectedDate);
			}
			SPCalendarNavigationProperty spcalendarNavigationProperty = new SPCalendarNavigationProperty(dateOpt, dateOptions, dateOpt.CalendarType, spcalendarType, SPResource.GetString("DirectionDirValue", new object[0]), viewType, selectedDate);
			return new string[] { spcalendarNavigationProperty.PreviousDate, spcalendarNavigationProperty.NextDate, spcalendarNavigationProperty.HeaderDate };
		}

		// Token: 0x06009496 RID: 38038 RVA: 0x003FB8D8 File Offset: 0x003F9AD8
		internal static string GenerateTable(SPRegionalSettings settings, DateOptions dto, string viewType, SPList list)
		{
			AjaxCalendarTableRenderer ajaxCalendarTableRenderer;
			if (viewType != null)
			{
				if (viewType == "weekgroup")
				{
					ajaxCalendarTableRenderer = new WeeklyGroupCalendarRenderer(dto, (SPCalendarType)settings.AlternateCalendarType);
					goto IL_012F;
				}
				if (viewType == "week")
				{
					ajaxCalendarTableRenderer = new WeeklyCalendarRenderer(dto, (SPCalendarType)settings.AlternateCalendarType)
					{
						Time24 = settings.Time24,
						WorkDayStartHour = (int)(settings.WorkDayStartHour / 60),
						WorkDayEndHour = (int)(settings.WorkDayEndHour / 60)
					};
					goto IL_012F;
				}
				if (viewType == "day")
				{
					ajaxCalendarTableRenderer = new DailyCalendarRenderer(dto, (SPCalendarType)settings.AlternateCalendarType)
					{
						Time24 = settings.Time24,
						WorkDayStartHour = (int)(settings.WorkDayStartHour / 60),
						WorkDayEndHour = (int)(settings.WorkDayEndHour / 60)
					};
					goto IL_012F;
				}
				if (viewType == "daygroup")
				{
					ajaxCalendarTableRenderer = new DailyGroupCalendarRenderer(dto, (SPCalendarType)settings.AlternateCalendarType)
					{
						Time24 = settings.Time24,
						WorkDayStartHour = (int)(settings.WorkDayStartHour / 60),
						WorkDayEndHour = (int)(settings.WorkDayEndHour / 60)
					};
					goto IL_012F;
				}
				if (!(viewType == "month"))
				{
				}
			}
			ajaxCalendarTableRenderer = new MonthlyCalendarRenderer(dto, (SPCalendarType)settings.AlternateCalendarType);
			IL_012F:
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

		// Token: 0x06009497 RID: 38039 RVA: 0x003FBA80 File Offset: 0x003F9C80
		internal static void ExecuteUpdate(SPList list, SPView view, string itemID, int deltaDays, int deltaTimeSlots, bool isDelete)
		{
			string text = null;
			bool flag = SPUtility.IsInstanceID(itemID);
			bool flag2 = SPUtility.IsExceptionID(itemID);
			if (flag)
			{
				text = SPUtility.GetID(itemID, SPUtility.SPItemIdType.RecurrenceInstanceId);
			}
			if (flag2)
			{
				text = itemID;
			}
			int num = Convert.ToInt32(SPUtility.GetID(itemID), CultureInfo.InvariantCulture);
			SPListItem splistItem;
			if (flag || flag2)
			{
				splistItem = CalendarInstanceQuery.Retrieve(list, text);
			}
			else
			{
				splistItem = list.GetItemById(num);
			}
			try
			{
				SPSecurity.CatchAccessDeniedException = false;
				if (isDelete)
				{
					CalendarService.DeleteItem(splistItem);
				}
				else
				{
					CalendarService.UpdateItem(view, splistItem, itemID, deltaDays, deltaTimeSlots);
					CalendarService.CheckOverbook(list, splistItem, itemID);
					splistItem.Update();
				}
			}
			catch (UnauthorizedAccessException ex)
			{
				throw new SPException(SPResource.GetString("AccessDenied", new object[0]), ex);
			}
		}

		// Token: 0x06009498 RID: 38040 RVA: 0x003FBB30 File Offset: 0x003F9D30
		private static void CheckOverbook(SPList list, SPListItem item, string itemID)
		{
			if (!item.FieldNames.Contains("Facilities"))
			{
				return;
			}
			object value = item.GetValue("Facilities", false);
			if (value != null && !string.IsNullOrEmpty(value.ToString()) && OverbookChecker.IsOverbook(list, itemID, item, false))
			{
				throw new SPException(SPResource.GetString("OverbookResourceSchedule", new object[0]));
			}
		}

		// Token: 0x06009499 RID: 38041 RVA: 0x003FBB8E File Offset: 0x003F9D8E
		private static void PrepareUpdateAllday(SPListItem item)
		{
			item["fAllDayEvent"] = 1;
			item["TimeZone"] = 0;
		}

		// Token: 0x0600949A RID: 38042 RVA: 0x003FBBB4 File Offset: 0x003F9DB4
		private static void PrepareUpdateException(SPListItem item)
		{
			item.SetExtraInfo("NewForms", "1", "NewForms#");
			item.SetExtraInfo("Modify:fRecurrence", "TRUE", "RecurrencePattern#");
			item.SetExtraInfo("Type:fRecurrence", 4.ToString(CultureInfo.InvariantCulture), "RecurrencePattern#");
		}

		// Token: 0x0600949B RID: 38043 RVA: 0x003FBC0C File Offset: 0x003F9E0C
		private static void UpdateItem(SPView view, SPListItem item, string instanceId, int deltaDays, int deltaTimeSlots)
		{
			if (SafeFieldAccessor.GetBoolFieldValue(item, "fAllDayEvent"))
			{
				CalendarService.PrepareUpdateAllday(item);
			}
			CalendarService.PrepareUpdateWorkspace(item);
			if (SPUtility.IsInstanceID(instanceId))
			{
				item.SetExtraInfo("NewModify:fRecurrence", "TRUE", "RecurrencePattern#");
				CalendarService.PrepareUpdateInstance(item);
			}
			else if (SPUtility.IsExceptionID(instanceId))
			{
				CalendarService.PrepareUpdateException(item);
			}
			string[] array = CalendarSourceView.RetrieveDateFieldNames(view.Query);
			SPField fieldByInternalName = item.Fields.GetFieldByInternalName(array[0]);
			SPField fieldByInternalName2 = item.Fields.GetFieldByInternalName(array[1]);
			if (fieldByInternalName.Type != SPFieldType.DateTime || fieldByInternalName2.Type != SPFieldType.DateTime)
			{
				return;
			}
			DateTime dateTime = (DateTime)item[array[0]];
			DateTime dateTime2 = (DateTime)item[array[1]];
			if (deltaDays != 0)
			{
				dateTime = dateTime.AddDays((double)deltaDays);
				dateTime2 = dateTime2.AddDays((double)deltaDays);
			}
			if (deltaTimeSlots != 0)
			{
				int num = deltaTimeSlots * 30;
				dateTime = dateTime.AddMinutes((double)num);
				dateTime2 = dateTime2.AddMinutes((double)num);
			}
			item[array[0]] = dateTime;
			item[array[1]] = dateTime2;
		}

		// Token: 0x0600949C RID: 38044 RVA: 0x003FBD1C File Offset: 0x003F9F1C
		private static void PrepareUpdateWorkspace(SPListItem item)
		{
			if (!item.FieldNames.Contains("Workspace") || !item.FieldNames.Contains("WorkspaceLink"))
			{
				return;
			}
			if (SafeFieldAccessor.GetBoolFieldValue(item, "WorkspaceLink"))
			{
				string stringFieldValue = SafeFieldAccessor.GetStringFieldValue(item, "Workspace");
				if (!string.IsNullOrEmpty(stringFieldValue))
				{
					item.SetExtraInfo("Workspace", stringFieldValue, "CPLink#");
				}
			}
		}

		// Token: 0x0600949D RID: 38045 RVA: 0x003FBD80 File Offset: 0x003F9F80
		private static void DeleteItem(SPListItem item)
		{
			if (SafeFieldAccessor.GetBoolFieldValue(item, "fAllDayEvent"))
			{
				CalendarService.PrepareUpdateAllday(item);
			}
			CalendarService.PrepareUpdateWorkspace(item);
			if (item.IsExceptionId)
			{
				item["EventType"] = 3;
				item["Title"] = SPResource.GetString("TitlePrefixForDeletedException", new object[0]) + item["Title"];
				item.Update();
				return;
			}
			if (item.IsInstanceId)
			{
				item.SetExtraInfo("DeletedException:fRecurrence", "TRUE", "RecurrencePattern#");
				string text = SPResource.GetString("TitlePrefixForDeletedException", new object[0]);
				text += (string)item["Title"];
				item["Title"] = text;
				CalendarService.PrepareUpdateInstance(item);
				item.Update();
				return;
			}
			if (item.ParentList.ParentWeb.Site.WebApplication.RecycleBinEnabled && !item.ListItems.HasExternalDataSource)
			{
				item.Recycle();
				return;
			}
			item.Delete();
		}

		// Token: 0x0600949E RID: 38046 RVA: 0x003FBE88 File Offset: 0x003FA088
		private static void PrepareUpdateInstance(SPListItem item)
		{
			item.SetExtraInfo("NewForms", "1", "NewForms#");
			item.SetExtraInfo("Type:fRecurrence", 5.ToString(CultureInfo.InvariantCulture), "RecurrencePattern#");
			HashSet<string> hashSet = new HashSet<string> { "ContentTypeId", "RecurrenceData", "UID", "TimeZone", "owshiddenversion" };
			foreach (string text in item.FieldNames)
			{
				SPField fieldByInternalName = item.Fields.GetFieldByInternalName(text, false);
				if (fieldByInternalName != null && !fieldByInternalName.Hidden && fieldByInternalName.Type != SPFieldType.Attachments && !fieldByInternalName.ReadOnlyField && !hashSet.Contains(text))
				{
					hashSet.Add(text);
				}
			}
			foreach (string text2 in hashSet)
			{
				object value = item.GetValue(text2, false);
				if (value != null)
				{
					item[text2] = value;
				}
			}
			int id = item.ID;
			DateTime dateTime = SPUtility.CreateDateTimeFromISO8601DateTimeString(item.RecurrenceID.Substring(item.RecurrenceID.LastIndexOf('.') + 1));
			item["RecurrenceID"] = SPContext.Current.RegionalSettings.TimeZone.UTCToLocalTime(dateTime);
		}

		// Token: 0x0600949F RID: 38047 RVA: 0x003FC014 File Offset: 0x003FA214
		internal static CalendarResolveResponse ExecuteResolve(int groupId)
		{
			CalendarResolveResponse calendarResolveResponse = default(CalendarResolveResponse);
			SPWeb web = SPContext.Current.Web;
			SPGroup byID = web.SiteGroups.GetByID(groupId);
			if (!byID.CanCurrentUserViewMembership)
			{
				throw new SPException(SPResource.GetString("GroupMemberAccessDenied", new object[0]));
			}
			int count = byID.Users.Count;
			calendarResolveResponse.Entities = new UserEntity[count];
			for (int i = 0; i < count; i++)
			{
				UserEntity userEntity = default(UserEntity);
				userEntity.DisplayName = byID.Users[i].Name;
				userEntity.AccountName = byID.Users[i].LoginName;
				userEntity.Email = byID.Users[i].Email;
				userEntity.Id = byID.Users[i].ID.ToString(CultureInfo.InvariantCulture);
				calendarResolveResponse.Entities[i] = userEntity;
			}
			return calendarResolveResponse;
		}

		// Token: 0x04005296 RID: 21142
		private const string FLD_WORKSPACE = "Workspace";

		// Token: 0x04005297 RID: 21143
		private const string FLD_WORKSPACELINK = "WorkspaceLink";

		// Token: 0x04005298 RID: 21144
		private const string CSS_SELECTED_DAY = "ms-picker-dayselected";
	}
}
