using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPAuditQuery
{
	private List<SPAuditEventType> m_alEvents;

	private SPList m_list;

	private SPListItem m_listItem;

	private DateTime m_dtStart;

	private DateTime m_dtEnd;

	private int m_userId;

	private SPSite m_site;

	private uint m_RowLimit;

	private bool? m_hasMoreItems;

	internal SPSite Site => m_site;

	internal bool IsSetEvents => m_alEvents.Count > 0;

	internal List<SPAuditEventType> Events => m_alEvents;

	internal bool IsSetListItemId => m_listItem != null;

	internal Guid ListItemId
	{
		get
		{
			if (!IsSetListItemId)
			{
				return Guid.Empty;
			}
			return m_listItem.UniqueId;
		}
	}

	internal bool IsSetListId => m_list != null;

	internal string DirName
	{
		get
		{
			if (!IsSetListId)
			{
				return null;
			}
			return m_list.ParentWeb.GetServerRelativeUrlFromUrl(m_list.RootFolderUrl).TrimStart('/');
		}
	}

	internal bool IsSetStartTime => m_dtStart != DateTime.MinValue;

	internal DateTime StartTime => m_dtStart;

	internal bool IsSetEndTime => m_dtEnd != DateTime.MaxValue;

	internal DateTime EndTime => m_dtEnd;

	internal bool IsSetUser => m_userId != -1;

	internal int User => m_userId;

	public uint RowLimit
	{
		get
		{
			return m_RowLimit;
		}
		set
		{
			m_RowLimit = value;
		}
	}

	public bool? HasMoreItems => m_hasMoreItems;

	public SPAuditQuery(SPSite site)
	{
		m_alEvents = new List<SPAuditEventType>();
		m_dtStart = DateTime.MinValue;
		m_dtEnd = DateTime.MaxValue;
		m_userId = -1;
		m_site = site;
		m_RowLimit = 2147483647u;
	}

	public void AddEventRestriction(SPAuditEventType eventId)
	{
		if (!m_alEvents.Contains(eventId))
		{
			m_alEvents.Add(eventId);
		}
	}

	public void RestrictToListItem(SPListItem listItem)
	{
		m_listItem = listItem;
		m_list = listItem.ParentList;
	}

	public void RestrictToList(SPList list)
	{
		if (m_list != list)
		{
			m_listItem = null;
			m_list = list;
		}
	}

	public void RestrictToUser(int userId)
	{
		m_userId = userId;
	}

	public void SetRangeStart(DateTime start)
	{
		if (start.Kind == DateTimeKind.Local)
		{
			start = start.ToUniversalTime();
		}
		if (start > m_dtEnd)
		{
			throw new ArgumentException();
		}
		m_dtStart = start;
	}

	public void SetRangeEnd(DateTime end)
	{
		if (end.Kind == DateTimeKind.Local)
		{
			end = end.ToUniversalTime();
		}
		if (end < m_dtStart)
		{
			throw new ArgumentException();
		}
		m_dtEnd = end;
	}

	internal void SetHasMoreItemsForNextStart(bool hasMoreItems, DateTime resume)
	{
		m_hasMoreItems = hasMoreItems;
		if (hasMoreItems)
		{
			if (resume <= m_dtStart)
			{
				throw new ArgumentException("resumeStart");
			}
			SetRangeStart(resume);
		}
	}

	internal void SetHasMoreItemsForNextEndLimit(bool hasMoreItems, DateTime resume)
	{
		m_hasMoreItems = hasMoreItems;
		if (hasMoreItems)
		{
			if (resume >= m_dtEnd)
			{
				throw new ArgumentException("resumeEnd");
			}
			SetRangeEnd(resume);
		}
	}
}
