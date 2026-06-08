using System;
using System.Collections.Generic;
using Cobalt.Base;
using Cobalt.Base.Collections;
using Cobalt.Base.IO;
using Cobalt.Serialization;
using Cobalt.SerializationElements.HostLockingStoreOnHostBlobStore;

namespace Cobalt;

public class HostMetadataStoreOnHostBlobStore : HostMetadataStore
{
	private class UpdateImpl : Update
	{
		private readonly HostMetadataStoreOnHostBlobStore _parentStore;

		private readonly List<KeyValuePair<string, Property>> _keysToAdd = new List<KeyValuePair<string, Property>>();

		private readonly List<string> _keysToDelete = new List<string>();

		public UpdateImpl(HostMetadataStoreOnHostBlobStore parentStore)
		{
			_parentStore = parentStore;
		}

		public override void Set(string key, PropertyValue value)
		{
			if (_keysToDelete.Contains(key))
			{
				_keysToDelete.Remove(key);
			}
			_keysToAdd.Add(new KeyValuePair<string, Property>(key, new Property(key, value)));
		}

		public override void Remove(string key)
		{
			if (_keysToAdd.Exists((KeyValuePair<string, Property> pair) => pair.Key == key))
			{
				_keysToAdd.Remove((KeyValuePair<string, Property> pair) => pair.Key == key);
			}
			_keysToDelete.Add(key);
		}

		public override void Abort()
		{
			_keysToAdd.Clear();
			_keysToDelete.Clear();
		}

		protected override void OnCommit()
		{
			if (_parentStore._table == null)
			{
				_parentStore.LoadStore();
			}
			foreach (string item in _keysToDelete)
			{
				_parentStore._table.Remove(item);
			}
			foreach (KeyValuePair<string, Property> item2 in _keysToAdd)
			{
				_parentStore._table[item2.Key] = item2.Value;
			}
			_parentStore.CommitStore();
		}
	}

	public static FilePartitionId HostMetadataStoreDataPartitionId = new FilePartitionId(ArrayGuid.Parse("{E2955B19-DF26-47B5-BEE5-6BF8ED6574F3}"));

	public List<FilePartitionId> SupportedPartitions = new List<FilePartitionId> { HostMetadataStoreDataPartitionId };

	internal static readonly IdNamespace HostMetadataStoreNamespace = new IdNamespace
	{
		{
			typeof(MetadataStore),
			1
		},
		{
			typeof(MetadataKeyValuePair),
			2
		}
	};

	private Dictionary<string, Property> _table;

	private readonly CobaltEndpoint _endpoint;

	public override string UniqueIdForCurrentUser => BasicCobaltUser.Anonymous.Login;

	public HostMetadataStoreOnHostBlobStore(EndpointUtils.CreateHostBlobStoreForPartition getHostBlobStore, DisposalEscrow disposal)
	{
		_endpoint = EndpointUtils.CreateCobaltEndpoint(disposal, getHostBlobStore, SupportedPartitions);
	}

	public override void ExecuteQuery(IEnumerable<Query> queries)
	{
		LoadStore();
		foreach (Query query in queries)
		{
			if (query is KeyQuery)
			{
				KeyQuery keyQuery = query as KeyQuery;
				keyQuery.Value = _table[keyQuery.Key];
				continue;
			}
			if (query is FullQuery)
			{
				FullQuery fullQuery = query as FullQuery;
				List<KeyValuePair<string, Property>> list = new List<KeyValuePair<string, Property>>();
				foreach (string key in _table.Keys)
				{
					if (_table[key] != null)
					{
						list.Add(new KeyValuePair<string, Property>(key, _table[key]));
					}
				}
				fullQuery.Results = list;
				continue;
			}
			throw new InvalidOperationException("Unsupported query type");
		}
	}

	public override Update CreateUpdate()
	{
		return new UpdateImpl(this);
	}

	private void LoadStore()
	{
		Dictionary<string, Property> dictionary = new Dictionary<string, Property>();
		using (new PushIdNamespace(HostMetadataStoreNamespace))
		{
			GenericFda genericFda = new GenericFda(_endpoint, HostMetadataStoreDataPartitionId);
			StreamFromBytes stream = new StreamFromBytes(genericFda.GetContentStream());
			Atom atom = Atom.CreateFromStream(stream);
			if (atom.Length == 0)
			{
				_table = dictionary;
				return;
			}
			MetadataStore metadataStore = MetadataStore.Read(atom, 0uL);
			SerializationElement nextChild;
			while ((nextChild = metadataStore.GetNextChild()) != null)
			{
				if (nextChild is MetadataKeyValuePair metadataKeyValuePair)
				{
					dictionary[metadataKeyValuePair.Key] = Property.Load(metadataKeyValuePair.Key, metadataKeyValuePair.Value);
				}
			}
			_table = dictionary;
		}
	}

	private void CommitStore()
	{
		if (_table == null)
		{
			return;
		}
		using (new PushIdNamespace(HostMetadataStoreNamespace))
		{
			AtomBuilder atomBuilder = new AtomBuilder();
			BinarySerializationWriter binarySerializationWriter = new BinarySerializationWriter(atomBuilder);
			MetadataStore element = new MetadataStore();
			binarySerializationWriter.WriteStart(element);
			foreach (string key in _table.Keys)
			{
				if (_table[key] != null)
				{
					MetadataKeyValuePair metadataKeyValuePair = new MetadataKeyValuePair();
					metadataKeyValuePair.Key = key;
					metadataKeyValuePair.Value = ((_table[key] != null) ? _table[key].Value.SerializeToXmlText() : "");
					MetadataKeyValuePair element2 = metadataKeyValuePair;
					binarySerializationWriter.Write(element2);
				}
			}
			binarySerializationWriter.WriteEnd(element);
			binarySerializationWriter.Flush();
			Atom data = atomBuilder.FinishBuild();
			GenericFdaSingleStream genericFdaSingleStream = new GenericFdaSingleStream(_endpoint, HostMetadataStoreDataPartitionId);
			genericFdaSingleStream.CopyInto(data);
			genericFdaSingleStream.CommitChanges();
		}
	}
}
