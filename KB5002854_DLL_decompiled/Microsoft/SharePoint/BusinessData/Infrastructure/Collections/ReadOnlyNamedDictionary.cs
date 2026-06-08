using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Infrastructure.Collections;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ReadOnlyNamedDictionary<TValue> : ReadOnlyDictionary<string, TValue>, IReadOnlyNamedDictionary<TValue>, IReadOnlyDictionary<string, TValue>, IReadOnlyCollection<KeyValuePair<string, TValue>>, IEnumerable<KeyValuePair<string, TValue>>, IEnumerable
{
	public override TValue this[string name]
	{
		get
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (name.Length == 0 || name.Length > 255)
			{
				throw new ArgumentOutOfRangeException("name");
			}
			return base[name];
		}
	}

	public ReadOnlyNamedDictionary()
	{
	}

	public ReadOnlyNamedDictionary(int size)
		: base(size)
	{
	}

	internal override void Set(string key, TValue item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		base.Set(string.Intern(key), item);
	}
}
