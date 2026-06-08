using System;

namespace Microsoft.SharePoint.Deployment;

internal class DeploymentLookupItem
{
	private int m_itemId;

	private Guid m_docId;

	private string m_url;

	private bool m_includedInPackage;

	private Guid m_listId;

	internal int ItemId
	{
		get
		{
			return m_itemId;
		}
		set
		{
			m_itemId = value;
		}
	}

	internal string Url
	{
		get
		{
			return m_url;
		}
		set
		{
			m_url = value;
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

	internal Guid DocId
	{
		get
		{
			return m_docId;
		}
		set
		{
			m_docId = value;
		}
	}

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

	internal DeploymentLookupItem(int itemId)
	{
		ItemId = itemId;
	}

	internal DeploymentLookupItem(int itemId, Guid listId)
	{
		ItemId = itemId;
		ListId = listId;
	}
}
