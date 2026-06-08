using System;
using System.Collections;
using System.Data;
using System.Security.Permissions;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
internal abstract class ProfileLinkList
{
	protected const string itemIdField = "ItemId";

	protected DataTable m_Data;

	protected bool m_hasFetchedItems;

	protected Guid m_partitionID;

	internal Microsoft.Office.Server.Administration.UserProfileApplicationProxy m_userProfileApplicationProxy;

	internal ProfileLinkList(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, Guid partitionID, Guid listId)
	{
	}

	internal virtual DataTable GetListData()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected void LoadListItems()
	{
	}

	internal virtual Hashtable GetTypeChoices()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal virtual void AddListData(string url, string title, string description, string imageUrl, string owner, string targetTo, long type)
	{
	}

	internal void UpdateListData(long itemId, string url, string title, string description, string imageUrl, string owner, string targetTo, long type)
	{
	}

	internal void DeleteListData(long[] itemIds)
	{
	}
}
