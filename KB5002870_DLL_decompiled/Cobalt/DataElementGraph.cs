using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;
using Cobalt.AllMetrics;
using Cobalt.Base;
using Cobalt.Base.Collections;
using Cobalt.Base.Graphing;
using Cobalt.BlobStorage;
using Cobalt.Serialization;
using Cobalt.SerializationElements.DataElementGraphElements;

namespace Cobalt;

public abstract class DataElementGraph
{
	public delegate void OnGetDataElementHandler(object sender, DataElementId id);

	public enum DeLoadSource
	{
		FromDec,
		FromStoredDe,
		OnlyIfLoaded
	}

	public class DataElementInfo : IDiagnosticDumpable
	{
		public int RefCount { get; set; }

		public DataElementType DataElementType { get; set; }

		public ulong SerializedSize { get; set; }

		public uint Crc32Checksum { get; set; }

		public ImmutableList<DataElementId> DataElementRefs { get; set; }

		public ImmutableList<IndexNodeId> IndexNodeRefs { get; set; }

		public SerialNumber SerialNumber { get; set; }

		public FormattedString DiagnosticDumpName => "DataElement Info";

		public DataElementInfo(int refCount, DataElementType dataElementType, SerialNumber serialNumber, ulong serializedSize, uint crc32Checksum, ImmutableList<DataElementId> dataElementRefs, ImmutableList<IndexNodeId> indexNodeRefs)
		{
			RefCount = refCount;
			DataElementType = dataElementType;
			SerialNumber = serialNumber;
			SerializedSize = serializedSize;
			Crc32Checksum = crc32Checksum;
			DataElementRefs = dataElementRefs;
			IndexNodeRefs = indexNodeRefs;
		}

		public object ToDiagnosticDump()
		{
			DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
			diagnosticDumpTable.AddRow("Ref Count", RefCount);
			diagnosticDumpTable.AddRow("DataElement Type", DataElementType);
			diagnosticDumpTable.AddRow("SerialNumber", SerialNumber);
			diagnosticDumpTable.AddRow("Serialized Size", SerializedSize);
			diagnosticDumpTable.AddRow("DataElement Refs", DataElementRefs);
			diagnosticDumpTable.AddRow("Key Refs", IndexNodeRefs);
			return diagnosticDumpTable;
		}
	}

	public abstract class Node
	{
		private readonly DataElementGraph _graph;

		public int RefCount => RefCountInternal;

		public int CellRefCount => CellRefCountInternal;

		public bool IsDirty { get; set; }

		public abstract SerialNumber SerialNumber { get; }

		public abstract ImmutableList<DataElementId> ChildDataElements { get; }

		public abstract ImmutableList<IndexNodeId> ChildIndexNodes { get; }

		public DataElementGraph ContainingGraph => _graph;

		protected abstract int RefCountInternal { get; set; }

		protected abstract int CellRefCountInternal { get; set; }

		public abstract bool IdEquals(IndexNodeId indexNodeId);

		public abstract bool IdEquals(DataElementId dataElementId);

		protected void SetDirty(bool addRefChangeOnly)
		{
			_graph.SetDirtyNode(this, addRefChangeOnly);
		}

