using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Query;

public interface IReadOnlyPropertyCollection : IEnumerable<KeyValuePair<string, object>>, IEnumerable, ICloneable
{
	object this[string key] { get; }

	bool ContainsKey(string key);

	bool TryGetValue(string key, out object value);

	string GetFormattedString();
}
