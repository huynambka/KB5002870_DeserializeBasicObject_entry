using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Activities;

internal sealed class SPActivityCountCollection : SPBaseCollection
{
	internal enum ActivityQueryScope
	{
		Item,
		List
	}

	private SPWeb m_web;

	private SPList m_list;

	private Guid m_listId;

	private SPActivityQuery m_query;

	private SPActivityToken m_lastActivityToken;

	private List<SPActivityCount> m_rows;

	private bool m_fIsDirty = true;

	private ActivityQueryScope m_scope;

	public SPActivityCount this[int index]
	{
		get
		{
			InitCollection();
			if (index < 0 || index >= Count)
			{
				throw new ArgumentOutOfRangeException();
			}
			return m_rows[index];
		}
	}

	public override int Count
	{
		get
		{
			InitCollection();
			return m_rows.Count;
		}
	}

	public List<SPActivityCount> Rows => m_rows;

	internal override bool IsDirty => m_fIsDirty;

	internal SPActivityToken LastActivityToken => m_lastActivityToken;

	internal ActivityQueryScope Scope => m_scope;

	public SPActivityCountCollection(SPList list, SPActivityQuery query)
	{
		m_list = list;
		m_web = list.ParentWeb;
		m_listId = list.ID;
		m_scope = ActivityQueryScope.List;
		BuildCollection(query);
	}

	internal override object ItemAtIndex(int rowIndex)
	{
		return this[rowIndex];
	}

	internal override void Undirty()
	{
		InitCollection();
	}

	private void BuildCollection(SPActivityQuery query)
	{
		if (query == null)
		{
			throw new ArgumentNullException("query");
		}
		m_query = query;
		InitCollection();
	}

	internal static ActivityResourceOutputLevel OutputLevelFromScope(ActivityQueryScope scope)
	{
		if (scope == ActivityQueryScope.List)
		{
			return ActivityResourceOutputLevel.InList;
		}
		ULS.SendTraceTag(26011072u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unknown scope");
		return ActivityResourceOutputLevel.Hide;
	}

	private DateTime GetHourFloor(DateTime date)
	{
		date = date.AddMinutes(-date.Minute);
		date = date.AddSeconds(-date.Second);
		date = date.AddMilliseconds(-date.Millisecond);
		return date;
	}

	private bool IsSameType(long activityTypeSQL)
	{
		bool result = false;
		if (activityTypeSQL < 0)
		{
			result = ((ulong)activityTypeSQL & (ulong)m_query.ActivityTypeMaskSQLExternal) != 0;
		}
		else if (activityTypeSQL > 0)
		{
			result = ((ulong)activityTypeSQL & (ulong)m_query.ActivityTypeMaskSQLInternal) != 0;
		}
		return result;
	}

	private List<SPActivityCount> AggregateActivitiesFromAccessor(List<SPActivityCount> rows, int top, out SPActivityToken token, out bool reachedFetchLimit)
	{
		List<SPActivityCount> list = new List<SPActivityCount>();
		token = null;
		reachedFetchLimit = false;
		long invalidActivityId = SPActivityAccessor.InvalidActivityId;
		long id = SPActivityAccessor.InvalidActivityId;
		DateTime time = SPActivityAccessor.InvalidActivityTime;
		DateTime invalidActivityTime = SPActivityAccessor.InvalidActivityTime;
		SPActivityToken sPActivityToken = null;
		SPActivityToken sPActivityToken2 = null;
		if (!SPKillSwitch.IsActivated(ActivityRestUtils.scanLimitBugFix, "12/11/2017", "ScanLimitBugFix") && rows.Count > 0)
		{
			SPActivityCount sPActivityCount = rows[rows.Count - 1];
			if (sPActivityCount.RowNumber == SPActivityAccessor.ScanLimit)
			{
				sPActivityToken2 = new SPActivityToken(sPActivityCount.Date, sPActivityCount.Id);
				if (!IsSameType(sPActivityCount.ActivityType))
				{
					m_rows.Remove(sPActivityCount);
				}
			}
		}
		if (rows.Count > 0)
		{
			id = rows[0].Id;
			time = rows[0].Date;
			rows[0].Date = GetHourFloor(rows[0].Date);
			list.Add(rows[0]);
		}
		for (int i = 1; i < rows.Count; i++)
		{
			if (reachedFetchLimit)
			{
				break;
			}
			invalidActivityId = rows[i].Id;
			invalidActivityTime = rows[i].Date;
			rows[i].Date = GetHourFloor(rows[i].Date);
			if (rows[i].Date == list[list.Count - 1].Date)
			{
				list[list.Count - 1].Count++;
			}
			else
			{
				if (SPKillSwitch.IsActivated(ActivityRestUtils.scanLimitBugFix, "12/11/2017", "ScanLimitBugFix"))
				{
					token = new SPActivityToken(time, id);
				}
				if (list.Count < top)
				{
					list.Add(rows[i]);
				}
				else
				{
					if (SPKillSwitch.IsActivated(ActivityRestUtils.scanLimitBugFix, "12/11/2017", "ScanLimitBugFix"))
					{
						token = new SPActivityToken(time, id);
					}
					reachedFetchLimit = true;
				}
			}
			if (!SPKillSwitch.IsActivated(ActivityRestUtils.scanLimitBugFix, "12/11/2017", "ScanLimitBugFix") && reachedFetchLimit)
			{
				sPActivityToken = new SPActivityToken(time, id);
			}
			id = invalidActivityId;
			time = invalidActivityTime;
		}
		if (!SPKillSwitch.IsActivated(ActivityRestUtils.scanLimitBugFix, "12/11/2017", "ScanLimitBugFix"))
		{
			token = sPActivityToken ?? sPActivityToken2;
		}
		return list;
	}

	private void InitCollection()
	{
		if (m_fIsDirty)
		{
			int fetchLimit = m_query.FetchLimit;
			SPActivityAccessor sPActivityAccessor = new SPActivityAccessor(m_web, m_listId, m_query);
			m_rows = sPActivityAccessor.GetActivityCounts();
			List<SPActivityCount> list = new List<SPActivityCount>();
			list = AggregateActivitiesFromAccessor(m_rows, fetchLimit, out var token, out var reachedFetchLimit);
			if (!SPKillSwitch.IsActivated(ActivityRestUtils.scanLimitBugFix, "12/11/2017", "ScanLimit bug fix"))
			{
				m_lastActivityToken = token;
			}
			else if ((m_rows.Count > 0 && m_rows[m_rows.Count - 1].RowNumber == SPActivityAccessor.ScanLimit) || reachedFetchLimit)
			{
				m_lastActivityToken = token;
			}
			m_rows = list;
			m_fIsDirty = false;
		}
	}
}