		public void AddRef(Node parentOfThisNode)
		{
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			Stack<ValueTuple<Node, Node>> stack = new Stack<ValueTuple<Node, Node>>();
			stack.Push(new ValueTuple<Node, Node>(this, parentOfThisNode));
			checked
			{
				while (stack.Count > 0)
				{
					ValueTuple<Node, Node> valueTuple = stack.Pop();
					Node item = valueTuple.Item1;
					Node item2 = valueTuple.Item2;
					item.RefCountInternal++;
					if (item2 is CellManifestNode)
					{
						item.CellRefCountInternal++;
					}
					if (item.RefCountInternal != 1)
					{
						continue;
					}
					Enumerator<DataElementId> enumerator = item.ChildDataElements.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							DataElementId current = enumerator.Current;
							DataElementNode dataElementNode = item.ContainingGraph.FindDataElementNode(current, DeLoadSource.FromDec);
							if (dataElementNode != null)
							{
								stack.Push(new ValueTuple<Node, Node>(dataElementNode, item));
							}
						}
					}
					finally
					{
						((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
					}
					Enumerator<IndexNodeId> enumerator2 = item.ChildIndexNodes.GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							IndexNodeId current2 = enumerator2.Current;
							IndexNode indexNode = item.ContainingGraph.FindIndexNode(current2);
							if (indexNode != null)
							{
								stack.Push(new ValueTuple<Node, Node>(indexNode, item));
							}
						}
					}
					finally
					{
						((IDisposable)enumerator2/*cast due to .constrained prefix*/).Dispose();
					}
				}
			}
		}

		public void ReleaseRef(Node parentOfThisNode, bool ignoreOnUnrooted = false)
		{
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			Stack<ValueTuple<Node, Node>> stack = new Stack<ValueTuple<Node, Node>>();
			stack.Push(new ValueTuple<Node, Node>(this, parentOfThisNode));
			checked
			{
				while (stack.Count > 0)
				{
					ValueTuple<Node, Node> valueTuple = stack.Pop();
					Node item = valueTuple.Item1;
					Node item2 = valueTuple.Item2;
					if (item.RefCountInternal == 0)
					{
						if (!ignoreOnUnrooted)
						{
							throw new ErrorExceptionTag(35768090u, ErrorValue.InvalidDataElementTopology1);
						}
						continue;
					}
					item.RefCountInternal--;
					if (item2 is CellManifestNode)
					{
						item.CellRefCountInternal--;
						if (item.CellRefCountInternal < 0)
						{
							throw new ErrorExceptionTag(35768091u, ErrorValue.InvalidDataElementTopology2);
						}
					}
					if (item.RefCountInternal > 0)
					{
						continue;
					}
					Enumerator<DataElementId> enumerator = item.ChildDataElements.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							DataElementId current = enumerator.Current;
							DataElementNode dataElementNode = item.ContainingGraph.FindDataElementNode(current, DeLoadSource.FromDec, nullIfNotFound: true);
							if (dataElementNode != null)
							{
								stack.Push(new ValueTuple<Node, Node>(dataElementNode, item));
							}
						}
					}
					finally
					{
						((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
					}
					Enumerator<IndexNodeId> enumerator2 = item.ChildIndexNodes.GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							IndexNodeId current2 = enumerator2.Current;
							IndexNode indexNode = item.ContainingGraph.FindIndexNode(current2);
							if (indexNode != null)
							{
								stack.Push(new ValueTuple<Node, Node>(indexNode, item));
							}
						}
					}
					finally
					{
						((IDisposable)enumerator2/*cast due to .constrained prefix*/).Dispose();
					}
				}
			}
		}

		protected Node(DataElementGraph graph)
		{
			_graph = graph;
		}
	}

	[DebuggerDisplay("DEID = {Id}, Type = {Type}, Ref = {RefCount}")]
	public abstract class DataElementNode : Node
	{
		private int _refCount;

		private SerialNumber _serialNumber;

		private ImmutableList<DataElementId> _childDataElements;

		private ImmutableList<IndexNodeId> _childIndexNodes;

		private DataElement _dataElement;

		private bool _haveDecInfo;

		public DataElement TheDataElement
		{
			get
			{
				if (_dataElement == null)
				{
					_dataElement = base.ContainingGraph.GetDataElement(Id, nullIfNotFound: false, excludedDataOk: true);
					if (base.ContainingGraph.GetDataElementEvent != null)
					{
						base.ContainingGraph.GetDataElementEvent(this, Id);
					}
				}
				return _dataElement;
			}
		}

		public DataElement TheDataElementIfLoaded => _dataElement;

		public DataElementId Id { get; protected set; }

		public DataElementGraphNodeId NodeId => new DataElementGraphNodeId(Id);

		public DataElementType Type { get; private set; }

		public ulong SerializedSize { get; private set; }

		public uint Crc32Checksum { get; private set; }

		protected override int RefCountInternal
		{
			get
			{
				EnsureLoadedFromDec();
				return _refCount;
			}
			set
			{
				_refCount = value;
				SetDirty(addRefChangeOnly: true);
			}
		}

		protected override int CellRefCountInternal
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public override SerialNumber SerialNumber => _serialNumber;

		public override ImmutableList<DataElementId> ChildDataElements => _childDataElements;

		public override ImmutableList<IndexNodeId> ChildIndexNodes => _childIndexNodes;

		public static DataElementNode Create(DataElementGraph graph, DataElementId dataElementId, DataElementInfo dataElementInfo)
		{
			DataElementNode dataElementNode = CreateInternal(dataElementInfo.DataElementType, graph);
			dataElementNode.Id = dataElementId;
			dataElementNode._serialNumber = dataElementInfo.SerialNumber;
			dataElementNode.Type = dataElementInfo.DataElementType;
			dataElementNode._refCount = dataElementInfo.RefCount;
			dataElementNode.SerializedSize = dataElementInfo.SerializedSize;
			dataElementNode.Crc32Checksum = dataElementInfo.Crc32Checksum;
			dataElementNode._childDataElements = dataElementInfo.DataElementRefs;
			dataElementNode._childIndexNodes = dataElementInfo.IndexNodeRefs;
			return dataElementNode;
		}

		public static DataElementNode Create(DataElementGraph graph, DataElement dataElement, bool isNew)
		{
			DataElementNode dataElementNode = CreateInternal(dataElement.Type, graph);
			dataElementNode.Id = dataElement.Id;
			dataElementNode.Type = dataElement.Type;
			dataElementNode._serialNumber = dataElement.SerialNumber;
			dataElementNode._refCount = 0;
			dataElementNode.SerializedSize = dataElement.SerializedSize;
			dataElementNode.Crc32Checksum = ((!graph.IsOneNoteSectionGraph && graph.CalculateDataElementCrcValues) ? dataElement.ComputeCrc32Checksum() : 0u);
			dataElementNode._childDataElements = dataElement.DataElementReferences;
			dataElementNode._childIndexNodes = dataElement.IndexNodeReferences;
			dataElementNode._dataElement = dataElement;
			dataElementNode._haveDecInfo = isNew;
			dataElementNode.SetDirty(addRefChangeOnly: false);
			return dataElementNode;
		}

		public void EnsureDataElementFullyPopulated()
		{
			if (_dataElement == null || _dataElement.IsIncomplete)
			{
				_dataElement = base.ContainingGraph.GetDataElement(Id, nullIfNotFound: false, excludedDataOk: false);
				if (base.ContainingGraph.GetDataElementEvent != null)
				{
					base.ContainingGraph.GetDataElementEvent(this, Id);
				}
			}
		}

		public DataElementCollection GetFragments(SerialNumberKnowledge serialNumberKnowledge, ulong quota)
		{
			return base.ContainingGraph.OnGetDataElementFragments(Id, serialNumberKnowledge, quota);
		}

		public string ToDiagnosticString()
		{
			return $"DataElement(Id={Id}, Type={Type})";
		}

		public override bool IdEquals(IndexNodeId indexNodeId)
		{
			return false;
		}

		public override bool IdEquals(DataElementId dataElementId)
		{
			return Id == dataElementId;
		}

		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}:Id={1}", new object[2] { Type, Id });
		}

		private void EnsureLoadedFromDec()
		{
			if (!_haveDecInfo)
			{
				DataElementInfo dataElementInfo = base.ContainingGraph.OnGetDataElementInfo(Id, nullIfNotFound: false);
				_refCount = dataElementInfo.RefCount;
				_serialNumber = dataElementInfo.SerialNumber;
				_childDataElements = dataElementInfo.DataElementRefs;
				_childIndexNodes = dataElementInfo.IndexNodeRefs;
				_haveDecInfo = true;
			}
		}

		protected DataElementNode(DataElementGraph graph)
			: base(graph)
		{
		}

		private static DataElementNode CreateInternal(DataElementType type, DataElementGraph graph)
		{
			return type switch
			{
				DataElementType.StorageManifest => new StorageManifestNode(graph), 
				DataElementType.CellManifest => new CellManifestNode(graph), 
				DataElementType.RevisionManifest => new RevisionManifestNode(graph), 
				DataElementType.ObjectGroup => new ObjectGroupNode(graph), 
				DataElementType.ObjectDataBlob => new ObjectDataBlobNode(graph), 
				DataElementType.Unknown => new UnknownNode(graph), 
				_ => throw new NotSupportedException(), 
			};
		}
	}

	public class StorageManifestNode : DataElementNode
	{
		public StorageManifest TheStorageManifest
		{
			get
			{
				if (!(base.TheDataElement is StorageManifest result))
				{
					throw new ErrorExceptionTag(35768092u, ErrorValue.InvalidDataElementTopology3);
				}
				return result;
			}
		}

		public StorageManifestNode(DataElementGraph graph)
			: base(graph)
		{
		}
	}

	public class CellManifestNode : DataElementNode
	{
		public CellManifest TheCellManifest
		{
			get
			{
				if (!(base.TheDataElement is CellManifest result))
				{
					throw new ErrorExceptionTag(35768093u, ErrorValue.InvalidDataElementTopology4);
				}
				return result;
			}
		}

		public CellManifestNode(DataElementGraph graph)
			: base(graph)
		{
		}
	}

	public class RevisionManifestNode : DataElementNode
	{
		public RevisionId DependencyRevisionId
		{
			get
			{
				if (ChildIndexNodes.Count > 1)
				{
					throw new ErrorExceptionTag(35768094u, ErrorValue.InvalidDataElementTopology5);
				}
				if (ChildIndexNodes.Count == 0)
				{
					return RevisionId.Nil;
				}
				if (((IEnumerable<IndexNodeId>)ChildIndexNodes).First().IndexNodeType != IndexNodeType.RevisionId)
				{
					throw new ErrorExceptionTag(35768095u, ErrorValue.InvalidDataElementTopology6);
				}
				return ((IEnumerable<IndexNodeId>)ChildIndexNodes).First().AsRevisionId();
			}
		}

		public RevisionIndexNode DependencyRevisionIndexNode
		{
			get
			{
				RevisionId dependencyRevisionId = DependencyRevisionId;
				if (dependencyRevisionId.IsNil)
				{
					return null;
				}
				return base.ContainingGraph.FindIndexNode<RevisionIndexNode>(new IndexNodeId(dependencyRevisionId));
			}
		}

		public IEnumerable<ObjectGroupNode> ObjectGroupNodes => ((IEnumerable<DataElementId>)ChildDataElements).Select((DataElementId child) => base.ContainingGraph.FindDataElementNode<ObjectGroupNode>(child, DeLoadSource.FromDec));

		public RevisionManifest TheRevisionManifest
		{
			get
			{
				if (!(base.TheDataElement is RevisionManifest result))
				{
					throw new ErrorExceptionTag(35768096u, ErrorValue.InvalidDataElementTopology7);
				}
				return result;
			}
		}

		public RevisionManifestNode(DataElementGraph graph)
			: base(graph)
		{
		}
	}

	public class ObjectGroupNode : DataElementNode
	{
		public ObjectGroup TheObjectGroup
		{
			get
			{
				if (!(base.TheDataElement is ObjectGroup result))
				{
					throw new ErrorExceptionTag(35768097u, ErrorValue.InvalidDataElementTopology8);
				}
				return result;
			}
		}

		public ObjectGroupNode(DataElementGraph graph)
			: base(graph)
		{
		}
	}

	public class ObjectDataBlobNode : DataElementNode
	{
		public ObjectDataBlob TheObjectDataBlob
		{
			get
			{
				if (!(base.TheDataElement is ObjectDataBlob result))
				{
					throw new ErrorExceptionTag(35768098u, ErrorValue.InvalidDataElementTopology9);
				}
				return result;
			}
		}

		public ObjectDataBlobNode(DataElementGraph graph)
			: base(graph)
		{
		}
	}

	public class UnknownNode : DataElementNode
	{
		public UnknownNode(DataElementGraph graph)
			: base(graph)
		{
		}
	}

	public class MissingDataElementNode : DataElementNode
	{
		protected override int RefCountInternal { get; set; }

		public override ImmutableList<DataElementId> ChildDataElements => ImmutableList<DataElementId>.Empty;

		public override ImmutableList<IndexNodeId> ChildIndexNodes => ImmutableList<IndexNodeId>.Empty;

		public MissingDataElementNode(DataElementGraph graph, DataElementId id)
			: base(graph)
		{
			base.Id = id;
		}
	}

	[DebuggerDisplay("Key = {IndexNodeId}, Child = {Child}, Ref = {RefCount}")]
	public abstract class IndexNode : Node, IDiagnosticDumpable
	{
		private IndexEntry _indexEntry;

		private int _refCount;

		private int _cellRefCount;

		public IndexEntry IndexEntry => _indexEntry;

		public IndexNodeId IndexNodeId => _indexEntry.IndexNodeId;

		public DataElementGraphNodeId NodeId => new DataElementGraphNodeId(_indexEntry.IndexNodeId);

		public IndexNodeEdge Edge => _indexEntry.Edge;

		public abstract IndexNodeType IndexNodeType { get; }

		public DataElementId Child => _indexEntry.Edge.TargetNodeId.AsDataElementId;

		public DataElementGraphNodeId ChildId => _indexEntry.Edge.TargetNodeId;

		protected override int RefCountInternal
		{
			get
			{
				if (IndexNodeId.IsRoot)
				{
					return 1;
				}
				return _refCount;
			}
			set
			{
				if (IndexNodeId.IsRoot && value != 0)
				{
					throw new ArgumentException("Unable to set root ref count");
				}
				_refCount = value;
				SetDirty(addRefChangeOnly: true);
			}
		}

		protected override int CellRefCountInternal
		{
			get
			{
				return _cellRefCount;
			}
			set
			{
				_cellRefCount = value;
				SetDirty(addRefChangeOnly: true);
			}
		}

		public override SerialNumber SerialNumber => IndexEntry.SerialNumber;

		public override ImmutableList<DataElementId> ChildDataElements => ImmutableList.Create<DataElementId>(Child);

		public override ImmutableList<IndexNodeId> ChildIndexNodes => ImmutableList<IndexNodeId>.Empty;

		public FormattedString DiagnosticDumpName => GetType().Name;

		public static IndexNode Create(DataElementGraph graph, IndexEntry indexEntry, int refCount, int cellRefCount, bool loadingFromStore)
		{
			return indexEntry.IndexNodeType switch
			{
				IndexNodeType.Root => new RootIndexNode(graph, indexEntry, refCount), 
				IndexNodeType.CellId => new CellIndexNode(graph, indexEntry, refCount), 
				IndexNodeType.RevisionId => new RevisionIndexNode(graph, indexEntry, refCount, cellRefCount, loadingFromStore), 
				_ => throw new NotSupportedException(), 
			};
		}

		public virtual void Load(DataElementGraph graph, IndexEntry indexEntry, int refCount, int cellRefCount, bool loadingFromStore)
		{
			_indexEntry = indexEntry;
			_refCount = refCount;
			_cellRefCount = cellRefCount;
		}

		public void SetChild(DataElementNode node)
		{
			if (!OnValidateChild(node))
			{
				throw new ErrorExceptionTag(35768099u, ErrorValue.InvalidDataElementTopology10);
			}
			DataElementNode dataElementNode = base.ContainingGraph.FindDataElementNode(Child, DeLoadSource.FromDec);
			if (base.ContainingGraph.IsExtendedCoherencyUpdate && this is CellIndexNode && dataElementNode != null)
			{
				RevisionId currentRevisionId = ((CellManifest)dataElementNode.TheDataElement).CurrentRevisionId;
				base.ContainingGraph.OnAddToCoherentRevisions(_indexEntry.IndexNodeId.AsCellId(), currentRevisionId);
			}
			_indexEntry = new IndexEntry(NodeId, BinaryId.Nil, node?.NodeId ?? DataElementGraphNodeId.Nil, IndexNodeType, base.ContainingGraph.OnAllocateIndexSerialNumber());
			if (base.RefCount > 0 || base.ContainingGraph.AllowOrphanedNodes)
			{
				node?.AddRef(this);
				dataElementNode?.ReleaseRef(this);
			}
			SetDirty(addRefChangeOnly: false);
		}

		public void SetCommittedSerialNumber(SerialNumber serialNumber)
		{
			_indexEntry = _indexEntry.ChangeSerialNumber(serialNumber);
		}

		public override bool IdEquals(IndexNodeId indexNodeId)
		{
			return IndexNodeId == indexNodeId;
		}

		public override bool IdEquals(DataElementId dataElementId)
		{
			return false;
		}

		public override string ToString()
		{
			return $"IndexEntry={IndexEntry}";
		}

		public object ToDiagnosticDump()
		{
			DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
			OnDiagnosticDump(diagnosticDumpTable);
			return diagnosticDumpTable;
		}

		protected abstract void OnDiagnosticDump(DiagnosticDumpTable table);

		protected IndexNode(DataElementGraph graph, IndexEntry indexEntry, int refCount, int cellRefCount)
			: base(graph)
		{
			_indexEntry = indexEntry;
			_refCount = refCount;
			_cellRefCount = cellRefCount;
		}

		protected abstract bool OnValidateChild(DataElementNode node);
	}

	public class RootIndexNode : IndexNode
	{
		public StorageManifestNode ChildStorageManifestNode => base.ContainingGraph.FindDataElementNode<StorageManifestNode>(base.Child, DeLoadSource.FromDec);

		public override IndexNodeType IndexNodeType => IndexNodeType.Root;

		public RootIndexNode(DataElementGraph graph, IndexEntry indexEntry, int refCount)
			: base(graph, indexEntry, refCount, 0)
		{
		}

		protected override bool OnValidateChild(DataElementNode node)
		{
			if (node != null)
			{
				return node is StorageManifestNode;
			}
			return true;
		}

		protected override void OnDiagnosticDump(DiagnosticDumpTable table)
		{
		}
	}

	public class CellIndexNode : IndexNode
	{
		public CellManifestNode ChildCellManifestNode => base.ContainingGraph.FindDataElementNode<CellManifestNode>(base.Child, DeLoadSource.FromDec);

		public override IndexNodeType IndexNodeType => IndexNodeType.CellId;

		public CellIndexNode(DataElementGraph graph, IndexEntry indexEntry, int refCount)
			: base(graph, indexEntry, refCount, 0)
		{
		}

		protected override bool OnValidateChild(DataElementNode node)
		{
			if (node != null)
			{
				return node is CellManifestNode;
			}
			return true;
		}

		protected override void OnDiagnosticDump(DiagnosticDumpTable table)
		{
			table.AddRow("CellId", base.IndexNodeId.AsCellId());
		}
	}

	public class RevisionIndexNode : IndexNode
	{
		public RevisionId RevisionId => base.IndexEntry.IndexNodeId.AsRevisionId();

		public RevisionManifestNode TheRevisionManifestNode
		{
			get
			{
				RevisionManifestNode revisionManifestNode = base.ContainingGraph.FindDataElementNode<RevisionManifestNode>(base.Child, DeLoadSource.FromDec);
				if (revisionManifestNode == null)
				{
					throw new ErrorExceptionTag(35768130u, ErrorValue.InvalidDataElementTopology11);
				}
				return revisionManifestNode;
			}
		}

		public bool IsPinnedRevision => base.CellRefCount > 0;

		public override IndexNodeType IndexNodeType => IndexNodeType.RevisionId;

		public RevisionIndexNode(DataElementGraph graph, IndexEntry indexEntry, int refCount, int cellRefCount, bool loadingFromStore)
			: base(graph, indexEntry, refCount, cellRefCount)
		{
			if (loadingFromStore && indexEntry.Edge.TargetNodeId.IsNil && !graph.ShouldDisableCorruptionChecks)
			{
				throw new ErrorExceptionTag(35768128u, ErrorValue.InvalidDataElementTopologyNullRevisionChild);
			}
		}

		public override void Load(DataElementGraph graph, IndexEntry indexEntry, int refCount, int cellRefCount, bool loadingFromStore)
		{
			if (loadingFromStore && indexEntry.Edge.TargetNodeId.IsNil && !graph.ShouldDisableCorruptionChecks)
			{
				throw new ErrorExceptionTag(35768129u, ErrorValue.InvalidDataElementTopologyNullRevisionChild);
			}
			base.Load(graph, indexEntry, refCount, cellRefCount, loadingFromStore);
		}

		protected override bool OnValidateChild(DataElementNode node)
		{
			if (node != null)
			{
				return node is RevisionManifestNode;
			}
			return false;
		}

		protected override void OnDiagnosticDump(DiagnosticDumpTable table)
		{
			table.AddRow("RevisionId:", base.IndexNodeId.AsRevisionId());
		}
	}

	public class RevisionDiff
	{
		private readonly Dictionary<RootId, ObjectId> _roots;

		private readonly Dictionary<ObjectPartitionId, ValueTuple<ObjectStateInObjectGroup, ObjectGroupNode>> _objects;

		public IEnumerable<RootAndObjectId> Roots => _roots.Select((KeyValuePair<RootId, ObjectId> kv) => new RootAndObjectId(kv.Key, kv.Value));

		public IEnumerable<ValueTuple<ObjectStateInObjectGroup, ObjectGroupNode>> ObjectStates => _objects.Values;

		public RevisionDiff(RevisionIndexNode previous, RevisionIndexNode latest)
		{
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			_roots = new Dictionary<RootId, ObjectId>();
			_objects = new Dictionary<ObjectPartitionId, ValueTuple<ObjectStateInObjectGroup, ObjectGroupNode>>();
			RevisionManifestTraverser revisionManifestTraverser = new RevisionManifestTraverser(latest.TheRevisionManifestNode, latest.ContainingGraph);
			RevisionManifestNode revisionManifestNode;
			while ((revisionManifestNode = revisionManifestTraverser.Next()) != null && (previous == null || revisionManifestNode != previous.TheRevisionManifestNode))
			{
				foreach (RootAndObjectId rootObjectId in revisionManifestNode.TheRevisionManifest.RootObjectIds)
				{
					if ((!latest.ContainingGraph.IsOneNoteSectionGraph || !(rootObjectId.RootId == CellStorageUsageConstants.OneNoteEncryptionKeyRootId) || !(revisionManifestNode.TheRevisionManifest.BaseRevisionId != RevisionId.Nil)) && !_roots.ContainsKey(rootObjectId.RootId))
					{
						_roots.Add(rootObjectId.RootId, rootObjectId.ObjectId);
					}
				}
				foreach (ObjectGroupNode objectGroupNode in revisionManifestNode.ObjectGroupNodes)
				{
					ObjectGroup theObjectGroup = objectGroupNode.TheObjectGroup;
					Enumerator<ObjectStateInObjectGroup> enumerator3 = theObjectGroup.ObjectStates.GetEnumerator();
					try
					{
						while (enumerator3.MoveNext())
						{
							ObjectStateInObjectGroup current3 = enumerator3.Current;
							if (!_objects.ContainsKey(current3.ObjectPartitionId))
							{
								_objects.Add(current3.ObjectPartitionId, new ValueTuple<ObjectStateInObjectGroup, ObjectGroupNode>(current3, objectGroupNode));
							}
						}
					}
					finally
					{
						((IDisposable)enumerator3/*cast due to .constrained prefix*/).Dispose();
					}
				}
			}
		}
	}

	public class GenerationId : IEquatable<GenerationId>, ICobaltSerializable
	{
		private readonly uint _uniqueId;

		private readonly int _lineagePosition;

		public uint UniqueId => _uniqueId;

		public int LineagePosition => _lineagePosition;

		public GenerationId(uint uniqueId, int lineagePosition)
		{
			_uniqueId = uniqueId;
			_lineagePosition = lineagePosition;
		}

		public override bool Equals(object right)
		{
			if (right == null)
			{
				return false;
			}
			if (GetType() != right.GetType())
			{
				return false;
			}
			if (object.ReferenceEquals(this, right))
			{
				return true;
			}
			return Equals((GenerationId)right);
		}

		public bool Equals(GenerationId other)
		{
			if (other != null && _uniqueId == other._uniqueId)
			{
				return _lineagePosition == other._lineagePosition;
			}
			return false;
		}

		public override int GetHashCode()
		{
			return Hashing.Hash((int)_uniqueId, _lineagePosition);
		}

		public static bool operator ==(GenerationId compare1, GenerationId compare2)
		{
			if (object.ReferenceEquals(compare1, compare2))
			{
				return true;
			}
			if ((object)compare1 == null || (object)compare2 == null)
			{
				return false;
			}
			return compare1.Equals(compare2);
		}

		public static bool operator !=(GenerationId compare1, GenerationId compare2)
		{
			if (object.ReferenceEquals(compare1, compare2))
			{
				return false;
			}
			if ((object)compare1 == null || (object)compare2 == null)
			{
				return true;
			}
			return !compare1.Equals(compare2);
		}

		public static GenerationId Deserialize(SerializationReader reader)
		{
			GenerationIdElement generationIdElement = GenerationIdElement.Deserialize(reader);
			return checked(new GenerationId((uint)generationIdElement.UniqueId, (int)generationIdElement.LineagePosition));
		}

		public void Serialize(SerializationWriter writer, int idOfRootElement, int scope = 0)
		{
			writer.Write(new GenerationIdElement
			{
				UniqueId = _uniqueId,
				LineagePosition = checked((ulong)_lineagePosition)
			}, idOfRootElement);
		}
	}

	public class Lineage : ICobaltSerializable, IDiagnosticDumpable
	{
		public enum IsInLineageResult
		{
			InLineage,
			InTheFuture,
			InThePastNotTracked,
			InDifferentLineage
		}

		public delegate void ChangedEventHandler(object sender, EventArgs e);

		private class GenerationUniqueIdArray : ListInByteArray<uint>
		{
			public GenerationUniqueIdArray(byte[] initialGenerations = null)
			{
				checked
				{
					base._002Ector(3, (Func<byte[], int, uint>)((byte[] array, int index) => (uint)(array[index] | (array[index + 1] << 8) | (array[index + 2] << 16))), (Action<uint, byte[], int>)delegate(uint item, byte[] array, int index)
					{
						if ((item & 0xFF000000u) != 0)
						{
							throw new ArgumentOutOfRangeException();
						}
						array[index] = (byte)(item & 0xFF);
						array[index + 1] = (byte)((item >> 8) & 0xFF);
						array[index + 2] = (byte)((item >> 16) & 0xFF);
					}, initialGenerations);
				}
			}

			public GenerationUniqueIdArray(GenerationUniqueIdArray copyFrom)
				: base((ListInByteArray<uint>)copyFrom)
			{
			}
		}

		private int _maxGenerations = 1024;

		private readonly GenerationUniqueIdArray _generationUniqueIdArray;

		private readonly int _lineagePositionOfFirst;

		public int Length => _generationUniqueIdArray.Count;

		public GenerationId Current
		{
			get
			{
				if (_generationUniqueIdArray.Count == 0)
				{
					return null;
				}
				return checked(new GenerationId(_generationUniqueIdArray[_generationUniqueIdArray.Count - 1], _lineagePositionOfFirst + _generationUniqueIdArray.Count - 1));
			}
		}

		public FormattedString DiagnosticDumpName => "Lineage";

		public event ChangedEventHandler Changed;

		public Lineage()
		{
			_generationUniqueIdArray = new GenerationUniqueIdArray();
			_lineagePositionOfFirst = 0;
		}

		public Lineage(Lineage copyFrom)
		{
			_maxGenerations = copyFrom._maxGenerations;
			_generationUniqueIdArray = copyFrom._generationUniqueIdArray;
			_lineagePositionOfFirst = copyFrom._lineagePositionOfFirst;
		}

		public void SetMaxGenerations(int maxGenerations)
		{
			_maxGenerations = maxGenerations;
		}

		public GenerationId CreateNewGenerationId()
		{
			int lineagePosition = checked(_lineagePositionOfFirst + _generationUniqueIdArray.Count);
			Random random = new Random((int)DateTime.Now.Ticks);
			uint num = checked((uint)(random.Next() & 0xFFFFFF));
			_generationUniqueIdArray.Add(num);
			OnChanged(EventArgs.Empty);
			return new GenerationId(num, lineagePosition);
		}

		public IsInLineageResult IsInLineage(GenerationId generation)
		{
			int lineagePositionOfFirst = _lineagePositionOfFirst;
			checked
			{
				int num = lineagePositionOfFirst + _generationUniqueIdArray.Count - 1;
				if (generation.LineagePosition < lineagePositionOfFirst)
				{
					return IsInLineageResult.InThePastNotTracked;
				}
				if (generation.LineagePosition > num)
				{
					return IsInLineageResult.InTheFuture;
				}
				if (_generationUniqueIdArray[generation.LineagePosition - lineagePositionOfFirst] != generation.UniqueId)
				{
					return IsInLineageResult.InDifferentLineage;
				}
				return IsInLineageResult.InLineage;
			}
		}

		protected virtual void OnChanged(EventArgs e)
		{
			if (this.Changed != null)
			{
				this.Changed(this, e);
			}
		}

		public static Lineage Deserialize(SerializationReader reader)
		{
			LineageElement lineageElement = LineageElement.Deserialize(reader);
			return new Lineage(lineageElement.UniqueGenerationIds, checked((int)lineageElement.LineagePositionOfFirst));
		}

		private Lineage(byte[] generations, int lineagePositionOfFirst)
		{
			_generationUniqueIdArray = new GenerationUniqueIdArray(generations);
			_lineagePositionOfFirst = lineagePositionOfFirst;
		}

		public void Serialize(SerializationWriter writer, int idOfRootElement, int scope = 0)
		{
			if (_lineagePositionOfFirst < 0)
			{
				throw new InvalidOperationException("Lineage position cannot be negative");
			}
			int num = Math.Min(_generationUniqueIdArray.Count, _maxGenerations);
			checked
			{
				int num2 = _generationUniqueIdArray.Count - num;
				byte[] bytes = _generationUniqueIdArray.GetBytes(num2, num);
				int num3 = _lineagePositionOfFirst + num2;
				writer.Write(new LineageElement
				{
					UniqueGenerationIds = bytes,
					LineagePositionOfFirst = (ulong)num3
				}, idOfRootElement);
			}
		}

		public object ToDiagnosticDump()
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = _lineagePositionOfFirst;
			foreach (uint item in _generationUniqueIdArray)
			{
				if (num != _lineagePositionOfFirst)
				{
					stringBuilder.Append(", ");
				}
				stringBuilder.AppendFormat("({0}, 0x{1,6:X})", num, item);
				num = checked(num + 1);
			}
			return stringBuilder.ToString();
		}
	}

	public class DataElementGraphIterator : GraphIterator<Node>
	{
		private readonly GetChildNodeEnumeratorImpl _childEnumerator;

		public bool InvalidTopologyOk
		{
			get
			{
				return _childEnumerator.InvalidTopologyOk;
			}
			set
			{
				_childEnumerator.InvalidTopologyOk = value;
			}
		}

		public bool UnresolvedReferencesOk
		{
			get
			{
				return _childEnumerator.UnresolvedReferencesOk;
			}
			set
			{
				_childEnumerator.UnresolvedReferencesOk = value;
			}
		}

		public DataElementGraphIterator(Node root, bool iterateAllPaths = false, Func<DataElementId, DataElement> getMissingDataElement = null, int getMissingDataElementMaxCount = 0)
			: this(iterateAllPaths)
		{
			_childEnumerator = new GetChildNodeEnumeratorImpl(root.ContainingGraph, getMissingDataElement);
			FinishInit(_childEnumerator.GetChildNodeEnumerator, root, null);
		}

		public DataElementGraphIterator(DataElementGraph graph, bool iterateAllPaths = false, Func<DataElementId, DataElement> getMissingDataElement = null, int getMissingDataElementMaxCount = 0)
			: this(iterateAllPaths)
		{
			_childEnumerator = new GetChildNodeEnumeratorImpl(graph, getMissingDataElement);
			FinishInit(_childEnumerator.GetChildNodeEnumerator, graph.RootNode, null);
		}

		private DataElementGraphIterator(bool iterateAllPaths)
			: base((Action<Node, Node>)null, iterateAllPaths, includeFirstCycleNode: false)
		{
			SetIsNonCycleNode((Node node) => node is CellIndexNode);
		}
	}

	private class GetChildNodeEnumeratorImpl
	{
		private readonly DataElementGraph _dataElementGraph;

		private readonly Func<DataElementId, DataElement> _getMissingDataElement;

		public bool InvalidTopologyOk { get; set; }

		public bool UnresolvedReferencesOk { get; set; }

		public GetChildNodeEnumeratorImpl(DataElementGraph dataElementGraph, Func<DataElementId, DataElement> getMissingDataElement = null, bool invalidTopologyOk = false, bool unresolvedReferencesOk = false)
		{
			_dataElementGraph = dataElementGraph;
			_getMissingDataElement = getMissingDataElement;
			InvalidTopologyOk = invalidTopologyOk;
			UnresolvedReferencesOk = unresolvedReferencesOk;
		}

		public IEnumerable<Node> GetChildNodeEnumerator(Node parent)
		{
			Enumerator<DataElementId> enumerator = parent.ChildDataElements.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					DataElementId dataElementId = enumerator.Current;
					DataElementId dataElementId2 = dataElementId;
					if (!dataElementId2.IsNil)
					{
						yield return _dataElementGraph.FindOrAddDataElementNode(dataElementId, DeLoadSource.FromDec, _getMissingDataElement, UnresolvedReferencesOk);
					}
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
			}
			Enumerator<IndexNodeId> enumerator2 = parent.ChildIndexNodes.GetEnumerator();
			try
			{
				while (enumerator2.MoveNext())
				{
					IndexNodeId key = enumerator2.Current;
					IndexNode indexNode = _dataElementGraph.FindIndexNode(key);
					if (indexNode != null)
					{
						yield return indexNode;
					}
					else if (!InvalidTopologyOk)
					{
						IndexNodeId indexNodeId = key;
						if (indexNodeId.IndexNodeType == IndexNodeType.RevisionId)
						{
							throw new ErrorExceptionTag(35768158u, ErrorValue.ReferencedRevisionNotFound);
						}
					}
				}
			}
			finally
			{
				((IDisposable)enumerator2/*cast due to .constrained prefix*/).Dispose();
			}
		}
	}

	public class RevisionManifestTraverser : IEnumerable<RevisionManifestNode>, IEnumerable
	{
		private readonly DataElementGraph _graph;

		private readonly HashSet<Node> _cycleDetectionSet;

		private RevisionManifestNode _revisionManifestNext;

		public RevisionManifestTraverser(RevisionManifestNode revisionManifestStart, DataElementGraph graph)
		{
			_graph = graph;
			_revisionManifestNext = revisionManifestStart;
			_cycleDetectionSet = new HashSet<Node>();
		}

		public RevisionManifestNode Next()
		{
			RevisionManifestNode revisionManifestNext = _revisionManifestNext;
			if (_revisionManifestNext != null)
			{
				RevisionId dependencyRevisionId = _revisionManifestNext.DependencyRevisionId;
				if (dependencyRevisionId.IsNil)
				{
					_revisionManifestNext = null;
				}
				else
				{
					IndexNode indexNode = _graph.FindIndexNode(new IndexNodeId(dependencyRevisionId));
					_revisionManifestNext = _graph.FindDataElementNode<RevisionManifestNode>(indexNode.Child, DeLoadSource.FromDec);
				}
			}
			if (revisionManifestNext != null)
			{
				if (_cycleDetectionSet.Contains(revisionManifestNext))
				{
					throw new ErrorExceptionTag(35768159u, ErrorValue.RevisionDependencyCycle);
				}
				_cycleDetectionSet.Add(revisionManifestNext);
			}
			return revisionManifestNext;
		}

		public IEnumerator<RevisionManifestNode> GetEnumerator()
		{
			while (true)
			{
				RevisionManifestNode revisionManifestNode;
				RevisionManifestNode next = (revisionManifestNode = Next());
				if (revisionManifestNode != null)
				{
					yield return next;
					continue;
				}
				break;
			}
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}
	}

	public class RevisionIndexDependencyTraverser
	{
		private readonly DataElementGraph _graph;

		private readonly HashSet<Node> _cycleDetectionSet;

		private RevisionIndexNode _revisionIndexNext;

		public RevisionIndexDependencyTraverser(RevisionIndexNode revisionIndexStart, DataElementGraph graph)
		{
			_graph = graph;
			_revisionIndexNext = revisionIndexStart;
			_cycleDetectionSet = new HashSet<Node>();
		}

		public RevisionIndexNode Next()
		{
			RevisionIndexNode revisionIndexNext = _revisionIndexNext;
			if (_revisionIndexNext != null)
			{
				RevisionManifestNode revisionManifestNode = _graph.FindDataElementNode<RevisionManifestNode>(_revisionIndexNext.Child, DeLoadSource.FromDec);
				if (revisionManifestNode == null)
				{
					throw new ErrorExceptionTag(35768160u, ErrorValue.InvalidDataElementTopologyNullRevisionChild);
				}
				if (revisionManifestNode.DependencyRevisionId.IsNil)
				{
					_revisionIndexNext = null;
				}
				else
				{
					_revisionIndexNext = _graph.FindIndexNode<RevisionIndexNode>(new IndexNodeId(revisionManifestNode.DependencyRevisionId));
					if (_revisionIndexNext.RefCount == 0)
					{
						throw new ErrorExceptionTag(35768161u, ErrorValue.DataElementGraphCorruptRefCountInconsistentDependencyRevisionTraverse);
					}
				}
			}
			if (revisionIndexNext != null)
			{
				if (_cycleDetectionSet.Contains(revisionIndexNext))
				{
					throw new ErrorExceptionTag(35768162u, ErrorValue.RevisionDependencyCycle);
				}
				_cycleDetectionSet.Add(revisionIndexNext);
			}
			return revisionIndexNext;
		}
	}

	public class RevisionObjectTraverser : IEnumerable<ObjectStateInObjectGroup>, IEnumerable
	{
		private Dictionary<RootId, ObjectId> _roots;

		private Dictionary<ObjectId, List<ObjectStateInObjectGroup>> _objects;

		private readonly Stack<ObjectStateInObjectGroup> _stack = new Stack<ObjectStateInObjectGroup>();

		private readonly HashSet<ObjectPartitionId> _traversed = new HashSet<ObjectPartitionId>();

		private IEnumerable<ObjectId> Roots => _roots.Values;

		public RevisionObjectTraverser(DataElementGraph graph, RevisionManifestNode revisionManifestNode)
		{
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			RevisionManifestTraverser revisionManifestTraverser = new RevisionManifestTraverser(revisionManifestNode, graph);
			Dictionary<RootId, ObjectId> dictionary = new Dictionary<RootId, ObjectId>();
			Dictionary<ObjectId, List<ObjectStateInObjectGroup>> dictionary2 = new Dictionary<ObjectId, List<ObjectStateInObjectGroup>>();
			foreach (RevisionManifestNode item in revisionManifestTraverser)
			{
				foreach (RootAndObjectId rootObjectId in item.TheRevisionManifest.RootObjectIds)
				{
					if (!dictionary.ContainsKey(rootObjectId.RootId))
					{
						dictionary.Add(rootObjectId.RootId, rootObjectId.ObjectId);
					}
				}
				foreach (ObjectGroupNode objectGroupNode in item.ObjectGroupNodes)
				{
					Enumerator<ObjectStateInObjectGroup> enumerator4 = objectGroupNode.TheObjectGroup.ObjectStates.GetEnumerator();
					try
					{
						while (enumerator4.MoveNext())
						{
							ObjectStateInObjectGroup current4 = enumerator4.Current;
							dictionary2.GetAddIfNot(current4.ObjectId).Add(current4);
						}
					}
					finally
					{
						((IDisposable)enumerator4/*cast due to .constrained prefix*/).Dispose();
					}
				}
			}
			Init(dictionary, dictionary2);
		}

		public RevisionObjectTraverser(Dictionary<RootId, ObjectId> roots, Dictionary<ObjectId, List<ObjectStateInObjectGroup>> objects)
		{
			Init(roots, objects);
		}

		public ObjectStateInObjectGroup Next()
		{
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			if (_stack.Count == 0)
			{
				return null;
			}
			ObjectStateInObjectGroup objectStateInObjectGroup = _stack.Pop();
			_traversed.Add(objectStateInObjectGroup.ObjectPartitionId);
			Enumerator<ObjectId> enumerator = objectStateInObjectGroup.ObjectRefs.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					ObjectId current = enumerator.Current;
					foreach (ObjectStateInObjectGroup item in TryGetObjectStates(current))
					{
						if (!_traversed.Contains(item.ObjectPartitionId))
						{
							_stack.Push(item);
						}
					}
				}
				return objectStateInObjectGroup;
			}
			finally
			{
				((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
			}
		}

		public IEnumerator<ObjectStateInObjectGroup> GetEnumerator()
		{
			while (true)
			{
				ObjectStateInObjectGroup objectStateInObjectGroup;
				ObjectStateInObjectGroup next = (objectStateInObjectGroup = Next());
				if (objectStateInObjectGroup != null)
				{
					yield return next;
					continue;
				}
				break;
			}
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}

		private IEnumerable<ObjectStateInObjectGroup> TryGetObjectStates(ObjectId objectId)
		{
			if (!_objects.TryGetValue(objectId, out var value))
			{
				throw new ErrorExceptionTag(35768163u, ErrorValue.InvalidObject);
			}
			return value;
		}

		private void Init(Dictionary<RootId, ObjectId> roots, Dictionary<ObjectId, List<ObjectStateInObjectGroup>> inputObjects)
		{
			_roots = roots;
			_objects = inputObjects;
			foreach (ObjectId root in Roots)
			{
				if (root.IsNil)
				{
					continue;
				}
				foreach (ObjectStateInObjectGroup item in TryGetObjectStates(root))
				{
					_stack.Push(item);
				}
			}
		}
	}

	public class RevisionBuilder
	{
		private const ulong MaxGroupSizeOther = 1048576uL;

		private readonly DataElementGraph _graph;

		private readonly RevisionId _revisionIdNew;

		private readonly SerialNumber _originalSerialNumber;

		private readonly RevisionIndexNode _revisionChainBase;

		private readonly RevisionBuildStrategy _revisionBuildStrategy;

		private readonly Dictionary<DataElementId, Tuple<ObjectGroupNode, HashSet<ObjectPartitionId>>> _objectGroupUsage;

		private readonly HashSet<ObjectPartitionId> _existingObjectsAdded;

		private Dictionary<ObjectPartitionId, DataElementId> _resultingObjectGroups;

		private RevisionManifest.Builder _revisionManifestBuilder;

		private static readonly Dictionary<ObjectChangeFrequency, ulong> MaxGroupSizes = new Dictionary<ObjectChangeFrequency, ulong>
		{
			{
				ObjectChangeFrequency.Unknown,
				8192uL
			},
			{
				ObjectChangeFrequency.Frequent,
				8192uL
			},
			{
				ObjectChangeFrequency.Infrequent,
				8192uL
			},
			{
				ObjectChangeFrequency.Solo,
				1uL
			}
		};

		private int _cUnchangedObjects;

		private int _cRegroupedObjects;

		private int _cPendingObjects;

		private int _cOGs;

		private ulong _sizeUnchanged;

		private ulong _sizeRegrouped;

		private ulong _sizePending;

		public RevisionId RevisionId => _revisionIdNew;

		public Dictionary<RootId, ObjectId> PendingRoots { get; private set; }

		public Dictionary<ObjectId, KeyValuePair<List<ObjectStateInObjectGroup>, bool>> PendingObjects { get; private set; }

		public RevisionBuilder(DataElementGraph graph, RevisionId revisionIdNew, RevisionIndexNode revisionChainBase, SerialNumber originalSerialNumber, RevisionBuildStrategy revisionBuildStrategy)
		{
			_graph = graph;
			_revisionIdNew = revisionIdNew;
			_revisionChainBase = revisionChainBase;
			_originalSerialNumber = originalSerialNumber;
			_revisionBuildStrategy = revisionBuildStrategy;
			_objectGroupUsage = new Dictionary<DataElementId, Tuple<ObjectGroupNode, HashSet<ObjectPartitionId>>>();
			PendingRoots = new Dictionary<RootId, ObjectId>();
			PendingObjects = new Dictionary<ObjectId, KeyValuePair<List<ObjectStateInObjectGroup>, bool>>();
			_existingObjectsAdded = new HashSet<ObjectPartitionId>();
		}

		public RevisionIndexNode FinishBuild()
		{
			_revisionManifestBuilder = new RevisionManifest.Builder(DataElementId.New(), SerialNumber.New());
			_revisionManifestBuilder.SetRevisionId(_revisionIdNew);
			_revisionManifestBuilder.SetOriginalRevisionSerialNumber(_originalSerialNumber);
			checked
			{
				foreach (KeyValuePair<ObjectId, KeyValuePair<List<ObjectStateInObjectGroup>, bool>> pendingObject in PendingObjects)
				{
					foreach (ObjectStateInObjectGroup item3 in pendingObject.Value.Key)
					{
						_cPendingObjects++;
						if (item3 is ObjectStateInlinedData)
						{
							_sizePending += (ulong)((ObjectStateInlinedData)item3).Data.Length;
						}
						else
						{
							_sizePending += DataElementId.GetBinarySerializedSize(((ObjectStateOdbData)item3).OdbId);
						}
					}
				}
				Dictionary<ObjectPartitionId, DataElementId> dictionary = new Dictionary<ObjectPartitionId, DataElementId>();
				foreach (KeyValuePair<DataElementId, Tuple<ObjectGroupNode, HashSet<ObjectPartitionId>>> item4 in _objectGroupUsage)
				{
					ObjectGroupNode item = item4.Value.Item1;
					HashSet<ObjectPartitionId> item2 = item4.Value.Item2;
					if (item2.IsSupersetOf(((IEnumerable<ObjectStateInObjectGroup>)item.TheObjectGroup.ObjectStates).Select((ObjectStateInObjectGroup objectState) => objectState.ObjectPartitionId)))
					{
						if ((_revisionBuildStrategy & RevisionBuildStrategy.OneNoteSpecialCasing) != RevisionBuildStrategy.Default)
						{
							Log.WriteTag(35768192u, ComponentId.DataElementGraph, Log.Level.Verbose, "OGF: Refactoring reusable OG {0} of size {1:0,0}", item.Id, ((IEnumerable<ObjectStateInObjectGroup>)item.TheObjectGroup.ObjectStates).Aggregate(0uL, (ulong sum, ObjectStateInObjectGroup objectState) => sum + objectState.DataInThisState));
							continue;
						}
						_revisionManifestBuilder.ObjectGroupIds.Add(item.Id);
						foreach (ObjectPartitionId item5 in item2)
						{
							ObjectPartitionId objPartId = item5;
							dictionary[objPartId] = item.Id;
							if (PendingObjects.ContainsKey(objPartId.ObjectId))
							{
								PendingObjects[objPartId.ObjectId].Key.Remove((ObjectStateInObjectGroup objState) => objState.ObjectPartitionId == objPartId);
								if (PendingObjects[objPartId.ObjectId].Key.Count() == 0)
								{
									PendingObjects.Remove(objPartId.ObjectId);
								}
							}
						}
						continue;
					}
					item.EnsureDataElementFullyPopulated();
					ObjectGroup theObjectGroup = item.TheObjectGroup;
					foreach (ObjectPartitionId item6 in item2)
					{
						ObjectPartitionId objPartId2 = item6;
						ObjectStateInObjectGroup objectStateInObjectGroup = ((IEnumerable<ObjectStateInObjectGroup>)theObjectGroup.ObjectStates).First((ObjectStateInObjectGroup os) => new ObjectPartitionId(os.ObjectId, os.PartitionId) == objPartId2);
						if (!PendingObjects.ContainsKey(objPartId2.ObjectId))
						{
							PendingObjects.Add(objPartId2.ObjectId, new KeyValuePair<List<ObjectStateInObjectGroup>, bool>(new List<ObjectStateInObjectGroup>(), value: true));
						}
						if (PendingObjects[objPartId2.ObjectId].Key.Find((ObjectStateInObjectGroup pendingObjectState) => pendingObjectState.ObjectPartitionId == objPartId2) == null)
						{
							PendingObjects[objPartId2.ObjectId].Key.Add(objectStateInObjectGroup);
						}
						_cRegroupedObjects++;
						ulong num = ((!objectStateInObjectGroup.KnowsSize) ? DataElementId.GetBinarySerializedSize(((ObjectStateOdbData)objectStateInObjectGroup).OdbId) : objectStateInObjectGroup.StateSize);
						_sizeRegrouped += num;
						Log.WriteTag(35768193u, ComponentId.DataElementGraph, Log.Level.VerboseEx, "OGF: Refactoring unchanged OBJ({0}) from OG {1} with frequency={2} size={3:0,0}", objectStateInObjectGroup.ObjectId.ToString(), theObjectGroup.Id.ToString(), objectStateInObjectGroup.ChangeFrequency.ToString(), num.ToString(CultureInfo.InvariantCulture));
					}
				}
				if (_revisionBuildStrategy.HasFlag(RevisionBuildStrategy.SingleObjectGroup))
				{
					ObjectGroup.Builder builder = new ObjectGroup.Builder(DataElementId.New(), SerialNumber.New());
					builder.SetOriginalRevisionSerialNumber(_originalSerialNumber);
					foreach (KeyValuePair<ObjectId, KeyValuePair<List<ObjectStateInObjectGroup>, bool>> pendingObject2 in PendingObjects)
					{
						if (!pendingObject2.Value.Value)
						{
							continue;
						}
						foreach (ObjectStateInObjectGroup item7 in pendingObject2.Value.Key)
						{
							builder.AddObject(item7);
							dictionary[item7.ObjectPartitionId] = builder.Id;
						}
					}
					ObjectGroup objectGroup = builder.FinishBuild();
					_revisionManifestBuilder.ObjectGroupIds.Add(objectGroup.Id);
					_graph.AddDataElementNode(objectGroup);
				}
				else if (_revisionBuildStrategy.HasFlag(RevisionBuildStrategy.NoObjectGroupFactoring))
				{
					foreach (KeyValuePair<ObjectId, KeyValuePair<List<ObjectStateInObjectGroup>, bool>> pendingObject3 in PendingObjects)
					{
						if (!pendingObject3.Value.Value)
						{
							continue;
						}
						foreach (ObjectStateInObjectGroup item8 in pendingObject3.Value.Key)
						{
							ObjectGroup.Builder builder2 = new ObjectGroup.Builder(DataElementId.New(), SerialNumber.New());
							builder2.SetOriginalRevisionSerialNumber(_originalSerialNumber);
							builder2.AddObject(item8);
							ObjectGroup objectGroup2 = builder2.FinishBuild();
							_revisionManifestBuilder.ObjectGroupIds.Add(objectGroup2.Id);
							_graph.AddDataElementNode(objectGroup2);
							dictionary[item8.ObjectPartitionId] = objectGroup2.Id;
						}
					}
				}
				else
				{
					int length = Enum.GetValues(typeof(ObjectChangeFrequency)).Length;
					Dictionary<ObjectChangeFrequency, ObjectGroup.Builder> dictionary2 = new Dictionary<ObjectChangeFrequency, ObjectGroup.Builder>(length);
					Dictionary<ObjectChangeFrequency, ulong> dictionary3 = new Dictionary<ObjectChangeFrequency, ulong>(length);
					Dictionary<ObjectChangeFrequency, ulong> dictionary4 = new Dictionary<ObjectChangeFrequency, ulong>(length);
					foreach (KeyValuePair<ObjectId, KeyValuePair<List<ObjectStateInObjectGroup>, bool>> pendingObject4 in PendingObjects)
					{
						if (!pendingObject4.Value.Value)
						{
							continue;
						}
						ObjectChangeFrequency objectChangeFrequency = pendingObject4.Value.Key.First().ChangeFrequency;
						if (PendingRoots.ContainsValue(pendingObject4.Key))
						{
							objectChangeFrequency = ObjectChangeFrequency.Solo;
						}
						if (!dictionary2.ContainsKey(objectChangeFrequency))
						{
							ObjectGroup.Builder builder3 = new ObjectGroup.Builder(DataElementId.New(), SerialNumber.New(), (_revisionBuildStrategy & RevisionBuildStrategy.OneNoteSpecialCasing) != 0);
							builder3.SetOriginalRevisionSerialNumber(_originalSerialNumber);
							dictionary2.Add(objectChangeFrequency, builder3);
							dictionary3.Add(objectChangeFrequency, 0uL);
							dictionary4.Add(objectChangeFrequency, 0uL);
						}
						ulong num2 = 0uL;
						foreach (ObjectStateInObjectGroup item9 in pendingObject4.Value.Key)
						{
							num2 = ((!item9.KnowsSize) ? (num2 + DataElementId.GetBinarySerializedSize(((ObjectStateOdbData)item9).OdbId)) : (num2 + item9.StateSize));
						}
						ulong num3 = (MaxGroupSizes.ContainsKey(objectChangeFrequency) ? MaxGroupSizes[objectChangeFrequency] : 1048576);
						if (dictionary3[objectChangeFrequency] + num2 > num3 && dictionary4[objectChangeFrequency] != 0)
						{
							_cOGs++;
							ObjectGroup objectGroup3 = dictionary2[objectChangeFrequency].FinishBuild();
							_revisionManifestBuilder.ObjectGroupIds.Add(objectGroup3.Id);
							_graph.AddDataElementNode(objectGroup3);
							if (Log.IsEnabled(ComponentId.DataElementGraph, Log.Level.VerboseEx))
							{
								Log.WriteTag(35768194u, ComponentId.DataElementGraph, Log.Level.VerboseEx, "OGF: Building OG ({3}) {0} size={1:0,0} count={2}", objectChangeFrequency.ToString(), dictionary3[objectChangeFrequency].ToString(CultureInfo.InvariantCulture), dictionary4[objectChangeFrequency].ToString(CultureInfo.InvariantCulture), objectGroup3.Id.ToString());
							}
							dictionary2[objectChangeFrequency] = new ObjectGroup.Builder(DataElementId.New(), SerialNumber.New(), (_revisionBuildStrategy & RevisionBuildStrategy.OneNoteSpecialCasing) != 0);
							dictionary2[objectChangeFrequency].SetOriginalRevisionSerialNumber(_originalSerialNumber);
							dictionary3[objectChangeFrequency] = 0uL;
							dictionary4[objectChangeFrequency] = 0uL;
						}
						if (Log.IsEnabled(ComponentId.DataElementGraph, Log.Level.VerboseEx))
						{
							Log.WriteTag(35768195u, ComponentId.DataElementGraph, Log.Level.VerboseEx, "OGF: Adding OBJ({0}) to OG: {1}", pendingObject4.Key.ToString(), objectChangeFrequency.ToString());
						}
						foreach (ObjectStateInObjectGroup item10 in pendingObject4.Value.Key)
						{
							dictionary2[objectChangeFrequency].AddObject(item10);
							dictionary4[objectChangeFrequency]++;
							dictionary[item10.ObjectPartitionId] = dictionary2[objectChangeFrequency].Id;
						}
						dictionary3[objectChangeFrequency] += num2;
					}
					foreach (KeyValuePair<ObjectChangeFrequency, ulong> item11 in dictionary4)
					{
						if (item11.Value != 0)
						{
							_cOGs++;
							if (Log.IsEnabled(ComponentId.DataElementGraph, Log.Level.VerboseEx))
							{
								Log.WriteTag(35768196u, ComponentId.DataElementGraph, Log.Level.VerboseEx, "OGF: Building OG; {0} size={1:0,0} count={2}", item11.Key.ToString(), dictionary3[item11.Key].ToString(CultureInfo.InvariantCulture), dictionary4[item11.Key].ToString(CultureInfo.InvariantCulture));
							}
							ObjectGroup objectGroup4 = dictionary2[item11.Key].FinishBuild();
							_revisionManifestBuilder.ObjectGroupIds.Add(objectGroup4.Id);
							_graph.AddDataElementNode(objectGroup4);
						}
					}
					if (Log.IsEnabled(ComponentId.DataElementGraph, Log.Level.VerboseEx))
					{
						Log.WriteTag(35768197u, ComponentId.DataElementGraph, Log.Level.VerboseEx, "OGF: **pending objs={0}({1:0,0}) unchanged objs={2}({3:0,0}) regrouped objs={4}({5:0,0}) OGs={6}", _cPendingObjects.ToString(CultureInfo.InvariantCulture), _sizePending.ToString(CultureInfo.InvariantCulture), _cUnchangedObjects.ToString(CultureInfo.InvariantCulture), _sizeUnchanged.ToString(CultureInfo.InvariantCulture), _cRegroupedObjects.ToString(CultureInfo.InvariantCulture), _sizeRegrouped.ToString(CultureInfo.InvariantCulture), _cOGs.ToString(CultureInfo.InvariantCulture));
					}
				}
				foreach (KeyValuePair<RootId, ObjectId> pendingRoot in PendingRoots)
				{
					_revisionManifestBuilder.SetRoot(pendingRoot.Key, pendingRoot.Value);
				}
				if (_revisionBuildStrategy.HasFlag(RevisionBuildStrategy.Chain) && _revisionChainBase != null)
				{
					_revisionManifestBuilder.SetBaseRevisionId(_revisionChainBase.RevisionId);
				}
				RevisionManifest revisionManifest = _revisionManifestBuilder.FinishBuild();
				DataElementNode child = _graph.AddDataElementNode(revisionManifest);
				IndexNode indexNode = _graph.FindIndexNode(new IndexNodeId(revisionManifest.RevisionId));
				indexNode.SetChild(child);
				_resultingObjectGroups = dictionary;
				return (RevisionIndexNode)indexNode;
			}
		}

		public bool TryGetObjectGroupForObject(ObjectPartitionId objectPartitionId, out DataElementId objectGroupId)
		{
			if (_resultingObjectGroups == null)
			{
				throw new InvalidOperationException("FinishBuild has not yet been called");
			}
			return _resultingObjectGroups.TryGetValue(objectPartitionId, out objectGroupId);
		}

		public void AddRoot(RootId rootId, ObjectId objectId)
		{
			PendingRoots[rootId] = objectId;
		}

		public void AddNewObjectState(ObjectStateInObjectGroup objectState, ObjectGroupNode objectGroupNode, bool knownRooted)
		{
			if (!objectState.IsCompleteState)
			{
				throw new ArgumentException();
			}
			if (!PendingObjects.ContainsKey(objectState.ObjectId))
			{
				PendingObjects.Add(objectState.ObjectId, new KeyValuePair<List<ObjectStateInObjectGroup>, bool>(new List<ObjectStateInObjectGroup>(), knownRooted));
			}
			if (PendingObjects[objectState.ObjectId].Key.Count((ObjectStateInObjectGroup os) => os.ObjectPartitionId == objectState.ObjectPartitionId) != 0)
			{
				throw new ErrorExceptionTag(35768198u, ErrorValue.ObjectGroupDuplicateObjects);
			}
			PendingObjects[objectState.ObjectId].Key.Add(objectState);
			if (knownRooted)
			{
				MarkObjectAsReferenced(objectState.ObjectPartitionId);
			}
			if (objectGroupNode != null)
			{
				if (!_objectGroupUsage.TryGetValue(objectGroupNode.Id, out var value))
				{
					value = new Tuple<ObjectGroupNode, HashSet<ObjectPartitionId>>(objectGroupNode, new HashSet<ObjectPartitionId>());
					_objectGroupUsage.Add(objectGroupNode.Id, value);
				}
				value.Item2.Add(objectState.ObjectPartitionId);
			}
		}

		public void AddExistingObjectState(ObjectPartitionId objectPartitionId, ObjectGroupNode objectGroupNode)
		{
			checked
			{
				if (!_objectGroupUsage.TryGetValue(objectGroupNode.Id, out var value))
				{
					_cUnchangedObjects++;
					value = new Tuple<ObjectGroupNode, HashSet<ObjectPartitionId>>(objectGroupNode, new HashSet<ObjectPartitionId>());
					_objectGroupUsage.Add(objectGroupNode.Id, value);
				}
				value.Item2.Add(objectPartitionId);
				_existingObjectsAdded.Add(objectPartitionId);
				if (Log.IsEnabled(ComponentId.DataElementGraph, Log.Level.VerboseEx))
				{
					Log.WriteTag(35768199u, ComponentId.DataElementGraph, Log.Level.VerboseEx, "OGF: Unchanged OBJ({0})", objectPartitionId.ObjectId.ToString());
				}
				ObjectStateInObjectGroup objectStateInObjectGroup = ((IEnumerable<ObjectStateInObjectGroup>)objectGroupNode.TheObjectGroup.ObjectStates).First((ObjectStateInObjectGroup os) => new ObjectPartitionId(os.ObjectId, os.PartitionId) == objectPartitionId);
				if (objectStateInObjectGroup.KnowsSize)
				{
					_sizeUnchanged += objectStateInObjectGroup.StateSize;
				}
				else
				{
					_sizeUnchanged += DataElementId.GetBinarySerializedSize(((ObjectStateOdbData)objectStateInObjectGroup).OdbId);
				}
			}
		}

		public void MarkObjectAsReferenced(ObjectPartitionId objectPartitionId)
		{
			if (!PendingObjects.ContainsKey(objectPartitionId.ObjectId))
			{
				throw new KeyNotFoundException();
			}
			if (!PendingObjects[objectPartitionId.ObjectId].Value)
			{
				PendingObjects[objectPartitionId.ObjectId] = new KeyValuePair<List<ObjectStateInObjectGroup>, bool>(PendingObjects[objectPartitionId.ObjectId].Key, value: true);
			}
		}

		public bool HaveAddedRoot(RootId rootId)
		{
			return PendingRoots.ContainsKey(rootId);
		}

		public bool HaveAddedObject(ObjectPartitionId objectPartitionId)
		{
			if (!PendingObjects.ContainsKey(objectPartitionId.ObjectId) || PendingObjects[objectPartitionId.ObjectId].Key.Find((ObjectStateInObjectGroup objectState) => objectState.ObjectPartitionId == objectPartitionId) == null)
			{
				return _existingObjectsAdded.Contains(objectPartitionId);
			}
			return true;
		}
	}

	private readonly bool _assignStoreSerialNumbers;

	private bool _isPendingUpdatePresent;

	private ExtendedCoherencyMode _extendedCoherencyMode;

	private TransactionContext _transactionContextForUpdate;

	private UserAgent _updateForUserAgent;

	private ArrayGuid _sessionId;

	protected bool _overwroteExtendedCoherencyChanges;

	private readonly Dictionary<DataElementId, DataElementNode> _dataElementNodes = new Dictionary<DataElementId, DataElementNode>();

	private readonly Dictionary<IndexNodeId, IndexNode> _indexNodes = new Dictionary<IndexNodeId, IndexNode>();

	private readonly Dictionary<Node, bool> _pendingNodes = new Dictionary<Node, bool>();

	private Func<DataElementId, DataElement> _missingDataElementProvider;

	private IList<HashSet<DataElementId>> _dataElementFetchBatches;

	private TransactionContext _currentTransactionContext;

	private static readonly IList<HashSet<DataElementId>> EmptyFetchBatch = new List<HashSet<DataElementId>>(0).AsReadOnly();

	public abstract ExtendedGuid.Allocator ExtendedGuidAllocator { get; }

	public RootIndexNode RootNode => FindIndexNode<RootIndexNode>(IndexNodeId.Root);

	public TransactionContext CurrentTransactionContext
	{
		get
		{
			if (!_isPendingUpdatePresent)
			{
				return _currentTransactionContext;
			}
			return _transactionContextForUpdate;
		}
	}

	public MultiSessionGraphMode MultiSessionGraphMode { get; set; }

	public virtual Knowledge CurrentKnowledgeState => null;

	public ArrayGuid CellSchemaId
	{
		get
		{
			StorageManifestNode storageManifestNode = FindDataElementNode<StorageManifestNode>(FindIndexNode(IndexNodeId.Root).Child, DeLoadSource.OnlyIfLoaded, nullIfNotFound: true);
			return ((storageManifestNode != null) ? ((StorageManifest)storageManifestNode.TheDataElementIfLoaded) : null)?.SchemaId ?? OnGetStoredCellStorageSchemaId();
		}
	}

	public virtual Lineage TheLineage => null;

	public bool IsOneNoteSectionGraph => CellSchemaId.Equals(CellStorageUsageConstants.OneNoteCellSchemaId);

	public IEnumerable<IndexNode> LoadedIndexNodes => _indexNodes.Values;

	public bool IsTransactionInProgress => _isPendingUpdatePresent;

	public ExtendedCoherencyMode ExtendedCoherencyMode => _extendedCoherencyMode;

	public bool IsExtendedCoherencyUpdate => ExtendedCoherencyMode != ExtendedCoherencyMode.None;

	public UserAgent UpdateForUserAgent => _updateForUserAgent;

	public ArrayGuid SessionId => _sessionId;

	public virtual bool ShouldDisableCorruptionChecks => false;

	public bool CalculateDataElementCrcValues { get; set; }

	public bool AllowOrphanedNodes { get; set; }

	public DataElementGraphOnStoreMetrics GetMetrics { get; private set; }

	public event OnGetDataElementHandler GetDataElementEvent;

	protected DataElementGraph(bool assignStoreSerialNumbers, TransactionContext transactionContext = TransactionContext.Normal)
	{
		if (transactionContext == TransactionContext.FinalMultiSession)
		{
			throw new ArgumentOutOfRangeException("transactionContext");
		}
		_assignStoreSerialNumbers = assignStoreSerialNumbers;
		_dataElementFetchBatches = EmptyFetchBatch;
		_currentTransactionContext = transactionContext;
		CalculateDataElementCrcValues = true;
		GetMetrics = new DataElementGraphOnStoreMetrics();
	}

	protected void RemoveOrphanedNode(DataElementNode node)
	{
		_dataElementNodes.Remove(node.Id);
	}

	public void RemoveUnrootedNodes(HashSet<Node> rootedNodes)
	{
		HashSet<Node> hashSet = new HashSet<Node>();
		foreach (DataElementNode item in _dataElementNodes.Values.Where((DataElementNode node) => !rootedNodes.Contains(node)))
		{
			hashSet.Add(item);
		}
		foreach (IndexNode item2 in _indexNodes.Values.Where((IndexNode node) => !rootedNodes.Contains(node)))
		{
			hashSet.Add(item2);
		}
		foreach (Node item3 in hashSet.Where((Node node) => node.RefCount > 0))
		{
			Log.WriteTag(35768131u, ComponentId.DataElementGraph, Log.Level.Verbose, "Releasing ref count to zero on unreferenced node {0}", item3);
			while (item3.RefCount > 0)
			{
				item3.ReleaseRef(null, ignoreOnUnrooted: true);
			}
		}
	}

	public DataElementNode FindDataElementNode(DataElementId id, DeLoadSource loadSource, bool nullIfNotFound = false)
	{
		if (id.IsNil)
		{
			return null;
		}
		if (_dataElementNodes.TryGetValue(id, out var value))
		{
			return value;
		}
		switch (loadSource)
		{
		case DeLoadSource.OnlyIfLoaded:
			return null;
		case DeLoadSource.FromDec:
		{
			DataElementInfo dataElementInfo = OnGetDataElementInfo(id, nullIfNotFound);
			if (dataElementInfo == null)
			{
				return null;
			}
			value = DataElementNode.Create(this, id, dataElementInfo);
			break;
		}
		default:
		{
			DataElement dataElement = GetDataElement(id, nullIfNotFound, excludedDataOk: true);
			if (this.GetDataElementEvent != null)
			{
				this.GetDataElementEvent(this, id);
			}
			if (dataElement == null)
			{
				return null;
			}
			value = DataElementNode.Create(this, dataElement, isNew: false);
			break;
		}
		}
		_dataElementNodes.Add(id, value);
		return value;
	}

	public TDataElementNode FindDataElementNode<TDataElementNode>(DataElementId id, DeLoadSource loadSource, bool nullIfNotFound = false) where TDataElementNode : DataElementNode
	{
		DataElementNode dataElementNode = FindDataElementNode(id, loadSource, nullIfNotFound);
		if (dataElementNode == null)
		{
			return null;
		}
		if (!(dataElementNode is TDataElementNode result))
		{
			throw new ErrorExceptionTag(35768132u, ErrorValue.InvalidDataElementTopology12);
		}
		return result;
	}

	public DataElementNode FindOrAddDataElementNode(DataElementId id, DeLoadSource loadSource, Func<DataElementId, DataElement> getMissingDataElement, out bool addedNode, bool unresolvedReferencesOk = false)
	{
		addedNode = false;
		if (id.IsNil)
		{
			return null;
		}
		DataElementNode dataElementNode = FindDataElementNode(id, loadSource, nullIfNotFound: true);
		if (dataElementNode != null)
		{
			return dataElementNode;
		}
		DataElement dataElement;
		if (getMissingDataElement == null || (dataElement = getMissingDataElement(id)) == null)
		{
			if (unresolvedReferencesOk)
			{
				dataElementNode = new MissingDataElementNode(this, id);
				_dataElementNodes.Add(id, dataElementNode);
				return dataElementNode;
			}
			throw new ErrorExceptionTag(35768133u, ErrorValue.ReferencedDataElementNotFound);
		}
		if (dataElement.IsIncomplete)
		{
			throw new ErrorExceptionTag(35768134u, ErrorValue.IncompleteDataElement);
		}
		if (!_isPendingUpdatePresent)
		{
			throw new InvalidOperationException("StartUpdateTransaction has not been called");
		}
		DataElement dataElement2;
		using (new LogScope(ComponentId.DataElementGraph, Log.Level.VerboseEx, "Adding DE={0}", id))
		{
			dataElement2 = OnAddDataElement(dataElement, _assignStoreSerialNumbers);
			Log.WriteTag(35768135u, ComponentId.DataElementGraph, Log.Level.VerboseEx, "DE added with SerialNumber={0}", dataElement2.SerialNumber);
		}
		dataElementNode = DataElementNode.Create(this, dataElement2, isNew: true);
		_dataElementNodes.Add(dataElementNode.Id, dataElementNode);
		addedNode = true;
		return dataElementNode;
	}

	public DataElementNode FindOrAddDataElementNode(DataElementId id, DeLoadSource loadSource, Func<DataElementId, DataElement> getMissingDataElement = null, bool unresolvedReferencesOk = false)
	{
		bool addedNode;
		return FindOrAddDataElementNode(id, loadSource, getMissingDataElement, out addedNode, unresolvedReferencesOk);
	}

	public DataElementNode AddDataElementNode(DataElement dataElement)
	{
		return FindOrAddDataElementNode(dataElement.Id, DeLoadSource.OnlyIfLoaded, (DataElementId id) => (!(id == dataElement.Id)) ? null : dataElement);
	}

	public StorageManifestNode AddStorageManifestNode(ArrayGuid schemaId, params Tuple<RootId, CellId>[] roots)
	{
		StorageManifest.Builder builder = new StorageManifest.Builder();
		builder.SchemaId = schemaId;
		StorageManifest.Builder builder2 = builder;
		foreach (Tuple<RootId, CellId> tuple in roots)
		{
			builder2.RootCells.Add(tuple.Item1, tuple.Item2);
		}
		return (StorageManifestNode)AddDataElementNode(builder2.FinishBuild());
	}

	public CellManifestNode AddCellManifestNode(RevisionId currentRevisionId)
	{
		CellManifest.Builder builder = new CellManifest.Builder();
		builder.CurrrentRevisionId = currentRevisionId;
		CellManifest.Builder builder2 = builder;
		return (CellManifestNode)AddDataElementNode(builder2.FinishBuild());
	}

	public RevisionManifestNode AddRevisionManifestNode(RevisionId revisionId, RevisionId baseRevisionId, IEnumerable<Tuple<RootId, ObjectId>> roots, params DataElementId[] objectGroupIds)
	{
		RevisionManifest.Builder builder = new RevisionManifest.Builder();
		builder.SetRevisionId(revisionId);
		builder.SetBaseRevisionId(baseRevisionId);
		foreach (Tuple<RootId, ObjectId> root in roots)
		{
			builder.SetRoot(root.Item1, root.Item2);
		}
		builder.ObjectGroupIds.AddRange(objectGroupIds);
		return (RevisionManifestNode)AddDataElementNode(builder.FinishBuild());
	}

	public ObjectGroupNode AddObjectGroupNode(params ObjectStateInObjectGroup[] objectStates)
	{
		ObjectGroup.Builder builder = new ObjectGroup.Builder();
		foreach (ObjectStateInObjectGroup objectState in objectStates)
		{
			builder.AddObject(objectState);
		}
		return (ObjectGroupNode)AddDataElementNode(builder.FinishBuild());
	}

	public ObjectGroupNode AddObjectGroupNode(DataElementId id, params ObjectStateInObjectGroup[] objectStates)
	{
		ObjectGroup.Builder builder = new ObjectGroup.Builder(id, SerialNumber.New());
		foreach (ObjectStateInObjectGroup objectState in objectStates)
		{
			builder.AddObject(objectState);
		}
		return (ObjectGroupNode)AddDataElementNode(builder.FinishBuild());
	}

	public void SetIndexNodeChild(IndexNodeId indexNodeId, DataElementNode node)
	{
		FindIndexNode(indexNodeId).SetChild(node);
	}

	public IndexNode FindIndexNode(IndexNodeId indexNodeId, bool nullIfNotExist = false)
	{
		if (_indexNodes.TryGetValue(indexNodeId, out var value))
		{
			return value;
		}
		if (nullIfNotExist)
		{
			return null;
		}
		using (new LogScope(ComponentId.DataElementGraph, Log.Level.Verbose, "StorageIndex lookup for Key={0}", indexNodeId))
		{
			if (OnGetIndexEntry(indexNodeId, out var indexEntry, out var refCount, out var cellRefCount))
			{
				value = IndexNode.Create(this, indexEntry, refCount, cellRefCount, loadingFromStore: true);
				_indexNodes.Add(indexNodeId, value);
				return value;
			}
			value = IndexNode.Create(this, new IndexEntry(new DataElementGraphNodeId(indexNodeId), BinaryId.Nil, DataElementGraphNodeId.Nil, indexNodeId.IndexNodeType, SerialNumber.Nil), 0, 0, loadingFromStore: false);
			_indexNodes.Add(value.IndexNodeId, value);
			return value;
		}
	}

	public TIndexNode FindIndexNode<TIndexNode>(IndexNodeId indexNodeId) where TIndexNode : IndexNode
	{
		IndexNode indexNode = FindIndexNode(indexNodeId);
		if (!(indexNode is TIndexNode result))
		{
			throw new ErrorExceptionTag(35768136u, ErrorValue.InvalidDataElementTopology13);
		}
		return result;
	}

	protected IndexNode PreloadIndexNode(IndexEntry indexEntry, int refCount, int cellRefCount)
	{
		if (_indexNodes.TryGetValue(indexEntry.IndexNodeId, out var value))
		{
			return value;
		}
		value = IndexNode.Create(this, indexEntry, refCount, cellRefCount, loadingFromStore: true);
		_indexNodes.Add(indexEntry.IndexNodeId, value);
		return value;
	}

	public void Refresh(bool prefetchTopology = false)
	{
		_dataElementNodes.Clear();
		_indexNodes.Clear();
		_pendingNodes.Clear();
		OnRefresh(prefetchTopology);
	}

	public void IncrementalRefresh(bool prefetchTopology = false)
	{
		if (_pendingNodes.Count > 0)
		{
			throw new InvalidOperationException("Cannot refresh with outstanding changes");
		}
		OnIncrementalRefresh(prefetchTopology);
	}

	public RevisionId GetRevisionOfDefaultRootCellFromStorageIndexMerge(StorageIndex storageIndex, DataElementCollection dataElements)
	{
		storageIndex = storageIndex ?? StorageIndex.Empty;
		dataElements = dataElements ?? DataElementCollection.Empty;
		StorageManifest dataElement = null;
		if (storageIndex.RootEdge.HasValue)
		{
			if (!dataElements.TryGetDataElement<StorageManifest>(storageIndex.RootEdge.Value.TargetNodeId, out dataElement, falseIfWrongType: false))
			{
				dataElement = FindDataElementNode<StorageManifestNode>(storageIndex.RootEdge.Value.TargetNodeId.AsDataElementId, DeLoadSource.FromDec, nullIfNotFound: true)?.TheStorageManifest;
			}
		}
		else if (RootNode != null && RootNode.ChildStorageManifestNode != null)
		{
			dataElement = RootNode.ChildStorageManifestNode.TheStorageManifest;
		}
		CellId cellId = CellId.Nil;
		if (dataElement != null && dataElement.RootCells.TryFindFirst((KeyValuePair<RootId, CellId> x) => x.Key == RootId.Default, out var found))
		{
			cellId = found.Value;
		}
		CellManifest dataElement2 = null;
		if (storageIndex.TryGetEdge(new DataElementGraphNodeId(cellId), BinaryId.Nil, out var edge))
		{
			if (!dataElements.TryGetDataElement<CellManifest>(edge.TargetNodeId, out dataElement2, falseIfWrongType: false))
			{
				dataElement2 = FindDataElementNode<CellManifestNode>(edge.TargetNodeId.AsDataElementId, DeLoadSource.FromDec, nullIfNotFound: true)?.TheCellManifest;
			}
		}
		else
		{
			CellIndexNode cellIndexNode = FindIndexNode<CellIndexNode>(new IndexNodeId(cellId));
			if (cellIndexNode != null && cellIndexNode.ChildCellManifestNode != null)
			{
				dataElement2 = cellIndexNode.ChildCellManifestNode.TheCellManifest;
			}
		}
		return dataElement2?.CurrentRevisionId ?? RevisionId.Nil;
	}

	public void GetRevisionIdOfDefaultRootCell(out CellId rootCellId, out RevisionId rootRevisionId)
	{
		rootCellId = CellId.Nil;
		rootRevisionId = RevisionId.Nil;
		if (RootNode == null || RootNode.ChildStorageManifestNode == null || RootNode.ChildStorageManifestNode.TheStorageManifest == null)
		{
			return;
		}
		foreach (KeyValuePair<RootId, CellId> rootCell in RootNode.ChildStorageManifestNode.TheStorageManifest.RootCells)
		{
			if (!(rootCell.Key != RootId.Default))
			{
				rootCellId = rootCell.Value;
				CellIndexNode cellIndexNode = FindIndexNode<CellIndexNode>(new IndexNodeId(rootCellId));
				if (cellIndexNode != null && cellIndexNode.ChildCellManifestNode != null && cellIndexNode.ChildCellManifestNode.TheCellManifest != null)
				{
					rootRevisionId = cellIndexNode.ChildCellManifestNode.TheCellManifest.CurrentRevisionId;
				}
				break;
			}
		}
	}

	public ulong GetCurrentTotalDataElementSize()
	{
		ulong num = 0uL;
		DepthFirstTraverser<Node> depthFirstTraverser = GetDepthFirstTraverser();
		checked
		{
			Node node;
			while ((node = depthFirstTraverser.Next()) != null)
			{
				if (node is DataElementNode dataElementNode)
				{
					num += dataElementNode.SerializedSize;
				}
				if (node is IndexNode indexNode)
				{
					num += indexNode.IndexEntry.StandardSerializedSize;
				}
			}
			return num;
		}
	}

	public void StartUpdateTransaction(ExtendedCoherencyMode extendedCoherencyMode = ExtendedCoherencyMode.None, StoreUpdateOptions options = null, UserAgent forUserAgent = null, ArrayGuid sessionId = default(ArrayGuid))
	{
		if (Log.IsEnabled(ComponentId.DataElementGraph, Log.Level.VerboseEx))
		{
			Log.WriteTag(35768137u, ComponentId.DataElementGraph, Log.Level.VerboseEx, "StartUpdateTransaction: extendedCoherencyUpdate:{0}, transactionContextForUpdate:{1}, versioningBehavior:{2}", extendedCoherencyMode, (options ?? StoreUpdateOptions.Default).TransactionContext, (options ?? StoreUpdateOptions.Default).VersioningBehavior);
		}
		if (options != null)
		{
			if (CurrentTransactionContext == TransactionContext.Normal)
			{
				if (options.TransactionContext != TransactionContext.Normal)
				{
					throw new ArgumentException();
				}
			}
			else if (options.TransactionContext != TransactionContext.MultiSession && options.TransactionContext != TransactionContext.FinalMultiSession)
			{
				throw new ArgumentException();
			}
		}
		_transactionContextForUpdate = options?.TransactionContext ?? CurrentTransactionContext;
		options = new StoreUpdateOptions(options, _transactionContextForUpdate, null, null, null, null, null, CellSchemaId);
		OnStartUpdateTransaction(options);
		_isPendingUpdatePresent = true;
		_extendedCoherencyMode = extendedCoherencyMode;
		_updateForUserAgent = forUserAgent;
		_sessionId = sessionId;
	}

	public virtual void StartUpdateTransactionExtendedGuidAllocator()
	{
	}

	public virtual void FinishUpdateTransactionExtendedGuidAllocator()
	{
	}

	private void SetDirtyNode(Node node, bool addRefChangeOnly)
	{
		checked
		{
			if (node is IndexNode)
			{
				GetMetrics.IndexUpdates++;
			}
			else
			{
				GetMetrics.PutDataElements++;
			}
			if (_pendingNodes.ContainsKey(node))
			{
				_pendingNodes[node] = _pendingNodes[node] && addRefChangeOnly;
			}
			else
			{
				_pendingNodes.Add(node, addRefChangeOnly);
			}
		}
	}

	public void CommitChanges(SerialNumberKnowledge.Builder serialNumberKnowledgeBuilder, ulong clientCurrentWaterline, Knowledge clientCurrentKnowledge, IReadOnlyList<ContentProperty> contentPropertyUpdates, out ulong updatedWaterline)
	{
		if (!_isPendingUpdatePresent)
		{
			throw new InvalidOperationException("StartUpdateTransaction not called");
		}
		using (new LogScope(ComponentId.DataElementGraph, Log.Level.VerboseEx, "CommitChanges"))
		{
			OnCommitUpdateTransaction(_pendingNodes, serialNumberKnowledgeBuilder, clientCurrentWaterline, clientCurrentKnowledge, out updatedWaterline, _transactionContextForUpdate, contentPropertyUpdates);
			_isPendingUpdatePresent = false;
			_pendingNodes.Clear();
			_currentTransactionContext = ((_transactionContextForUpdate != TransactionContext.FinalMultiSession) ? _transactionContextForUpdate : TransactionContext.Normal);
		}
	}

	public void CommitChanges()
	{
		SerialNumberKnowledge.Builder serialNumberKnowledgeBuilder = new SerialNumberKnowledge.Builder();
		CommitChanges(serialNumberKnowledgeBuilder, 0uL, null, null, out var _);
	}

	public void CheckForRevisionCycles()
	{
		HashSet<DataElementId> checkedRevisionManifests = new HashSet<DataElementId>();
		foreach (KeyValuePair<IndexNodeId, IndexNode> indexNode in _indexNodes)
		{
			if (indexNode.Value.RefCount > 0)
			{
				CheckRevisionCyclesInternal(indexNode.Value.Child, checkedRevisionManifests);
			}
		}
	}

	public bool CheckForNullRevisionMappings()
	{
		return _indexNodes.Any((KeyValuePair<IndexNodeId, IndexNode> keyvalue) => keyvalue.Value.IndexNodeId.IndexNodeType == IndexNodeType.RevisionId && keyvalue.Value.RefCount > 0 && keyvalue.Value.Child.IsNil);
	}

	private void CheckRevisionCyclesInternal(DataElementId dataElementId, HashSet<DataElementId> checkedRevisionManifests)
	{
		bool addedNode;
		DataElementNode dataElementNode = FindOrAddDataElementNode(dataElementId, DeLoadSource.FromDec, null, out addedNode);
		if (dataElementNode is RevisionManifestNode revisionManifestNode && !checkedRevisionManifests.Contains(revisionManifestNode.Id))
		{
			RevisionManifestTraverser revisionManifestTraverser = new RevisionManifestTraverser(revisionManifestNode, this);
			DataElementNode dataElementNode2;
			while ((dataElementNode2 = revisionManifestTraverser.Next()) != null)
			{
				checkedRevisionManifests.Add(dataElementNode2.Id);
			}
		}
	}

	public void UpdateIndex(IndexNode indexNode, DataElementNode dataElementNode, StorageIndex storageIndexExpected, DataElementCollection dataElementsContainingExpected, bool implyNullExpectedIfNoMapping, bool ignoreRevisionManifestIndexUpdateCoherency, bool checkOnly)
	{
		bool checkForCoherency;
		DataElementId dataElementIdExpected;
		if (storageIndexExpected != null && storageIndexExpected.TryGetEdge(indexNode.NodeId, BinaryId.Nil, out var edge))
		{
			checkForCoherency = true;
			dataElementIdExpected = edge.TargetNodeId.AsDataElementId;
		}
		else
		{
			checkForCoherency = implyNullExpectedIfNoMapping;
			dataElementIdExpected = DataElementId.Nil;
		}
		if (indexNode.IndexNodeId.IndexNodeType == IndexNodeType.RevisionId && ignoreRevisionManifestIndexUpdateCoherency)
		{
			checkForCoherency = false;
		}
		if (Log.IsEnabled(ComponentId.CellStorage, Log.Level.Verbose))
		{
			string text;
			if (indexNode.IndexNodeId.IndexNodeType == IndexNodeType.Root)
			{
				text = "StorageManifest Root -> SMID=";
			}
			else if (indexNode.IndexNodeId.IndexNodeType == IndexNodeType.CellId)
			{
				text = string.Format(CultureInfo.InvariantCulture, "CellId={0} -> CMID=", new object[1] { indexNode.IndexNodeId.AsCellId() });
			}
			else
			{
				if (indexNode.IndexNodeId.IndexNodeType != IndexNodeType.RevisionId)
				{
					throw new ArgumentException("UpdateIndex called with invalid/unsupported key type");
				}
				text = string.Format(CultureInfo.InvariantCulture, "RevisionId={0} -> RMID=", new object[1] { indexNode.IndexNodeId.AsRevisionId() });
			}
			DataElementId dataElementId = dataElementNode?.Id ?? DataElementId.Nil;
			Log.WriteTag(35768138u, ComponentId.CellStorage, Log.Level.Verbose, "IndexUpdate: {0}{1}, checkForCoherency={2}, expectedValue={3} ", text, dataElementId.ToString(), checkForCoherency.ToString(CultureInfo.InvariantCulture), dataElementIdExpected.ToString());
		}
		UpdateIndexCore(indexNode, dataElementNode, checkForCoherency, dataElementIdExpected, dataElementsContainingExpected, checkOnly, secondPass: false, allowCoherentAgainstNew: true);
	}

	public static bool IsDataElementNullState(DataElement dataElement)
	{
		if (dataElement is StorageManifest storageManifest && storageManifest.RootCells.Any((KeyValuePair<RootId, CellId> keyvalue) => !keyvalue.Value.IsNil))
		{
			return false;
		}
		if (dataElement is CellManifest cellManifest && cellManifest.CurrentRevisionId == RevisionId.Nil)
		{
			return true;
		}
		return false;
	}

	private void UpdateIndexEquivalentCoherencyCheck(IndexNode indexNode, DataElementCollection dataElementsContainingExpected, DataElementNode dataElementNode, DataElementId dataElementIdExpected, DataElement dataElementCurrent, bool checkOnly, bool allowCoherentAgainstNew)
	{
		DataElement dataElement = null;
		if (!dataElementIdExpected.Value.IsNil)
		{
			dataElement = dataElementsContainingExpected.GetDataElement<DataElement>(dataElementIdExpected, nullIfNotFound: true);
			if (dataElement == null)
			{
				throw new ErrorExceptionTag(35768139u, ErrorValue.CoherencyFailure);
			}
		}
		if (dataElementCurrent == null)
		{
			Log.WriteTag(35768140u, ComponentId.CellStorage, Log.Level.Verbose, "No current mapping. Expected state for mapping must be DataElementId.Nil");
			if (dataElement == null || IsDataElementNullState(dataElement))
			{
				UpdateIndexCore(indexNode, dataElementNode, checkForCoherency: true, DataElementId.Nil, dataElementsContainingExpected, checkOnly, secondPass: true, allowCoherentAgainstNew: false);
				return;
			}
			Log.WriteTag(35768141u, ComponentId.CoherencyFailure, Log.Level.Verbose, "Expected state is not DataElementId.Nil. Coherency failure is correct.");
			throw new ErrorExceptionTag(35768142u, ErrorValue.CoherencyFailure);
		}
		if (DataElement.AreDataElementsEquivalent(dataElementCurrent, dataElement))
		{
			Log.WriteTag(35768143u, ComponentId.CellStorage, Log.Level.Verbose, "Current store state is equivalent, retrying index update (2nd pass)");
			UpdateIndexCore(indexNode, dataElementNode, checkForCoherency: true, dataElementCurrent.Id, dataElementsContainingExpected, checkOnly, secondPass: true, allowCoherentAgainstNew: false);
			return;
		}
		if (indexNode.IndexNodeId.IndexNodeType == IndexNodeType.CellId)
		{
			CellManifest cellManifestExpected = dataElement as CellManifest;
			if (cellManifestExpected != null)
			{
				Log.WriteTag(35768144u, ComponentId.CellStorage, Log.Level.Verbose, "Current store state is not equivalent, checking extended coherency");
				if (OnGetCoherentRevisions().Any((Tuple<CellId, RevisionId> x) => x.Item1 == indexNode.IndexNodeId.AsCellId() && x.Item2 == cellManifestExpected.CurrentRevisionId))
				{
					Log.WriteTag(35768145u, ComponentId.CellStorage, Log.Level.Verbose, "Extended coherency match, retrying index update (2nd pass)");
					_overwroteExtendedCoherencyChanges = true;
					UpdateIndexCore(indexNode, dataElementNode, checkForCoherency: true, dataElementCurrent.Id, dataElementsContainingExpected, checkOnly, secondPass: true, allowCoherentAgainstNew: false);
					return;
				}
				Log.WriteTag(35768146u, ComponentId.CellStorage, Log.Level.Verbose, "Extended coherency did not match. Coherency failure is correct.");
			}
		}
		if (allowCoherentAgainstNew)
		{
			UpdateIndexCore(indexNode, dataElementNode, checkForCoherency: true, dataElementNode.Id, dataElementsContainingExpected, checkOnly, secondPass: false, allowCoherentAgainstNew: false);
			return;
		}
		Log.WriteTag(35768147u, ComponentId.CoherencyFailure, Log.Level.Verbose, "Current store state is not equivalent. Coherency failure is correct.");
		throw new ErrorExceptionTag(35768148u, ErrorValue.CoherencyFailure);
	}

	private void UpdateIndexCore(IndexNode indexNode, DataElementNode dataElementNode, bool checkForCoherency, DataElementId dataElementIdExpected, DataElementCollection dataElementsContainingExpected, bool checkOnly, bool secondPass, bool allowCoherentAgainstNew)
	{
		if (!checkOnly && indexNode is RevisionIndexNode && dataElementNode == null)
		{
			Log.WriteTag(35768149u, ComponentId.CellStorage, Log.Level.Error, "Invalid RevisionId update. Cannot set RevisionId {0} to Nil data element", ((RevisionIndexNode)indexNode).RevisionId);
			throw new ErrorExceptionTag(35768150u, ErrorValue.InvalidRevisionIdIndexUpdate);
		}
		if (!checkForCoherency || !(indexNode.Child != dataElementIdExpected))
		{
			if (!checkOnly && (dataElementNode == null || indexNode.Child != dataElementNode.Id))
			{
				indexNode.SetChild(dataElementNode);
			}
			return;
		}
		if (!checkForCoherency)
		{
			Log.WriteTag(35768151u, ComponentId.DataElementGraph, Log.Level.Critical, "InternalImplementationFailure UpdateIndexCore encounterd invalid coherency failure");
			throw new ErrorExceptionTag(35768152u, ErrorValue.InternalImplementationFailure25, "InternalImplementationFailure UpdateIndexCore encounterd invalid coherency failure");
		}
		if (secondPass)
		{
			Log.WriteTag(35768153u, ComponentId.CoherencyFailure, Log.Level.Verbose, "IndexUpdate failed again on second pass. Coherency failure is correct.");
			throw new ErrorExceptionTag(35768154u, ErrorValue.CoherencyFailure);
		}
		Log.WriteTag(35768155u, ComponentId.CellStorage, Log.Level.Verbose, "IndexUpdate failed on 1st pass with coherency failure. Checking for equivalence against current store state");
		DataElement dataElementCurrent = null;
		DataElementId asDataElementId = indexNode.IndexEntry.Edge.TargetNodeId.AsDataElementId;
		if (!asDataElementId.IsNil)
		{
			DataElementNode dataElementNode2 = FindDataElementNode(asDataElementId, DeLoadSource.FromDec, nullIfNotFound: true);
			if (dataElementNode2 == null)
			{
				Log.WriteTag(35768156u, ComponentId.CellStorage, Log.Level.Verbose, "Get blob for current store state failed with error");
				throw new ErrorExceptionTag(35768157u, ErrorValue.DataElementGraphCorruptTryingToUpdateIndexToNonExistantDataElement);
			}
			dataElementCurrent = dataElementNode2.TheDataElement;
		}
		UpdateIndexEquivalentCoherencyCheck(indexNode, dataElementsContainingExpected, dataElementNode, dataElementIdExpected, dataElementCurrent, checkOnly, allowCoherentAgainstNew);
	}

	public GraphIterator<Node> GetIterator(Node root = null, bool iterateAllPaths = false, bool invalidTopologyOk = false, bool unresolvedReferencesOk = false, Action<Node> onEnter = null, Action<Node> onExit = null, Func<DataElementId, DataElement> getMissingDataElement = null, int getMissingDataElementMaxCount = 0)
	{
		DataElementGraphIterator dataElementGraphIterator = new DataElementGraphIterator(root ?? RootNode, iterateAllPaths, getMissingDataElement, getMissingDataElementMaxCount);
		if (onEnter != null)
		{
			dataElementGraphIterator.SetOnEnter(onEnter);
		}
		if (onExit != null)
		{
			dataElementGraphIterator.SetOnExit(onExit);
		}
		dataElementGraphIterator.SetIsNonCycleNode((Node node) => node is CellIndexNode);
		dataElementGraphIterator.InvalidTopologyOk = invalidTopologyOk;
		dataElementGraphIterator.UnresolvedReferencesOk = unresolvedReferencesOk;
		return dataElementGraphIterator;
	}

	public DepthFirstTraverser<Node> GetDepthFirstTraverser()
	{
		return new DepthFirstTraverser<Node>(GetIterator());
	}

	public DepthFirstTraverser<Node> GetDepthFirstTraverser(Node startNode, bool iterateAllPaths = false, bool invalidTopologyOk = false, bool unresolvedReferencesOk = false, Action<DepthFirstTraverser<Node>> onEnter = null, Action<DepthFirstTraverser<Node>> onExit = null, Func<DataElementId, DataElement> getMissingDataElement = null, int getMissingDataElementMaxCount = 0)
	{
		GraphIterator<Node> iterator = GetIterator(startNode, iterateAllPaths, invalidTopologyOk, unresolvedReferencesOk, null, null, getMissingDataElement, getMissingDataElementMaxCount);
		DepthFirstTraverser<Node> traverser = new DepthFirstTraverser<Node>(iterator);
		if (onEnter != null)
		{
			iterator.SetOnEnter(delegate
			{
				onEnter(traverser);
			});
			onEnter(traverser);
		}
		if (onExit != null)
		{
			iterator.SetOnExit(delegate
			{
				onExit(traverser);
			});
		}
		return traverser;
	}

	public DepthFirstTraverser<Node> GetDepthFirstTraverser(GraphIterator<Node> iterator, Action<DepthFirstTraverser<Node>> onEnter = null, Action<DepthFirstTraverser<Node>> onExit = null)
	{
		DepthFirstTraverser<Node> traverser = new DepthFirstTraverser<Node>(iterator);
		if (onEnter != null)
		{
			iterator.SetOnEnter(delegate
			{
				onEnter(traverser);
			});
			onEnter(traverser);
		}
		if (onExit != null)
		{
			iterator.SetOnExit(delegate
			{
				onExit(traverser);
			});
		}
		return traverser;
	}

	protected void Reset()
	{
		_dataElementNodes.Clear();
		_indexNodes.Clear();
		_pendingNodes.Clear();
	}

	public void SetMissingDataElementProvider(Func<DataElementId, DataElement> missingDataElementProvider)
	{
		_missingDataElementProvider = missingDataElementProvider;
	}

	protected abstract ArrayGuid OnGetStoredCellStorageSchemaId();

	protected abstract DataElement OnGetCachedDataElement(DataElementId dataElementId);

	protected abstract IEnumerable<DataElement> OnCacheDataElements(ImmutableList<DataElementId> dataElementIds);

	protected abstract DataElementCollection OnGetDataElementFragments(DataElementId dataElementId, SerialNumberKnowledge serialNumberKnowledge, ulong quota);

	protected abstract DataElementInfo OnGetDataElementInfo(DataElementId dataElementId, bool nullIfNotFound);

	protected abstract bool OnGetIndexEntry(IndexNodeId indexNodeId, out IndexEntry indexEntry, out int refCount, out int cellRefCount);

	protected abstract DataElement OnAddDataElement(DataElement dataElement, bool assignStoreSerialNumbers);

	protected abstract SerialNumber OnAllocateIndexSerialNumber();

	protected abstract void OnStartUpdateTransaction(StoreUpdateOptions options = null);

	protected abstract void OnCommitUpdateTransaction(ICollection<KeyValuePair<Node, bool>> pendingNodes, SerialNumberKnowledge.Builder serialNumberKnowledgeBuilder, ulong clientCurrentWaterline, Knowledge clientCurrentKnowledge, out ulong updatedWaterline, TransactionContext transactionContext, IReadOnlyList<ContentProperty> contentPropertyUpdates);

	protected abstract void OnRefresh(bool prefetchTopology);

	protected virtual IEnumerable<IndexNodeId> OnIncrementalRefresh(bool prefetchTopology)
	{
		Refresh(prefetchTopology);
		return null;
	}

	protected virtual IList<Tuple<CellId, RevisionId>> OnGetCoherentRevisions()
	{
		return (IList<Tuple<CellId, RevisionId>>)ImmutableList<Tuple<CellId, RevisionId>>.Empty;
	}

	protected virtual void OnAddToCoherentRevisions(CellId cellId, RevisionId coherentRevisionId)
	{
	}

	public virtual void SetDataElementFetchBatches(List<HashSet<DataElementId>> batches)
	{
		_dataElementFetchBatches = batches;
	}

	public abstract void GetDataElementIds(out IEnumerable<DataElementId> dataElementIds, out IEnumerable<IndexNodeId> keys);

	protected DataElement GetDataElement(DataElementId dataElementId, bool nullIfNotFound, bool excludedDataOk)
	{
		DataElement dataElement = OnGetCachedDataElement(dataElementId);
		if (dataElement != null && (excludedDataOk || !dataElement.IsIncomplete))
		{
			return dataElement;
		}
		HashSet<DataElementId> hashSet = _dataElementFetchBatches.FirstOrDefault((HashSet<DataElementId> set) => set.Contains(dataElementId));
		ImmutableList<DataElementId> dataElementIds = ((hashSet != null) ? ImmutableList.CreateRange<DataElementId>((IEnumerable<DataElementId>)hashSet) : ImmutableList.Create<DataElementId>(dataElementId));
		IEnumerable<DataElement> source = OnCacheDataElements(dataElementIds);
		dataElement = source.FirstOrDefault((DataElement de) => de.Id == dataElementId);
		if (dataElement == null && !nullIfNotFound)
		{
			throw new ErrorExceptionTag(35768200u, ErrorValue.ReferencedDataElementNotFound);
		}
		if (dataElement != null && dataElement.IsIncomplete)
		{
			Log.WriteTag(35768201u, ComponentId.DataElementGraph, Log.Level.Critical, "InternalImplementationFailure GetDataElement encountered non-fragment marked as incomplete");
			throw new ErrorExceptionTag(35768202u, ErrorValue.InternalImplementationFailure26, "InternalImplementationFailure GetDataElement encountered non-fragment marked as incomplete");
		}
		return dataElement;
	}

	protected DataElement GetMissingDataElement(DataElementId dataElementId)
	{
		DataElement dataElement = null;
		if (_missingDataElementProvider != null)
		{
			dataElement = _missingDataElementProvider(dataElementId);
		}
		if (dataElement == null)
		{
			throw new ErrorExceptionTag(35768203u, ErrorValue.ReferencedDataElementNotFound);
		}
		return dataElement;
	}

	protected void LoadInvalidateIndexNode(IndexNode indexNode)
	{
		using (new LogScope(ComponentId.DataElementGraph, Log.Level.Verbose, "StorageIndex lookup for Key={0}", indexNode.IndexNodeId))
		{
			if (OnGetIndexEntry(indexNode.IndexNodeId, out var indexEntry, out var refCount, out var cellRefCount))
			{
				indexNode.Load(this, indexEntry, refCount, cellRefCount, loadingFromStore: true);
			}
			else
			{
				indexNode.Load(this, new IndexEntry(indexNode.NodeId, BinaryId.Nil, DataElementGraphNodeId.Nil, IndexNodeType.Nil, SerialNumber.Nil), 0, 0, loadingFromStore: false);
			}
		}
	}

	protected void LoadInvalidateIndexNode(IndexNodeId indexNodeId)
	{
		IndexNode indexNode = FindIndexNode(indexNodeId, nullIfNotExist: true);
		if (indexNode != null)
		{
			LoadInvalidateIndexNode(indexNode);
		}
	}
}
