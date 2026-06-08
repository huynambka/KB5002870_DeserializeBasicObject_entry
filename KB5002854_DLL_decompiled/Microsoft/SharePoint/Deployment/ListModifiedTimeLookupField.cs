using System;

namespace Microsoft.SharePoint.Deployment;

internal sealed class ListModifiedTimeLookupField : ListLookupField
{
	private DateTime? m_lastTimeModified;

	private DateTime? m_lastTimeUserModified;

	internal DateTime? LastTimeModified
	{
		get
		{
			return m_lastTimeModified;
		}
		set
		{
			m_lastTimeModified = value;
		}
	}

	internal DateTime? LastTimeUserModified => m_lastTimeUserModified;

	internal ListModifiedTimeLookupField(Guid webId, Guid listId, DateTime? lastModified, DateTime? lastUserModified)
		: base(webId, listId, Guid.Empty, null, null)
	{
		LastTimeModified = lastModified;
		m_lastTimeUserModified = lastUserModified;
	}
}
