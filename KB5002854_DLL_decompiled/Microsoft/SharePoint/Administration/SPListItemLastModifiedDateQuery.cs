using System;
using System.Collections;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPListItemLastModifiedDateQuery
{
	private ArrayList m_rglm;

	private Guid m_subscriptionId = Guid.Empty;

	public int CountLimit => 1000;

	internal ArrayList LastModifiedArray => m_rglm;

	public Guid SubscriptionId
	{
		get
		{
			return m_subscriptionId;
		}
		set
		{
			m_subscriptionId = value;
		}
	}

	public SPListItemLastModifiedDateQuery()
	{
		m_rglm = new ArrayList();
	}

	public void Add(Uri fullListRootFolderUrl)
	{
		if (m_rglm.Count >= CountLimit)
		{
			throw new NotSupportedException();
		}
		if (!fullListRootFolderUrl.IsAbsoluteUri)
		{
			throw new ArgumentException(WebPartPageResource.GetString("AbsoluteUriRequired"), "fullListRootFolderUrl");
		}
		SPListItemLastModifiedDate value = new SPListItemLastModifiedDate(fullListRootFolderUrl);
		m_rglm.Add(value);
	}

	public void Clear()
	{
		m_rglm.Clear();
	}
}
