using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.PerformanceTracing;

namespace Cobalt.StreamStorage;

public class StreamGraph : DataElementGraphNew, IObjectStorage
{
	private sealed class ObjectStorageUpdateTransactionImpl : IObjectStorageUpdateTransaction, IDisposable
	{
		private readonly StreamGraph _graph;

		private readonly DataElementGraphUpdate _graphUpdate;

		public ObjectStorageUpdateTransactionImpl(StreamGraph graph)
		{
			_graph = graph;
			_graphUpdate = graph.CreateUpdateTransaction();
		}

		public void Commit()
		{
			_graphUpdate.Commit();
		}

		public void Abort()
		{
			_graphUpdate.Abort();
		}

		public void Dispose()
		{
			_graphUpdate.Dispose();
		}
	}

	public StreamStorageConfig StreamStorageConfig { get; private set; }

	public ScopePath ScopePath { get; private set; }

	public StreamIndexNode StreamIndex
	{
		get
		{
			return (StreamIndexNode)base.Root;
		}
		set
		{
			base.Root = value;
		}
	}

	public int CountOfObjects
	{
		get
		{
			if (StreamIndex == null)
			{
				return 0;
			}
			return StreamIndex.CountOfObjects;
		}
	}

	static StreamGraph()
	{
		StreamIndexNode.Register();
		StreamNode.Register();
		CompositeStreamBlobNode.Register();
		DataStreamBlobNodeUsingAtom.Register();
		DictionaryStorageObjectNode.Register();
		ExpiryDictionaryStorageObjectNode.Register();
		ExpiryDictionaryKeyIndexNode.Register();
		ExpiryDictionaryTimeIndexNode.Register();
		ExpiryDictionaryValueNode.Register();
	}

	public StreamGraph(DataElementGraphStore store, Config config = null, StreamStorageConfig streamStorageConfig = null, ScopePath scopePath = null)
		: base(store, config)
	{
		StreamStorageConfig = streamStorageConfig ?? StreamStorageConfig.Default;
		ScopePath = scopePath;
	}

	public StreamGraph(DataElementGraphStore store, Config config, ScopePath scopePath)
		: base(store, config)
	{
		ScopePath = scopePath;
	}

	public StreamGraph(DataElementGraphStore store, Config config)
		: base(store, config)
	{
		ScopePath = ScopePath.Content;
	}

	public StreamGraph(HostBlobStore hostBlobStore, Config config = null, StreamStorageConfig streamStorageConfig = null, ScopePath scopePath = null)
		: this(new StreamGraphStoreInBlobs(hostBlobStore), config, scopePath)
	{
		StreamStorageConfig = streamStorageConfig ?? StreamStorageConfig.Default;
	}

	public StreamIndexNode GetStreamIndexEnsureExist()
	{
		using (new PushExtendedGuidAllocator(GetUpdateThrowIfNull().GuidAllocator))
		{
			if (StreamIndex == null)
			{
				StreamIndex = new StreamIndexNode(GetUpdateThrowIfNull(), DataElementGraphNodeId.New());
			}
			return StreamIndex;
		}
	}

