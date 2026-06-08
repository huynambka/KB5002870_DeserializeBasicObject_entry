using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.Office.Server.ApplicationRegistry.SystemSpecific.Db;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal sealed class DbAdapterObject
{
	private const int threshold = 10;

	private IList<object> values;

	private IList<string> keys;

	private IDictionary<string, object> hash;

	internal object this[string key]
	{
		get
		{
			if (hash == null)
			{
				for (int i = 0; i < keys.Count; i = checked(i + 1))
				{
					if (keys[i].Equals(key))
					{
						return values[i];
					}
				}
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8626), new object[1] { key }));
			}
			object value = null;
			hash.TryGetValue(key, out value);
			if (value != null || hash.ContainsKey(key))
			{
				return value;
			}
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8626), new object[1] { key }));
		}
		set
		{
			if (hash == null)
			{
				for (int i = 0; i < keys.Count; i = checked(i + 1))
				{
					if (keys[i].Equals(key))
					{
						values[i] = value;
						return;
					}
				}
				keys.Add(key);
				values.Add(value);
			}
			else
			{
				hash[key] = value;
			}
		}
	}

	internal DbAdapterObject(int initialCapacity)
	{
		if (initialCapacity < 10)
		{
			keys = new List<string>(initialCapacity);
			values = new List<object>(initialCapacity);
		}
		else
		{
			hash = new Dictionary<string, object>(initialCapacity);
		}
	}
}
