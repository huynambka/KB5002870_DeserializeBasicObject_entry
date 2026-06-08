using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023B8 RID: 9144
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPCalendarItem : ISPCalendarItem, IComparable
	{
		// Token: 0x0601670C RID: 91916 RVA: 0x008958FC File Offset: 0x00893AFC
		public SPCalendarItem()
		{
		}

		// Token: 0x0601670D RID: 91917 RVA: 0x0089598C File Offset: 0x00893B8C
		public SPCalendarItem(int calendarType, DateTime startDate, DateTime endDate, bool hasEndDate, bool bAllDayEvent, string title, string itemID, string desc, string location, bool bRecurrence, bool bRecurrenceExc, string workspaceLink, string dispFormUrl, string direction)
		{
			this.m_calendarType = calendarType;
			this.m_startDate = startDate;
			this.m_endDate = endDate;
			this.m_bEndDate = hasEndDate;
			this.m_bAllDayEvent = bAllDayEvent;
			this.m_title = title;
			this.m_itemID = itemID;
			this.m_desc = desc;
			this.m_location = location;
			this.m_bRecurrence = bRecurrence;
			this.m_bRecurrenceException = bRecurrenceExc;
			this.m_workspaceLink = SPHttpUtility.UrlPathEncodeEx(workspaceLink, true);
			if (dispFormUrl != null && SPUrlUtility.IsUrlRelative(dispFormUrl))
			{
				this.m_dispFormUrl = SPHttpUtility.UrlPathEncodeEx(dispFormUrl, true);
			}
			this.m_direction = direction;
		}

		// Token: 0x17006B83 RID: 27523
		// (get) Token: 0x0601670E RID: 91918 RVA: 0x00895AA1 File Offset: 0x00893CA1
		// (set) Token: 0x0601670F RID: 91919 RVA: 0x00895AA9 File Offset: 0x00893CA9
		public string BackgroundColorClassName
		{
			get
			{
				return this.m_bgcolor;
			}
			set
			{
				this.m_bgcolor = value;
			}
		}

		// Token: 0x17006B84 RID: 27524
		// (get) Token: 0x06016710 RID: 91920 RVA: 0x00895AB2 File Offset: 0x00893CB2
		// (set) Token: 0x06016711 RID: 91921 RVA: 0x00895ABA File Offset: 0x00893CBA
		public int CalendarType
		{
			get
			{
				return this.m_calendarType;
			}
			set
			{
				this.m_calendarType = value;
			}
		}

		// Token: 0x17006B85 RID: 27525
		// (get) Token: 0x06016712 RID: 91922 RVA: 0x00895AC3 File Offset: 0x00893CC3
		// (set) Token: 0x06016713 RID: 91923 RVA: 0x00895ACB File Offset: 0x00893CCB
		public DateTime StartDate
		{
			get
			{
				return this.m_startDate;
			}
			set
			{
				this.m_startDate = value;
			}
		}

		// Token: 0x17006B86 RID: 27526
		// (get) Token: 0x06016714 RID: 91924 RVA: 0x00895AD4 File Offset: 0x00893CD4
		// (set) Token: 0x06016715 RID: 91925 RVA: 0x00895ADC File Offset: 0x00893CDC
		public DateTime EndDate
		{
			get
			{
				return this.m_endDate;
			}
			set
			{
				this.m_endDate = value;
			}
		}

		// Token: 0x17006B87 RID: 27527
		// (get) Token: 0x06016716 RID: 91926 RVA: 0x00895AE5 File Offset: 0x00893CE5
		// (set) Token: 0x06016717 RID: 91927 RVA: 0x00895AED File Offset: 0x00893CED
		public bool hasEndDate
		{
			get
			{
				return this.m_bEndDate;
			}
			set
			{
				this.m_bEndDate = value;
			}
		}

		// Token: 0x17006B88 RID: 27528
		// (get) Token: 0x06016718 RID: 91928 RVA: 0x00895AF6 File Offset: 0x00893CF6
		// (set) Token: 0x06016719 RID: 91929 RVA: 0x00895AFE File Offset: 0x00893CFE
		public bool IsAllDayEvent
		{
			get
			{
				return this.m_bAllDayEvent;
			}
			set
			{
				this.m_bAllDayEvent = value;
			}
		}

		// Token: 0x17006B89 RID: 27529
		// (get) Token: 0x0601671A RID: 91930 RVA: 0x00895B07 File Offset: 0x00893D07
		// (set) Token: 0x0601671B RID: 91931 RVA: 0x00895B0F File Offset: 0x00893D0F
		public bool IsRecurrence
		{
			get
			{
				return this.m_bRecurrence;
			}
			set
			{
				this.m_bRecurrence = value;
			}
		}

		// Token: 0x17006B8A RID: 27530
		// (get) Token: 0x0601671C RID: 91932 RVA: 0x00895B18 File Offset: 0x00893D18
		// (set) Token: 0x0601671D RID: 91933 RVA: 0x00895B20 File Offset: 0x00893D20
		public bool IsRecurrenceException
		{
			get
			{
				return this.m_bRecurrenceException;
			}
			set
			{
				this.m_bRecurrenceException = value;
			}
		}

		// Token: 0x17006B8B RID: 27531
		// (get) Token: 0x0601671E RID: 91934 RVA: 0x00895B29 File Offset: 0x00893D29
		// (set) Token: 0x0601671F RID: 91935 RVA: 0x00895B4F File Offset: 0x00893D4F
		public string Title
		{
			get
			{
				if (!string.IsNullOrEmpty(this.m_title))
				{
					return this.m_title;
				}
				return SPResource.GetString("NoTitle", new object[0]);
			}
			set
			{
				this.m_title = value;
			}
		}

		// Token: 0x17006B8C RID: 27532
		// (get) Token: 0x06016720 RID: 91936 RVA: 0x00895B58 File Offset: 0x00893D58
		// (set) Token: 0x06016721 RID: 91937 RVA: 0x00895B60 File Offset: 0x00893D60
		public string ItemID
		{
			get
			{
				return this.m_itemID;
			}
			set
			{
				this.m_itemID = value;
			}
		}

		// Token: 0x17006B8D RID: 27533
		// (get) Token: 0x06016722 RID: 91938 RVA: 0x00895B69 File Offset: 0x00893D69
		// (set) Token: 0x06016723 RID: 91939 RVA: 0x00895B71 File Offset: 0x00893D71
		public string Location
		{
			get
			{
				return this.m_location;
			}
			set
			{
				this.m_location = value;
			}
		}

		// Token: 0x17006B8E RID: 27534
		// (get) Token: 0x06016724 RID: 91940 RVA: 0x00895B7A File Offset: 0x00893D7A
		// (set) Token: 0x06016725 RID: 91941 RVA: 0x00895B82 File Offset: 0x00893D82
		public string Description
		{
			get
			{
				return this.m_desc;
			}
			set
			{
				this.m_desc = value;
			}
		}

		// Token: 0x17006B8F RID: 27535
		// (get) Token: 0x06016726 RID: 91942 RVA: 0x00895B8B File Offset: 0x00893D8B
		// (set) Token: 0x06016727 RID: 91943 RVA: 0x00895B93 File Offset: 0x00893D93
		public string WorkSpaceLink
		{
			get
			{
				return this.m_workspaceLink;
			}
			set
			{
				this.m_workspaceLink = SPHttpUtility.UrlPathEncodeEx(value, true);
			}
		}

		// Token: 0x17006B90 RID: 27536
		// (get) Token: 0x06016728 RID: 91944 RVA: 0x00895BA2 File Offset: 0x00893DA2
		// (set) Token: 0x06016729 RID: 91945 RVA: 0x00895BAA File Offset: 0x00893DAA
		public string DisplayFormUrl
		{
			get
			{
				return this.m_dispFormUrl;
			}
			set
			{
				if (SPUrlUtility.IsUrlRelative(value))
				{
					this.m_dispFormUrl = SPHttpUtility.UrlPathEncodeEx(value, true);
					return;
				}
				throw new ArgumentException(SPResource.GetString("UrlIsNotSafe", new object[0]));
			}
		}

		// Token: 0x17006B91 RID: 27537
		// (get) Token: 0x0601672A RID: 91946 RVA: 0x00895BD7 File Offset: 0x00893DD7
		// (set) Token: 0x0601672B RID: 91947 RVA: 0x00895BDF File Offset: 0x00893DDF
		public string Direction
		{
			get
			{
				return this.m_direction;
			}
			set
			{
				this.m_direction = value;
			}
		}

		// Token: 0x17006B92 RID: 27538
		// (get) Token: 0x0601672C RID: 91948 RVA: 0x00895BE8 File Offset: 0x00893DE8
		// (set) Token: 0x0601672D RID: 91949 RVA: 0x00895BF0 File Offset: 0x00893DF0
		internal string Permissions { get; set; }

		// Token: 0x0601672E RID: 91950 RVA: 0x00895BFC File Offset: 0x00893DFC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public int CompareTo(object obj)
		{
			SPCalendarItem spcalendarItem = (SPCalendarItem)obj;
			if (!(spcalendarItem != null))
			{
				throw new ArgumentException("object is not a SPCalendarItem");
			}
			if (this.StartDate > spcalendarItem.StartDate)
			{
				return 1;
			}
			if (this.StartDate == spcalendarItem.StartDate)
			{
				return 0;
			}
			return -1;
		}

		// Token: 0x0601672F RID: 91951 RVA: 0x00895C4F File Offset: 0x00893E4F
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override bool Equals(object obj)
		{
			return obj is SPCalendarItem && this.CompareTo(obj) == 0;
		}

		// Token: 0x06016730 RID: 91952 RVA: 0x00895C68 File Offset: 0x00893E68
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override int GetHashCode()
		{
			return this.StartDate.Year + this.StartDate.Month + this.StartDate.Day;
		}

		// Token: 0x06016731 RID: 91953 RVA: 0x00895CA1 File Offset: 0x00893EA1
		public static bool operator <(SPCalendarItem obj1, SPCalendarItem obj2)
		{
			if (obj1 == null)
			{
				throw new ArgumentException(SPResource.GetString("SPCalendarItemExceptionText", new object[0]));
			}
			return obj1.CompareTo(obj2) < 0;
		}

		// Token: 0x06016732 RID: 91954 RVA: 0x00895CCC File Offset: 0x00893ECC
		public static bool operator >(SPCalendarItem obj1, SPCalendarItem obj2)
		{
			if (obj1 == null)
			{
				throw new ArgumentException(SPResource.GetString("SPCalendarItemExceptionText", new object[0]));
			}
			return obj1.CompareTo(obj2) > 0;
		}

		// Token: 0x06016733 RID: 91955 RVA: 0x00895CF7 File Offset: 0x00893EF7
		public static bool operator ==(SPCalendarItem obj1, SPCalendarItem obj2)
		{
			if (obj1 == null)
			{
				throw new ArgumentException(SPResource.GetString("SPCalendarItemExceptionText", new object[0]));
			}
			return obj1.CompareTo(obj2) == 0;
		}

		// Token: 0x06016734 RID: 91956 RVA: 0x00895D22 File Offset: 0x00893F22
		public static bool operator !=(SPCalendarItem obj1, SPCalendarItem obj2)
		{
			if (obj1 == null)
			{
				throw new ArgumentException(SPResource.GetString("SPCalendarItemExceptionText", new object[0]));
			}
			return obj1.CompareTo(obj2) != 0;
		}

		// Token: 0x0400E5A0 RID: 58784
		private int m_calendarType = 1;

		// Token: 0x0400E5A1 RID: 58785
		private DateTime m_startDate = DateTime.UtcNow;

		// Token: 0x0400E5A2 RID: 58786
		private DateTime m_endDate = DateTime.UtcNow;

		// Token: 0x0400E5A3 RID: 58787
		private bool m_bEndDate = true;

		// Token: 0x0400E5A4 RID: 58788
		private bool m_bAllDayEvent;

		// Token: 0x0400E5A5 RID: 58789
		private bool m_bRecurrence;

		// Token: 0x0400E5A6 RID: 58790
		private bool m_bRecurrenceException;

		// Token: 0x0400E5A7 RID: 58791
		private string m_title = string.Empty;

		// Token: 0x0400E5A8 RID: 58792
		private string m_itemID = string.Empty;

		// Token: 0x0400E5A9 RID: 58793
		private string m_desc = string.Empty;

		// Token: 0x0400E5AA RID: 58794
		private string m_location = string.Empty;

		// Token: 0x0400E5AB RID: 58795
		private string m_workspaceLink = string.Empty;

		// Token: 0x0400E5AC RID: 58796
		private string m_dispFormUrl = string.Empty;

		// Token: 0x0400E5AD RID: 58797
		private string m_direction = string.Empty;

		// Token: 0x0400E5AE RID: 58798
		private string m_bgcolor = "ms-cal-defaultbgcolor";
	}
}
