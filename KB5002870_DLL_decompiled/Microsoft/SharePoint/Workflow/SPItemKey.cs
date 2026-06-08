using System;
using System.ComponentModel;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.Web.Design.Server;

namespace Microsoft.SharePoint.Workflow;

[NoNameChangeOnRemoteAuthoring]
[ProxyTypeConverter(typeof(StringConverter))]
[Serializable]
public sealed class SPItemKey
{
	[Persisted]
	private string key;

	[Persisted]
	private int id;

	public string Key
	{
		get
		{
			return key;
		}
		set
		{
			key = value;
		}
	}

	public int Id
	{
		get
		{
			return id;
		}
		set
		{
			id = value;
		}
	}

	public static SPItemKey Empty => new SPItemKey();

	public SPItemKey()
	{
		Key = string.Empty;
		Id = -1;
	}

	public SPItemKey(int id)
	{
		Key = id.ToString();
		Id = id;
	}

	public SPItemKey(string key)
	{
		Key = key;
		try
		{
			Id = int.Parse(key);
		}
		catch (FormatException)
		{
			Id = -1;
		}
		catch (OverflowException)
		{
			Id = -1;
		}
	}

	public override int GetHashCode()
	{
		return Id ^ Key.GetHashCode();
	}

	public override bool Equals(object rhs)
	{
		if (rhs is SPItemKey)
		{
			if (IsEmpty(this))
			{
				return IsEmpty((SPItemKey)rhs);
			}
			if (Key == ((SPItemKey)rhs).Key)
			{
				return Id == ((SPItemKey)rhs).Id;
			}
			return false;
		}
		if (rhs is int)
		{
			return Id == (int)rhs;
		}
		if (rhs is string)
		{
			return Key == (string)rhs;
		}
		return false;
	}

	public static bool operator ==(SPItemKey lhs, SPItemKey rhs)
	{
		if ((object)lhs == null && (object)rhs == null)
		{
			return true;
		}
		if ((object)lhs == null || (object)rhs == null)
		{
			return false;
		}
		return lhs.Equals(rhs);
	}

	public static bool operator !=(SPItemKey lhs, SPItemKey rhs)
	{
		if ((object)lhs == null && (object)rhs == null)
		{
			return false;
		}
		if ((object)lhs == null || (object)rhs == null)
		{
			return true;
		}
		return !lhs.Equals(rhs);
	}

	public static bool operator ==(SPItemKey lhs, object rhs)
	{
		if ((object)lhs == null && rhs == null)
		{
			return true;
		}
		if ((object)lhs == null || rhs == null)
		{
			return false;
		}
		return lhs.Equals(rhs);
	}

	public static bool operator !=(SPItemKey lhs, object rhs)
	{
		if ((object)lhs == null && rhs == null)
		{
			return false;
		}
		if ((object)lhs == null || rhs == null)
		{
			return true;
		}
		return !lhs.Equals(rhs);
	}

	public static bool IsEmpty(SPItemKey itemKey)
	{
		if (!(null == itemKey))
		{
			if (itemKey.Id == -1)
			{
				return string.IsNullOrEmpty(itemKey.Key);
			}
			return false;
		}
		return true;
	}

	public override string ToString()
	{
		return Key;
	}

	internal SPListItem GetItemByIdFromList(SPList list)
	{
		if (list == null)
		{
			throw SPUtility.GetStandardArgumentException("list");
		}
		if (list.HasExternalDataSource)
		{
			return list.DataSource.GetListItemByBdcIdentity(list.Items, Key);
		}
		return list.GetItemById(Id);
	}
}
