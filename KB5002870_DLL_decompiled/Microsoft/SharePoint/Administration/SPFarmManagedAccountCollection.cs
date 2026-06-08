using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Security.Principal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("F136C998-E403-4F41-903C-40577CE12C09")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPFarmManagedAccountCollection : ICollection<SPManagedAccount>, IEnumerable<SPManagedAccount>, IEnumerable
{
	private SPPersistedTypeCollection<SPManagedAccount> m_Accounts;

	private SPFarm m_Farm;

	public int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			int num = 0;
			using IEnumerator<SPManagedAccount> enumerator = GetEnumerator();
			while (enumerator.MoveNext())
			{
				_ = enumerator.Current;
				num++;
			}
			return num;
		}
	}

	public bool IsReadOnly
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return true;
		}
	}

	public SPManagedAccount this[string username]
	{
		get
		{
			SecurityIdentifier sid = SPUserUtility.AccountNameToSid(username);
			return this[sid];
		}
	}

	internal SPManagedAccount this[SecurityIdentifier sid]
	{
		get
		{
			if (null == sid)
			{
				return null;
			}
			SPManagedAccount result = null;
			using (IEnumerator<SPManagedAccount> enumerator = GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					SPManagedAccount current = enumerator.Current;
					if (!(null == current) && sid.CompareTo(current.Sid) == 0)
					{
						result = current;
						break;
					}
				}
			}
			return result;
		}
	}

	public SPFarmManagedAccountCollection(SPFarm farm)
	{
		m_Accounts = new SPPersistedTypeCollection<SPManagedAccount>(farm);
		m_Farm = farm;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void Add(SPManagedAccount acct)
	{
		throw new InvalidOperationException();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void Clear()
	{
		throw new InvalidOperationException();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public bool Contains(SPManagedAccount acct)
	{
		if (null == acct)
		{
			throw new ArgumentNullException("acct");
		}
		return null != this[acct.Username];
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void CopyTo(SPManagedAccount[] array, int arrayIndex)
	{
		using IEnumerator<SPManagedAccount> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			SPManagedAccount current = enumerator.Current;
			array[arrayIndex] = current;
			arrayIndex = checked(arrayIndex + 1);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public bool Remove(SPManagedAccount acct)
	{
		throw new InvalidOperationException();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public IEnumerator<SPManagedAccount> GetEnumerator()
	{
		return m_Accounts.GetEnumerator();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	internal SPManagedAccount FindOrCreateAccount(SecurityIdentifier sid, out bool alreadyExists)
	{
		alreadyExists = true;
		SPManagedAccount sPManagedAccount = this[sid];
		if (null != sPManagedAccount)
		{
			return sPManagedAccount;
		}
		alreadyExists = false;
		string name = "managed-account-" + sid.ToString();
		sPManagedAccount = new SPManagedAccount(name, m_Farm);
		sPManagedAccount.Sid = sid;
		return sPManagedAccount;
	}

	internal SPManagedAccount FindOrCreateAccount(SecurityIdentifier sid)
	{
		bool alreadyExists;
		return FindOrCreateAccount(sid, out alreadyExists);
	}

	internal SPManagedAccount FindOrCreateAccount(string username, out bool alreadyExists)
	{
		SecurityIdentifier sid = SPUserUtility.AccountNameToSid(username);
		return FindOrCreateAccount(sid, out alreadyExists);
	}

	public SPManagedAccount FindOrCreateAccount(string username)
	{
		bool alreadyExists;
		return FindOrCreateAccount(username, out alreadyExists);
	}
}
