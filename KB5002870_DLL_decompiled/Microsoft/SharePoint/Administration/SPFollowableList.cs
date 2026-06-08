using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPFollowableList
{
	private Guid m_subscriptionId;

	private Guid m_siteId;

	private Guid m_webId;

	private Guid m_listId;

	private DateTime m_dtLastItemModifiedDate;

	private DateTime m_dtLastItemDeletedDate;

	private Uri m_uriListRootFolderUrl;

	public Guid SiteSubscriptionId => m_subscriptionId;

	public Guid SiteId => m_siteId;

	public Guid WebId => m_webId;

	public Guid ListId => m_listId;

	public DateTime LastItemModifiedDate => m_dtLastItemModifiedDate;

	public DateTime LastItemDeletedDate => m_dtLastItemDeletedDate;

	public Uri ListRootFolderUrl => m_uriListRootFolderUrl;

	internal SPFollowableList(Guid siteSubscriptionId, Guid siteId, Guid webId, Guid listId, DateTime dtLastItemModifiedDate, DateTime dtLastItemDeletedDate, Uri uriListRootFolderUrl)
	{
		m_subscriptionId = siteSubscriptionId;
		m_siteId = siteId;
		m_webId = webId;
		m_listId = listId;
		m_dtLastItemModifiedDate = dtLastItemModifiedDate;
		m_dtLastItemDeletedDate = dtLastItemDeletedDate;
		m_uriListRootFolderUrl = uriListRootFolderUrl;
	}
}
