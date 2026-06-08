using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Base;
using Cobalt.Serialization;
using Cobalt.SerializationElements.GuidTable;

namespace Cobalt;

public class GuidTable : ICobaltSerializable, IDiagnosticDumpable
{
	private class Mapping : IEnumerable<KeyValuePair<uint, ArrayGuid>>, IEnumerable
	{
		private readonly Dictionary<ArrayGuid, uint> _guidToIndex;

		private readonly Dictionary<uint, ArrayGuid> _indexToGuid;

		public int Count => _guidToIndex.Count;

		public Mapping()
		{
			_guidToIndex = new Dictionary<ArrayGuid, uint>();
			_indexToGuid = new Dictionary<uint, ArrayGuid>();
		}

		public Mapping(int capacity)
		{
			_guidToIndex = new Dictionary<ArrayGuid, uint>(capacity);
			_indexToGuid = new Dictionary<uint, ArrayGuid>(capacity);
		}

		public Mapping(Mapping mapping)
		{
			_guidToIndex = new Dictionary<ArrayGuid, uint>(mapping._guidToIndex);
			_indexToGuid = new Dictionary<uint, ArrayGuid>(mapping._indexToGuid);
		}

		public void Add(ArrayGuid guid, uint index)
		{
			if (_guidToIndex.ContainsKey(guid) || _indexToGuid.ContainsKey(index))
			{
				throw new ErrorExceptionTag(18675458u, ErrorValue.InvalidSerialization);
			}
			_guidToIndex.Add(guid, index);
			_indexToGuid.Add(index, guid);
		}

		public bool Contains(ArrayGuid guid)
		{
			return _guidToIndex.ContainsKey(guid);
		}

		public bool Contains(uint index)
		{
			return _indexToGuid.ContainsKey(index);
		}

		public bool TryGet(ArrayGuid guid, out uint index)
		{
			return _guidToIndex.TryGetValue(guid, out index);
		}

		public bool TryGet(uint index, out ArrayGuid guid)
		{
			return _indexToGuid.TryGetValue(index, out guid);
		}

		public IEnumerator<KeyValuePair<uint, ArrayGuid>> GetEnumerator()
		{
			return _indexToGuid.GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}
	}

	public class Builder
	{
		private Mapping _indexAndGuids;

		private uint _nextIndex;

		public Builder()
		{
			_indexAndGuids = new Mapping();
			_nextIndex = 0u;
		}

		public Builder(GuidTable guidTable)
		{
			_indexAndGuids = new Mapping(guidTable._indexAndGuids);
			_nextIndex = guidTable._nextIndex;
		}

		public void Add(ArrayGuid guid)
		{
			checked
			{
				if (!_indexAndGuids.Contains(guid))
				{
					_indexAndGuids.Add(guid, _nextIndex);
					_nextIndex++;
				}
			}
		}

		public void Add(ArrayGuid guid, uint index)
		{
			_indexAndGuids.Add(guid, index);
			_nextIndex = Math.Max(_nextIndex, checked(index + 1));
		}

		public ArrayGuid? IndexToGuidHash(uint index, bool nullIfNotFound)
		{
			if (_indexAndGuids.TryGet(index, out var guid))
			{
				return guid;
			}
			if (nullIfNotFound)
			{
				return null;
			}
			throw new ErrorExceptionTag(18675459u, ErrorValue.GuidIndexInvalid);
		}

		public void BuildHistogramAndAddGuids(params IEnumerable<ArrayGuid>[] enumGuids)
		{
			Dictionary<ArrayGuid, int> dictionary = new Dictionary<ArrayGuid, int>();
			foreach (ArrayGuid item in enumGuids.SelectMany((IEnumerable<ArrayGuid> guids) => guids))
			{
				if (PushGlobalGuidTable.Current == null || PushGlobalGuidTable.Current.GuidHashToIndex(item) == uint.MaxValue)
				{
					dictionary.TryGetValue(item, out var value);
					dictionary[item] = checked(value + 1);
				}
			}
			foreach (KeyValuePair<ArrayGuid, int> item2 in dictionary.Where((KeyValuePair<ArrayGuid, int> keyvalue) => keyvalue.Value > 3))
			{
				Add(item2.Key);
			}
		}

		public GuidTable FinishBuild()
		{
			Mapping indexAndGuids = _indexAndGuids;
			_indexAndGuids = null;
			return new GuidTable(indexAndGuids, _nextIndex);
		}
	}

	public static readonly GuidTable Empty = new GuidTable();

	private static readonly IdNamespace IdNamespace = new IdNamespace { 
	{
		typeof(GuidTableEntryElement),
		1
	} };

	private readonly Mapping _indexAndGuids;

	private readonly uint _nextIndex;

	private readonly bool _dynamicForRecovery;

	public int Count
	{
		get
		{
			if (_dynamicForRecovery)
			{
				throw new NotSupportedException("Not supported in dynamic recovery mode");
			}
			return _indexAndGuids.Count;
		}
	}

	public IEnumerable<KeyValuePair<uint, ArrayGuid>> Entries => _indexAndGuids.Select((KeyValuePair<uint, ArrayGuid> x) => new KeyValuePair<uint, ArrayGuid>(x.Key, x.Value));

	public FormattedString DiagnosticDumpName => "Guid Table";

