using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000925 RID: 2341
	[Guid("5669B3E1-5BB4-40d1-A944-2CAFE00D8C3F")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPLargeListThrottleSettings : SPPersistedObject
	{
		// Token: 0x17001B60 RID: 7008
		// (get) Token: 0x06006125 RID: 24869 RVA: 0x002DEA4C File Offset: 0x002DCC4C
		// (set) Token: 0x06006126 RID: 24870 RVA: 0x002DEA54 File Offset: 0x002DCC54
		public uint MaximumResultSet
		{
			get
			{
				return this.m_MaximumResultSet;
			}
			set
			{
				if (value > 2147483647U)
				{
					value = 2147483647U;
				}
				if (value < 2000U)
				{
					throw new ArgumentException(SPResource.GetString("LargeListSetMaxResultSetTooLow", new object[] { 2000 }));
				}
				if (value < this.m_WarningLevelItems)
				{
					this.m_WarningLevelItems = (uint)(value * 0.6);
					ULS.SendTraceTag(880373090U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, SPResource.GetString("LargeListLimitAndWarningNotMatch", new object[0]));
				}
				this.m_MaximumResultSet = value;
				ULS.SendTraceTag(963196784U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, SPResource.GetString("LargeListSetMaxResultSet", new object[] { value }));
			}
		}

		// Token: 0x17001B61 RID: 7009
		// (get) Token: 0x06006127 RID: 24871 RVA: 0x002DEB0E File Offset: 0x002DCD0E
		// (set) Token: 0x06006128 RID: 24872 RVA: 0x002DEB18 File Offset: 0x002DCD18
		public uint MaximumResultSetOverride
		{
			get
			{
				return this.m_MaximumResultSetOverride;
			}
			set
			{
				if (value > 2147483647U)
				{
					value = 2147483647U;
				}
				this.m_MaximumResultSetOverride = value;
				ULS.SendTraceTag(1651258987U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, SPResource.GetString("LargeListSetMaxResultSetOverride", new object[] { value }));
			}
		}

		// Token: 0x17001B62 RID: 7010
		// (get) Token: 0x06006129 RID: 24873 RVA: 0x002DEB67 File Offset: 0x002DCD67
		// (set) Token: 0x0600612A RID: 24874 RVA: 0x002DEB70 File Offset: 0x002DCD70
		public uint WarningLevelItems
		{
			get
			{
				return this.m_WarningLevelItems;
			}
			set
			{
				if (value > 2147483647U)
				{
					value = 2147483647U;
				}
				if (value > this.m_MaximumResultSet)
				{
					if (value < 1288490188U)
					{
						this.m_MaximumResultSet = (uint)(value / 0.6);
					}
					else
					{
						this.m_MaximumResultSet = 2147483647U;
					}
					ULS.SendTraceTag(880373095U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, SPResource.GetString("LargeListLimitAndWarningNotMatch", new object[0]));
				}
				this.m_WarningLevelItems = value;
				ULS.SendTraceTag(963196785U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, SPResource.GetString("LargeListSetWarningLevel", new object[] { value }));
			}
		}

		// Token: 0x17001B63 RID: 7011
		// (get) Token: 0x0600612B RID: 24875 RVA: 0x002DEC12 File Offset: 0x002DCE12
		// (set) Token: 0x0600612C RID: 24876 RVA: 0x002DEC1A File Offset: 0x002DCE1A
		internal uint InternalMaximumResultSet
		{
			get
			{
				return this.m_MaximumResultSet;
			}
			set
			{
				this.m_MaximumResultSet = value;
				this.m_WarningLevelItems = (uint)(value * 0.6);
			}
		}

		// Token: 0x17001B64 RID: 7012
		// (get) Token: 0x0600612D RID: 24877 RVA: 0x002DEC37 File Offset: 0x002DCE37
		public uint StartHourInUTC
		{
			get
			{
				return this.m_StartHour;
			}
		}

		// Token: 0x17001B65 RID: 7013
		// (get) Token: 0x0600612E RID: 24878 RVA: 0x002DEC3F File Offset: 0x002DCE3F
		public uint StartMinutesInUTC
		{
			get
			{
				return this.m_StartMinute;
			}
		}

		// Token: 0x17001B66 RID: 7014
		// (get) Token: 0x0600612F RID: 24879 RVA: 0x002DEC47 File Offset: 0x002DCE47
		// (set) Token: 0x06006130 RID: 24880 RVA: 0x002DEC4F File Offset: 0x002DCE4F
		public uint DurationHour
		{
			get
			{
				return this.m_DurationHour;
			}
			set
			{
				this.m_DurationHour = value;
			}
		}

		// Token: 0x17001B67 RID: 7015
		// (get) Token: 0x06006131 RID: 24881 RVA: 0x002DEC58 File Offset: 0x002DCE58
		// (set) Token: 0x06006132 RID: 24882 RVA: 0x002DEC60 File Offset: 0x002DCE60
		public bool UnthrottledWindowEnabled
		{
			get
			{
				return this.m_UnthrottledWindowEnabled;
			}
			set
			{
				this.m_UnthrottledWindowEnabled = value;
				ULS.SendTraceTag(963196786U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, SPResource.GetString("LargeListEnableUnthrottledWindow", new object[] { value }));
			}
		}

		// Token: 0x17001B68 RID: 7016
		// (get) Token: 0x06006133 RID: 24883 RVA: 0x002DECA0 File Offset: 0x002DCEA0
		// (set) Token: 0x06006134 RID: 24884 RVA: 0x002DECA8 File Offset: 0x002DCEA8
		public bool AllowOMOverride
		{
			get
			{
				return this.m_AllowOMOverride;
			}
			set
			{
				this.m_AllowOMOverride = value;
				ULS.SendTraceTag(963196787U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, SPResource.GetString("LargeListSetAllowOMOverride", new object[] { value }));
			}
		}

		// Token: 0x17001B69 RID: 7017
		// (get) Token: 0x06006135 RID: 24885 RVA: 0x002DECE8 File Offset: 0x002DCEE8
		// (set) Token: 0x06006136 RID: 24886 RVA: 0x002DECF0 File Offset: 0x002DCEF0
		public uint MaxUniquePermScopesPerList
		{
			get
			{
				return this.m_MaxUniqueScopesPerList;
			}
			set
			{
				if (value > 2147483647U)
				{
					value = 2147483647U;
				}
				this.m_MaxUniqueScopesPerList = value;
			}
		}

		// Token: 0x17001B6A RID: 7018
		// (get) Token: 0x06006137 RID: 24887 RVA: 0x002DED08 File Offset: 0x002DCF08
		// (set) Token: 0x06006138 RID: 24888 RVA: 0x002DED10 File Offset: 0x002DCF10
		public uint MaximumQueryLookupFields
		{
			get
			{
				return this.m_MaximumQueryLookupFields;
			}
			set
			{
				if (value > 2147483647U)
				{
					value = 2147483647U;
				}
				this.m_MaximumQueryLookupFields = value;
			}
		}

		// Token: 0x17001B6B RID: 7019
		// (get) Token: 0x06006139 RID: 24889 RVA: 0x002DED28 File Offset: 0x002DCF28
		// (set) Token: 0x0600613A RID: 24890 RVA: 0x002DED30 File Offset: 0x002DCF30
		public uint MaximumListItemRowStorage
		{
			get
			{
				return this.m_MaximumListItemRowStorage;
			}
			set
			{
				if (value > 2147483647U)
				{
					value = 2147483647U;
				}
				this.m_MaximumListItemRowStorage = value;
			}
		}

		// Token: 0x0600613B RID: 24891 RVA: 0x002DED48 File Offset: 0x002DCF48
		public SPLargeListThrottleSettings()
		{
		}

		// Token: 0x0600613C RID: 24892 RVA: 0x002DEDA0 File Offset: 0x002DCFA0
		internal SPLargeListThrottleSettings(SPPersistedObject parent)
			: base(string.Empty, parent)
		{
		}

		// Token: 0x0600613D RID: 24893 RVA: 0x002DEDFC File Offset: 0x002DCFFC
		public bool IsInUnthrottledWindow(DateTime timeStamp)
		{
			if (!this.UnthrottledWindowEnabled)
			{
				return false;
			}
			DateTime dateTime = timeStamp.ToUniversalTime();
			DateTime utcstartTime = this.GetUTCStartTime(timeStamp);
			DateTime dateTime2 = utcstartTime.AddHours(this.m_DurationHour);
			bool flag;
			if (DateTime.Compare(dateTime, utcstartTime) < 0)
			{
				DateTime dateTime3 = dateTime2.Subtract(TimeSpan.FromDays(1.0));
				flag = DateTime.Compare(dateTime, dateTime3) < 0;
			}
			else
			{
				flag = DateTime.Compare(dateTime, dateTime2) < 0;
			}
			return flag;
		}

		// Token: 0x0600613E RID: 24894 RVA: 0x002DEE70 File Offset: 0x002DD070
		public bool IsInUnthrottledWindowNow()
		{
			return this.IsInUnthrottledWindow(DateTime.Now);
		}

		// Token: 0x0600613F RID: 24895 RVA: 0x002DEE80 File Offset: 0x002DD080
		public void SetValues(uint hour, uint minute, uint duration, SPTimeZone zone)
		{
			if (hour > 23U)
			{
				throw new ArgumentOutOfRangeException(SPResource.GetString("UnthrottleWindowHourOutOfRange", new object[0]));
			}
			if (minute > 59U)
			{
				throw new ArgumentOutOfRangeException(SPResource.GetString("UnthrottleWindowMinuteOutOfRange", new object[0]));
			}
			if (duration > 24U)
			{
				throw new ArgumentOutOfRangeException(SPResource.GetString("UnthrottleWindowDurationOutOfRange", new object[0]));
			}
			ULS.SendTraceTag(963196788U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, SPResource.GetString("LargeListSetUnthrottledWindow", new object[] { hour, minute, duration }));
			DateTime dateTime = DateTime.Today.AddHours(hour).AddMinutes(minute);
			DateTime dateTime2 = zone.LocalTimeToUTC(dateTime);
			this.m_StartHour = (uint)dateTime2.Hour;
			this.m_StartMinute = (uint)dateTime2.Minute;
			this.m_DurationHour = duration;
		}

		// Token: 0x06006140 RID: 24896 RVA: 0x002DEF64 File Offset: 0x002DD164
		public void SetValues(uint hour, uint minute, uint duration, TimeZone zone)
		{
			if (hour > 23U)
			{
				throw new ArgumentOutOfRangeException("The parameter hour is out of range. It should be between 0 and 23");
			}
			if (minute > 59U)
			{
				throw new ArgumentOutOfRangeException("The parameter minute is out of range. It should be between 0 to 59");
			}
			if (duration > 24U)
			{
				throw new ArgumentOutOfRangeException("The parameter minute is out of range. It should be between from 0 to 24");
			}
			ULS.SendTraceTag(963196789U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, SPResource.GetString("LargeListSetUnthrottledWindow", new object[] { hour, minute, duration }));
			DateTime dateTime = DateTime.Today.AddHours(hour).AddMinutes(minute);
			DateTime dateTime2 = zone.ToUniversalTime(dateTime);
			this.m_StartHour = (uint)dateTime2.Hour;
			this.m_StartMinute = (uint)dateTime2.Minute;
			this.m_DurationHour = duration;
		}

		// Token: 0x06006141 RID: 24897 RVA: 0x002DF028 File Offset: 0x002DD228
		public DateTime GetTodayStartTime(SPTimeZone zone)
		{
			DateTime utcstartTime = this.GetUTCStartTime(DateTime.Now);
			return zone.UTCToLocalTime(utcstartTime);
		}

		// Token: 0x06006142 RID: 24898 RVA: 0x002DF048 File Offset: 0x002DD248
		internal DateTime GetUTCStartTime(DateTime timeStamp)
		{
			DateTime dateTime = timeStamp.ToUniversalTime();
			DateTime dateTime2 = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, (int)this.m_StartHour, (int)this.m_StartMinute, 0, DateTimeKind.Utc);
			return dateTime2;
		}

		// Token: 0x06006143 RID: 24899 RVA: 0x002DF088 File Offset: 0x002DD288
		internal static SPLargeListThrottleSettings EnsureDefaultSettings(SPPersistedObject parent)
		{
			if (parent != null)
			{
				SPLargeListThrottleSettings splargeListThrottleSettings = new SPLargeListThrottleSettings(parent);
				SPWebApplication spwebApplication = parent as SPWebApplication;
				if (spwebApplication != null)
				{
					if (spwebApplication.DefaultTimeZone >= 0)
					{
						splargeListThrottleSettings.SetValues(22U, 0U, 0U, new SPTimeZone((ushort)spwebApplication.DefaultTimeZone));
					}
					else
					{
						splargeListThrottleSettings.SetValues(22U, 0U, 0U, TimeZone.CurrentTimeZone);
					}
				}
				splargeListThrottleSettings.Update(true);
				return splargeListThrottleSettings;
			}
			return null;
		}

		// Token: 0x06006144 RID: 24900 RVA: 0x002DF0F0 File Offset: 0x002DD2F0
		public uint StartHourInTimeZone(SPTimeZone zone)
		{
			return (uint)this.GetTodayStartTime(zone).Hour;
		}

		// Token: 0x06006145 RID: 24901 RVA: 0x002DF10C File Offset: 0x002DD30C
		public uint StartMinuteInTimeZone(SPTimeZone zone)
		{
			return (uint)this.GetTodayStartTime(zone).Minute;
		}

		// Token: 0x06006146 RID: 24902 RVA: 0x002DF128 File Offset: 0x002DD328
		public uint StartHourInTimeZone(TimeZone zone)
		{
			DateTime utcstartTime = this.GetUTCStartTime(DateTime.Now);
			return (uint)zone.ToLocalTime(utcstartTime).Hour;
		}

		// Token: 0x06006147 RID: 24903 RVA: 0x002DF150 File Offset: 0x002DD350
		public uint StartMinuteInTimeZone(TimeZone zone)
		{
			DateTime utcstartTime = this.GetUTCStartTime(DateTime.Now);
			return (uint)zone.ToLocalTime(utcstartTime).Minute;
		}

		// Token: 0x04003A29 RID: 14889
		[Persisted]
		private uint m_MaximumResultSet = 5000U;

		// Token: 0x04003A2A RID: 14890
		[Persisted]
		private uint m_MaximumResultSetOverride = 20000U;

		// Token: 0x04003A2B RID: 14891
		[Persisted]
		private uint m_WarningLevelItems = 3000U;

		// Token: 0x04003A2C RID: 14892
		[Persisted]
		private bool m_UnthrottledWindowEnabled;

		// Token: 0x04003A2D RID: 14893
		[Persisted]
		private uint m_StartHour;

		// Token: 0x04003A2E RID: 14894
		[Persisted]
		private uint m_StartMinute;

		// Token: 0x04003A2F RID: 14895
		[Persisted]
		private uint m_DurationHour;

		// Token: 0x04003A30 RID: 14896
		[Persisted]
		private bool m_AllowOMOverride = true;

		// Token: 0x04003A31 RID: 14897
		[Persisted]
		private uint m_MaximumQueryLookupFields = 12U;

		// Token: 0x04003A32 RID: 14898
		[Persisted]
		private uint m_MaximumListItemRowStorage = 1U;

		// Token: 0x04003A33 RID: 14899
		[Persisted]
		private uint m_MaxUniqueScopesPerList = 50000U;
	}
}
