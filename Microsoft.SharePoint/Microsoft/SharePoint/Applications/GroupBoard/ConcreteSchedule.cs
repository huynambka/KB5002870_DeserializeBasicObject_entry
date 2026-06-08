using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard
{
	// Token: 0x020034D8 RID: 13528
	internal sealed class ConcreteSchedule : ISchedule
	{
		// Token: 0x0601F8AE RID: 129198 RVA: 0x00AF5495 File Offset: 0x00AF3695
		public ConcreteSchedule()
		{
		}

		// Token: 0x0601F8AF RID: 129199 RVA: 0x00AF549D File Offset: 0x00AF369D
		public ConcreteSchedule(SPRegionalSettings region, IHolidays holidays, DateOptions dateOptions)
			: this(region.CalendarType, (int)region.AdjustHijriDays, holidays, dateOptions)
		{
		}

		// Token: 0x0601F8B0 RID: 129200 RVA: 0x00AF54B3 File Offset: 0x00AF36B3
		public ConcreteSchedule(short calType, int hijriAdjustment, IHolidays holidays, DateOptions dateOptions)
		{
			this.m_dateOptions = dateOptions;
			this.m_holidays = holidays;
			this.m_calendarType = calType;
			this.m_hijriAdjustment = hijriAdjustment;
		}

		// Token: 0x1700A237 RID: 41527
		// (get) Token: 0x0601F8B1 RID: 129201 RVA: 0x00AF54D8 File Offset: 0x00AF36D8
		// (set) Token: 0x0601F8B2 RID: 129202 RVA: 0x00AF54FF File Offset: 0x00AF36FF
		public ISimpleDateConverter SimpleDateConverter
		{
			get
			{
				if (this.m_simpleDateConverter == null)
				{
					this.m_simpleDateConverter = new SimpleDateConverter((SPCalendarType)this.m_calendarType, this.m_hijriAdjustment);
				}
				return this.m_simpleDateConverter;
			}
			set
			{
				this.m_simpleDateConverter = value;
			}
		}

		// Token: 0x1700A238 RID: 41528
		// (get) Token: 0x0601F8B3 RID: 129203 RVA: 0x00AF5508 File Offset: 0x00AF3708
		// (set) Token: 0x0601F8B4 RID: 129204 RVA: 0x00AF5510 File Offset: 0x00AF3710
		public IHolidays Holidays
		{
			get
			{
				return this.m_holidays;
			}
			set
			{
				this.m_holidays = value;
			}
		}

		// Token: 0x1700A239 RID: 41529
		// (get) Token: 0x0601F8B5 RID: 129205 RVA: 0x00AF5519 File Offset: 0x00AF3719
		// (set) Token: 0x0601F8B6 RID: 129206 RVA: 0x00AF5534 File Offset: 0x00AF3734
		public SPWeb Web
		{
			get
			{
				if (this.m_web == null)
				{
					this.m_web = GroupBoardUtility.GetSharePointWeb();
				}
				return this.m_web;
			}
			set
			{
				this.m_web = value;
			}
		}

		// Token: 0x0601F8B7 RID: 129207 RVA: 0x00AF5540 File Offset: 0x00AF3740
		public string[] ExpandGroupId(string[] ids)
		{
			List<string> list = new List<string>();
			foreach (string text in ids)
			{
				try
				{
					int num = Convert.ToInt32(text, CultureInfo.InvariantCulture);
					if (this.IsUser(num))
					{
						list.Add(text);
					}
					else
					{
						string[] array = this.GroupOneLevelMembers(num);
						list.AddRange(array);
					}
				}
				catch (ArgumentException)
				{
				}
			}
			return GroupBoardUtility.Unique(list.ToArray());
		}

		// Token: 0x0601F8B8 RID: 129208 RVA: 0x00AF55BC File Offset: 0x00AF37BC
		private bool IsUser(int id)
		{
			return !this.IdOrganizationItemDictionary.Keys.Contains(id);
		}

		// Token: 0x0601F8B9 RID: 129209 RVA: 0x00AF55D2 File Offset: 0x00AF37D2
		private SPGroup GetOrganizationItem(int id)
		{
			return (SPGroup)this.IdOrganizationItemDictionary[id];
		}

		// Token: 0x0601F8BA RID: 129210 RVA: 0x00AF55E8 File Offset: 0x00AF37E8
		private string[] GroupOneLevelMembers(int orgId)
		{
			SPGroup organizationItem = this.GetOrganizationItem(orgId);
			List<string> list = new List<string>();
			foreach (object obj in organizationItem.Users)
			{
				SPUser spuser = (SPUser)obj;
				list.Add(spuser.ID.ToString(CultureInfo.InvariantCulture));
			}
			return list.ToArray();
		}

		// Token: 0x1700A23A RID: 41530
		// (get) Token: 0x0601F8BB RID: 129211 RVA: 0x00AF566C File Offset: 0x00AF386C
		public IDictionary<int, SPPrincipal> IdOrganizationItemDictionary
		{
			get
			{
				if (this.m_idOrganizationItemDictionary == null)
				{
					SPGroupCollection siteGroups = this.Web.SiteGroups;
					this.m_idOrganizationItemDictionary = new Dictionary<int, SPPrincipal>();
					foreach (object obj in siteGroups)
					{
						SPGroup spgroup = (SPGroup)obj;
						this.m_idOrganizationItemDictionary[spgroup.ID] = spgroup;
					}
				}
				return this.m_idOrganizationItemDictionary;
			}
		}

		// Token: 0x0601F8BC RID: 129212 RVA: 0x00AF56F0 File Offset: 0x00AF38F0
		public DateTime NormalizeDate(SimpleDate sDate)
		{
			return this.SimpleDateConverter.ConvertSimpleDate(sDate);
		}

		// Token: 0x0601F8BD RID: 129213 RVA: 0x00AF5700 File Offset: 0x00AF3900
		private DateTime SimpleDateToSystemDate(SimpleDate sDate)
		{
			return this.NormalizeDate(sDate).Date;
		}

		// Token: 0x0601F8BE RID: 129214 RVA: 0x00AF571C File Offset: 0x00AF391C
		public bool IsHoliday(SimpleDate date)
		{
			DateTime dateTime = this.SimpleDateToSystemDate(date);
			return this.Holidays.IsHoliday(dateTime);
		}

		// Token: 0x0601F8BF RID: 129215 RVA: 0x00AF573D File Offset: 0x00AF393D
		public bool IsHoliday(DateTime date)
		{
			return this.Holidays.IsHoliday(date);
		}

		// Token: 0x0601F8C0 RID: 129216 RVA: 0x00AF574C File Offset: 0x00AF394C
		public string HolidayName(SimpleDate date)
		{
			DateTime dateTime = this.SimpleDateToSystemDate(date);
			return this.Holidays.HolidayName(dateTime);
		}

		// Token: 0x0601F8C1 RID: 129217 RVA: 0x00AF5770 File Offset: 0x00AF3970
		public string AllHolidays(SimpleDate date, string stDelimiter)
		{
			DateTime dateTime = this.SimpleDateToSystemDate(date);
			return this.Holidays.AllHolidays(dateTime, stDelimiter);
		}

		// Token: 0x0601F8C2 RID: 129218 RVA: 0x00AF5794 File Offset: 0x00AF3994
		public string AllHolidaysWithCategory(SimpleDate date, string stDelimiter)
		{
			DateTime dateTime = this.SimpleDateToSystemDate(date);
			return this.Holidays.AllHolidaysWithCategory(dateTime, stDelimiter);
		}

		// Token: 0x0601F8C3 RID: 129219 RVA: 0x00AF57B8 File Offset: 0x00AF39B8
		private bool IsDayOfWeek(SimpleDate date, DayOfWeek dow)
		{
			return this.SimpleDateToSystemDate(date).DayOfWeek == dow;
		}

		// Token: 0x0601F8C4 RID: 129220 RVA: 0x00AF57D7 File Offset: 0x00AF39D7
		public bool IsSunday(SimpleDate date)
		{
			return this.IsDayOfWeek(date, DayOfWeek.Sunday);
		}

		// Token: 0x0601F8C5 RID: 129221 RVA: 0x00AF57E1 File Offset: 0x00AF39E1
		public bool IsSaturday(SimpleDate date)
		{
			return this.IsDayOfWeek(date, DayOfWeek.Saturday);
		}

		// Token: 0x0601F8C6 RID: 129222 RVA: 0x00AF57EC File Offset: 0x00AF39EC
		public void DataBind(SPCalendarItemContainer container, bool time24)
		{
			ISPCalendarItem ispcalendarItem = container.DataItem as ISPCalendarItem;
			container.DateTimeString = this.m_dateOptions.GetTimeString(time24, ispcalendarItem.StartDate, ispcalendarItem.EndDate, SPResource.GetString("SRItemDateFormat", new object[0]));
			container.DataBind();
		}

		// Token: 0x04019DE1 RID: 105953
		private short m_calendarType;

		// Token: 0x04019DE2 RID: 105954
		private int m_hijriAdjustment;

		// Token: 0x04019DE3 RID: 105955
		private IHolidays m_holidays;

		// Token: 0x04019DE4 RID: 105956
		private DateOptions m_dateOptions;

		// Token: 0x04019DE5 RID: 105957
		private ISimpleDateConverter m_simpleDateConverter;

		// Token: 0x04019DE6 RID: 105958
		private SPWeb m_web;

		// Token: 0x04019DE7 RID: 105959
		private IDictionary<int, SPPrincipal> m_idOrganizationItemDictionary;
	}
}