	public TStorageObjectNode GetStorageObjectNode<TStorageObjectNode>(BinaryId id) where TStorageObjectNode : DataElementGraphNode, IStorageObject
	{
		using (ComponentTracer.Create(ComponentId.StreamGraph, Log.Level.Verbose, "GetStorageObjectNode", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\StreamStorage\\StreamGraph.cs", 141))
		{
			if (StreamIndex == null)
			{
				return null;
			}
			return StreamIndex.GetStorageObjectNode<TStorageObjectNode>(id);
		}
	}

	public TStorageObjectNode GetStorageObjectNodeEnsure<TStorageObjectNode>(BinaryId id) where TStorageObjectNode : DataElementGraphNode, IStorageObject
	{
		using (ComponentTracer.Create(ComponentId.StreamGraph, Log.Level.Verbose, "GetStorageObjectNodeEnsure", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\StreamStorage\\StreamGraph.cs", 157))
		{
			return GetStreamIndexEnsureExist().GetStorageObjectNode<TStorageObjectNode>(id, createIfNotExist: true);
		}
	}

	public Atom GetStreamData(BinaryId streamId)
	{
		using (ComponentTracer.Create(ComponentId.StreamGraph, Log.Level.Verbose, "GetStreamData", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\StreamStorage\\StreamGraph.cs", 170))
		{
			StreamNode storageObjectNode = GetStorageObjectNode<StreamNode>(streamId);
			if (storageObjectNode == null)
			{
				return null;
			}
			return new StreamStorageAtom(storageObjectNode.StreamTopology, StreamStorageConfig.ReadPrefetchGranularityInBytes);
		}
	}

	public void SetStream(BinaryId streamId, ByteData source, UnitOfChangeAnalyzer analyzer = null, StreamAccessHints streamAccessHints = null)
	{
		using (ComponentTracer.Create(ComponentId.StreamGraph, Log.Level.Verbose, "SetStream", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\StreamStorage\\StreamGraph.cs", 192))
		{
			using (new PushExtendedGuidAllocator(base.Update.GuidAllocator))
			{
				StreamBlobNode streamTopology = StreamBlobNode.BuildTopology(source, analyzer, 2, streamAccessHints);
				StreamNode streamNode = new StreamNode(GetUpdateThrowIfNull());
				streamNode.StreamTopology = streamTopology;
				StreamNode child = streamNode;
				GetStreamIndexEnsureExist().SetChild(streamId, child);
			}
		}
	}

	protected override bool IsValidRoot(DataElementGraphNode node)
	{
		return node is StreamIndexNode;
	}

	public override DataElementGraphUpdate CreateUpdateTransaction(DataElementGraphUpdateOptions options)
	{
		using (ComponentTracer.Create(ComponentId.StreamGraph, Log.Level.Verbose, "CreateUpdateTransaction", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\StreamStorage\\StreamGraph.cs", 211))
		{
			return base.CreateUpdateTransaction(options);
		}
	}

	IObjectStorageUpdateTransaction IObjectStorage.CreateUpdateTransaction()
	{
		return new ObjectStorageUpdateTransactionImpl(this);
	}

	public TStorageObject CreateStorageObject<TStorageObject>() where TStorageObject : IStorageObject
	{
		if (typeof(TStorageObject) == typeof(IStreamStorageObject))
		{
			return (TStorageObject)(object)new StreamNode(GetUpdateThrowIfNull());
		}
		if (typeof(TStorageObject) == typeof(IDictionaryStorageObject))
		{
			return (TStorageObject)(object)new DictionaryStorageObjectNode(GetUpdateThrowIfNull());
		}
		if (typeof(TStorageObject) == typeof(IExpiryDictionaryStorageObject))
		{
			return (TStorageObject)(object)new ExpiryDictionaryStorageObjectNode(GetUpdateThrowIfNull());
		}
		throw new MissingCodeException();
	}

	public IStorageObject GetStorageObject(BinaryId id)
	{
		using (ComponentTracer.Create(ComponentId.StreamGraph, Log.Level.Verbose, "GetStorageObject", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\StreamStorage\\StreamGraph.cs", 278))
		{
			return StreamIndex.GetStorageObject(id);
		}
	}

	public TStorageObject GetStorageObject<TStorageObject>(BinaryId id, bool nullIfWrongType = false) where TStorageObject : class, IStorageObject
	{
		IStorageObject storageObject = GetStorageObject(id);
		if (storageObject == null)
		{
			return null;
		}
		TStorageObject val = storageObject as TStorageObject;
		if (val == null && !nullIfWrongType)
		{
			throw new ErrorExceptionTag(33629144u, ErrorValue.UnexpectedStorageObject);
		}
		return val;
	}

	public TStorageObject GetStorageObjectEnsure<TStorageObject>(BinaryId id) where TStorageObject : class, IStorageObject
	{
		using (ComponentTracer.Create(ComponentId.StreamGraph, Log.Level.Verbose, "GetStorageObjectEnsure", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\StreamStorage\\StreamGraph.cs", 297))
		{
			if (typeof(TStorageObject) == typeof(IStreamStorageObject))
			{
				return (TStorageObject)(object)GetStreamIndexEnsureExist().GetStorageObjectNode<StreamNode>(id, createIfNotExist: true);
			}
			if (typeof(TStorageObject) == typeof(IDictionaryStorageObject))
			{
				return (TStorageObject)(object)GetStreamIndexEnsureExist().GetStorageObjectNode<DictionaryStorageObjectNode>(id, createIfNotExist: true);
			}
			if (typeof(TStorageObject) == typeof(IExpiryDictionaryStorageObject))
			{
				return (TStorageObject)(object)GetStreamIndexEnsureExist().GetStorageObjectNode<ExpiryDictionaryStorageObjectNode>(id, createIfNotExist: true);
			}
			throw new MissingCodeException();
		}
	}

	public IEnumerable<BinaryId> GetObjectIds()
	{
		if (StreamIndex == null)
		{
			return Enumerable.Empty<BinaryId>();
		}
		return StreamIndex.StorageObjectIds;
	}

	public StorageObjectInfo GetStorageObjectInfo(BinaryId id)
	{
		throw new NotImplementedException();
	}

	public bool RemoveObject(BinaryId id)
	{
		return StreamIndex.ChildDictionary.Remove(id);
	}
}