	public static GuidTable FromSerialization(GuidTableElement guidTableElement)
	{
		Mapping mapping = new Mapping();
		using (new PushIdNamespace(IdNamespace))
		{
			SerializationElement[] preAllocSerializationElements = new SerializationElement[1]
			{
				new GuidTableEntryElement()
			};
			SerializationElement nextChild;
			while ((nextChild = guidTableElement.GetNextChild(preAllocSerializationElements)) != null)
			{
				if (nextChild is GuidTableEntryElement guidTableEntryElement)
				{
					mapping.Add(guidTableEntryElement.Guid, checked((uint)guidTableEntryElement.Index));
				}
			}
		}
		return new GuidTable(mapping);
	}

	public static GuidTable CreateDynamicForRecovery(GuidTable initialEntries = null)
	{
		return new GuidTable(dynamicForRecovery: true, initialEntries);
	}

	public uint GuidHashToIndex(ArrayGuid guid)
	{
		if (_dynamicForRecovery)
		{
			throw new NotSupportedException("Not supported in dynamic recovery mode");
		}
		if (_indexAndGuids.TryGet(guid, out var index))
		{
			return index;
		}
		return uint.MaxValue;
	}

	public ArrayGuid IndexToGuidHash(uint index)
	{
		if (_indexAndGuids.TryGet(index, out var guid))
		{
			return guid;
		}
		if (_dynamicForRecovery)
		{
			guid = ArrayGuid.NewGuid();
			_indexAndGuids.Add(guid, index);
			return guid;
		}
		throw new ErrorExceptionTag(18675460u, ErrorValue.GuidIndexInvalid);
	}

	public ArrayGuid? IndexToGuidHash(uint index, bool nullIfNotFound)
	{
		if (_indexAndGuids.TryGet(index, out var guid))
		{
			return guid;
		}
		if (nullIfNotFound)
		{
			return null;
		}
		throw new ErrorExceptionTag(18675461u, ErrorValue.GuidIndexInvalid);
	}

	public bool ContainsGuid(ArrayGuid guid)
	{
		if (_dynamicForRecovery)
		{
			throw new NotSupportedException("Not supported in dynamic recovery mode");
		}
		return _indexAndGuids.Contains(guid);
	}

	public bool IsSuperSetOf(GuidTable guidTable)
	{
		if (Count < guidTable.Count)
		{
			return false;
		}
		foreach (KeyValuePair<uint, ArrayGuid> indexAndGuid in guidTable._indexAndGuids)
		{
			if (!_indexAndGuids.TryGet(indexAndGuid.Key, out var guid))
			{
				return false;
			}
			if (guid != indexAndGuid.Value)
			{
				return false;
			}
		}
		return true;
	}

	public static GuidTable Merge(IEnumerable<GuidTable> guidTables)
	{
		Builder builder = new Builder();
		foreach (GuidTable guidTable in guidTables)
		{
			foreach (KeyValuePair<uint, ArrayGuid> entry in guidTable.Entries)
			{
				ArrayGuid? arrayGuid = builder.IndexToGuidHash(entry.Key, nullIfNotFound: true);
				if (arrayGuid.HasValue)
				{
					if (arrayGuid != (ArrayGuid?)entry.Value)
					{
						return null;
					}
				}
				else
				{
					builder.Add(entry.Value, entry.Key);
				}
			}
		}
		return builder.FinishBuild();
	}

	public static GuidTable Deserialize(SerializationReader reader)
	{
		GuidTableElement guidTableElement = GuidTableElement.Deserialize(reader);
		return FromSerialization(guidTableElement);
	}

	public void Serialize(SerializationWriter writer, int idOfRootElement, int scope = 0)
	{
		GuidTableElement element = new GuidTableElement();
		writer.WriteStart(element, idOfRootElement);
		using (new PushIdNamespace(IdNamespace))
		{
			foreach (KeyValuePair<uint, ArrayGuid> indexAndGuid in _indexAndGuids)
			{
				writer.Write(new GuidTableEntryElement
				{
					Index = indexAndGuid.Key,
					Guid = indexAndGuid.Value
				});
			}
		}
		writer.WriteEnd(element);
	}

	public object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable("Index", "Guid");
		foreach (KeyValuePair<uint, ArrayGuid> indexAndGuid in _indexAndGuids)
		{
			diagnosticDumpTable.AddRow(indexAndGuid.Key, indexAndGuid.Value);
		}
		return diagnosticDumpTable;
	}

	private GuidTable(Mapping indexAndGuids, uint nextIndex = uint.MaxValue)
	{
		_indexAndGuids = indexAndGuids;
		_nextIndex = nextIndex;
		if (_nextIndex == uint.MaxValue)
		{
			_nextIndex = ((_indexAndGuids.Count > 0) ? checked(_indexAndGuids.Max((KeyValuePair<uint, ArrayGuid> x) => x.Key) + 1) : 0u);
		}
	}

	private GuidTable()
	{
		_indexAndGuids = new Mapping(0);
		_nextIndex = 0u;
	}

	private GuidTable(bool dynamicForRecovery, GuidTable initialEntries)
	{
		if (!dynamicForRecovery)
		{
			throw new ArgumentException("dynamicForRecovery must be true", "dynamicForRecovery");
		}
		_indexAndGuids = new Mapping();
		if (initialEntries != null)
		{
			foreach (KeyValuePair<uint, ArrayGuid> entry in initialEntries.Entries)
			{
				_indexAndGuids.Add(entry.Value, entry.Key);
			}
		}
		_dynamicForRecovery = true;
	}
}
