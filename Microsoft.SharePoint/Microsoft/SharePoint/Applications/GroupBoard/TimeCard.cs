using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;

namespace Microsoft.SharePoint.Applications.GroupBoard
{
	// Token: 0x020034DE RID: 13534
	internal sealed class TimeCard : ITimeCard
	{
		// Token: 0x1700A244 RID: 41540
		// (get) Token: 0x0601F8DD RID: 129245 RVA: 0x00AF5B82 File Offset: 0x00AF3D82
		// (set) Token: 0x0601F8DE RID: 129246 RVA: 0x00AF5B8A File Offset: 0x00AF3D8A
		public ITimeCardSettings Settings
		{
			get
			{
				return this.m_settings;
			}
			set
			{
				this.m_settings = value;
			}
		}

		// Token: 0x0601F8DF RID: 129247 RVA: 0x00AF5B93 File Offset: 0x00AF3D93
		public TimeCard(SPList tcList, IHolidays holidays, ITimeCardSettings settings, SPQuery query)
		{
			this.m_query = query;
			this.m_tcList = tcList;
			this.m_holidays = holidays;
			this.m_settings = settings;
		}

		// Token: 0x1700A245 RID: 41541
		// (get) Token: 0x0601F8E0 RID: 129248 RVA: 0x00AF5BB8 File Offset: 0x00AF3DB8
		private Dictionary<DateTime, SPItem> TimeCardItems
		{
			get
			{
				GroupBoardUtility.Assert(this.m_setup);
				return this.m_timeCardItems;
			}
		}

		// Token: 0x0601F8E1 RID: 129249 RVA: 0x00AF5BCB File Offset: 0x00AF3DCB
		public bool ItemCreated(DateTime date)
		{
			return this.TimeCardItems.ContainsKey(date);
		}

		// Token: 0x0601F8E2 RID: 129250 RVA: 0x00AF5BD9 File Offset: 0x00AF3DD9
		public SPItem GetItem(DateTime date)
		{
			if (this.ItemCreated(date))
			{
				return this.TimeCardItems[date];
			}
			return this.CreateItem(date);
		}

		// Token: 0x0601F8E3 RID: 129251 RVA: 0x00AF5BF8 File Offset: 0x00AF3DF8
		public void Setup()
		{
			this.m_setup = true;
			this.m_timeCardItems = new Dictionary<DateTime, SPItem>();
			SPQuery query = this.m_query;
			SPListItemCollection items = this.m_tcList.GetItems(query);
			foreach (object obj in items)
			{
				SPListItem splistItem = (SPListItem)obj;
				this.m_timeCardItems[(DateTime)splistItem["Date"]] = splistItem;
			}
		}

		// Token: 0x0601F8E4 RID: 129252 RVA: 0x00AF5C8C File Offset: 0x00AF3E8C
		public SPItem CreateItem(DateTime date)
		{
			SPItem spitem = this.m_tcList.AddItem();
			spitem["UserName"] = GroupBoardUtility.LogonUser;
			spitem["Date"] = date;
			spitem["DayOfWeek"] = date.ToString("ddd", CultureInfo.CurrentCulture.DateTimeFormat);
			spitem["Break"] = this.Settings.RestTimeUnit;
			this.TimeCardItems[date] = spitem;
			return spitem;
		}

		// Token: 0x1700A246 RID: 41542
		// (get) Token: 0x0601F8E5 RID: 129253 RVA: 0x00AF5D0C File Offset: 0x00AF3F0C
		public string Now
		{
			get
			{
				return DateTime.Now.ToString("HH:mm", CultureInfo.CurrentCulture);
			}
		}

		// Token: 0x0601F8E6 RID: 129254 RVA: 0x00AF5D30 File Offset: 0x00AF3F30
		public bool IsHoliday(DateTime date)
		{
			return this.m_holidays.IsHoliday(date) || this.Settings.IsNonWorkingDay((int)date.DayOfWeek);
		}

		// Token: 0x1700A247 RID: 41543
		// (get) Token: 0x0601F8E7 RID: 129255 RVA: 0x00AF5D54 File Offset: 0x00AF3F54
		public string DefaultBreakTime
		{
			get
			{
				return this.Settings.RestTimeUnit;
			}
		}

		// Token: 0x1700A248 RID: 41544
		// (get) Token: 0x0601F8E8 RID: 129256 RVA: 0x00AF5D61 File Offset: 0x00AF3F61
		public string DefaultViewUrl
		{
			get
			{
				return this.m_tcList.DefaultViewUrl;
			}
		}

		// Token: 0x0601F8E9 RID: 129257 RVA: 0x00AF5D6E File Offset: 0x00AF3F6E
		public bool DoesUserHavePermission()
		{
			return this.m_tcList.DoesUserHavePermissions(SPBasePermissions.AddListItems | SPBasePermissions.EditListItems);
		}

		// Token: 0x04019DF0 RID: 105968
		private SPList m_tcList;

		// Token: 0x04019DF1 RID: 105969
		private ITimeCardSettings m_settings;

		// Token: 0x04019DF2 RID: 105970
		private IHolidays m_holidays;

		// Token: 0x04019DF3 RID: 105971
		private SPQuery m_query;

		// Token: 0x04019DF4 RID: 105972
		private Dictionary<DateTime, SPItem> m_timeCardItems;

		// Token: 0x04019DF5 RID: 105973
		private bool m_setup;
	}
}
