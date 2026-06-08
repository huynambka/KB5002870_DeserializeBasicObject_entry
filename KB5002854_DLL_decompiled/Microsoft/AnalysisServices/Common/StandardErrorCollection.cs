using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Microsoft.AnalysisServices.Common;

public class StandardErrorCollection : Collection<StandardError>
{
	public ReadOnlyCollection<string> GetErrorKeys(string prefixFilter)
	{
		List<string> list = new List<string>();
		using (IEnumerator<StandardError> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				StandardError current = enumerator.Current;
				if (current.Key.StartsWith(prefixFilter, StringComparison.OrdinalIgnoreCase))
				{
					list.Add(current.Key);
				}
			}
		}
		return new ReadOnlyCollection<string>(list);
	}

	public bool RemoveErrorByKey(string key)
	{
		List<StandardError> list = new List<StandardError>();
		using (IEnumerator<StandardError> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				StandardError current = enumerator.Current;
				if (string.CompareOrdinal(current.Key, key) == 0)
				{
					list.Add(current);
				}
			}
		}
		foreach (StandardError item in list)
		{
			Remove(item);
		}
		return list.Count > 0;
	}
}
