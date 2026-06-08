using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Owin.BuilderProperties;

public struct AddressCollection : IEnumerable<Address>, IEnumerable
{
	private readonly IList<IDictionary<string, object>> _list;

	public IList<IDictionary<string, object>> List => _list;

	public int Count => _list.Count;

	public Address this[int index]
	{
		get
		{
			return new Address(_list[index]);
		}
		set
		{
			_list[index] = value.Dictionary;
		}
	}

	public AddressCollection(IList<IDictionary<string, object>> list)
	{
		_list = list;
	}

	public void Add(Address address)
	{
		_list.Add(address.Dictionary);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable<Address>)this).GetEnumerator();
	}

	public IEnumerator<Address> GetEnumerator()
	{
		foreach (IDictionary<string, object> entry in List)
		{
			yield return new Address(entry);
		}
	}

	public static AddressCollection Create()
	{
		return new AddressCollection(new List<IDictionary<string, object>>());
	}

	public bool Equals(AddressCollection other)
	{
		return object.Equals(_list, other._list);
	}

	public override bool Equals(object obj)
	{
		if (obj is AddressCollection)
		{
			return Equals((AddressCollection)obj);
		}
		return false;
	}

	public override int GetHashCode()
	{
		if (_list == null)
		{
			return 0;
		}
		return _list.GetHashCode();
	}

	public static bool operator ==(AddressCollection left, AddressCollection right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(AddressCollection left, AddressCollection right)
	{
		return !left.Equals(right);
	}
}
