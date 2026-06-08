using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Base;
using Cobalt.Base.Collections;
using Cobalt.Base.IO;
using Cobalt.Serialization;
using Cobalt.SerializationElements.BxStoreOnBlobStore.Index;

namespace Cobalt.BlobStorage;

internal class FlatIndex : IWriteableBxIndex, IReadOnlyBxIndex, ISortedDictionary<BinaryId, BxStore.IndexValueAndBsn>, IDictionary<BinaryId, BxStore.IndexValueAndBsn>, ICollection<KeyValuePair<BinaryId, BxStore.IndexValueAndBsn>>, IEnumerable<KeyValuePair<BinaryId, BxStore.IndexValueAndBsn>>, IEnumerable
{
	internal static readonly IdNamespace IdNamespace = new IdNamespace
	{
		{
			typeof(IndexLeafElement),
			1
		},
		{
			typeof(IndexLeafEntriesElement),
			2
		},
		{
			typeof(IndexLeafEntryElement),
			3
		},
		{
			typeof(IndexLeafEntry2Element),
			4
		},
		{
			typeof(IndexLeafEntry3Element),
			5
		},
		{
			typeof(IndexLeafTombstoneEntryElement),
			6
		},
		{
			typeof(IndexLeafTombstoneEntry2Element),
			7
		},
		{
			typeof(IndexLeafTombstoneEntry3Element),
			8
		},
		{
			typeof(PreviousCommittedIndexLeafElement),
			9
		}
	};

	private readonly Dictionary<BinaryId, BxStore.IndexValueAndBsn> _entries;

	public int Count => _entries.Count;

	public bool IsReadOnly => true;

	public BxStore.IndexValueAndBsn this[BinaryId key]
	{
		get
		{
			return _entries[key];
		}
		set
		{
			throw new NotSupportedException("Index is R/O");
		}
	}

	public ICollection<BinaryId> Keys => _entries.Keys;

	public ICollection<BxStore.IndexValueAndBsn> Values => _entries.Values;

	public FlatIndex(Atom data)
	{
		Dictionary<BinaryId, BxStore.IndexValueAndBsn> dictionary = null;
		using (new PushIdNamespace(IdNamespace))
		{
			IndexLeafElement indexLeafElement = IndexLeafElement.Read(data, 0uL);
			foreach (SerializationElement child in indexLeafElement.Children)
			{
				if (child is IndexLeafEntriesElement entriesElement)
				{
					if (dictionary != null)
					{
						throw new ErrorExceptionTag(23938334u, ErrorValue.InvalidSerialization, "Multiple entry collections");
					}
					dictionary = new Dictionary<BinaryId, BxStore.IndexValueAndBsn>();
					ReadEntries(entriesElement, dictionary);
				}
			}
			if (dictionary == null)
			{
				throw new ErrorExceptionTag(23938335u, ErrorValue.InvalidSerialization, "Entry collection not found");
			}
		}
		_entries = dictionary;
	}

