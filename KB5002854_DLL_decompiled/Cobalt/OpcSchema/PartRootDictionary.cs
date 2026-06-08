using System.Collections;
using System.Collections.Generic;

namespace Cobalt.OpcSchema;

public class PartRootDictionary : IEnumerable<PartRoot>, IEnumerable
{
	private readonly Dictionary<string, PartRoot> _partRootHashTable = new Dictionary<string, PartRoot>();

	public int Count => _partRootHashTable.Count;

	public void Add(PartRoot part)
	{
		_partRootHashTable.Add(GetKey(part), part);
	}

	public void Clear()
	{
		_partRootHashTable.Clear();
	}

	public bool Remove(PartRoot part)
	{
		return _partRootHashTable.Remove(GetKey(part));
	}

	public bool Contains(PartRoot part)
	{
		return _partRootHashTable.ContainsKey(GetKey(part));
	}

	public bool TryGetPartRoot(PartUri partUri, out PartRoot partRoot)
	{
		return _partRootHashTable.TryGetValue(partUri.ToString(), out partRoot);
	}

	private static string GetKey(PartRoot part)
	{
		return part.Uri.ToString();
	}

	public IEnumerator<PartRoot> GetEnumerator()
	{
		return _partRootHashTable.Values.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
