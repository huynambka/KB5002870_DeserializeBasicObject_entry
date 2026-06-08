using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPListItemLastModifiedDate
{
	private Guid m_subscriptionId = Guid.Empty;

	private Guid m_dbId = Guid.Empty;

	private Guid m_siteId = Guid.Empty;

	private Guid m_webId = Guid.Empty;

	private Guid m_listId = Guid.Empty;

	private Uri m_uriListRootFolderUrl;

	private DateTime? m_dtLastItemModifiedDate = null;

	private DateTime? m_dtLastItemDeletedDate = null;

	public Guid SubscriptionId
	{
		get
		{
			return m_subscriptionId;
		}
		internal set
		{
			m_subscriptionId = value;
		}
	}

	public Guid DatabaseId
	{
		get
		{
			return m_dbId;
		}
		internal set
		{
			m_dbId = value;
		}
	}

	public Guid SiteId
	{
		get
		{
			return m_siteId;
		}
		internal set
		{
			m_siteId = value;
		}
	}

	public Guid WebId
	{
		get
		{
			return m_webId;
		}
		internal set
		{
			m_webId = value;
		}
	}

	public Guid ListId
	{
		get
		{
			return m_listId;
		}
		internal set
		{
			m_listId = value;
		}
	}

	public Uri ListRootFolderUrl => m_uriListRootFolderUrl;

	public DateTime? LastItemModifiedDate
	{
		get
		{
			return m_dtLastItemModifiedDate;
		}
		internal set
		{
			m_dtLastItemModifiedDate = value;
		}
	}

	public DateTime? LastItemDeletedDate
	{
		get
		{
			return m_dtLastItemDeletedDate;
		}
		internal set
		{
			m_dtLastItemDeletedDate = value;
		}
	}

	public bool Exists => m_dtLastItemModifiedDate.HasValue;

	internal SPListItemLastModifiedDate(Uri uriListRootFolderUrl)
	{
		m_uriListRootFolderUrl = uriListRootFolderUrl;
	}

	internal void ClearResults()
	{
		m_subscriptionId = Guid.Empty;
		m_dbId = Guid.Empty;
		m_siteId = Guid.Empty;
		m_webId = Guid.Empty;
		m_listId = Guid.Empty;
		m_dtLastItemModifiedDate = null;
		m_dtLastItemDeletedDate = null;
	}
}
