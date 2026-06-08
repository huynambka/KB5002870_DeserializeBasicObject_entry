using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.Owin.Infrastructure;

namespace Microsoft.Owin;

public class ReadableStringCollection : IReadableStringCollection, IEnumerable<KeyValuePair<string, string[]>>, IEnumerable
{
	private IDictionary<string, string[]> Store { get; set; }

	public string this[string key] => Get(key);

	public ReadableStringCollection(IDictionary<string, string[]> store)
	{
		if (store == null)
		{
			throw new ArgumentNullException("store");
		}
		Store = store;
	}

	public string Get(string key)
	{
		return OwinHelpers.GetJoinedValue(Store, key);
	}

	public IList<string> GetValues(string key)
	{
		Store.TryGetValue(key, out var value);
		return value;
	}

	public IEnumerator<KeyValuePair<string, string[]>> GetEnumerator()
	{
		return Store.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
