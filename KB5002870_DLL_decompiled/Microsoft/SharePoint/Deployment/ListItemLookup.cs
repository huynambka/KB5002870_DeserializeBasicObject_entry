using System;

namespace Microsoft.SharePoint.Deployment;

internal class ListItemLookup : DeploymentLookupField
{
	private Guid m_listId;

	private int m_itemId;

	private int m_sourceLookupItemId;

	private bool m_isUserLookup;

	private string m_userLogin;

	private Guid m_lookupDocId;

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

	internal int LookupItemId
	{
		get
		{
			return m_sourceLookupItemId;
		}
		set
		{
			m_sourceLookupItemId = value;
		}
	}

	internal bool IsUserLookup
	{
		get
		{
			return m_isUserLookup;
		}
		set
		{
			m_isUserLookup = value;
		}
	}

	internal string UserLogin
	{
		get
		{
			return m_userLogin;
		}
		set
		{
			m_userLogin = value;
		}
	}

	internal Guid LookupDocId
	{
		get
		{
			return m_lookupDocId;
		}
		set
		{
			m_lookupDocId = value;
		}
	}

	internal ListItemLookup(Guid webId, Guid listId, int itemId, string fieldInternalName, Guid sourceLookupListId, int sourceLookupItemId, bool isUserLookup, string userLogin)
		: base(webId, sourceLookupListId, fieldInternalName)
	{
		ListId = listId;
		ItemId = itemId;
		LookupItemId = sourceLookupItemId;
		IsUserLookup = isUserLookup;
		UserLogin = userLogin;
	}
}
