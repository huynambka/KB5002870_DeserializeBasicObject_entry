using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
using System.Xml;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.ExchangeSync;

internal sealed class ExchangeCalendarSyncUtil
{
	private const int MAX_DAYS_EXCHANGE14_SP1 = 62;

	private const int MAX_DAYS_EXCHANGE14 = 42;

	private const int MAX_NB_USERS = 100;

	private const int MIN_NB_HOURS = 4;

	public static Guid ExchangeCalOOfSyncCorrelationUID = new Guid("F96EDD80-7C62-4B51-9C80-C2336E3FE59C");

	private IPlatformContext _context;

	public ExchangeCalendarSyncUtil(IPlatformContext context)
	{
		_context = context;
	}

	private string GetEwsUrl(ExchangeProfileDataSet.ProfileRow profileRow)
	{
		string text = string.Empty;
		if (profileRow.IsRES_EXCHANGE_EWS_URLNull())
		{
			_context.Error.SendTraceTag(81952u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.Verbose, "ExchangeOOFSync() - We don't have a EWS url for resource {0}, trying to get one", profileRow.RES_UID);
			_context.Error.SendTraceTag(81953u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.Medium, "Calling Autodiscover as '{0}' using email for Resource: {1}", ExchangeSyncUtil.GetLoggableUserNameFromThread(), profileRow.RES_UID);
			try
			{
				text = ExchangeSyncUtil.GetExchangeUrl(profileRow.WRES_EMAIL);
			}
			catch (Exception ex)
			{
				_context.Error.SendTraceTag(81954u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.Medium, "Unable to determine Exchange information for user via autodiscovery.Autodiscover failled for user:{0} with error: {1}", profileRow.RES_UID, ex.Message);
			}
			if (!string.IsNullOrEmpty(text))
			{
				_context.Error.SendTraceTag(81955u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.Medium, "Successfully contacted autodiscovery service to determine account information for user: {0}", profileRow.RES_UID);
				_context.Dal.Operational.Statusing.UpdateUserExchangeServer(profileRow.RES_UID, text);
			}
			else
			{
				_context.Error.SendTraceTag(81984u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.Medium, "Unable to determine Exchange information for user:{0} via autodiscovery.", profileRow.RES_UID);
			}
		}
		else
		{
			text = profileRow.RES_EXCHANGE_EWS_URL;
		}
		return text;
	}

	private void GetUsersMappingEWSUrl(ExchangeProfileDataSet resourceProfile, out Dictionary<string, List<Dictionary<string, Guid>>> ewsURLUsers)
	{
		ewsURLUsers = new Dictionary<string, List<Dictionary<string, Guid>>>();
		foreach (ExchangeProfileDataSet.ProfileRow row in resourceProfile.Profile.Rows)
		{
			if (row.IsRES_CAL_OOF_EXCHANGE_SYNCNull() || !row.RES_CAL_OOF_EXCHANGE_SYNC || row.IsWRES_EMAILNull() || string.IsNullOrEmpty(row.WRES_EMAIL))
			{
				_context.Error.SendTraceTag(137118u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.Medium, "ExchangeOofSync - Exchange Calendar Out of Office Sync is disabled or invalid email address for user:{0}", row.RES_UID);
				row["SyncStatus"] = false;
				continue;
			}
			string ewsUrl = GetEwsUrl(row);
			if (string.IsNullOrEmpty(ewsUrl))
			{
				row["SyncStatus"] = false;
				continue;
			}
			if (!ewsURLUsers.TryGetValue(ewsUrl, out var value))
			{
				value = new List<Dictionary<string, Guid>>();
				ewsURLUsers.Add(ewsUrl, value);
			}
			Dictionary<string, Guid> dictionary = value.FirstOrDefault((Dictionary<string, Guid> item) => item.Count < 100);
			if (dictionary == null)
			{
				dictionary = new Dictionary<string, Guid>();
				value.Add(dictionary);
			}
			dictionary.Add(row.WRES_EMAIL, row.RES_UID);
			row["SyncStatus"] = true;
		}
	}

