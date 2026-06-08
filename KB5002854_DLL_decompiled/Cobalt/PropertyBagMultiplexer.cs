using System.Collections.Generic;

namespace Cobalt;

public class PropertyBagMultiplexer
{
	private readonly List<PropertyBag> _list;

	public PropertyBagMultiplexer()
	{
		_list = new List<PropertyBag>();
	}

	public void Add(PropertyBag propertyBag)
	{
		_list.Add(propertyBag);
	}

	public void Remove(PropertyBag propertyBag)
	{
		_list.Remove(propertyBag);
	}

	public void NumericAdd(string id, NumericPropertyValue value, bool ignoreIncompatibleTypes = true, bool ignoreClipOverflowErrors = true)
	{
		foreach (PropertyBag item in _list)
		{
			item.NumericAdd(id, value, ignoreIncompatibleTypes, ignoreClipOverflowErrors);
		}
	}

	public void NumericAdd(PropertyBag propertyBag, bool skipNonNumericProperties = true, bool ignoreIncompatibleTypes = true, bool ignoreClipOverflowErrors = true)
	{
		foreach (PropertyBag item in _list)
		{
			item.NumericAdd(propertyBag, skipNonNumericProperties, ignoreIncompatibleTypes, ignoreClipOverflowErrors);
		}
	}
}
