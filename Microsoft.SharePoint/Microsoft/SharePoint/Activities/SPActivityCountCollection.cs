using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x02000251 RID: 593
	internal sealed class SPActivityCountCollection : SPBaseCollection
	{
		// Token: 0x06001EB6 RID: 7862 RVA: 0x001D16FF File Offset: 0x001CF8FF
		public SPActivityCountCollection(SPList list, SPActivityQuery query)
		{
			this.m_list = list;
			this.m_web = list.ParentWeb;
			this.m_listId = list.ID;
			this.m_scope = SPActivityCountCollection.ActivityQueryScope.List;
			this.BuildCollection(query);
		}

		// Token: 0x17000768 RID: 1896
		public SPActivityCount this[int index]
		{
			get
			{
				this.InitCollection();
				if (index < 0 || index >= this.Count)
				{
					throw new ArgumentOutOfRangeException();
				}
				return this.m_rows[index];
			}
		}

		// Token: 0x17000769 RID: 1897
		// (get) Token: 0x06001EB8 RID: 7864 RVA: 0x001D1762 File Offset: 0x001CF962
		public override int Count
		{
			get
			{
				this.InitCollection();
				return this.m_rows.Count;
			}
		}

		// Token: 0x1700076A RID: 1898
		// (get) Token: 0x06001EB9 RID: 7865 RVA: 0x001D1775 File Offset: 0x001CF975
		public List<SPActivityCount> Rows
		{
			get
			{
				return this.m_rows;
			}
		}

		// Token: 0x1700076B RID: 1899
		// (get) Token: 0x06001EBA RID: 7866 RVA: 0x001D177D File Offset: 0x001CF97D
		internal override bool IsDirty
		{
			get
			{
				return this.m_fIsDirty;
			}
		}

		// Token: 0x1700076C RID: 1900
		// (get) Token: 0x06001EBB RID: 7867 RVA: 0x001D1785 File Offset: 0x001CF985
		internal SPActivityToken LastActivityToken
		{
			get
			{
				return this.m_lastActivityToken;
			}
		}

		// Token: 0x1700076D RID: 1901
		// (get) Token: 0x06001EBC RID: 7868 RVA: 0x001D178D File Offset: 0x001CF98D
		internal SPActivityCountCollection.ActivityQueryScope Scope
		{
			get
			{
				return this.m_scope;
			}
		}

		// Token: 0x06001EBD RID: 7869 RVA: 0x001D1795 File Offset: 0x001CF995
		internal override object ItemAtIndex(int rowIndex)
		{
			return this[rowIndex];
		}

		// Token: 0x06001EBE RID: 7870 RVA: 0x001D179E File Offset: 0x001CF99E
		internal override void Undirty()
		{
			this.InitCollection();
		}

		// Token: 0x06001EBF RID: 7871 RVA: 0x001D17A6 File Offset: 0x001CF9A6
		private void BuildCollection(SPActivityQuery query)
		{
			if (query == null)
			{
				throw new ArgumentNullException("query");
			}
			this.m_query = query;
			this.InitCollection();
		}

		// Token: 0x06001EC0 RID: 7872 RVA: 0x001D17C4 File Offset: 0x001CF9C4
		internal static ActivityResourceOutputLevel OutputLevelFromScope(SPActivityCountCollection.ActivityQueryScope scope)
		{
			if (scope == SPActivityCountCollection.ActivityQueryScope.List)
			{
				return ActivityResourceOutputLevel.InList;
			}
			ULS.SendTraceTag(26011072U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unknown scope");
			return ActivityResourceOutputLevel.Hide;
		}

		// Token: 0x06001EC1 RID: 7873 RVA: 0x001D17F0 File Offset: 0x001CF9F0
		private DateTime GetHourFloor(DateTime date)
		{
			date = date.AddMinutes((double)(-(double)date.Minute));
			date = date.AddSeconds((double)(-(double)date.Second));
			date = date.AddMilliseconds((double)(-(double)date.Millisecond));
			return date;
		}

		// Token: 0x06001EC2 RID: 7874 RVA: 0x001D182C File Offset: 0x001CFA2C
		private bool IsSameType(long activityTypeSQL)
		{
			bool flag = false;
			if (activityTypeSQL < 0L)
			{
				flag = (activityTypeSQL & (long)this.m_query.ActivityTypeMaskSQLExternal) != 0L;
			}
			else if (activityTypeSQL > 0L)
			{
				flag = (activityTypeSQL & (long)this.m_query.ActivityTypeMaskSQLInternal) != 0L;
			}
			return flag;
		}

		// Token: 0x06001EC3 RID: 7875 RVA: 0x001D1874 File Offset: 0x001CFA74
		private List<SPActivityCount> AggregateActivitiesFromAccessor(List<SPActivityCount> rows, int top, out SPActivityToken token, out bool reachedFetchLimit)
		{
			List<SPActivityCount> list = new List<SPActivityCount>();
			token = null;
			reachedFetchLimit = false;
			long num = SPActivityAccessor.InvalidActivityId;
			long num2 = SPActivityAccessor.InvalidActivityId;
			DateTime dateTime = SPActivityAccessor.InvalidActivityTime;
			DateTime dateTime2 = SPActivityAccessor.InvalidActivityTime;
			SPActivityToken spactivityToken = null;
			SPActivityToken spactivityToken2 = null;
			if (!SPKillSwitch.IsActivated(ActivityRestUtils.scanLimitBugFix, "12/11/2017", "ScanLimitBugFix") && rows.Count > 0)
			{
				SPActivityCount spactivityCount = rows[rows.Count - 1];
				if (spactivityCount.RowNumber == (long)SPActivityAccessor.ScanLimit)
				{
					spactivityToken2 = new SPActivityToken(spactivityCount.Date, spactivityCount.Id);
					if (!this.IsSameType(spactivityCount.ActivityType))
					{
						this.m_rows.Remove(spactivityCount);
					}
				}
			}
			if (rows.Count > 0)
			{
				num2 = rows[0].Id;
				dateTime = rows[0].Date;
				rows[0].Date = this.GetHourFloor(rows[0].Date);
				list.Add(rows[0]);
			}
			int num3 = 1;
			while (num3 < rows.Count && !reachedFetchLimit)
			{
				num = rows[num3].Id;
				dateTime2 = rows[num3].Date;
				rows[num3].Date = this.GetHourFloor(rows[num3].Date);
				if (rows[num3].Date == list[list.Count - 1].Date)
				{
					list[list.Count - 1].Count++;
				}
				else
				{
					if (SPKillSwitch.IsActivated(ActivityRestUtils.scanLimitBugFix, "12/11/2017", "ScanLimitBugFix"))
					{
						token = new SPActivityToken(dateTime, num2);
					}
					if (list.Count < top)
					{
						list.Add(rows[num3]);
					}
					else
					{
						if (SPKillSwitch.IsActivated(ActivityRestUtils.scanLimitBugFix, "12/11/2017", "ScanLimitBugFix"))
						{
							token = new SPActivityToken(dateTime, num2);
						}
						reachedFetchLimit = true;
					}
				}
				if (!SPKillSwitch.IsActivated(ActivityRestUtils.scanLimitBugFix, "12/11/2017", "ScanLimitBugFix") && reachedFetchLimit)
				{
					spactivityToken = new SPActivityToken(dateTime, num2);
				}
				num2 = num;
				dateTime = dateTime2;
				num3++;
			}
			if (!SPKillSwitch.IsActivated(ActivityRestUtils.scanLimitBugFix, "12/11/2017", "ScanLimitBugFix"))
			{
				token = spactivityToken ?? spactivityToken2;
			}
			return list;
		}

		// Token: 0x06001EC4 RID: 7876 RVA: 0x001D1AB4 File Offset: 0x001CFCB4
		private void InitCollection()
		{
			if (!this.m_fIsDirty)
			{
				return;
			}
			int fetchLimit = this.m_query.FetchLimit;
			SPActivityAccessor spactivityAccessor = new SPActivityAccessor(this.m_web, this.m_listId, this.m_query);
			this.m_rows = spactivityAccessor.GetActivityCounts();
			List<SPActivityCount> list = new List<SPActivityCount>();
			SPActivityToken spactivityToken;
			bool flag;
			list = this.AggregateActivitiesFromAccessor(this.m_rows, fetchLimit, out spactivityToken, out flag);
			if (!SPKillSwitch.IsActivated(ActivityRestUtils.scanLimitBugFix, "12/11/2017", "ScanLimit bug fix"))
			{
				this.m_lastActivityToken = spactivityToken;
			}
			else if ((this.m_rows.Count > 0 && this.m_rows[this.m_rows.Count - 1].RowNumber == (long)SPActivityAccessor.ScanLimit) || flag)
			{
				this.m_lastActivityToken = spactivityToken;
			}
			this.m_rows = list;
			this.m_fIsDirty = false;
		}

		// Token: 0x0400152F RID: 5423
		private SPWeb m_web;

		// Token: 0x04001530 RID: 5424
		private SPList m_list;

		// Token: 0x04001531 RID: 5425
		private Guid m_listId;

		// Token: 0x04001532 RID: 5426
		private SPActivityQuery m_query;

		// Token: 0x04001533 RID: 5427
		private SPActivityToken m_lastActivityToken;

		// Token: 0x04001534 RID: 5428
		private List<SPActivityCount> m_rows;

		// Token: 0x04001535 RID: 5429
		private bool m_fIsDirty = true;

		// Token: 0x04001536 RID: 5430
		private SPActivityCountCollection.ActivityQueryScope m_scope;

		// Token: 0x02000252 RID: 594
		internal enum ActivityQueryScope
		{
			// Token: 0x04001538 RID: 5432
			Item,
			// Token: 0x04001539 RID: 5433
			List
		}
	}
}
