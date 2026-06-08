using System;
using System.Collections.Generic;
using Cobalt.Base;
using Cobalt.Base.Graphing;
using Cobalt.Base.IO;
using Cobalt.PerformanceTracing;

namespace Cobalt.StreamStorage;

public class StreamStorageAtom : Atom
{
	private readonly StreamBlobNode _rootNode;

	private readonly HashSet<DataStreamBlobNode> _loadedNodes;

	private readonly ulong _prefetchLength;

	public override long Length => checked((long)_rootNode.Length);

	public StreamStorageAtom(StreamBlobNode rootNode, ulong prefetchLength = 0uL)
	{
		_rootNode = rootNode;
		_loadedNodes = new HashSet<DataStreamBlobNode>();
		_prefetchLength = prefetchLength;
	}

	public StreamStorageAtom(HostBlobStore hostBlobStore, ulong prefetchLength = 0uL)
	{
		StreamGraphStoreInBlobs store = new StreamGraphStoreInBlobs(hostBlobStore);
		StreamGraph streamGraph = new StreamGraph(store);
		_rootNode = streamGraph.GetStorageObjectNode<StreamNode>(BinaryId.Nil).StreamTopology;
		_loadedNodes = new HashSet<DataStreamBlobNode>();
		_prefetchLength = prefetchLength;
	}

	public override int Read(Range rangeToRead, byte[] buffer, int offset)
	{
		using (ComponentTracer.Create(ComponentId.StreamGraph, Log.Level.Verbose, "Read", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\StreamStorage\\StreamGraph.cs", 433))
		{
			GraphIterator<DataElementGraphNode> iterator = _rootNode.GetIterator();
			_rootNode.FindData(iterator, rangeToRead, 0uL, out var foundDataStreamBlobNode, out var absoluteRangeOfFoundNode);
			if (foundDataStreamBlobNode == null)
			{
				return 0;
			}
			if (iterator.CurrentNode == foundDataStreamBlobNode)
			{
				PrefetchAdjacentNodes(iterator, foundDataStreamBlobNode);
			}
			Range range = Range.Intersection(absoluteRangeOfFoundNode, rangeToRead);
			return checked(foundDataStreamBlobNode.GetData().Read((long)(range.Min - absoluteRangeOfFoundNode.Min), buffer, offset, (int)range.Length));
		}
	}

	private void PrefetchAdjacentNodes(GraphIterator<DataElementGraphNode> iterator, DataStreamBlobNode node)
	{
		using (ComponentTracer.Create(ComponentId.StreamGraph, Log.Level.Verbose, "PrefetchAdjacentNodes", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\StreamStorage\\StreamGraph.cs", 483))
		{
			if (iterator.CurrentNode != node)
			{
				throw new ArgumentException();
			}
			if (_loadedNodes.Contains(node) || _prefetchLength == 0 || !(_rootNode.TheGraph.Store is StreamGraphStoreInBlobs streamGraphStoreInBlobs))
			{
				return;
			}
			List<DataStreamBlobNode> list = new List<DataStreamBlobNode>();
			ulong num = 0uL;
			while (!iterator.AtRoot)
			{
				if (iterator.CurrentNode is DataStreamBlobNode dataStreamBlobNode)
				{
					list.Add(dataStreamBlobNode);
					num = checked(num + dataStreamBlobNode.Length);
					if (num >= _prefetchLength)
					{
						break;
					}
				}
				if (iterator.GoFirstChild() == null)
				{
					while (!iterator.AtRoot && iterator.GoNextSiblingOrPop() == null)
					{
					}
				}
			}
			streamGraphStoreInBlobs.BulkLoad(list);
			_loadedNodes.UnionWith(list);
		}
	}
}
