using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPJobHistoryEntries : IEnumerable<SPJobHistory>, IEnumerable
{
	private SPFarm m_farm;

	private SPJobHistoryEnumerator.HistoryScope m_scope;

	private Guid m_scopeId;

	private string m_DatabaseName;

	internal SPJobHistoryEntries(SPPersistedObject parent)
		: this(parent, null)
	{
	}

	internal SPJobHistoryEntries(SPPersistedObject parent, string dbName)
	{
		if (parent == null)
		{
			throw new ArgumentNullException("parent");
		}
		m_farm = parent.Farm;
		m_scope = SPJobHistoryEnumerator.GetHistoryScope(parent);
		m_scopeId = parent.Id;
		m_DatabaseName = dbName;
	}

	IEnumerator<SPJobHistory> IEnumerable<SPJobHistory>.GetEnumerator()
	{
		return new SPJobHistoryEnumerator(m_farm, m_scope, m_scopeId, m_DatabaseName);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return new SPJobHistoryEnumerator(m_farm, m_scope, m_scopeId, m_DatabaseName);
	}
}
