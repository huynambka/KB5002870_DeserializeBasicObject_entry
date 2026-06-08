using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Base;
using Cobalt.Base.Collections;
using Cobalt.Base.Graphing;
using Cobalt.DataElementSync;
using Cobalt.PerformanceTracing;

namespace Cobalt.StreamStorage;

public class CompositeStreamBlobNode : StreamBlobNode
{
	private List<ulong> _childMaxOffsetsCacheOnlyUseInPropertyAccessor;

	private Tuple<Range, DataStreamBlobNode> _lastLookupCacheOnlyUseInPropertyAccessor;

	private ulong _length;

	private DelayLoadedChildren<DataElementGraphNode> _children;

	public override ulong Length => _length;

	private Tuple<Range, DataStreamBlobNode> LastLookupCache
	{
		get
		{
			return _lastLookupCacheOnlyUseInPropertyAccessor;
		}
		set
		{
			_lastLookupCacheOnlyUseInPropertyAccessor = value;
		}
	}

	protected override PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.IDelayLoadedChildren DerivedDelayLoadedChildrenX => _children;

	protected override bool IsDelayLoadedChildrenXImplemented => true;

	public override DataElementGraphNodeType NodeType => new DataElementGraphNodeType(IdSpace.Core, 31u);

	public override ulong SerializedSize => 4uL;

	public static void Register()
	{
		DataElementNode.Register(new DataElementGraphNodeType(IdSpace.Core, 31u), (DataElementGraphNodeId id, NodeMetadata nodeMetadata, ArrayGuid serialNumberGuid, IDataElementNodeLoader dataElementNodeLoader) => new CompositeStreamBlobNode(id, (CompositeBlobNodeMetadata)nodeMetadata, serialNumberGuid, dataElementNodeLoader), (DataElementGraphNodeId id, CompleteDataElementNodeSyncFragment CompleteDataElementNodeSyncFragment) => new CompositeStreamBlobNode(id, CompleteDataElementNodeSyncFragment));
	}

	public CompositeStreamBlobNode(NewArgs newArgs = null)
		: base(newArgs)
	{
		_children = new DelayLoadedChildren<DataElementGraphNode>(this);
	}

	public CompositeStreamBlobNode(DataElementGraphNodeId id, CompleteDataElementNodeSyncFragment CompleteDataElementNodeSyncFragment)
		: base(id, CompleteDataElementNodeSyncFragment)
	{
		SetLength(((CompositeBlobNodeContents)CompleteDataElementNodeSyncFragment.Contents).Length);
	}

	public override void FinishConstructFromSyncFragments(CompleteDataElementNodeSyncFragment CompleteDataElementNodeSyncFragment, PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.NodeGetter nodeGetter)
	{
		MarkDirty(DirtyReason.ChildAdded);
		_children = new DelayLoadedChildren<DataElementGraphNode>(this, nodeGetter.GetNodes<DataElementGraphNode>((IEnumerable<DataElementGraphNodeId>)CompleteDataElementNodeSyncFragment.Children));
	}

	public CompositeStreamBlobNode(DataElementGraphNodeId id, CompositeBlobNodeMetadata nodeMetadata, ArrayGuid serialNumberGuid, IDataElementNodeLoader dataElementNodeLoader)
		: base(id, nodeMetadata, serialNumberGuid)
	{
		_length = nodeMetadata.Length;
		base.XorHash = nodeMetadata.XorHash;
		_children = new DelayLoadedChildren<DataElementGraphNode>(this, ((IEnumerable<DataElementId>)nodeMetadata.DataElementRefs).Select((DataElementId x) => new DataElementGraphNodeId(x)));
		base.IsUnderConstruction = false;
	}

	public CompositeStreamBlobNode(DataElementGraphNodeId id, SerialNumber serialNumber, IEnumerable<DataElementGraphNodeId> childReferences, ulong length, byte[] xorHash, int refCount)
		: base(id, serialNumber, refCount)
	{
		_length = length;
		base.XorHash = xorHash;
		_children = new DelayLoadedChildren<DataElementGraphNode>(this, childReferences);
		base.IsUnderConstruction = false;
	}

	public CompositeStreamBlobNode(CompositeStreamBlobNodeDataElement dataElement, int refCount)
		: base(dataElement, refCount)
	{
		_length = dataElement.Length;
		base.XorHash = dataElement.XorHash;
		_children = new DelayLoadedChildren<DataElementGraphNode>(this, dataElement.References);
		base.IsUnderConstruction = false;
	}

	public void SetLength(ulong length)
	{
		MarkDirty(DirtyReason.NodeContent);
		_length = length;
	}

