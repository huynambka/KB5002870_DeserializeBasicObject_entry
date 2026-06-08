using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Cobalt.Base;
using Cobalt.Base.Collections;
using Cobalt.Base.IO;
using Cobalt.DataElementStorage.GenericStore;
using Cobalt.PerformanceTracing;

namespace Cobalt.StreamStorage;

public class StreamNode : StorageObjectNode, IStreamStorageObject, IStorageObject
{
	internal static readonly BinaryId StreamTopologyKey = new BinaryId(1);

	public override DataElementGraphNodeType NodeType => new DataElementGraphNodeType(IdSpace.Core, 34u);

	public long Length
	{
		get
		{
			if (StreamTopology == null)
			{
				return 0L;
			}
			return checked((long)StreamTopology.Length);
		}
	}

	public StreamStorageConfig StreamStorageConfig
	{
		get
		{
			if (base.TheGraph == null)
			{
				return StreamStorageConfig.Default;
			}
			return ((StreamGraph)base.TheGraph).StreamStorageConfig;
		}
	}

	public StreamBlobNode StreamTopology
	{
		get
		{
			return base.ChildDictionary.GetChild<StreamBlobNode>(StreamTopologyKey, onlyIfLoaded: false, nullIfNotExist: true);
		}
		set
		{
			base.ChildDictionary[StreamTopologyKey] = value;
		}
	}

	public DataElementGraphNodeId StreamTopologyId
	{
		get
		{
			if (base.ChildDictionary.ContainsKey(StreamTopologyKey))
			{
				return base.ChildDictionary.GetChildId(StreamTopologyKey);
			}
			return DataElementGraphNodeId.Nil;
		}
	}

	public static void Register()
	{
		IndexNode.Register(new DataElementGraphNodeType(IdSpace.Core, 34u), (DataElementGraphNodeId id, IndexNodeMetadata metadata, ISortedDictionary<BinaryId, DataElementGraphNodeId> edges) => new StreamNode(id, metadata, edges), (DataElementGraphUpdate update, DataElementGraphNodeId id) => new StreamNode(update, id), (DataElementGraphNodeId id, NewIndexNodeMetadata metadata, ISortedDictionary<BinaryId, DataElementGraphNodeId> edges) => new StreamNode(id, metadata, edges));
	}

	public StreamNode(DataElementGraphUpdate update, DataElementGraphNodeId id)
		: base(update, id)
	{
	}

	public StreamNode(DataElementGraphUpdate update)
		: base(update)
	{
	}

	public StreamNode(DataElementGraphNodeId id, IndexNodeMetadata metadata, ISortedDictionary<BinaryId, DataElementGraphNodeId> edges)
		: base(id, metadata, edges)
	{
	}

	public StreamNode(DataElementGraphNodeId id, NewIndexNodeMetadata metadata, ISortedDictionary<BinaryId, DataElementGraphNodeId> edges)
		: base(id, metadata, edges)
	{
	}

	public StreamNode(DataElementGraphNodeId id, IndexNodeEdges edges, int refCount = 0)
		: base(id, edges, refCount)
	{
	}

	public StreamNode(DataElementGraphNodeId id, ISortedDictionary<BinaryId, DataElementGraphNodeId> edges, int refCount = 0)
		: base(id, edges, refCount)
	{
	}

	protected override void OnDiagnosticDump(DiagnosticDumpTable table)
	{
	}

	public StreamInfo GetStreamInfo()
	{
		return new StreamInfo(StreamPath.Content, StreamTopology != null, (StreamTopology != null) ? StreamTopology.Length : 0, (StreamTopology != null) ? StreamTopology.XorHash : null, null);
	}

	public Task<StreamInfo> GetStreamInfoAsync()
	{
		throw new NotImplementedException();
	}

	public Atom GetStreamData(Atom coherencyToken)
	{
		return new StreamStorageAtom(StreamTopology, 0uL);
	}

	public IEnumerable<GetStreamDataResult> GetStreamData(IEnumerable<Range> streamRanges, Atom coherencyToken = null)
	{
		List<GetStreamDataResult> list = new List<GetStreamDataResult>();
		foreach (Range streamRange in streamRanges)
		{
			Range subset = Range.Intersection(Range.CreateFromFirstAndSize(0, Length), streamRange);
			list.Add(new GetStreamDataResult(new StreamStorageAtom(StreamTopology, StreamStorageConfig.ReadPrefetchGranularityInBytes).MakeAtom(subset), streamRange, checked((ulong)Length), null));
		}
		return list;
	}

