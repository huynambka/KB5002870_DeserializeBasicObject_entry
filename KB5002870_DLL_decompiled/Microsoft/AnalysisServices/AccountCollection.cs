using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("38F084B9-2895-46dc-93A4-ABDC0AAACC69")]
public sealed class AccountCollection : ModelComponentCollection
{
	protected override Type ItemsType => typeof(Account);

	public Account this[string accountType] => (Account)(object)((ModelComponentCollection)this).GetItem(accountType, true, "AccountType");

	public Account this[int index] => (Account)(object)((ModelComponentCollection)this)[index];

	internal AccountCollection(Database parent)
		: base((IModelComponent)(object)parent)
	{
	}

	public Account Find(string accountType)
	{
		return (Account)(object)((ModelComponentCollection)this).GetItem(accountType, false, (string)null);
	}

	public int Add(Account item)
	{
		return ((ModelComponentCollection)this).Add((ModelComponent)(object)item);
	}

	public Account Add(string accountType)
	{
		Account account = new Account(accountType);
		((ModelComponentCollection)this).Add((ModelComponent)(object)account);
		return account;
	}

	public void Insert(int index, Account item)
	{
		((ModelComponentCollection)this).Insert(index, (ModelComponent)(object)item);
	}

	public Account Insert(int index, string accountType)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		Account account = new Account(accountType);
		((ModelComponentCollection)this).Insert(index, (ModelComponent)(object)account);
		return account;
	}

	public void Remove(Account item)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, true);
	}

	public void Remove(Account item, bool cleanUp)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, cleanUp);
	}

	public void Remove(string accountType)
	{
		((ModelComponentCollection)this).Remove(accountType, true);
	}

	public void Remove(string accountType, bool cleanUp)
	{
		((ModelComponentCollection)this).Remove(accountType, cleanUp);
	}

	public Account Move(int fromIndex, int toIndex)
	{
		return (Account)(object)((ModelComponentCollection)this).Move(fromIndex, toIndex);
	}

	public Account Move(string accountType, int toIndex)
	{
		return (Account)(object)((ModelComponentCollection)this).Move(accountType, toIndex);
	}

	public void Move(Account item, int toIndex)
	{
		((ModelComponentCollection)this).Move((IModelComponent)(object)item, toIndex);
	}

	public bool Contains(Account item)
	{
		return ((ModelComponentCollection)this).Contains((IModelComponent)(object)item);
	}

	public bool Contains(string accountType)
	{
		return ((ModelComponentCollection)this).Contains(accountType);
	}

	public int IndexOf(Account item)
	{
		return ((ModelComponentCollection)this).IndexOf((IModelComponent)(object)item);
	}

	public int IndexOf(string accountType)
	{
		return ((ModelComponentCollection)this).IndexOf(accountType);
	}
}