	public override void FindData(GraphIterator<DataElementGraphNode> iterator, Range absoluteRangeToFind, ulong absoluteOffsetOfThisNode, out DataStreamBlobNode foundDataStreamBlobNode, out Range absoluteRangeOfFoundNode)
	{
		checked
		{
			using (ComponentTracer.Create(ComponentId.StreamGraph, Log.Level.Verbose, "FindData", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\StreamStorage\\StreamGraph.cs", 1379))
			{
				if (iterator == null || iterator.CurrentNode != this)
				{
					throw new ArgumentException();
				}
				Range range = Range.CreateFromFirstAndSize(absoluteOffsetOfThisNode, Length);
				Range.Intersection(absoluteRangeToFind, range);
				if (LastLookupCache != null)
				{
					Tuple<Range, DataStreamBlobNode> lastLookupCache = LastLookupCache;
					if (lastLookupCache.Item1.Intersects(absoluteRangeToFind) && lastLookupCache.Item1.Contains(absoluteRangeToFind.Min))
					{
						foundDataStreamBlobNode = lastLookupCache.Item2;
						absoluteRangeOfFoundNode = lastLookupCache.Item1;
						return;
					}
				}
				IList<StreamBlobNode> list = ChildrenAsType<StreamBlobNode>();
				List<ulong> childMaxOffsetsCache = GetChildMaxOffsetsCache(createIfNull: true, list.Count);
				StreamBlobNode streamBlobNode = null;
				ulong absoluteOffsetOfThisNode2 = 0uL;
				if (absoluteRangeToFind.Min >= childMaxOffsetsCache.LastOrDefault())
				{
					for (int i = childMaxOffsetsCache.Count; i < list.Count; i++)
					{
						StreamBlobNode streamBlobNode2 = list[i];
						Range range2 = Range.CreateFromFirstAndSize((i > 0) ? childMaxOffsetsCache[i - 1] : absoluteOffsetOfThisNode, streamBlobNode2.Length);
						childMaxOffsetsCache.Add(range2.Max);
						if (absoluteRangeToFind.Intersects(range2))
						{
							streamBlobNode = streamBlobNode2;
							absoluteOffsetOfThisNode2 = range2.Min;
							break;
						}
					}
				}
				else
				{
					int num = childMaxOffsetsCache.BinarySearch(absoluteRangeToFind.First);
					int num2 = ((num < 0) ? (~num) : (num + 1));
					if (num2 < childMaxOffsetsCache.Count)
					{
						streamBlobNode = list[num2];
						absoluteOffsetOfThisNode2 = ((num2 == 0) ? absoluteOffsetOfThisNode : childMaxOffsetsCache[num2 - 1]);
					}
				}
				if (streamBlobNode != null)
				{
					iterator?.GoChild(streamBlobNode);
					streamBlobNode.FindData(iterator, absoluteRangeToFind, absoluteOffsetOfThisNode2, out foundDataStreamBlobNode, out absoluteRangeOfFoundNode);
					LastLookupCache = new Tuple<Range, DataStreamBlobNode>(absoluteRangeOfFoundNode, foundDataStreamBlobNode);
				}
				else
				{
					foundDataStreamBlobNode = null;
					absoluteRangeOfFoundNode = Range.Nil;
				}
			}
		}
	}

	public Dictionary<byte[], SingleValueOptimizedList<StreamBlobNode>> GetChildHashDictionary()
	{
		IList<CompositeStreamBlobNode> list = ChildrenAsType<CompositeStreamBlobNode>();
		Dictionary<byte[], SingleValueOptimizedList<StreamBlobNode>> dictionary = new Dictionary<byte[], SingleValueOptimizedList<StreamBlobNode>>(list.Count, ByteArrayComparer.Instance);
		foreach (CompositeStreamBlobNode item in list)
		{
			if (item.XorHash != null)
			{
				SingleValueOptimizedList<StreamBlobNode> addIfNot = dictionary.GetAddIfNot(item.XorHash);
				addIfNot.Add(item);
			}
		}
		return dictionary;
	}

	private List<ulong> GetChildMaxOffsetsCache(bool createIfNull, int capacity)
	{
		if (_childMaxOffsetsCacheOnlyUseInPropertyAccessor == null)
		{
			if (createIfNull)
			{
				_childMaxOffsetsCacheOnlyUseInPropertyAccessor = new List<ulong>(capacity);
			}
			else
			{
				_childMaxOffsetsCacheOnlyUseInPropertyAccessor = null;
			}
		}
		return _childMaxOffsetsCacheOnlyUseInPropertyAccessor;
	}

	public void AddChild(DataElementGraphNode node)
	{
		_children.Add(node);
	}

	public bool Equals(CompositeStreamBlobNode other, bool checkSerialNumber)
	{
		if (other == null)
		{
			return false;
		}
		if (Id == other.Id && (!checkSerialNumber || base.SerialNumber == other.SerialNumber) && Length == other.Length)
		{
			return ByteArrayUtils.AreEqualBytes(base.XorHash, other.XorHash);
		}
		return false;
	}

	public CompositeStreamBlobNode WithChildren(params DataElementGraphNode[] children)
	{
		_children.AddRange(children);
		return this;
	}

	public bool Equals(CompositeStreamBlobNode other)
	{
		return Equals(other, checkSerialNumber: true);
	}

	public override string ToString()
	{
		return $"Len={Length}";
	}

	public override int GetContentHash()
	{
		return Hashing.Hash(Length);
	}

	public override bool AreNodeContentsEqual(DataElementGraphNode other)
	{
		if (!(other is CompositeStreamBlobNode compositeStreamBlobNode))
		{
			return false;
		}
		return Length == compositeStreamBlobNode.Length;
	}

	internal override void ResolveDelayLoadedChildren(PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.NodeGetter nodeGetter)
	{
		_children.ResolveDelayLoadedChildren(nodeGetter);
	}

	protected override NodeCompleteSyncContents GetNodeSyncContents()
	{
		CompositeBlobNodeContents compositeBlobNodeContents = new CompositeBlobNodeContents();
		compositeBlobNodeContents.Length = Length;
		compositeBlobNodeContents.XorHash = base.XorHash;
		return compositeBlobNodeContents;
	}

	protected override DataElement OnGetDataElement()
	{
		CompositeStreamBlobNodeDataElement.Builder builder = new CompositeStreamBlobNodeDataElement.Builder(Id.AsDataElementId, base.SerialNumber);
		builder.DataElementRefs.AddRange(from x in _children.ChildrenForceLoad.OfType<DataElementNode>()
			select x.Id.AsDataElementId);
		builder.IndexNodeRefs.AddRange(from x in _children.ChildrenForceLoad.OfType<IndexNode>()
			select x.Id.AsIndexNodeId);
		builder.Length = Length;
		return builder.FinishBuild();
	}
}
