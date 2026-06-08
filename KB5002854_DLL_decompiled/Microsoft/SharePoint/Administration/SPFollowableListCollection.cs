using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPFollowableListCollection : IEnumerable<SPFollowableList>, IEnumerable
{
	private SPContentDatabase m_db;

	private DateTime m_dtLastItemModifiedDateStart = (DateTime)SqlDateTime.MaxValue;

	private Guid m_listIdStart = Guid.Empty;

	public DateTime StartLastItemModifiedDate
	{
		get
		{
			return m_dtLastItemModifiedDateStart;
		}
		set
		{
			m_dtLastItemModifiedDateStart = value;
		}
	}

	public Guid StartListId
	{
		get
		{
			return m_listIdStart;
		}
		set
		{
			m_listIdStart = value;
		}
	}

	internal SPFollowableListCollection(SPContentDatabase db)
	{
		m_db = db;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public IEnumerator<SPFollowableList> GetEnumerator()
	{
		return new SPFollowableListEnumerator(m_db, m_dtLastItemModifiedDateStart, m_listIdStart);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
