using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Owin;

public class RequestCookieCollection : IEnumerable<KeyValuePair<string, string>>, IEnumerable
{
	private IDictionary<string, string> Store { get; set; }

	public string this[string key]
	{
		get
		{
			Store.TryGetValue(key, out var value);
			return value;
		}
	}

	public RequestCookieCollection(IDictionary<string, string> store)
	{
		if (store == null)
		{
			throw new ArgumentNullException("store");
		}
		Store = store;
	}

	public IEnumerator<KeyValuePair<string, string>> GetEnumerator()
	{
		return Store.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