	public Task<IEnumerable<GetStreamDataResult>> GetStreamDataAsync(IEnumerable<Range> streamRanges, Atom coherencyToken = null, AsyncArgs asyncArgs = null)
	{
		throw new NotImplementedException();
	}

	public GetStreamDataResult GetStreamData(Range streamRange, Stream destStream, Atom coherencyToken = null)
	{
		throw new NotImplementedException();
	}

	public Task<GetStreamDataResult> GetStreamDataAsync(Range streamRange, Stream destStream, Atom coherencyToken = null, AsyncArgs asyncArgs = null)
	{
		throw new NotImplementedException();
	}

	public void SetStreamData(ByteData data, bool isDiffGram, Atom coherencyToken, FileHash expectedFinalDataHash = null, StreamAccessHints streamAccessHints = null)
	{
		using (ComponentTracer.Create(ComponentId.StreamGraph, Log.Level.Verbose, "SetStreamData", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\StreamStorage\\StreamGraph.cs", 911))
		{
			using (new PushExtendedGuidAllocator(GetUpdateThrowIfNull().GuidAllocator))
			{
				if (isDiffGram)
				{
					throw new NotSupportedException();
				}
				StreamBlobNode streamTopology = StreamBlobNode.BuildTopology(data, null, 2, streamAccessHints);
				StreamTopology = streamTopology;
			}
		}
	}

	public Task SetStreamDataAsync(ByteData data, bool isDiffGram, Atom coherencyToken, FileHash expectedFinalDataHash = null, StreamAccessHints streamAccessHints = null, AsyncArgs asyncArgs = null)
	{
		throw new NotImplementedException();
	}

	public UpdateSessionStatus CreateStreamUpdateSession(ArrayGuid sessionId, Atom coherencyToken = null)
	{
		throw new NotImplementedException();
	}

	public Task<UpdateSessionStatus> CreateStreamUpdateSessionAsync(ArrayGuid sessionId, Atom coherencyToken = null, AsyncArgs asyncArgs = null)
	{
		throw new NotImplementedException();
	}

	public ulong StreamFragmentUpdate(ArrayGuid sessionId, Range streamRange, ByteData data, ulong? expectedFinalLength = null, bool isDiffGram = false, Atom coherencyToken = null)
	{
		throw new NotImplementedException();
	}

	public Task<ulong> StreamFragmentUpdateAsync(ArrayGuid sessionId, Range streamRange, ByteData data, ulong? expectedFinalLength = null, bool isDiffGram = false, Atom coherencyToken = null, AsyncArgs asyncArgs = null)
	{
		throw new NotImplementedException();
	}

	public void CommitUpdateSession(ArrayGuid sessionId, ulong? expectedLength = null, Atom coherencyToken = null, FileHash expectedFinalDataHash = null)
	{
		throw new NotImplementedException();
	}

	public Task CommitUpdateSessionAsync(ArrayGuid sessionId, ulong? expectedLength = null, Atom coherencyToken = null, FileHash expectedFinalDataHash = null, AsyncArgs asyncArgs = null)
	{
		throw new NotImplementedException();
	}

	public void AbortUpdateSession(ArrayGuid sessionId)
	{
		throw new NotImplementedException();
	}

	public Task AbortUpdateSessionAsync(ArrayGuid sessionId, AsyncArgs asyncArgs = null)
	{
		throw new NotImplementedException();
	}

	public UpdateSessionStatus GetUpdateSessionStatus(ArrayGuid sessionId)
	{
		throw new NotImplementedException();
	}

	public Task<UpdateSessionStatus> GetUpdateSessionStatusAsync(ArrayGuid sessionId, AsyncArgs asyncArgs = null)
	{
		throw new NotImplementedException();
	}

	public Manifest GetStreamManifest(UnitOfChangeAnalysis.AnalysisTypes analysisType, Atom coherencyToken)
	{
		throw new NotImplementedException();
	}

	public Task<Manifest> GetStreamManifestAsync(UnitOfChangeAnalysis.AnalysisTypes analysisType, Atom coherencyToken, AsyncArgs asyncArgs = null)
	{
		throw new NotImplementedException();
	}

	public DiffGram GetStreamDiffGram(Manifest manifest)
	{
		throw new NotImplementedException();
	}

	public Task<DiffGram> GetStreamDiffGramAsync(Manifest manifest, AsyncArgs asyncArgs = null)
	{
		throw new NotImplementedException();
	}
}
