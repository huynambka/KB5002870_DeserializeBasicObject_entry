using System.Collections.Generic;
using System.Linq;
using Cobalt.PerformanceTracing;

namespace Cobalt.StreamStorage;

public static class GraphDiff
{
	public static StreamBlobNode CopyDataIn(StreamBlobNode original, StreamBlobNode become)
	{
		using (ComponentTracer.Create(ComponentId.StreamGraph, Log.Level.Verbose, "CopyDataIn", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\StreamStorage\\StreamGraph.cs", 345))
		{
			Dictionary<byte[], StreamBlobNode> dictionary = new Dictionary<byte[], StreamBlobNode>(ByteArrayComparer.Instance);
			foreach (StreamBlobNode item in original.GetDepthFirstTraverser().OfType<StreamBlobNode>())
			{
				dictionary[item.XorHash] = item;
			}
			return CopyDataInCore(dictionary, original, become);
		}
	}

	public static StreamBlobNode CopyDataInCore(IDictionary<byte[], StreamBlobNode> hashToNode, StreamBlobNode original, StreamBlobNode become)
	{
		using (ComponentTracer.Create(ComponentId.StreamGraph, Log.Level.Verbose, "CopyDataInCore", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\StreamStorage\\StreamGraph.cs", 362))
		{
			if (ByteArrayUtils.AreEqualBytes(original.XorHash, become.XorHash))
			{
				if (original.Length != become.Length)
				{
					throw new ErrorExceptionTag(23660507u, ErrorValue.InternalImplementationFailure38);
				}
				return original;
			}
			QuickXorHash.AggregatingFileHash aggregatingFileHash = new QuickXorHash.AggregatingFileHash(160, 11);
			CompositeStreamBlobNode compositeStreamBlobNode = new CompositeStreamBlobNode();
			compositeStreamBlobNode.SetLength(become.Length);
			ulong num = 0uL;
			foreach (StreamBlobNode item in become.ChildrenAsType<StreamBlobNode>())
			{
				StreamBlobNode value = null;
				if (hashToNode.TryGetValue(item.XorHash, out value))
				{
					if (value.Length != item.Length)
					{
						throw new ErrorExceptionTag(23660508u, ErrorValue.InternalImplementationFailure38);
					}
				}
				else
				{
					value = item;
				}
				aggregatingFileHash.ApplyHashOfDataBlock(item.XorHash, num);
				num = checked(num + item.Length);
				compositeStreamBlobNode.AddChild(value);
			}
			compositeStreamBlobNode.XorHash = aggregatingFileHash.FinalizeHash(null);
			return compositeStreamBlobNode;
		}
	}
}