	public bool SyncOofTimeFromExchange(ExchangeProfileDataSet resourceProfile)
	{
		if (resourceProfile == null || resourceProfile.Profile.Count == 0)
		{
			return false;
		}
		if (!resourceProfile.Profile.Columns.Contains("SyncStatus"))
		{
			resourceProfile.Profile.Columns.Add("SyncStatus", typeof(bool));
		}
		GetUsersMappingEWSUrl(resourceProfile, out var ewsURLUsers);
		if (ewsURLUsers.Count == 0)
		{
			return false;
		}
		GetUserAvailabilityRequestType getUserAvailabilityRequestType = BuildFreeBusyRequest(dummyRequest: true);
		ExchangeServiceBinding exchangeServiceBinding = InitializeExchangeWebService();
		GetUserAvailabilityRequestType getUserAvailabilityRequestType2 = BuildFreeBusyRequest(dummyRequest: false);
		if (getUserAvailabilityRequestType2 == null)
		{
			return false;
		}
		DateTime endTime = getUserAvailabilityRequestType2.FreeBusyViewOptions.TimeWindow.EndTime;
		foreach (KeyValuePair<string, List<Dictionary<string, Guid>>> item in ewsURLUsers)
		{
			exchangeServiceBinding.Url = item.Key;
			List<Dictionary<string, Guid>> value = item.Value;
			foreach (Dictionary<string, Guid> item2 in value)
			{
				string[] array = item2.Keys.ToArray();
				getUserAvailabilityRequestType.MailboxDataArray = BuildMailboxData(array);
				GetUserAvailabilityResponseType getUserAvailabilityResponseType = null;
				try
				{
					_context.Error.SendTraceTag(81986u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.Verbose, "Calling service.GetUserAvailability() with dummy request.");
					getUserAvailabilityResponseType = exchangeServiceBinding.GetUserAvailability(getUserAvailabilityRequestType);
				}
				catch (Exception ex)
				{
					_context.Error.SendTraceTag(81987u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.Medium, "RetrieveFreeBusy() - GetUserAvailability for retrieving users EWS timeZone failed with exception:{0} for users: {1}", ex.Message, PSDBUtility.GuidArrayToCommaDelimitedString(item2.Values.ToArray()));
					SetStatus(resourceProfile, item2.Values.ToArray());
					ResetEwsUrl(item2.Values.ToArray());
					continue;
				}
				if (getUserAvailabilityResponseType == null || getUserAvailabilityResponseType.FreeBusyResponseArray == null)
				{
					_context.Error.SendTraceTag(81988u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.Medium, "Retrieving users EWS timeZone failed - The availability response or free busy data structure is null for users:{0}.", PSDBUtility.GuidArrayToCommaDelimitedString(item2.Values.ToArray()));
					SetStatus(resourceProfile, item2.Values.ToArray());
					ResetEwsUrl(item2.Values.ToArray());
					continue;
				}
				getUserAvailabilityRequestType2.FreeBusyViewOptions.TimeWindow.EndTime = AdjustRequestEndTimeByEWSServerVersion(exchangeServiceBinding.ServerVersionInfoValue, getUserAvailabilityRequestType2.FreeBusyViewOptions.TimeWindow.StartTime, endTime);
				for (int i = 0; i < getUserAvailabilityResponseType.FreeBusyResponseArray.Length; i++)
				{
					Guid guid = item2[array[i]];
					if (getUserAvailabilityResponseType.FreeBusyResponseArray[i].ResponseMessage.ResponseClass != ResponseClassType.Success)
					{
						GetErrorFromResponseMessage(guid, getUserAvailabilityResponseType.FreeBusyResponseArray[i].ResponseMessage.MessageXml);
						SetStatus(resourceProfile, new Guid[1] { guid });
						ResetEwsUrl(new Guid[1] { guid });
						continue;
					}
					if (getUserAvailabilityResponseType.FreeBusyResponseArray[i].FreeBusyView == null || getUserAvailabilityResponseType.FreeBusyResponseArray[i].FreeBusyView.WorkingHours == null)
					{
						_context.Error.SendTraceTag(137119u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.Medium, "Retrieving users EWS timeZone failed - WorkingHours is null for user:{0}", guid);
						continue;
					}
					SerializableTimeZone timeZone = getUserAvailabilityResponseType.FreeBusyResponseArray[i].FreeBusyView.WorkingHours.TimeZone;
					if (timeZone == null)
					{
						_context.Error.SendTraceTag(137120u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.Medium, "Retrieving users EWS timeZone failed - TimeZone is null for user:{0}", guid);
						continue;
					}
					getUserAvailabilityRequestType2.TimeZone = timeZone;
					getUserAvailabilityRequestType2.MailboxDataArray = BuildMailboxData(new string[1] { array[i] });
					if (!ExchangeOofDataToProjectServerCalendarData(exchangeServiceBinding, getUserAvailabilityRequestType2, guid))
					{
						SetStatus(resourceProfile, new Guid[1] { guid });
					}
				}
			}
		}
		return resourceProfile.Profile.Select("SyncStatus = false").Length == 0;
	}

