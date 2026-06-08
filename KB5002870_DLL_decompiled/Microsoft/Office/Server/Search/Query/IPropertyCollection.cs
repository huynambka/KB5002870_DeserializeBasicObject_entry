using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Query;

public interface IPropertyCollection : IEnumerable<KeyValuePair<string, object>>, IEnumerable
{
	object this[string key] { get; set; }

	bool ContainsKey(string key);

	bool TryGetValue(string key, out object value);

	bool IsSupported(Type type);
}
