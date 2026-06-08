using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Deployment;

internal class DeploymentLookupList
{
	private Guid m_listId;

	private string m_rootFolderUrl;

	private bool m_includedInPackage;

	private Dictionary<int, DeploymentLookupItem> m_items;

	internal Guid ListId
	{
		get
		{
			return m_listId;
		}
		set
		{
			m_listId = value;
		}
	}

	internal string RootFolderUrl
	{
		get
		{
			return m_rootFolderUrl;
		}
		set
		{
			m_rootFolderUrl = value;
		}
	}

	internal bool IncludedInPackage
	{
		get
		{
			return m_includedInPackage;
		}
		set
		{
			m_includedInPackage = value;
		}
	}

	internal Dictionary<int, DeploymentLookupItem> Items
	{
		get
		{
			if (m_items == null)
			{
				m_items = new Dictionary<int, DeploymentLookupItem>();
			}
			return m_items;
		}
	}

	internal DeploymentLookupList(Guid listId, string rootFolderUrl, bool includedInPackage)
	{
		ListId = listId;
		RootFolderUrl = rootFolderUrl;
		IncludedInPackage = includedInPackage;
	}
}