	private static ExchangeServiceBinding InitializeExchangeWebService()
	{
		ExchangeServiceBinding exchangeServiceBinding = new ExchangeServiceBinding();
		RequestServerVersion requestServerVersion = new RequestServerVersion();
		requestServerVersion.Version = ExchangeVersionType.Exchange2010;
		exchangeServiceBinding.RequestServerVersionValue = requestServerVersion;
		exchangeServiceBinding.Credentials = CredentialCache.DefaultNetworkCredentials;
		exchangeServiceBinding.Timeout = 120000;
		exchangeServiceBinding.EnableDecompression = true;
		exchangeServiceBinding.PreAuthenticate = true;
		exchangeServiceBinding.CookieContainer = new CookieContainer();
		return exchangeServiceBinding;
	}

	private void SetStatus(ExchangeProfileDataSet resourceProfile, Guid[] resUids)
	{
		HashSet<Guid> resUidSet = new HashSet<Guid>(resUids);
		(from row in resourceProfile.Profile.Rows.OfType<ExchangeProfileDataSet.ProfileRow>()
			where resUidSet.Contains(row.RES_UID)
			select row).Apply(delegate(ExchangeProfileDataSet.ProfileRow row)
		{
			row["SyncStatus"] = false;
		});
	}

	private void ResetEwsUrl(Guid[] resUids)
	{
		for (int i = 0; i < resUids.Length; i++)
		{
			_context.Dal.Operational.Statusing.UpdateUserExchangeServer(resUids[i], null);
		}
	}

	private bool ExchangeOofDataToProjectServerCalendarData(ExchangeServiceBinding service, GetUserAvailabilityRequestType request, Guid userUid)
	{
		if (service == null || request == null)
		{
			return false;
		}
		GetUserAvailabilityResponseType getUserAvailabilityResponseType = null;
		try
		{
			_context.Error.SendTraceTag(81989u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.Verbose, "Calling service.GetUserAvailability() for user:{0} for period:{1}-{2}", userUid, request.FreeBusyViewOptions.TimeWindow.StartTime, request.FreeBusyViewOptions.TimeWindow.EndTime);
			getUserAvailabilityResponseType = service.GetUserAvailability(request);
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(81990u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.Medium, "ExchangeOofSync() - GetUserAvailability failed with exception:{0} for user:{1}", ex.Message, userUid);
			return false;
		}
		if (getUserAvailabilityResponseType == null || getUserAvailabilityResponseType.FreeBusyResponseArray == null)
		{
			_context.Error.SendTraceTag(81991u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.Medium, "ExchangeOofSync() - The availability response or free busy data structure is null for user:{0}.", userUid);
			return false;
		}
		if (getUserAvailabilityResponseType.FreeBusyResponseArray.Length == 0)
		{
			return false;
		}
		FreeBusyResponseType freeBusyResponseType = getUserAvailabilityResponseType.FreeBusyResponseArray[0];
		if (freeBusyResponseType.ResponseMessage.ResponseClass != ResponseClassType.Success)
		{
			GetErrorFromResponseMessage(userUid, freeBusyResponseType.ResponseMessage.MessageXml);
			return false;
		}
		if (freeBusyResponseType.FreeBusyView.CalendarEventArray == null || freeBusyResponseType.FreeBusyView.CalendarEventArray.Length == 0)
		{
			_context.Error.SendTraceTag(137121u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.Verbose, "No events for user: {0} in the requested period.", userUid);
		}
		else
		{
			_context.Error.SendTraceTag(137122u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.Verbose, "GetUserAvailability() for user:{0} returned: {1} calendar events", userUid, freeBusyResponseType.FreeBusyView.CalendarEventArray.Length);
		}
		DateTime startTime = request.FreeBusyViewOptions.TimeWindow.StartTime;
		DateTime endTime = request.FreeBusyViewOptions.TimeWindow.EndTime;
		NonWorkingTime[] nonworkTimes = BuildNonWorkingArray(startTime, endTime, freeBusyResponseType.FreeBusyView);
		return UpdateNonWorkingTimeForResource(userUid, nonworkTimes);
	}

