using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000934 RID: 2356
	public sealed class SPMaintenanceWindow : SPAutoSerializingObject
	{
		// Token: 0x17001B99 RID: 7065
		// (get) Token: 0x060061D0 RID: 25040 RVA: 0x002E252C File Offset: 0x002E072C
		// (set) Token: 0x060061D1 RID: 25041 RVA: 0x002E253C File Offset: 0x002E073C
		public DateTime MaintenanceStartDate
		{
			get
			{
				return DateTime.SpecifyKind(this.m_maintenanceStartDate, DateTimeKind.Utc);
			}
			set
			{
				DateTime dateTime = value.ToUniversalTime();
				if (dateTime >= this.MaintenanceEndDate)
				{
					throw new ArgumentException("MaintenanceStartDate");
				}
				this.m_maintenanceStartDate = dateTime;
			}
		}

		// Token: 0x17001B9A RID: 7066
		// (get) Token: 0x060061D2 RID: 25042 RVA: 0x002E2571 File Offset: 0x002E0771
		// (set) Token: 0x060061D3 RID: 25043 RVA: 0x002E2580 File Offset: 0x002E0780
		public DateTime MaintenanceEndDate
		{
			get
			{
				return DateTime.SpecifyKind(this.m_maintenanceEndDate, DateTimeKind.Utc);
			}
			set
			{
				DateTime dateTime = value.ToUniversalTime();
				if (dateTime < this.MaintenanceStartDate)
				{
					throw new ArgumentException("MaintenanceEndDate");
				}
				this.m_maintenanceEndDate = dateTime;
			}
		}

		// Token: 0x17001B9B RID: 7067
		// (get) Token: 0x060061D4 RID: 25044 RVA: 0x002E25B5 File Offset: 0x002E07B5
		// (set) Token: 0x060061D5 RID: 25045 RVA: 0x002E25BD File Offset: 0x002E07BD
		public TimeSpan Duration
		{
			get
			{
				return this.m_Duration;
			}
			set
			{
				this.m_Duration = value;
			}
		}

		// Token: 0x17001B9C RID: 7068
		// (get) Token: 0x060061D6 RID: 25046 RVA: 0x002E25C6 File Offset: 0x002E07C6
		// (set) Token: 0x060061D7 RID: 25047 RVA: 0x002E25D4 File Offset: 0x002E07D4
		public DateTime NotificationStartDate
		{
			get
			{
				return DateTime.SpecifyKind(this.m_notificationStartDate, DateTimeKind.Utc);
			}
			set
			{
				DateTime dateTime = value.ToUniversalTime();
				if (dateTime >= this.NotificationEndDate)
				{
					throw new ArgumentException("NotificationStartDate");
				}
				this.m_notificationStartDate = dateTime;
			}
		}

		// Token: 0x17001B9D RID: 7069
		// (get) Token: 0x060061D8 RID: 25048 RVA: 0x002E2609 File Offset: 0x002E0809
		// (set) Token: 0x060061D9 RID: 25049 RVA: 0x002E2618 File Offset: 0x002E0818
		public DateTime NotificationEndDate
		{
			get
			{
				return DateTime.SpecifyKind(this.m_notificationEndDate, DateTimeKind.Utc);
			}
			set
			{
				DateTime dateTime = value.ToUniversalTime();
				if (dateTime < this.NotificationStartDate)
				{
					throw new ArgumentException("NotificationEndDate");
				}
				this.m_notificationEndDate = dateTime;
			}
		}

		// Token: 0x17001B9E RID: 7070
		// (get) Token: 0x060061DA RID: 25050 RVA: 0x002E264D File Offset: 0x002E084D
		// (set) Token: 0x060061DB RID: 25051 RVA: 0x002E2655 File Offset: 0x002E0855
		public SPMaintenanceWindowType MaintenanceType
		{
			get
			{
				return this.m_type;
			}
			set
			{
				this.m_type = value;
			}
		}

		// Token: 0x17001B9F RID: 7071
		// (get) Token: 0x060061DC RID: 25052 RVA: 0x002E265E File Offset: 0x002E085E
		// (set) Token: 0x060061DD RID: 25053 RVA: 0x002E2666 File Offset: 0x002E0866
		public string MaintenanceLink
		{
			get
			{
				return this.m_MaintenanceLink;
			}
			set
			{
				this.m_MaintenanceLink = value;
			}
		}

		// Token: 0x060061DE RID: 25054 RVA: 0x002E2670 File Offset: 0x002E0870
		public bool ShouldNotify(DateTime date)
		{
			DateTime dateTime = date.ToUniversalTime();
			return this.NotificationStartDate <= dateTime && dateTime <= this.NotificationEndDate;
		}

		// Token: 0x060061DF RID: 25055 RVA: 0x002E26A1 File Offset: 0x002E08A1
		public SPMaintenanceWindow()
		{
		}

		// Token: 0x060061E0 RID: 25056 RVA: 0x002E26AC File Offset: 0x002E08AC
		public SPMaintenanceWindow(SPMaintenanceWindowType type, DateTime maintenanceStartDate, DateTime maintenanceEndDate, DateTime notificationStartDate, DateTime notificationEndDate, TimeSpan duration, string link)
		{
			this.m_type = type;
			this.m_maintenanceStartDate = maintenanceStartDate.ToUniversalTime();
			this.MaintenanceEndDate = maintenanceEndDate;
			this.m_notificationStartDate = notificationStartDate.ToUniversalTime();
			this.NotificationEndDate = notificationEndDate;
			this.Duration = duration;
			this.MaintenanceLink = link;
		}

		// Token: 0x04003A6A RID: 14954
		[Persisted]
		private SPMaintenanceWindowType m_type;

		// Token: 0x04003A6B RID: 14955
		[Persisted]
		private DateTime m_maintenanceStartDate;

		// Token: 0x04003A6C RID: 14956
		[Persisted]
		private DateTime m_maintenanceEndDate;

		// Token: 0x04003A6D RID: 14957
		[Persisted]
		private DateTime m_notificationStartDate;

		// Token: 0x04003A6E RID: 14958
		[Persisted]
		private DateTime m_notificationEndDate;

		// Token: 0x04003A6F RID: 14959
		[Persisted]
		private string m_MaintenanceLink;

		// Token: 0x04003A70 RID: 14960
		[Persisted]
		private TimeSpan m_Duration;
	}
}