	internal static void ReadEntries(SerializationElement entriesElement, Dictionary<BinaryId, BxStore.IndexValueAndBsn> entries)
	{
		SerializationElement[] preAllocSerializationElements = new SerializationElement[3]
		{
			new IndexLeafEntryElement(),
			new IndexLeafEntry2Element(),
			new IndexLeafEntry3Element()
		};
		SerializationElement nextChild;
		while ((nextChild = entriesElement.GetNextChild(preAllocSerializationElements)) != null)
		{
			if (nextChild is IndexLeafEntryElement indexLeafEntryElement)
			{
				BinaryId key = BinaryId.FromGuidFollowedByUInt32Postfix(indexLeafEntryElement.Key);
				entries.Add(key, new BxStore.IndexValueAndBsn(new BxStore.IndexValue(indexLeafEntryElement.Value), indexLeafEntryElement.Bsn));
			}
			if (nextChild is IndexLeafEntry2Element indexLeafEntry2Element)
			{
				BinaryId key2 = new BinaryId(indexLeafEntry2Element.KeyExtendedGuid1);
				entries.Add(key2, new BxStore.IndexValueAndBsn(new BxStore.IndexValue(indexLeafEntry2Element.Value), indexLeafEntry2Element.Bsn));
			}
			if (nextChild is IndexLeafEntry3Element indexLeafEntry3Element)
			{
				BinaryId key3 = new BinaryId(indexLeafEntry3Element.KeyExtendedGuid1, indexLeafEntry3Element.KeyExtendedGuid2);
				entries.Add(key3, new BxStore.IndexValueAndBsn(new BxStore.IndexValue(indexLeafEntry3Element.Value), indexLeafEntry3Element.Bsn));
			}
			if (nextChild is IndexLeafTombstoneEntryElement indexLeafTombstoneEntryElement)
			{
				BinaryId key4 = BinaryId.FromGuidFollowedByUInt32Postfix(indexLeafTombstoneEntryElement.Key);
				entries.Add(key4, new BxStore.IndexValueAndBsn(new BxStore.IndexValue(null), indexLeafTombstoneEntryElement.Bsn));
			}
			if (nextChild is IndexLeafTombstoneEntry2Element indexLeafTombstoneEntry2Element)
			{
				BinaryId key5 = new BinaryId(indexLeafTombstoneEntry2Element.KeyExtendedGuid1);
				entries.Add(key5, new BxStore.IndexValueAndBsn(new BxStore.IndexValue(null), indexLeafTombstoneEntry2Element.Bsn));
			}
			if (nextChild is IndexLeafTombstoneEntry3Element indexLeafTombstoneEntry3Element)
			{
				BinaryId key6 = new BinaryId(indexLeafTombstoneEntry3Element.KeyExtendedGuid1, indexLeafTombstoneEntry3Element.KeyExtendedGuid2);
				entries.Add(key6, new BxStore.IndexValueAndBsn(new BxStore.IndexValue(null), indexLeafTombstoneEntry3Element.Bsn));
			}
		}
	}

	public IEnumerator<KeyValuePair<BinaryId, BxStore.IndexValueAndBsn>> GetEnumerator()
	{
		return _entries.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable)_entries).GetEnumerator();
	}

	public void Add(KeyValuePair<BinaryId, BxStore.IndexValueAndBsn> item)
	{
		throw new NotSupportedException("Index is R/O");
	}

	public void Clear()
	{
		throw new NotSupportedException("Index is R/O");
	}

	public bool Contains(KeyValuePair<BinaryId, BxStore.IndexValueAndBsn> item)
	{
		return _entries.Contains(item);
	}

	public void CopyTo(KeyValuePair<BinaryId, BxStore.IndexValueAndBsn>[] array, int arrayIndex)
	{
		throw new NotSupportedException();
	}

	public bool Remove(KeyValuePair<BinaryId, BxStore.IndexValueAndBsn> item)
	{
		throw new NotSupportedException("Index is R/O");
	}

	public bool ContainsKey(BinaryId key)
	{
		return _entries.ContainsKey(key);
	}

	public void Add(BinaryId key, BxStore.IndexValueAndBsn value)
	{
		throw new NotSupportedException("Index is R/O");
	}

	public bool Remove(BinaryId key)
	{
		throw new NotSupportedException("Index is R/O");
	}

	public bool TryGetValue(BinaryId key, out BxStore.IndexValueAndBsn value)
	{
		return _entries.TryGetValue(key, out value);
	}

	public IList<BxStore.IndexEntry> QueryChanges(ulong bsn)
	{
		List<BxStore.IndexEntry> list = new List<BxStore.IndexEntry>();
		foreach (KeyValuePair<BinaryId, BxStore.IndexValueAndBsn> entry in _entries)
		{
			if (entry.Value.Bsn > bsn)
			{
				list.Add(new BxStore.IndexEntry(entry.Key, entry.Value.Value, entry.Value.Bsn));
				MetricCollector.NumericIncrement("BxStore.ChangeQueriedIndexEntries");
			}
		}
		return list;
	}

	public KeyValuePair<BinaryId, BxStore.IndexValueAndBsn> GetAtIndex(int index)
	{
		throw new NotSupportedException();
	}

	public void SetAtIndex(int index, BxStore.IndexValueAndBsn value)
	{
		throw new NotSupportedException();
	}

	public int IndexOfKey(BinaryId key)
	{
		throw new NotSupportedException();
	}

	public IEnumerable<KeyValuePair<BinaryId, BxStore.IndexValueAndBsn>> EnumerateGreaterThanOrEqual(BinaryId key)
	{
		throw new NotSupportedException();
	}

	public IEnumerable<KeyValuePair<BinaryId, BxStore.IndexValueAndBsn>> EnumerateLessThanOrEqual(BinaryId key)
	{
		throw new NotSupportedException();
	}

	public ulong AllocateBsn()
	{
		throw new NotSupportedException();
	}
}
