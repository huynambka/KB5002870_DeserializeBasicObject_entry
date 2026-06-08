using System;
using System.Collections;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPUserStorageCollection : ReadOnlyCollectionBase
{
	private enum Fields
	{
		UserId,
		UserName,
		Length
	}

	private SPWeb m_web;

	private string m_serverRelativeUrl;

	private bool m_initialized;

	internal string ServerRelativeUrl => m_serverRelativeUrl;

	internal ArrayList UserStorageObjects
	{
		get
		{
			EnsureUserStorageData();
			return base.InnerList;
		}
	}

	public object SyncRoot => this;

	public bool IsSynchronized => false;

	public SPUserStorage this[int index] => (SPUserStorage)UserStorageObjects[index];

	public new int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			EnsureUserStorageData();
			return base.Count;
		}
	}

	internal SPUserStorageCollection(SPWeb web, string serverRelativeUrl)
	{
		m_web = web;
		m_serverRelativeUrl = serverRelativeUrl;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public new IEnumerator GetEnumerator()
	{
		EnsureUserStorageData();
		return base.GetEnumerator();
	}

	private void EnsureUserStorageData()
	{
		if (!m_initialized)
		{
			AddUserStorageInfo();
			m_initialized = true;
		}
	}

	public void CopyTo(SPUserStorage[] userStorageArray, int index)
	{
		if (userStorageArray == null)
		{
			throw new ArgumentNullException();
		}
		for (int i = 0; i < Count; i++)
		{
			userStorageArray.SetValue(this[i], index + i);
		}
	}

	private void AddUserStorageInfo()
	{
		Utility.SplitUrl(ServerRelativeUrl, out var dirName, out var leafName);
		m_web.Request.GetUserStorageInfo(m_web.Url, dirName, leafName, out var pdwRowCount, out var pvarRowSet);
		if (pvarRowSet != null)
		{
			object[,] array = (object[,])pvarRowSet;
			for (int i = 0; i < pdwRowCount; i++)
			{
				SPUserStorage value = new SPUserStorage((long)array[2, i], (string)array[1, i], (int)array[0, i]);
				base.InnerList.Add(value);
			}
		}
	}
}