	private NonWorkingTime[] BuildNonWorkingArray(DateTime start, DateTime end, FreeBusyView freeBusyView)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<DateTime, SortedList<DateTime, DateTime>> dailyOofTimeIntervals = null;
		BuildDailyOofTimeDictionary(freeBusyView, out dailyOofTimeIntervals);
		List<NonWorkingTime> list = new List<NonWorkingTime>();
		while (start < end)
		{
			RelTime timeOffPerDay = RelTime.Zero;
			if (dailyOofTimeIntervals.TryGetValue(start, out var value))
			{
				int num = 0;
				foreach (KeyValuePair<DateTime, DateTime> item2 in value)
				{
					num += (item2.Value - item2.Key).Hours;
				}
				if (num >= 4)
				{
					timeOffPerDay = RelTime.FromHours(num);
				}
			}
			NonWorkingTime item = new NonWorkingTime(string.Empty, start, start.AddDays(1.0).AddSeconds(-1.0), timeOffPerDay);
			list.Add(item);
			start = start.AddDays(1.0);
		}
		return list.ToArray();
	}

	private void BuildDailyOofTimeDictionary(FreeBusyView freeBusyView, out Dictionary<DateTime, SortedList<DateTime, DateTime>> dailyOofTimeIntervals)
	{
		dailyOofTimeIntervals = new Dictionary<DateTime, SortedList<DateTime, DateTime>>();
		if (freeBusyView.CalendarEventArray == null || freeBusyView.CalendarEventArray.Length == 0)
		{
			return;
		}
		int startTimeInMinutes = freeBusyView.WorkingHours.WorkingPeriodArray[0].StartTimeInMinutes;
		int endTimeInMinutes = freeBusyView.WorkingHours.WorkingPeriodArray[0].EndTimeInMinutes;
		CalendarEvent[] calendarEventArray = freeBusyView.CalendarEventArray;
		foreach (CalendarEvent calendarEvent in calendarEventArray)
		{
			if (calendarEvent.BusyType != LegacyFreeBusyType.OOF)
			{
				continue;
			}
			DateTime dateTime = calendarEvent.StartTime;
			while (dateTime < calendarEvent.EndTime)
			{
				DateTime date = dateTime.Date;
				DateTime time = date.AddMinutes(startTimeInMinutes);
				DateTime time2 = date.AddMinutes(endTimeInMinutes);
				DateTime dateTime2 = Max(time, dateTime);
				DateTime dateTime3 = Min(time2, calendarEvent.EndTime);
				if (dateTime2 < dateTime3)
				{
					if (!dailyOofTimeIntervals.TryGetValue(date, out var value))
					{
						value = new SortedList<DateTime, DateTime>();
						dailyOofTimeIntervals.Add(date, value);
					}
					if (value.ContainsKey(dateTime2))
					{
						DateTime time3 = value[dateTime2];
						value[dateTime2] = Max(dateTime3, time3);
					}
					else
					{
						value.Add(dateTime2, dateTime3);
					}
				}
				dateTime = dateTime.Date.AddDays(1.0);
			}
		}
		foreach (SortedList<DateTime, DateTime> value2 in dailyOofTimeIntervals.Values)
		{
			if (value2.Count >= 2)
			{
				int maxIteration = endTimeInMinutes - startTimeInMinutes;
				CompactDailyOofTimeIntervals(value2, ref maxIteration);
			}
		}
	}

	private static DateTime Min(DateTime time1, DateTime time2)
	{
		if (!(time1 < time2))
		{
			return time2;
		}
		return time1;
	}

	private static DateTime Max(DateTime time1, DateTime time2)
	{
		if (!(time1 > time2))
		{
			return time2;
		}
		return time1;
	}

	private void CompactDailyOofTimeIntervals(SortedList<DateTime, DateTime> dailyList, ref int maxIteration)
	{
		DateTime key = DateTime.MinValue;
		DateTime dateTime = DateTime.MinValue;
		if (maxIteration == 0)
		{
			_context.Error.SendTraceTag(81994u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.Verbose, "CompactDailyOofTimeIntervals - The number of iteems exceeded the limit");
			return;
		}
		foreach (DateTime key2 in dailyList.Keys)
		{
			DateTime dateTime2 = dailyList[key2];
			if (key2 > dateTime)
			{
				key = key2;
				dateTime = dateTime2;
				continue;
			}
			dailyList[key] = Max(dateTime, dateTime2);
			dailyList.Remove(key2);
			maxIteration--;
			CompactDailyOofTimeIntervals(dailyList, ref maxIteration);
			break;
		}
	}

	private GetUserAvailabilityRequestType BuildFreeBusyRequest(bool dummyRequest)
	{
		FreeBusyViewOptionsType freeBusyViewOptionsType = BuildFreeBusyViewOptions(dummyRequest);
		if (freeBusyViewOptionsType == null)
		{
			return null;
		}
		SerializableTimeZone timeZone = null;
		MailboxData[] mailboxDataArray = null;
		if (dummyRequest)
		{
			timeZone = BuildUTCTimeZone();
		}
		GetUserAvailabilityRequestType getUserAvailabilityRequestType = new GetUserAvailabilityRequestType();
		getUserAvailabilityRequestType.TimeZone = timeZone;
		getUserAvailabilityRequestType.MailboxDataArray = mailboxDataArray;
		getUserAvailabilityRequestType.FreeBusyViewOptions = freeBusyViewOptionsType;
		return getUserAvailabilityRequestType;
	}

	private FreeBusyViewOptionsType BuildFreeBusyViewOptions(bool isDummyRequest)
	{
		Duration duration = GetDuration(isDummyRequest);
		if (duration == null)
		{
			return null;
		}
		FreeBusyViewOptionsType freeBusyViewOptionsType = new FreeBusyViewOptionsType();
		freeBusyViewOptionsType.TimeWindow = duration;
		freeBusyViewOptionsType.RequestedView = FreeBusyViewType.FreeBusyMerged;
		return freeBusyViewOptionsType;
	}

	private Duration GetDuration(bool isDummy)
	{
		DateTime currentDateTime = PlatformContextUtility.GetCurrentDateTime(_context);
		Duration duration = new Duration();
		if (isDummy)
		{
			duration.StartTime = currentDateTime;
			duration.EndTime = duration.StartTime.AddHours(1.0);
			return duration;
		}
		TimePeriodDataSet timePeriodDataSet = _context.Dal.Operational.Admin.ReadPeriods(2);
		TimePeriodDataSet currentOpenPeriod = _context.Dal.Operational.Timesheet.GetCurrentOpenPeriod(currentDateTime);
		if (timePeriodDataSet.TimePeriods.Count == 0)
		{
			_context.Error.SendTraceTag(81995u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.Medium, "GetDuration() - No timesheets periods defined or not current timesheet period for date: {0}", PlatformContextUtility.GetTodaysDate(_context));
			return null;
		}
		if (currentOpenPeriod.TimePeriods.Count != 0)
		{
			duration.StartTime = ((TimePeriodDataSet.TimePeriodsRow)currentOpenPeriod.TimePeriods.Rows[0]).WPRD_START_DATE;
		}
		else
		{
			duration.StartTime = ((TimePeriodDataSet.TimePeriodsRow)timePeriodDataSet.TimePeriods.Rows[0]).WPRD_START_DATE;
		}
		duration.EndTime = ((TimePeriodDataSet.TimePeriodsRow)timePeriodDataSet.TimePeriods.Rows[timePeriodDataSet.TimePeriods.Count - 1]).WPRD_FINISH_DATE;
		return duration;
	}

	private static SerializableTimeZone BuildUTCTimeZone()
	{
		SerializableTimeZone serializableTimeZone = new SerializableTimeZone();
		serializableTimeZone.Bias = 0;
		serializableTimeZone.DaylightTime = new SerializableTimeZoneTime();
		serializableTimeZone.DaylightTime.Bias = 0;
		serializableTimeZone.DaylightTime.DayOfWeek = DayOfWeekType.Sunday.ToString();
		serializableTimeZone.DaylightTime.DayOrder = 0;
		serializableTimeZone.DaylightTime.Month = 0;
		serializableTimeZone.DaylightTime.Time = "00:00:00";
		serializableTimeZone.StandardTime = new SerializableTimeZoneTime();
		serializableTimeZone.StandardTime.Bias = 0;
		serializableTimeZone.StandardTime.DayOfWeek = DayOfWeekType.Sunday.ToString();
		serializableTimeZone.StandardTime.DayOrder = 0;
		serializableTimeZone.StandardTime.Month = 0;
		serializableTimeZone.StandardTime.Time = "00:00:00";
		return serializableTimeZone;
	}

	private MailboxData[] BuildMailboxData(string[] usersEmail)
	{
		MailboxData[] array = new MailboxData[usersEmail.Length];
		for (int i = 0; i < usersEmail.Length; i++)
		{
			array[i] = new MailboxData();
			array[i].Email = new EmailAddress();
			array[i].Email.Name = string.Empty;
			array[i].Email.Address = usersEmail[i];
		}
		return array;
	}

	private void GetErrorFromResponseMessage(Guid userUid, ResponseMessageTypeMessageXml messageXml)
	{
		int exceptionCodeFromResponseMessage = GetExceptionCodeFromResponseMessage(messageXml);
		string exceptionMessageFromResponseMessage = GetExceptionMessageFromResponseMessage(messageXml);
		_context.Error.SendTraceTag(81996u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.Medium, "RetrieveFreeBusy() - GetUserAvailability failed for user:{0} with code: {1}, exception message: {2}", userUid, exceptionCodeFromResponseMessage.ToString(), exceptionMessageFromResponseMessage);
	}

	private static int GetExceptionCodeFromResponseMessage(ResponseMessageTypeMessageXml messageXml)
	{
		if (messageXml != null)
		{
			XmlElement[] any = messageXml.Any;
			foreach (XmlElement xmlElement in any)
			{
				if (xmlElement.Name == "ExceptionCode")
				{
					return int.Parse(xmlElement.InnerText);
				}
			}
		}
		return -1;
	}

	private static string GetExceptionMessageFromResponseMessage(ResponseMessageTypeMessageXml messageXml)
	{
		if (messageXml != null)
		{
			XmlElement[] any = messageXml.Any;
			foreach (XmlElement xmlElement in any)
			{
				if (xmlElement.Name == "ExceptionMessage")
				{
					return SimplifyWebExceptionMessage(xmlElement.InnerText);
				}
			}
		}
		return string.Empty;
	}

	private static string SimplifyWebExceptionMessage(string message)
	{
		Regex regex = new Regex("(Error Code.*)");
		if (regex.IsMatch(message))
		{
			return regex.Match(message).Groups[1].ToString();
		}
		regex = new Regex("[\r\n]+");
		message = regex.Replace(message, " ");
		return message;
	}

	public bool RemoveExchangeExceptions(Guid[] resUids)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		if (resUids.Length == 0)
		{
			return false;
		}
		Duration duration = GetDuration(isDummy: false);
		if (duration == null)
		{
			return false;
		}
		duration.EndTime = Min(duration.EndTime, duration.StartTime.AddDays(62.0));
		bool flag = true;
		DateTime dateTime = duration.StartTime;
		DateTime endTime = duration.EndTime;
		List<NonWorkingTime> list = new List<NonWorkingTime>();
		while (dateTime < endTime)
		{
			NonWorkingTime item = new NonWorkingTime("ExchangeOofSync", dateTime, dateTime.AddDays(1.0).AddSeconds(-1.0), RelTime.Zero);
			list.Add(item);
			dateTime = dateTime.AddDays(1.0);
		}
		foreach (Guid resUID in resUids)
		{
			bool flag2 = UpdateNonWorkingTimeForResource(resUID, list.ToArray());
			flag = flag && flag2;
		}
		return flag;
	}

	private bool UpdateNonWorkingTimeForResource(Guid resUID, NonWorkingTime[] nonworkTimes)
	{
		_context.Error.SendTraceTag(81997u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.Verbose, "Call UpdateNonWorkingTime for user: {0}", resUID);
		Microsoft.Office.Project.Server.BusinessLayer.Resource resource = new Microsoft.Office.Project.Server.BusinessLayer.Resource(_context);
		resource.UpdateNonWorkingTime(resUID, nonworkTimes, (TimeOffSource)1, weeklyMode: false);
		bool result = !_context.Error.HasErrors;
		if (_context.Error.LastError == PSErrorID.CICOCheckedOutToOtherUser)
		{
			_context.Error.ClearAllErrors();
			_context.Error.SendTraceTag(81998u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.Medium, "ExchangeOofSync() - UpdateNonWorkingTimeForResource failed because resource:{0} is checked out", resUID);
		}
		return result;
	}

	private static DateTime AdjustRequestEndTimeByEWSServerVersion(ServerVersionInfo serverInfo, DateTime requestStartDate, DateTime maxEndDate)
	{
		if (serverInfo == null)
		{
			return maxEndDate;
		}
		DateTime time = (((serverInfo.MajorVersion != 14 || serverInfo.MinorVersion <= 0) && serverInfo.MajorVersion <= 14) ? requestStartDate.AddDays(42.0) : requestStartDate.AddDays(62.0));
		return Min(time, maxEndDate);
	}
}
