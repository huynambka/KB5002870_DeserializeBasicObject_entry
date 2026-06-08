using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint;

internal class SPScheduleOverride
{
	private string JobName;

	private DateTime NetworkOffPeakStartTime;

	private DateTime NetworkOffPeakEndTime;

	private static readonly Guid KillMinuteOverrideId = new Guid("a4af4840-a145-4355-9bfa-c755778f5975");

	public SPScheduleOverride(string jobName)
	{
		JobName = jobName;
		NetworkOffPeakStartTime = DateTime.SpecifyKind(SPFarm.Local.InitializationSettings.GetValue<DateTime>("NetworkOffPeakStartTimeUtc"), DateTimeKind.Utc).ToLocalTime();
		NetworkOffPeakEndTime = DateTime.SpecifyKind(SPFarm.Local.InitializationSettings.GetValue<DateTime>("NetworkOffPeakEndTimeUtc"), DateTimeKind.Utc).ToLocalTime();
	}

	public SPSchedule GetSPSchedule()
	{
		SPSchedule sPSchedule = null;
		if (string.IsNullOrWhiteSpace(JobName))
		{
			ULS.SendTraceTag(4839075u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Empty job name is specified to retrieve schedule definition from SPFarmInitializationSettings in farm \"{0}\"", SPFarm.Local.Name);
			return null;
		}
		if (IsMissingNetworkData())
		{
			ULS.SendTraceTag(4839104u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "NetworkOffPeakTime data missing for network {0}. NetworkOffPeakStartTime = {1}, NetworkOffPeakEndTime = {2}", SPFarm.Local.InitializationSettings.GetValue<int>("GridNetworkId"), NetworkOffPeakStartTime.ToString(), NetworkOffPeakEndTime.ToString());
			return null;
		}
		string jobScheduleKeyPrefix = "JobSchedule_";
		string text = jobScheduleKeyPrefix + JobName;
		SPFarmInitializationSettings initializationSettings = SPFarm.Local.InitializationSettings;
		if (!initializationSettings.ContainsKey(text))
		{
			List<string> regexJobScheduleKeys = initializationSettings.Keys.Where((string key) => key.StartsWith(jobScheduleKeyPrefix)).ToList();
			text = GetRegexJobScheduleKey(regexJobScheduleKeys, text);
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			ULS.SendTraceTag(4839105u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Did not find schedule definition for job \"{0}\" from SPFarmInitializationSettings in farm \"{1}\"", JobName, SPFarm.Local.Name);
			return null;
		}
		string value = initializationSettings.GetValue<string>(text);
		if (string.IsNullOrWhiteSpace(value))
		{
			ULS.SendTraceTag(4839106u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Retrieved empty schedule definition for job \"{0}\" from SPFarmInitializationSettings in farm \"{1}\"", JobName, SPFarm.Local.Name);
			return null;
		}
		string[] source = value.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries);
		source = source.Select((string part) => part.Trim(' ', '\t')).ToArray();
		source = source.Where((string part) => !string.IsNullOrWhiteSpace(part)).ToArray();
		if (source.Length < 5)
		{
			if (!SPKillSwitch.IsActivated(KillMinuteOverrideId, "3/30/2018", "SNAP_KillMinutesScheduleOverride"))
			{
				sPSchedule = SPSchedule.FromString(value.Trim(' ', '\t'), throwException: false);
			}
			if (sPSchedule == null)
			{
				ULS.SendTraceTag(4839107u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Retrieved malformed schedule definition for job \"{0}\" from SPFarmInitializationSettings in farm \"{1}\". Expect at least 5 parts but got {2}: {3}", JobName, SPFarm.Local.Name, source.Length, value);
				return null;
			}
		}
		else
		{
			sPSchedule = GetScheduleFromOverrideFormat(source);
		}
		return sPSchedule;
	}

	private SPSchedule GetScheduleFromOverrideFormat(string[] parts)
	{
		if (!Enum.TryParse<SPSchedule.RecurToken>(parts[0], out var result) || result < SPSchedule.RecurToken.Daily || result > SPSchedule.RecurToken.Monthly)
		{
			ULS.SendTraceTag(4839108u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Retrieved unsupported schedule recur type for job \"{0}\" from SPFarmInitializationSettings in farm \"{1}\": {2}", JobName, SPFarm.Local.Name, parts[0]);
			return null;
		}
		string[] parts2 = parts.Skip(1).ToArray();
		SPSchedule result2 = null;
		switch (result)
		{
		case SPSchedule.RecurToken.Daily:
			result2 = GetDailySchedule(parts2);
			break;
		case SPSchedule.RecurToken.Weekly:
			result2 = GetWeeklySchedule(parts2);
			break;
		case SPSchedule.RecurToken.Monthly:
			result2 = GetMonthlySchedule(parts2);
			break;
		}
		return result2;
	}

	private SPDailySchedule GetDailySchedule(string[] parts)
	{
		if (parts.Length != 4)
		{
			ULS.SendTraceTag(4839109u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Retrieved malformed schedule definition for job \"{0}\" from SPFarmInitializationSettings in farm \"{1}\", expect 4 parts for range but got {2}", JobName, SPFarm.Local.Name, parts.Length);
			return null;
		}
		if (!GetRange(parts, out var startTime, out var endTime))
		{
			return null;
		}
		SPDailySchedule sPDailySchedule = new SPDailySchedule();
		sPDailySchedule.WasFixed = startTime == endTime;
		SPSchedule.SetDailyScheduleFromTimes(startTime, endTime, sPDailySchedule);
		return sPDailySchedule;
	}

	private SPWeeklySchedule GetWeeklySchedule(string[] parts)
	{
		if (parts.Length != 5)
		{
			ULS.SendTraceTag(4839110u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Retrieved malformed schedule definition for job \"{0}\" from SPFarmInitializationSettings in farm \"{1}\", expect 5 parts for day and range but got {2}", JobName, SPFarm.Local.Name, parts.Length);
			return null;
		}
		try
		{
			DayOfWeek dayOfWeek = (DayOfWeek)Enum.Parse(typeof(DayOfWeek), parts[0]);
			string[] parts2 = parts.Skip(1).ToArray();
			if (!GetRange(parts2, out var startTime, out var endTime))
			{
				return null;
			}
			SPWeeklySchedule sPWeeklySchedule = new SPWeeklySchedule();
			sPWeeklySchedule.WasFixed = startTime == endTime;
			SPSchedule.SetWeeklyScheduleFromTimes(dayOfWeek, startTime, dayOfWeek, endTime, sPWeeklySchedule);
			return sPWeeklySchedule;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4839111u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Got exception when parsing schedule definition for job \"{0}\" from SPFarmInitializationSettings in farm \"{1}\": {2}", JobName, SPFarm.Local.Name, ex.Message);
			return null;
		}
	}

	private SPMonthlySchedule GetMonthlySchedule(string[] parts)
	{
		if (parts.Length != 5)
		{
			ULS.SendTraceTag(4839112u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Retrieved malformed schedule definition for job \"{0}\" from SPFarmInitializationSettings in farm \"{1}\", expect 5 parts for day and range but got {2}", JobName, SPFarm.Local.Name, parts.Length);
			return null;
		}
		try
		{
			int dayOfMonth = int.Parse(parts[0]);
			string[] parts2 = parts.Skip(1).ToArray();
			if (!GetRange(parts2, out var startTime, out var endTime))
			{
				return null;
			}
			SPMonthlySchedule sPMonthlySchedule = new SPMonthlySchedule();
			sPMonthlySchedule.WasFixed = startTime == endTime;
			SPSchedule.SetMonthlyScheduleFromTimes(dayOfMonth, startTime, endTime, sPMonthlySchedule);
			return sPMonthlySchedule;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4839113u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Got exception when parsing schedule definition for job \"{0}\" from SPFarmInitializationSettings in farm \"{1}\": {2}", JobName, SPFarm.Local.Name, ex.Message);
			return null;
		}
	}

	private bool GetRange(string[] parts, out DateTime startTime, out DateTime endTime)
	{
		startTime = default(DateTime);
		endTime = default(DateTime);
		TimeOffsetBase timeOffsetBase = TimeOffsetBase.OffPeakStart;
		TimeOffsetBase timeOffsetBase2 = TimeOffsetBase.OffPeakStart;
		float num = 0f;
		float num2 = 0f;
		try
		{
			timeOffsetBase = (TimeOffsetBase)Enum.Parse(typeof(TimeOffsetBase), parts[0]);
			num = float.Parse(parts[1]);
			timeOffsetBase2 = (TimeOffsetBase)Enum.Parse(typeof(TimeOffsetBase), parts[2]);
			num2 = float.Parse(parts[3]);
			startTime = ((timeOffsetBase == TimeOffsetBase.OffPeakStart) ? NetworkOffPeakStartTime.AddHours(num) : NetworkOffPeakEndTime.AddHours(num));
			endTime = ((timeOffsetBase2 == TimeOffsetBase.OffPeakStart) ? NetworkOffPeakStartTime.AddHours(num2) : NetworkOffPeakEndTime.AddHours(num2));
			return true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4839114u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Got exception when parsing schedule definition for job \"{0}\" from SPFarmInitializationSettings in farm \"{1}\": {2}", JobName, SPFarm.Local.Name, ex.Message);
			return false;
		}
	}

	private string GetRegexJobScheduleKey(List<string> regexJobScheduleKeys, string targetJobScheduleKey)
	{
		if (regexJobScheduleKeys == null || !regexJobScheduleKeys.Any() || string.IsNullOrWhiteSpace(targetJobScheduleKey))
		{
			return null;
		}
		foreach (string regexJobScheduleKey in regexJobScheduleKeys)
		{
			try
			{
				Regex regex = new Regex(regexJobScheduleKey);
				Match match = regex.Match(targetJobScheduleKey);
				if (match.Success)
				{
					return regexJobScheduleKey;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4839115u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Got exception when parsing schedule definition for job \"{0}\" from SPFarmInitializationSettings in farm \"{1}\": {2}", JobName, SPFarm.Local.Name, ex.Message);
			}
		}
		return null;
	}

	private bool IsMissingNetworkData()
	{
		if (!(NetworkOffPeakStartTime == default(DateTime)))
		{
			return NetworkOffPeakEndTime == default(DateTime);
		}
		return true;
	}
}
