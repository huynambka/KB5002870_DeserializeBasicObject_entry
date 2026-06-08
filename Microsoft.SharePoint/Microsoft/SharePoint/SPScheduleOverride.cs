using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint
{
	// Token: 0x02001616 RID: 5654
	internal class SPScheduleOverride
	{
		// Token: 0x0600E676 RID: 58998 RVA: 0x005A8124 File Offset: 0x005A6324
		public SPScheduleOverride(string jobName)
		{
			this.JobName = jobName;
			this.NetworkOffPeakStartTime = DateTime.SpecifyKind(SPFarm.Local.InitializationSettings.GetValue<DateTime>("NetworkOffPeakStartTimeUtc"), DateTimeKind.Utc).ToLocalTime();
			this.NetworkOffPeakEndTime = DateTime.SpecifyKind(SPFarm.Local.InitializationSettings.GetValue<DateTime>("NetworkOffPeakEndTimeUtc"), DateTimeKind.Utc).ToLocalTime();
		}

		// Token: 0x0600E677 RID: 58999 RVA: 0x005A81D4 File Offset: 0x005A63D4
		public SPSchedule GetSPSchedule()
		{
			SPSchedule spschedule = null;
			if (string.IsNullOrWhiteSpace(this.JobName))
			{
				ULS.SendTraceTag(4839075U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Empty job name is specified to retrieve schedule definition from SPFarmInitializationSettings in farm \"{0}\"", new object[] { SPFarm.Local.Name });
				return null;
			}
			if (this.IsMissingNetworkData())
			{
				ULS.SendTraceTag(4839104U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "NetworkOffPeakTime data missing for network {0}. NetworkOffPeakStartTime = {1}, NetworkOffPeakEndTime = {2}", new object[]
				{
					SPFarm.Local.InitializationSettings.GetValue<int>("GridNetworkId"),
					this.NetworkOffPeakStartTime.ToString(),
					this.NetworkOffPeakEndTime.ToString()
				});
				return null;
			}
			string jobScheduleKeyPrefix = "JobSchedule_";
			string text = jobScheduleKeyPrefix + this.JobName;
			SPFarmInitializationSettings initializationSettings = SPFarm.Local.InitializationSettings;
			if (!initializationSettings.ContainsKey(text))
			{
				List<string> list = initializationSettings.Keys.Where<string>((string key) => key.StartsWith(jobScheduleKeyPrefix)).ToList<string>();
				text = this.GetRegexJobScheduleKey(list, text);
			}
			if (string.IsNullOrWhiteSpace(text))
			{
				ULS.SendTraceTag(4839105U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Did not find schedule definition for job \"{0}\" from SPFarmInitializationSettings in farm \"{1}\"", new object[]
				{
					this.JobName,
					SPFarm.Local.Name
				});
				return null;
			}
			string value = initializationSettings.GetValue<string>(text);
			if (string.IsNullOrWhiteSpace(value))
			{
				ULS.SendTraceTag(4839106U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Retrieved empty schedule definition for job \"{0}\" from SPFarmInitializationSettings in farm \"{1}\"", new object[]
				{
					this.JobName,
					SPFarm.Local.Name
				});
				return null;
			}
			string[] array = value.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
			array = array.Select<string, string>((string part) => part.Trim(new char[] { ' ', '\t' })).ToArray<string>();
			array = array.Where<string>((string part) => !string.IsNullOrWhiteSpace(part)).ToArray<string>();
			if (array.Length < 5)
			{
				if (!SPKillSwitch.IsActivated(SPScheduleOverride.KillMinuteOverrideId, "3/30/2018", "SNAP_KillMinutesScheduleOverride"))
				{
					spschedule = SPSchedule.FromString(value.Trim(new char[] { ' ', '\t' }), false);
				}
				if (spschedule == null)
				{
					ULS.SendTraceTag(4839107U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Retrieved malformed schedule definition for job \"{0}\" from SPFarmInitializationSettings in farm \"{1}\". Expect at least 5 parts but got {2}: {3}", new object[]
					{
						this.JobName,
						SPFarm.Local.Name,
						array.Length,
						value
					});
					return null;
				}
			}
			else
			{
				spschedule = this.GetScheduleFromOverrideFormat(array);
			}
			return spschedule;
		}

		// Token: 0x0600E678 RID: 59000 RVA: 0x005A84A0 File Offset: 0x005A66A0
		private SPSchedule GetScheduleFromOverrideFormat(string[] parts)
		{
			SPSchedule.RecurToken recurToken;
			if (!Enum.TryParse<SPSchedule.RecurToken>(parts[0], out recurToken) || recurToken < SPSchedule.RecurToken.Daily || recurToken > SPSchedule.RecurToken.Monthly)
			{
				ULS.SendTraceTag(4839108U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Retrieved unsupported schedule recur type for job \"{0}\" from SPFarmInitializationSettings in farm \"{1}\": {2}", new object[]
				{
					this.JobName,
					SPFarm.Local.Name,
					parts[0]
				});
				return null;
			}
			string[] array = parts.Skip<string>(1).ToArray<string>();
			SPSchedule spschedule = null;
			if (recurToken == SPSchedule.RecurToken.Daily)
			{
				spschedule = this.GetDailySchedule(array);
			}
			else if (recurToken == SPSchedule.RecurToken.Weekly)
			{
				spschedule = this.GetWeeklySchedule(array);
			}
			else if (recurToken == SPSchedule.RecurToken.Monthly)
			{
				spschedule = this.GetMonthlySchedule(array);
			}
			return spschedule;
		}

		// Token: 0x0600E679 RID: 59001 RVA: 0x005A8538 File Offset: 0x005A6738
		private SPDailySchedule GetDailySchedule(string[] parts)
		{
			if (parts.Length != 4)
			{
				ULS.SendTraceTag(4839109U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Retrieved malformed schedule definition for job \"{0}\" from SPFarmInitializationSettings in farm \"{1}\", expect 4 parts for range but got {2}", new object[]
				{
					this.JobName,
					SPFarm.Local.Name,
					parts.Length
				});
				return null;
			}
			DateTime dateTime;
			DateTime dateTime2;
			if (!this.GetRange(parts, out dateTime, out dateTime2))
			{
				return null;
			}
			SPDailySchedule spdailySchedule = new SPDailySchedule();
			spdailySchedule.WasFixed = dateTime == dateTime2;
			SPSchedule.SetDailyScheduleFromTimes(dateTime, dateTime2, spdailySchedule);
			return spdailySchedule;
		}

		// Token: 0x0600E67A RID: 59002 RVA: 0x005A85B8 File Offset: 0x005A67B8
		private SPWeeklySchedule GetWeeklySchedule(string[] parts)
		{
			if (parts.Length != 5)
			{
				ULS.SendTraceTag(4839110U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Retrieved malformed schedule definition for job \"{0}\" from SPFarmInitializationSettings in farm \"{1}\", expect 5 parts for day and range but got {2}", new object[]
				{
					this.JobName,
					SPFarm.Local.Name,
					parts.Length
				});
				return null;
			}
			SPWeeklySchedule spweeklySchedule;
			try
			{
				DayOfWeek dayOfWeek = (DayOfWeek)Enum.Parse(typeof(DayOfWeek), parts[0]);
				string[] array = parts.Skip<string>(1).ToArray<string>();
				DateTime dateTime;
				DateTime dateTime2;
				if (!this.GetRange(array, out dateTime, out dateTime2))
				{
					spweeklySchedule = null;
				}
				else
				{
					SPWeeklySchedule spweeklySchedule2 = new SPWeeklySchedule();
					spweeklySchedule2.WasFixed = dateTime == dateTime2;
					SPSchedule.SetWeeklyScheduleFromTimes(dayOfWeek, dateTime, dayOfWeek, dateTime2, spweeklySchedule2);
					spweeklySchedule = spweeklySchedule2;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4839111U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Got exception when parsing schedule definition for job \"{0}\" from SPFarmInitializationSettings in farm \"{1}\": {2}", new object[]
				{
					this.JobName,
					SPFarm.Local.Name,
					ex.Message
				});
				spweeklySchedule = null;
			}
			return spweeklySchedule;
		}

		// Token: 0x0600E67B RID: 59003 RVA: 0x005A86CC File Offset: 0x005A68CC
		private SPMonthlySchedule GetMonthlySchedule(string[] parts)
		{
			if (parts.Length != 5)
			{
				ULS.SendTraceTag(4839112U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Retrieved malformed schedule definition for job \"{0}\" from SPFarmInitializationSettings in farm \"{1}\", expect 5 parts for day and range but got {2}", new object[]
				{
					this.JobName,
					SPFarm.Local.Name,
					parts.Length
				});
				return null;
			}
			SPMonthlySchedule spmonthlySchedule;
			try
			{
				int num = int.Parse(parts[0]);
				string[] array = parts.Skip<string>(1).ToArray<string>();
				DateTime dateTime;
				DateTime dateTime2;
				if (!this.GetRange(array, out dateTime, out dateTime2))
				{
					spmonthlySchedule = null;
				}
				else
				{
					SPMonthlySchedule spmonthlySchedule2 = new SPMonthlySchedule();
					spmonthlySchedule2.WasFixed = dateTime == dateTime2;
					SPSchedule.SetMonthlyScheduleFromTimes(num, dateTime, dateTime2, spmonthlySchedule2);
					spmonthlySchedule = spmonthlySchedule2;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4839113U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Got exception when parsing schedule definition for job \"{0}\" from SPFarmInitializationSettings in farm \"{1}\": {2}", new object[]
				{
					this.JobName,
					SPFarm.Local.Name,
					ex.Message
				});
				spmonthlySchedule = null;
			}
			return spmonthlySchedule;
		}

		// Token: 0x0600E67C RID: 59004 RVA: 0x005A87D0 File Offset: 0x005A69D0
		private bool GetRange(string[] parts, out DateTime startTime, out DateTime endTime)
		{
			startTime = default(DateTime);
			endTime = default(DateTime);
			bool flag;
			try
			{
				TimeOffsetBase timeOffsetBase = (TimeOffsetBase)Enum.Parse(typeof(TimeOffsetBase), parts[0]);
				float num = float.Parse(parts[1]);
				TimeOffsetBase timeOffsetBase2 = (TimeOffsetBase)Enum.Parse(typeof(TimeOffsetBase), parts[2]);
				float num2 = float.Parse(parts[3]);
				startTime = ((timeOffsetBase == TimeOffsetBase.OffPeakStart) ? this.NetworkOffPeakStartTime.AddHours((double)num) : this.NetworkOffPeakEndTime.AddHours((double)num));
				endTime = ((timeOffsetBase2 == TimeOffsetBase.OffPeakStart) ? this.NetworkOffPeakStartTime.AddHours((double)num2) : this.NetworkOffPeakEndTime.AddHours((double)num2));
				flag = true;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4839114U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Got exception when parsing schedule definition for job \"{0}\" from SPFarmInitializationSettings in farm \"{1}\": {2}", new object[]
				{
					this.JobName,
					SPFarm.Local.Name,
					ex.Message
				});
				flag = false;
			}
			return flag;
		}

		// Token: 0x0600E67D RID: 59005 RVA: 0x005A88E8 File Offset: 0x005A6AE8
		private string GetRegexJobScheduleKey(List<string> regexJobScheduleKeys, string targetJobScheduleKey)
		{
			if (regexJobScheduleKeys == null || !regexJobScheduleKeys.Any<string>() || string.IsNullOrWhiteSpace(targetJobScheduleKey))
			{
				return null;
			}
			foreach (string text in regexJobScheduleKeys)
			{
				try
				{
					Regex regex = new Regex(text);
					Match match = regex.Match(targetJobScheduleKey);
					if (match.Success)
					{
						return text;
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(4839115U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Got exception when parsing schedule definition for job \"{0}\" from SPFarmInitializationSettings in farm \"{1}\": {2}", new object[]
					{
						this.JobName,
						SPFarm.Local.Name,
						ex.Message
					});
				}
			}
			return null;
		}

		// Token: 0x0600E67E RID: 59006 RVA: 0x005A89B8 File Offset: 0x005A6BB8
		private bool IsMissingNetworkData()
		{
			return this.NetworkOffPeakStartTime == default(DateTime) || this.NetworkOffPeakEndTime == default(DateTime);
		}

		// Token: 0x04009104 RID: 37124
		private string JobName;

		// Token: 0x04009105 RID: 37125
		private DateTime NetworkOffPeakStartTime;

		// Token: 0x04009106 RID: 37126
		private DateTime NetworkOffPeakEndTime;

		// Token: 0x04009107 RID: 37127
		private static readonly Guid KillMinuteOverrideId = new Guid("a4af4840-a145-4355-9bfa-c755778f5975");
	}
}
