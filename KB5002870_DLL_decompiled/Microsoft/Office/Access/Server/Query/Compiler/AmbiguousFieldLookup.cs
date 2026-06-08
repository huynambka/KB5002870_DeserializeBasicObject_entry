using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Microsoft.Office.Access.Server.Data;

namespace Microsoft.Office.Access.Server.Query.Compiler;

internal class AmbiguousFieldLookup : IBag<string, string>, IEnumerable<KeyValuePair<string, ICollection<string>>>, IEnumerable
{
	internal struct AliasMetaDataPair
	{
		public string Alias;

		public IObjectMetaData MetaData;
	}

	private const int DefaultListCount = 4;

	private List<AliasMetaDataPair> m_aliasMetaDataPairs;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	public ICollection<string> Keys
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	public IEnumerable<string> Values
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public ICollection<string> this[string key]
	{
		get
		{
			if (!TryGetValue(key, out var value))
			{
				throw new KeyNotFoundException();
			}
			return value;
		}
	}

	public AmbiguousFieldLookup(IEnumerable<AliasMetaDataPair> aliasMetaDataPairs)
	{
		m_aliasMetaDataPairs = new List<AliasMetaDataPair>(4);
		foreach (AliasMetaDataPair aliasMetaDataPair in aliasMetaDataPairs)
		{
			m_aliasMetaDataPairs.Add(aliasMetaDataPair);
		}
	}

	public bool TryGetValue(string key, out ICollection<string> value)
	{
		LinkedList<string> linkedList = new LinkedList<string>();
		foreach (AliasMetaDataPair aliasMetaDataPair in m_aliasMetaDataPairs)
		{
			if (aliasMetaDataPair.MetaData.Fields.FindByDisplayName(key) != null)
			{
				linkedList.AddLast(aliasMetaDataPair.Alias);
			}
		}
		if (linkedList.Count == 0)
		{
			value = null;
			return false;
		}
		value = linkedList;
		return true;
	}

	public bool ContainsKey(string key)
	{
		if (TryGetValue(key, out var _))
		{
			return true;
		}
		return false;
	}

	public void Add(string key, string value)
	{
		throw new NotSupportedException();
	}

	public bool Remove(string key, string value)
	{
		throw new NotSupportedException();
	}

	public bool RemoveKey(string key)
	{
		throw new NotSupportedException();
	}

	public IEnumerator<KeyValuePair<string, ICollection<string>>> GetEnumerator()
	{
		foreach (string key in Keys)
		{
			yield return new KeyValuePair<string, ICollection<string>>(key, this[key]);
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
