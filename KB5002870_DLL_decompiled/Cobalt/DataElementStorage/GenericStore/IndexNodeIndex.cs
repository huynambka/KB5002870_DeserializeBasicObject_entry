using System.Collections.Generic;
using System.Linq;
using Cobalt.Base;
using Cobalt.Base.Collections;
using Cobalt.Base.IO;
using Cobalt.BlobStorage;

namespace Cobalt.DataElementStorage.GenericStore;

public class IndexNodeIndex : SortedDictionaryBase<BinaryId, DataElementGraphNodeId>
{
	private IReadOnlyBxIndex _readIndex;

	private IWriteableBxIndex _writeIndex;

	public override int Count => IndexForRead.Count;

	public override ICollection<BinaryId> Keys => IndexForRead.Keys;

	public override ICollection<DataElementGraphNodeId> Values => IndexForRead.Values.SelectCollection(From);

	private IReadOnlyBxIndex IndexForRead => _readIndex;

	private IWriteableBxIndex IndexForWrite => _writeIndex;

	public IndexNodeIndex(IReadOnlyBxIndex index)
	{
		_readIndex = index;
	}

	public IndexNodeIndex(IWriteableBxIndex index)
	{
		_readIndex = index;
		_writeIndex = index;
	}

	public void SetCommitted(IReadOnlyBxIndex index)
	{
		_readIndex = index;
		_writeIndex = null;
	}

	public void Zombie()
	{
		_readIndex = null;
		_writeIndex = null;
	}

	public override IEnumerator<KeyValuePair<BinaryId, DataElementGraphNodeId>> GetEnumerator()
	{
		return IndexForRead.Select((KeyValuePair<BinaryId, BxStore.IndexValueAndBsn> kv) => new KeyValuePair<BinaryId, DataElementGraphNodeId>(kv.Key, From(kv.Value))).GetEnumerator();
	}

	public override void Clear()
	{
		IndexForWrite.Clear();
	}

	public override bool ContainsKey(BinaryId key)
	{
		return IndexForRead.ContainsKey(key);
	}

	public override bool Remove(BinaryId key)
	{
		return IndexForWrite.Remove(key);
	}

	public override bool TryGetValue(BinaryId key, out DataElementGraphNodeId value)
	{
		if (!IndexForRead.TryGetValue(key, out var value2))
		{
			value = default(DataElementGraphNodeId);
			return false;
		}
		value = From(value2);
		return true;
	}

	public override KeyValuePair<BinaryId, DataElementGraphNodeId> GetAtIndex(int index)
	{
		KeyValuePair<BinaryId, BxStore.IndexValueAndBsn> atIndex = IndexForRead.GetAtIndex(index);
		return new KeyValuePair<BinaryId, DataElementGraphNodeId>(atIndex.Key, From(atIndex.Value));
	}

	public override void SetAtIndex(int index, DataElementGraphNodeId value)
	{
		IndexForWrite.SetAtIndex(index, From(value));
	}

	public override int IndexOfKey(BinaryId key)
	{
		return IndexForRead.IndexOfKey(key);
	}

	public override IEnumerable<KeyValuePair<BinaryId, DataElementGraphNodeId>> EnumerateGreaterThanOrEqual(BinaryId key)
	{
		return from kv in IndexForRead.EnumerateGreaterThanOrEqual(key)
			select new KeyValuePair<BinaryId, DataElementGraphNodeId>(kv.Key, From(kv.Value));
	}

	public override IEnumerable<KeyValuePair<BinaryId, DataElementGraphNodeId>> EnumerateLessThanOrEqual(BinaryId key)
	{
		return from kv in IndexForRead.EnumerateLessThanOrEqual(key)
			select new KeyValuePair<BinaryId, DataElementGraphNodeId>(kv.Key, From(kv.Value));
	}

	public override void Add(BinaryId key, DataElementGraphNodeId value, bool okIfExists)
	{
		if (okIfExists)
		{
			IndexForWrite[key] = From(value);
		}
		else
		{
			IndexForWrite.Add(key, From(value));
		}
	}

	private DataElementGraphNodeId From(BxStore.IndexValueAndBsn indexValueAndBsn)
	{
		return new DataElementGraphNodeId(new BinaryId(indexValueAndBsn.Value.ValueData));
	}

	private BxStore.IndexValueAndBsn From(DataElementGraphNodeId id)
	{
		return new BxStore.IndexValueAndBsn(new BxStore.IndexValue(Atom.CreateFromArray(id.Value.ToByteArray())), 0uL);
	}
}
