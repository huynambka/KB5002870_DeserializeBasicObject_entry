using System.Collections.Generic;
using System.Linq;
using Cobalt.Base;
using Cobalt.Base.Graphing;
using Cobalt.Base.IO;
using Cobalt.DataElementSync;
using Cobalt.PerformanceTracing;

namespace Cobalt.StreamStorage;

public abstract class StreamBlobNode : DataElementNode
{
	private byte[] _xorHash;

	public BinaryId? StreamId
	{
		get
		{
			DataElementGraphNode dataElementGraphNode = this;
			DataElementGraphNode dataElementGraphNode2;
			StreamIndexNode streamIndexNode;
			do
			{
				if (dataElementGraphNode.Parents.Count != 1)
				{
					return null;
				}
				dataElementGraphNode2 = dataElementGraphNode;
				dataElementGraphNode = dataElementGraphNode.Parents.First();
				streamIndexNode = dataElementGraphNode as StreamIndexNode;
			}
			while (streamIndexNode == null);
			if (dataElementGraphNode2 is StreamNode child)
			{
				return streamIndexNode.GetChildId(child);
			}
			return null;
		}
	}

	public abstract ulong Length { get; }

	public byte[] XorHash
	{
		get
		{
			return _xorHash;
		}
		set
		{
			MarkDirty(DirtyReason.NodeContent);
			_xorHash = value;
		}
	}

	protected StreamBlobNode(NewArgs newArgs = null)
		: base(newArgs)
	{
	}

	protected StreamBlobNode(DataElementGraphNodeId id, CompleteDataElementNodeSyncFragment CompleteDataElementNodeSyncFragment)
		: base(id, CompleteDataElementNodeSyncFragment)
	{
		XorHash = ((StreamNodeBaseContents)CompleteDataElementNodeSyncFragment.Contents).XorHash;
	}

	protected StreamBlobNode(DataElementGraphNodeId id, NodeMetadata nodeMetadata, ArrayGuid serialNumberGuid)
		: base(id, nodeMetadata, serialNumberGuid)
	{
	}

	protected StreamBlobNode(DataElement dataElement, int refCount)
		: base(dataElement, refCount)
	{
	}

	protected StreamBlobNode(DataElementGraphNodeId id, SerialNumber serialNumber, int refCount)
		: base(id, serialNumber, refCount)
	{
	}

	protected override void OnDiagnosticDump(DiagnosticDumpTable table)
	{
		table.AddRow("Length", Length);
		table.AddRow("Hash", XorHash);
	}

	public static StreamBlobNode BuildTopology(ByteData data, UnitOfChangeAnalyzer analyzer = null, int branchingFactor = 2, StreamAccessHints streamAccessHints = null)
	{
		using (ComponentTracer.Create(ComponentId.StreamGraph, Log.Level.Verbose, "BuildTopology", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\StreamStorage\\StreamGraph.cs", 1138))
		{
			analyzer = analyzer ?? new FilterMaxAnalyzer();
			streamAccessHints = streamAccessHints ?? StreamAccessHints.Default;
			List<StreamBlobNode> list = new List<StreamBlobNode>();
			Atom asAtom = data.GetAsAtom();
			CobaltRandomAccessBinaryReader reader = new CobaltRandomAccessBinaryReader(asAtom, 0L);
			FindNextChunkResult findNextChunkResult;
			while (true)
			{
				findNextChunkResult = analyzer.FindNextChunk(reader, endOfReaderIsEndOfStream: true);
				if (!(findNextChunkResult is FoundChunkResult foundChunkResult))
				{
					break;
				}
				QuickXorHash quickXorHash = new QuickXorHash(includeLength: false);
				byte[] xorHash = quickXorHash.ComputeHash(new StreamFromBytes(new BytesRange(asAtom, foundChunkResult.Location)));
				DataStreamBlobNodeUsingAtom dataStreamBlobNodeUsingAtom = new DataStreamBlobNodeUsingAtom();
				dataStreamBlobNodeUsingAtom.XorHash = xorHash;
				DataStreamBlobNodeUsingAtom dataStreamBlobNodeUsingAtom2 = dataStreamBlobNodeUsingAtom;
				dataStreamBlobNodeUsingAtom2.SetData(asAtom.MakeAtom(foundChunkResult.Location));
				list.Add(dataStreamBlobNodeUsingAtom2);
			}
			if (!(findNextChunkResult is NoMoreChunksResult))
			{
				throw new CatastrophicBugException("Unexpected result");
			}
			while (list.Count > 1)
			{
				list = Reduce(list, 2);
			}
			return list[0];
		}
	}

	public static List<StreamBlobNode> Reduce(IList<StreamBlobNode> nodes, int branchFactor)
	{
		using (ComponentTracer.Create(ComponentId.StreamGraph, Log.Level.Verbose, "Reduce", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\StreamStorage\\StreamGraph.cs", 1178))
		{
			CompositeStreamBlobNode compositeStreamBlobNode = new CompositeStreamBlobNode();
			List<StreamBlobNode> list = new List<StreamBlobNode>();
			list.Add(compositeStreamBlobNode);
			List<StreamBlobNode> list2 = list;
			QuickXorHash.AggregatingFileHash aggregatingFileHash = new QuickXorHash.AggregatingFileHash(160, 11);
			foreach (StreamBlobNode node in nodes)
			{
				if (compositeStreamBlobNode.CountOfChildren >= branchFactor)
				{
					compositeStreamBlobNode.XorHash = aggregatingFileHash.FinalizeHash(null);
					compositeStreamBlobNode = new CompositeStreamBlobNode();
					aggregatingFileHash = new QuickXorHash.AggregatingFileHash(160, 11);
					list2.Add(compositeStreamBlobNode);
				}
				compositeStreamBlobNode.AddChild(node);
				compositeStreamBlobNode.SetLength(checked(compositeStreamBlobNode.Length + node.Length));
				aggregatingFileHash.ApplyHashOfDataBlock(node.XorHash, 0uL);
			}
			compositeStreamBlobNode.XorHash = aggregatingFileHash.FinalizeHash(null);
			return list2;
		}
	}

	public abstract void FindData(GraphIterator<DataElementGraphNode> iterator, Range absoluteRangeToFind, ulong absoluteOffsetOfThisNode, out DataStreamBlobNode foundDataStreamBlobNode, out Range absoluteRangeOfFoundNode);
}
