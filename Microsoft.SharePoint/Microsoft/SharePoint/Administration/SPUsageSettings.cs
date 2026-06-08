using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C00 RID: 3072
	[Obsolete("Use SPUsageManager instead.", false)]
	[Guid("61CA9E43-225E-4c7e-8FCB-1F7B1DF8B8A3")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPUsageSettings : SPPersistedObject
	{
		// Token: 0x17002751 RID: 10065
		// (get) Token: 0x0600844A RID: 33866 RVA: 0x003B1364 File Offset: 0x003AF564
		public SPUsageIdentityTable UsageIdentities
		{
			get
			{
				return base.GetChild<SPUsageIdentityTable>();
			}
		}

		// Token: 0x17002752 RID: 10066
		// (get) Token: 0x0600844B RID: 33867 RVA: 0x003B1379 File Offset: 0x003AF579
		// (set) Token: 0x0600844C RID: 33868 RVA: 0x003B1381 File Offset: 0x003AF581
		public string LogFilesDirectory
		{
			get
			{
				return this.m_logFilesDirectory;
			}
			set
			{
				this.m_logFilesDirectory = value;
			}
		}

		// Token: 0x17002753 RID: 10067
		// (get) Token: 0x0600844D RID: 33869 RVA: 0x003B138A File Offset: 0x003AF58A
		// (set) Token: 0x0600844E RID: 33870 RVA: 0x003B1392 File Offset: 0x003AF592
		public uint NumberLogFiles
		{
			get
			{
				return this.m_NumberLogFiles;
			}
			set
			{
				this.m_NumberLogFiles = value;
			}
		}

		// Token: 0x17002754 RID: 10068
		// (get) Token: 0x0600844F RID: 33871 RVA: 0x003B139B File Offset: 0x003AF59B
		// (set) Token: 0x06008450 RID: 33872 RVA: 0x003B13A3 File Offset: 0x003AF5A3
		internal uint LogBufferSize
		{
			get
			{
				return this.m_LogBufferSize;
			}
			set
			{
				this.m_LogBufferSize = value;
			}
		}

		// Token: 0x17002755 RID: 10069
		// (get) Token: 0x06008451 RID: 33873 RVA: 0x003B13AC File Offset: 0x003AF5AC
		// (set) Token: 0x06008452 RID: 33874 RVA: 0x003B13B4 File Offset: 0x003AF5B4
		public bool LoggingEnabled
		{
			get
			{
				return this.m_LoggingEnabled;
			}
			set
			{
				this.m_LoggingEnabled = value;
			}
		}

		// Token: 0x17002756 RID: 10070
		// (get) Token: 0x06008453 RID: 33875 RVA: 0x003B13BD File Offset: 0x003AF5BD
		// (set) Token: 0x06008454 RID: 33876 RVA: 0x003B13C5 File Offset: 0x003AF5C5
		public bool UsageProcessingEnabled
		{
			get
			{
				return this.m_UsageProcessingEnabled;
			}
			set
			{
				this.m_UsageProcessingEnabled = value;
			}
		}

		// Token: 0x17002757 RID: 10071
		// (get) Token: 0x06008455 RID: 33877 RVA: 0x003B13CE File Offset: 0x003AF5CE
		// (set) Token: 0x06008456 RID: 33878 RVA: 0x003B13D6 File Offset: 0x003AF5D6
		internal uint MonthsToKeepData
		{
			get
			{
				return this.m_MonthsToKeepData;
			}
			set
			{
				this.m_MonthsToKeepData = value;
			}
		}

		// Token: 0x17002758 RID: 10072
		// (get) Token: 0x06008457 RID: 33879 RVA: 0x003B13DF File Offset: 0x003AF5DF
		// (set) Token: 0x06008458 RID: 33880 RVA: 0x003B13FA File Offset: 0x003AF5FA
		public string Recurrence
		{
			get
			{
				if (this.m_Recurrence == null)
				{
					this.m_Recurrence = "daily between 01:00:00 and 01:00:00";
				}
				return this.m_Recurrence;
			}
			set
			{
				this.m_Recurrence = value;
				this.SetIntervalFromRecurrenceString();
			}
		}

		// Token: 0x17002759 RID: 10073
		// (get) Token: 0x06008459 RID: 33881 RVA: 0x003B140A File Offset: 0x003AF60A
		public DateTime ProcessingStartTime
		{
			get
			{
				this.SetIntervalFromRecurrenceString();
				return this.m_ProcessingStartTime;
			}
		}

		// Token: 0x1700275A RID: 10074
		// (get) Token: 0x0600845A RID: 33882 RVA: 0x003B1419 File Offset: 0x003AF619
		public DateTime ProcessingEndTime
		{
			get
			{
				this.SetIntervalFromRecurrenceString();
				return this.m_ProcessingEndTime;
			}
		}

		// Token: 0x0600845B RID: 33883 RVA: 0x003B1428 File Offset: 0x003AF628
		internal void SetRecurrenceStringFromInterval()
		{
			this.Recurrence = ((!this.UsageProcessingEnabled) ? "" : ("daily between " + this.m_ProcessingStartTime.ToString("HH:mm:ss", CultureInfo.InvariantCulture) + " and " + this.m_ProcessingEndTime.ToString("HH:mm:ss", CultureInfo.InvariantCulture)));
		}

		// Token: 0x0600845C RID: 33884 RVA: 0x003B1484 File Offset: 0x003AF684
		internal bool SetIntervalFromRecurrenceString()
		{
			bool flag = true;
			char[] array = new char[] { ' ' };
			string[] array2 = this.Recurrence.Split(array, 5);
			if (array2.Length == 5 && SPUtility.StsCompareStrings(array2[0], "daily") && SPUtility.StsCompareStrings(array2[1], "between") && SPUtility.StsCompareStrings(array2[3], "and"))
			{
				int num;
				int num2;
				SPUsageSettings.ParseHourMin(array2[2], out num, out num2);
				int num3;
				int num4;
				SPUsageSettings.ParseHourMin(array2[4], out num3, out num4);
				this.SetIntervalFromHourMinute(num, num2, num3, num4);
			}
			else
			{
				this.m_ProcessingStartTime = new DateTime(1899, 1, 1, 1, 0, 0);
				this.m_ProcessingEndTime = this.m_ProcessingStartTime;
				flag = false;
			}
			return flag;
		}

		// Token: 0x0600845D RID: 33885 RVA: 0x003B1530 File Offset: 0x003AF730
		public void SetProcessingInterval(int hourBegin, int minBegin, int hourEnd, int minEnd)
		{
			this.SetIntervalFromHourMinute(hourBegin, minBegin, hourEnd, minEnd);
			this.SetRecurrenceStringFromInterval();
		}

		// Token: 0x0600845E RID: 33886 RVA: 0x003B1543 File Offset: 0x003AF743
		internal void SetIntervalFromHourMinute(int hourBegin, int minBegin, int hourEnd, int minEnd)
		{
			this.m_ProcessingStartTime = new DateTime(1899, 1, 1, hourBegin, minBegin, 0);
			this.m_ProcessingEndTime = new DateTime(1899, 1, 1, hourEnd, minEnd, 0);
		}

		// Token: 0x0600845F RID: 33887 RVA: 0x003B1570 File Offset: 0x003AF770
		private static void ParseHourMin(string strTime, out int hour, out int min)
		{
			char[] array = new char[] { ':' };
			string[] array2 = strTime.Split(array, 3);
			hour = Convert.ToInt32(array2[0]);
			min = Convert.ToInt32(array2[1]);
		}

		// Token: 0x04004A4E RID: 19022
		public const uint MaxNumberLogFiles = 30U;

		// Token: 0x04004A4F RID: 19023
		private const string strDaily = "daily";

		// Token: 0x04004A50 RID: 19024
		private const string strBetween = "between";

		// Token: 0x04004A51 RID: 19025
		private const string strAnd = "and";

		// Token: 0x04004A52 RID: 19026
		private const string strBlank = " ";

		// Token: 0x04004A53 RID: 19027
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private string m_logFilesDirectory;

		// Token: 0x04004A54 RID: 19028
		[Persisted]
		private uint m_NumberLogFiles = 1U;

		// Token: 0x04004A55 RID: 19029
		[Persisted]
		private uint m_LogBufferSize = 65536U;

		// Token: 0x04004A56 RID: 19030
		[Persisted]
		private bool m_UsageProcessingEnabled;

		// Token: 0x04004A57 RID: 19031
		[Persisted]
		private bool m_LoggingEnabled;

		// Token: 0x04004A58 RID: 19032
		[Persisted]
		private uint m_MonthsToKeepData = 31U;

		// Token: 0x04004A59 RID: 19033
		[Persisted]
		private string m_Recurrence;

		// Token: 0x04004A5A RID: 19034
		private DateTime m_ProcessingStartTime;

		// Token: 0x04004A5B RID: 19035
		private DateTime m_ProcessingEndTime;
	}
}
