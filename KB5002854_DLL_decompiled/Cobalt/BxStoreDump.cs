using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Cobalt.AllMetrics;
using Cobalt.Base;
using Cobalt.Base.Collections;
using Cobalt.Base.IO;
using Cobalt.BlobStorage;
using Cobalt.ProgressReporting;
using Cobalt.ReportMetrics;
using Cobalt.Serialization;
using Cobalt.SerializationElements.BxStore.BlobCollectionIndexValue;
using Cobalt.SerializationElements.BxStoreOnBlobStore.Index;

namespace Cobalt;

public class BxStoreDump : Dump, IDiagnosticDumpable
{
	public class BxStoreDumpBlob : BxStore.Blob, IDiagnosticDumpable
	{
		public object DiagnosticObject
		{
			get
			{
				return AggregatorContainerBlob.DiagnosticObject;
			}
			set
			{
				AggregatorContainerBlob.DiagnosticObject = value;
			}
		}

		public BlobAggregatorDump.DumpAggregatorBlob AggregatorContainerBlob { get; private set; }

		public FormattedString DiagnosticDumpName => "Blob";

		public BxStoreDumpBlob(uint blobId, BlobAggregatorDump.DumpAggregatorBlob aggregatorContainerBlob)
			: base(blobId, aggregatorContainerBlob.Bsn, aggregatorContainerBlob.Data, new BxStore.BlobProperties(aggregatorContainerBlob.Properties))
		{
			AggregatorContainerBlob = aggregatorContainerBlob;
		}

		public object ToDiagnosticDump()
		{
			DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
			diagnosticDumpTable.AddRow("BlobId", base.BlobId);
			diagnosticDumpTable.AddRow("Bsn", base.Bsn);
			diagnosticDumpTable.AddRow("Data", base.Data);
			diagnosticDumpTable.AddRow("Properties", base.Properties);
			diagnosticDumpTable.AddRow("Contents", DiagnosticObject);
			return diagnosticDumpTable;
		}
	}

	public class BlobCollection : IDiagnosticDumpable
	{
		private readonly DictionaryDupeTracking<uint, BxStoreDumpBlob> _blobs;

		public BinaryId BlobCollectionId { get; set; }

		public IList<BxStoreDumpBlob> Blobs => _blobs.ValueList;

		public BlobCollectionInfoEntry BlobCollectionInfo { get; set; }

		public BlobChangeFrequency? ChangeFrequency { get; set; }

		public FormattedString DiagnosticDumpName => "BlobCollection";

		public BlobCollection(BinaryId blobCollectionId)
		{
			BlobCollectionId = blobCollectionId;
			_blobs = new DictionaryDupeTracking<uint, BxStoreDumpBlob>();
		}

		public void AddBlob(BxStoreDumpBlob blob)
		{
			_blobs.Add(blob.BlobId, blob);
		}

		public bool TryGetBlob(uint integer, out BxStoreDumpBlob blob)
		{
			return _blobs.TryGetValue(integer, out blob);
		}

		public BxStore.BlobCollection GetAsBxStoreBlobCollection()
		{
			return new BxStore.BlobCollection(BlobCollectionId, ImmutableList.CreateRange<BxStore.Blob>(Blobs.Cast<BxStore.Blob>()), ChangeFrequency.HasValue ? ChangeFrequency.Value : BlobChangeFrequency.Unknown, isCollectionIncomplete: true);
		}

		public void CheckHealth(DumpReport report)
		{
			if (!ChangeFrequency.HasValue && _blobs.Any())
			{
				report.AddIssue("BlobCollection {0} has no change frequency, but has blobs", BlobCollectionId);
			}
		}

		public void CalculateMetrics(BxStoreReportMetrics metrics)
		{
			metrics.BlobsPerBlobCollections.Add(_blobs.Count);
			metrics.BlobSizes.AddRange(Blobs.Select((BxStoreDumpBlob b) => b.Data.Length));
			if (BlobCollectionInfo != null)
			{
				metrics.BlobCollectionInfoSizes.Add(BlobCollectionInfo.BlobCollectionInfo.Length);
			}
		}

		public object ToDiagnosticDump()
		{
			return _blobs.Values;
		}
	}

	public abstract class Index : IDiagnosticDumpable
	{
		public class BxStoreIndexEntry : BxStore.IndexEntry
		{
			public object KeyDiagnosticObject { get; set; }

			public object ValueDiagnosticObject { get; set; }

			public BxStoreIndexEntry(BinaryId key, BxStore.IndexValue value, ulong bsn)
				: base(key, value, bsn)
			{
			}

			public override object ToDiagnosticDump()
			{
				DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
				diagnosticDumpTable.AddRow("Key", KeyDiagnosticObject ?? ((object)base.Key));
				diagnosticDumpTable.AddRow("Value", ValueDiagnosticObject ?? ((object)base.Value));
				diagnosticDumpTable.AddRow("BSN", base.Bsn);
				return diagnosticDumpTable;
			}
		}

		public BinaryId IndexId { get; private set; }

		public string ReadableIndexId => IndexManager.GetReadableIndexId(IndexId);

		public IndexManager.KnownIndexType KnownIndexType => IndexManager.GetKnownIndexType(IndexId);

		public abstract IEnumerable<BxStoreIndexEntry> Entries { get; }

		public abstract FormattedString DiagnosticDumpName { get; }

		protected Index(BinaryId indexId)
		{
			IndexId = indexId;
		}

		public abstract bool TryGetEntry(BinaryId key, out BxStoreIndexEntry entry);

		public abstract uint GetLeafNodeId(BinaryId key);

		public abstract object ToDiagnosticDump();
	}

	public class BtreeIndex : Index
	{
		public class BtreeAnalysisInput
		{
			private readonly Dictionary<uint, BPlusTreeNodeData> _nodes;

			private readonly Dictionary<uint, ulong> _nodeToStorageToken;

			public IndexRoot IndexRoot { get; private set; }

			public IDictionary<uint, BPlusTreeNodeData> Nodes => _nodes;

			public IDictionary<uint, ulong> StorageTokenMappings => _nodeToStorageToken;

			public BtreeAnalysisInput()
			{
				_nodes = new Dictionary<uint, BPlusTreeNodeData>();
				_nodeToStorageToken = new Dictionary<uint, ulong>();
			}

			public void SetRoot(IndexRoot root)
			{
				IndexRoot = root;
			}

			public void AddNode(uint nodeId, ulong storageToken, BPlusTreeNodeData node)
			{
				_nodes.Add(nodeId, node);
				_nodeToStorageToken.Add(nodeId, storageToken);
			}
		}

		public abstract class DiagnosticNode : IDiagnosticDumpable
		{
			public uint NodeId { get; private set; }

			public List<DiagnosticNode> Children { get; private set; }

			public abstract IEnumerable<uint> ChildIds { get; }

			public abstract FormattedString DiagnosticDumpName { get; }

			public static DiagnosticNode Create(uint nodeId, BPlusTreeNodeData nodeData)
			{
				if (nodeData is BPlusTreeIntermediateNodeData)
				{
					return new DiagnosticIntermediateNode(nodeId, (BPlusTreeIntermediateNodeData)nodeData);
				}
				if (nodeData is BPlusTreeLeafNodeData)
				{
					return new DiagnosticLeafNode(nodeId, (BPlusTreeLeafNodeData)nodeData);
				}
				throw new MissingCodeException();
			}

			protected DiagnosticNode(uint nodeId)
			{
				NodeId = nodeId;
				Children = new List<DiagnosticNode>();
			}

			public abstract void CheckHealth(DumpReport report);

			public abstract object ToDiagnosticDump();
		}

		public class DiagnosticIntermediateNode : DiagnosticNode
		{
			private readonly ImmutableSerializedArray<uint> _children;

			public BPlusTreeIntermediateNodeData NodeData { get; private set; }

			public ImmutableSerializedArray<BinaryId> Keys { get; private set; }

			public SerializedArrayMetrics KeyMetrics => Keys.GetMetrics();

			public SerializedArrayMetrics ChildMetrics => _children.GetMetrics();

			public override IEnumerable<uint> ChildIds => _children;

			public override FormattedString DiagnosticDumpName => "Intermediate Node";

			public DiagnosticIntermediateNode(uint nodeId, BPlusTreeIntermediateNodeData nodeData)
				: base(nodeId)
			{
				NodeData = nodeData;
				Keys = new ImmutableSerializedArray<BinaryId>(NodeData.KeySerialization, BinaryId.ToLegacyByteArrayBinarySerializer);
				_children = new ImmutableSerializedArray<uint>(NodeData.ChildIdSerialization, null);
			}

			public uint FindChildForKey(BinaryId key)
			{
				int num = Keys.BinarySearch(key);
				num = ((num >= 0) ? checked(num + 1) : (~num));
				return _children[num];
			}

			public override void CheckHealth(DumpReport report)
			{
			}

			public override object ToDiagnosticDump()
			{
				DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
				diagnosticDumpTable.AddRow("Key Array Metrics", Keys.GetMetrics());
				diagnosticDumpTable.AddRow("Child Array Metrics", _children.GetMetrics());
				diagnosticDumpTable.AddRow("Children", base.Children);
				return diagnosticDumpTable;
			}
		}

		public class DiagnosticLeafNode : DiagnosticNode
		{
			public IDictionary<BinaryId, BxStore.IndexValueAndBsn> KeyValueDictionary;

			public BPlusTreeLeafNodeData NodeData { get; private set; }

			public IEnumerable<BxStoreIndexEntry> Entries
			{
				get
				{
					IEnumerable<KeyValuePair<BinaryId, BxStore.IndexValueAndBsn>> source = BPlusTree<BinaryId, BxStore.IndexValueAndBsn, uint>.LeafKeyValuePairsFromArrayData(NodeData.KeyValuePairSerialization, BinaryId.ToLegacyByteArrayBinarySerializer, null);
					return source.Select((KeyValuePair<BinaryId, BxStore.IndexValueAndBsn> kv) => new BxStoreIndexEntry(kv.Key, kv.Value.Value, kv.Value.Bsn));
				}
			}

			public SerializedArrayMetrics KeyMetrics { get; private set; }

			public SerializedArrayMetrics ValueMetrics { get; private set; }

			public override IEnumerable<uint> ChildIds => Enumerable.Empty<uint>();

			public override FormattedString DiagnosticDumpName => "Leaf Node";

			public DiagnosticLeafNode(uint nodeId, BPlusTreeLeafNodeData nodeData)
				: base(nodeId)
			{
				NodeData = nodeData;
				KeyValueDictionary = new SerializedSortedArray<BinaryId, BxStore.IndexValueAndBsn>(nodeData.KeyValuePairSerialization, BxStoreBTree.KeyComparer, BinaryId.ToLegacyByteArrayBinarySerializer, null);
				SerializedSortedArray<BinaryId, BxStore.IndexValueAndBsn>.GetMetricsFromSerialization(nodeData.KeyValuePairSerialization, BinaryId.ToLegacyByteArrayBinarySerializer, null, out var keyMetrics, out var valueMetrics);
				KeyMetrics = keyMetrics;
				ValueMetrics = valueMetrics;
			}

			public override void CheckHealth(DumpReport report)
			{
				BinaryId binaryId = default(BinaryId);
				bool flag = true;
				IEnumerable<KeyValuePair<BinaryId, BxStore.IndexValueAndBsn>> enumerable = BPlusTree<BinaryId, BxStore.IndexValueAndBsn, uint>.LeafKeyValuePairsFromArrayData(NodeData.KeyValuePairSerialization, BinaryId.ToLegacyByteArrayBinarySerializer, null);
				foreach (KeyValuePair<BinaryId, BxStore.IndexValueAndBsn> item in enumerable)
				{
					if (!flag && binaryId.CompareTo(item.Key) > 0)
					{
						report.AddIssue("Leaf node {0} contains unordered entries", base.NodeId);
					}
					binaryId = item.Key;
					flag = false;
				}
			}

			public override object ToDiagnosticDump()
			{
				DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
				diagnosticDumpTable.AddRow("Key Array Metrics", KeyMetrics);
				diagnosticDumpTable.AddRow("Value Array Metrics", ValueMetrics);
				diagnosticDumpTable.AddRow("Leaf Entries", Entries);
				return diagnosticDumpTable;
			}
		}

		private readonly BtreeAnalysisInput _input;

		private readonly DiagnosticNode _rootDiagnosticNode;

		private readonly Dictionary<uint, DiagnosticNode> _nodes;

		private readonly DictionaryDupeTracking<BinaryId, BxStoreIndexEntry> _entries;

		private readonly SerializedArrayMetrics _aggregatedIntermediateKeyArrayMetrics;

		private readonly SerializedArrayMetrics _aggregatedIntermediateChildArrayMetrics;

		private readonly SerializedArrayMetrics _aggregatedLeafKeyArrayMetrics;

		private readonly SerializedArrayMetrics _aggregatedLeafValueArrayMetrics;

		public override IEnumerable<BxStoreIndexEntry> Entries => _entries.Values;

		public override FormattedString DiagnosticDumpName => $"B-Tree: {base.ReadableIndexId}";

		public BtreeIndex(BinaryId indexId, BtreeAnalysisInput input, DumpReport report)
			: base(indexId)
		{
			_input = input;
			_nodes = new Dictionary<uint, DiagnosticNode>();
			_entries = new DictionaryDupeTracking<BinaryId, BxStoreIndexEntry>();
			HashSet<uint> rootedNodes = new HashSet<uint>();
			List<DiagnosticNode> list = new List<DiagnosticNode>();
			_aggregatedIntermediateKeyArrayMetrics = new SerializedArrayMetrics();
			_aggregatedIntermediateChildArrayMetrics = new SerializedArrayMetrics();
			_aggregatedLeafKeyArrayMetrics = new SerializedArrayMetrics();
			_aggregatedLeafValueArrayMetrics = new SerializedArrayMetrics();
			Stack<Tuple<uint, DiagnosticNode>> stack = new Stack<Tuple<uint, DiagnosticNode>>();
			if (input.IndexRoot.RootNodeId != 0)
			{
				stack.Push(new Tuple<uint, DiagnosticNode>(input.IndexRoot.RootNodeId, null));
			}
			while (stack.Count > 0)
			{
				Tuple<uint, DiagnosticNode> tuple = stack.Pop();
				uint item = tuple.Item1;
				DiagnosticNode item2 = tuple.Item2;
				rootedNodes.Add(item);
				if (!input.Nodes.TryGetValue(item, out var value))
				{
					report.AddIssue("B-Tree corrupt: NodeId {0} cannot be found", item);
					continue;
				}
				BlobIdAndStorageToken blobIdAndStorageToken = input.IndexRoot.GetBlobIdAndStorageToken(item, nullIfNotFound: true);
				if (blobIdAndStorageToken == null)
				{
					report.AddIssue("B-Tree corrupt: No storage token mapping exists for NodeId {0}", item);
				}
				if (!input.StorageTokenMappings.TryGetValue(item, out var value2))
				{
					report.AddIssue("Internal analysis failure, we should have an actual storage token for this node");
				}
				if (blobIdAndStorageToken != null && blobIdAndStorageToken.StorageToken != value2)
				{
					report.AddIssue("B-Tree corrupt: Storage token mapping is invalid for node {0}. Mapped={0}, Actual={1}", item, blobIdAndStorageToken.StorageToken, value2);
				}
				DiagnosticNode diagnosticNode = DiagnosticNode.Create(item, value);
				list.Add(diagnosticNode);
				if (item2 != null)
				{
					item2.Children.Add(diagnosticNode);
				}
				else
				{
					_rootDiagnosticNode = diagnosticNode;
				}
				_nodes.Add(item, diagnosticNode);
				if (diagnosticNode is DiagnosticIntermediateNode diagnosticIntermediateNode)
				{
					_aggregatedIntermediateKeyArrayMetrics.AddFrom(diagnosticIntermediateNode.KeyMetrics);
					_aggregatedIntermediateChildArrayMetrics.AddFrom(diagnosticIntermediateNode.ChildMetrics);
				}
				else
				{
					DiagnosticLeafNode diagnosticLeafNode = (DiagnosticLeafNode)diagnosticNode;
					_aggregatedLeafKeyArrayMetrics.AddFrom(diagnosticLeafNode.KeyMetrics);
					_aggregatedLeafValueArrayMetrics.AddFrom(diagnosticLeafNode.ValueMetrics);
				}
				foreach (uint childId in diagnosticNode.ChildIds)
				{
					stack.Push(new Tuple<uint, DiagnosticNode>(childId, diagnosticNode));
				}
			}
			foreach (DiagnosticNode item3 in list)
			{
				item3.CheckHealth(report);
			}
			foreach (BxStoreIndexEntry item4 in list.OfType<DiagnosticLeafNode>().SelectMany((DiagnosticLeafNode x) => x.Entries))
			{
				_entries.Add(item4.Key, item4);
			}
			uint[] array = input.Nodes.Keys.Where((uint id) => !rootedNodes.Contains(id)).ToArray();
			if (array.Length > 0)
			{
				report.AddIssue("B-Tree contains {0} unrooted nodes", array.Length);
			}
			report.GetObject<BxStoreReportMetrics>().IndexEntriesPerIndex.Add(_entries.Count);
			report.GetObject<BxStoreReportMetrics>().IndexEntrySizes.AddRange(from v in _entries.Values
				where v.Value.ValueData != null
				select v.Value.ValueData.Length);
		}

		public DiagnosticLeafNode FindLeaf(BinaryId key)
		{
			DiagnosticNode value = _rootDiagnosticNode;
			for (DiagnosticIntermediateNode diagnosticIntermediateNode = value as DiagnosticIntermediateNode; diagnosticIntermediateNode != null; diagnosticIntermediateNode = value as DiagnosticIntermediateNode)
			{
				uint key2 = diagnosticIntermediateNode.FindChildForKey(key);
				if (!_nodes.TryGetValue(key2, out value))
				{
					throw new ShipAssertFailedException();
				}
			}
			return (DiagnosticLeafNode)value;
		}

		public void WalkToLeaf(BinaryId key, IList<DiagnosticNode> nodes)
		{
			DiagnosticNode value = _rootDiagnosticNode;
			nodes.Add(value);
			DiagnosticIntermediateNode diagnosticIntermediateNode = value as DiagnosticIntermediateNode;
			while (diagnosticIntermediateNode != null)
			{
				uint key2 = diagnosticIntermediateNode.FindChildForKey(key);
				if (!_nodes.TryGetValue(key2, out value))
				{
					throw new ShipAssertFailedException();
				}
				diagnosticIntermediateNode = value as DiagnosticIntermediateNode;
				nodes.Add(value);
			}
		}

		public override bool TryGetEntry(BinaryId key, out BxStoreIndexEntry entry)
		{
			return _entries.TryGetValue(key, out entry);
		}

		public override uint GetLeafNodeId(BinaryId key)
		{
			List<DiagnosticNode> list = new List<DiagnosticNode>();
			WalkToLeaf(key, list);
			return list.OfType<DiagnosticLeafNode>().Single().NodeId;
		}

		public override object ToDiagnosticDump()
		{
			DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
			diagnosticDumpTable.AddRow("Entries", Entries);
			DiagnosticDumpTable diagnosticDumpTable2 = new DiagnosticDumpTable();
			diagnosticDumpTable2.AddRow("B-tree Root", _rootDiagnosticNode);
			diagnosticDumpTable2.AddRow("Index Root", _input.IndexRoot);
			diagnosticDumpTable2.AddRow("Intermediate Key Metrics", _aggregatedIntermediateKeyArrayMetrics);
			diagnosticDumpTable2.AddRow("Intermediate ChildId Metrics", _aggregatedIntermediateChildArrayMetrics);
			diagnosticDumpTable2.AddRow("Leaf Key Metrics", _aggregatedLeafKeyArrayMetrics);
			diagnosticDumpTable2.AddRow("Leaf Value Metrics", _aggregatedLeafValueArrayMetrics);
			diagnosticDumpTable2.AddRow("Node count", _input.Nodes.Count);
			diagnosticDumpTable2.AddRow("Node sizes", Values<long, ValuesUnits.Bytes>.Create(_input.Nodes.Values, (BPlusTreeNodeData x) => x.Size));
			diagnosticDumpTable.AddRow("B-tree Structure", diagnosticDumpTable2);
			return diagnosticDumpTable;
		}

		public static object NodeDataToDiagnosticDumpObject(BPlusTreeNodeData nodeData, IndexManager.KnownIndexType knownIndexType, bool limitDump = true)
		{
			BPlusTreeIntermediateNodeData bPlusTreeIntermediateNodeData = nodeData as BPlusTreeIntermediateNodeData;
			BPlusTreeLeafNodeData bPlusTreeLeafNodeData = nodeData as BPlusTreeLeafNodeData;
			if (bPlusTreeIntermediateNodeData != null)
			{
				DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
				SerializedArray<BinaryId> serializedArray = new SerializedArray<BinaryId>(64, bPlusTreeIntermediateNodeData.KeySerialization, BinaryId.ToLegacyByteArrayBinarySerializer);
				SerializedArray<uint> serializedArray2 = new SerializedArray<uint>(64, bPlusTreeIntermediateNodeData.ChildIdSerialization, null);
				diagnosticDumpTable.AddRow("Keys", serializedArray);
				diagnosticDumpTable.AddRow("Children", serializedArray2);
				return diagnosticDumpTable;
			}
			if (bPlusTreeLeafNodeData != null)
			{
				IEnumerable<KeyValuePair<BinaryId, BxStore.IndexValueAndBsn>> enumerable = BPlusTree<BinaryId, BxStore.IndexValueAndBsn, uint>.LeafKeyValuePairsFromArrayData(bPlusTreeLeafNodeData.KeyValuePairSerialization, BinaryId.ToLegacyByteArrayBinarySerializer, null);
				DiagnosticDumpTable diagnosticDumpTable2 = new DiagnosticDumpTable();
				int num = 0;
				foreach (KeyValuePair<BinaryId, BxStore.IndexValueAndBsn> item in enumerable)
				{
					if (num > 100 && limitDump)
					{
						diagnosticDumpTable2.AddRow("Truncated", "...");
						break;
					}
					diagnosticDumpTable2.AddRow("Key", item.Key);
					diagnosticDumpTable2.AddRow("BSN", item.Value.Bsn);
					switch (knownIndexType)
					{
					case IndexManager.KnownIndexType.BlobCollectionIndex:
						diagnosticDumpTable2.AddRow("Value", new BlobCollectionInfoEntry(item.Value.Value.ValueData));
						break;
					case IndexManager.KnownIndexType.StorageIndex:
					{
						DataElementGraphOnStore.IndexSerialization.DeserializeValue(new BxStore.IndexEntry(item.Key, item.Value.Value, item.Value.Bsn), new ArrayGuid("{11111111-1111-1111-1111-111111111111}"), out var indexEntry, out var _, out var _);
						diagnosticDumpTable2.AddRow("Value", indexEntry);
						break;
					}
					default:
						diagnosticDumpTable2.AddRow("Value", item.Value.Value.ValueData);
						break;
					}
				}
				return diagnosticDumpTable2;
			}
			return "Unknown node type";
		}
	}

	public class FlatIndex : Index
	{
		private readonly Dictionary<BinaryId, BxStoreIndexEntry> _primaryEntries;

		private readonly Dictionary<BinaryId, BxStoreIndexEntry> _secondaryPreviousCommitted;

		public override IEnumerable<BxStoreIndexEntry> Entries => _primaryEntries.Values;

		public override FormattedString DiagnosticDumpName => $"Flat Index: {base.ReadableIndexId}";

		public bool IsMultiSession { get; private set; }

		public bool EntriesCollectionExists { get; private set; }

		public bool PreviousCommittedCollectionExists { get; private set; }

		public FlatIndex(BinaryId indexId, Atom flatIndexBlob, DumpReport report)
			: base(indexId)
		{
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			IndexLeafElement indexLeafElement = IndexLeafElement.Read(flatIndexBlob, 0uL);
			IsMultiSession = indexLeafElement.IsMultiSession;
			_primaryEntries = new Dictionary<BinaryId, BxStoreIndexEntry>();
			_secondaryPreviousCommitted = new Dictionary<BinaryId, BxStoreIndexEntry>();
			foreach (SerializationElement child in indexLeafElement.Children)
			{
				using (new PushIdNamespace(BxStoreOnBlobStore.Index.IdNamespace))
				{
					if (child is IndexLeafEntriesElement entriesElement)
					{
						if (EntriesCollectionExists)
						{
							report.AddIssue("Index blob {0} contains multiple entry collection elements. Ignoring all but the first.", base.IndexId);
						}
						else
						{
							Builder<BinaryId, BxStore.IndexEntry> val = ImmutableDictionary.CreateBuilder<BinaryId, BxStore.IndexEntry>();
							BxStoreOnBlobStore.Index.ReadEntries(entriesElement, val);
							Enumerator<BinaryId, BxStore.IndexEntry> enumerator2 = val.ToImmutable().GetEnumerator();
							try
							{
								while (enumerator2.MoveNext())
								{
									KeyValuePair<BinaryId, BxStore.IndexEntry> current2 = enumerator2.Current;
									_primaryEntries.Add(current2.Key, new BxStoreIndexEntry(current2.Key, current2.Value.Value, current2.Value.Bsn));
								}
							}
							finally
							{
								((IDisposable)enumerator2/*cast due to .constrained prefix*/).Dispose();
							}
							EntriesCollectionExists = true;
						}
					}
					if (!(child is PreviousCommittedIndexLeafElement entriesElement2))
					{
						continue;
					}
					if (PreviousCommittedCollectionExists)
					{
						report.AddIssue("Index blob {0} contains multiple previous committed entry collection elements. Ignoring all but the first.", base.IndexId);
						continue;
					}
					Builder<BinaryId, BxStore.IndexEntry> val2 = ImmutableDictionary.CreateBuilder<BinaryId, BxStore.IndexEntry>();
					BxStoreOnBlobStore.Index.ReadEntries(entriesElement2, val2);
					_secondaryPreviousCommitted = ((IEnumerable<KeyValuePair<BinaryId, BxStore.IndexEntry>>)val2).ToDictionary((KeyValuePair<BinaryId, BxStore.IndexEntry> kv) => kv.Key, (KeyValuePair<BinaryId, BxStore.IndexEntry> kv) => new BxStoreIndexEntry(kv.Key, kv.Value.Value, kv.Value.Bsn));
					PreviousCommittedCollectionExists = true;
				}
			}
			if (!EntriesCollectionExists)
			{
				report.AddIssue("Index {0} does not contain a primary entry collection. There effectively is no index", base.IndexId);
			}
			if (!IsMultiSession && PreviousCommittedCollectionExists)
			{
				report.AddIssue("Non-multi-session index {0} contains a previous committed collection.", base.IndexId);
			}
		}

		public override bool TryGetEntry(BinaryId key, out BxStoreIndexEntry entry)
		{
			if (!_primaryEntries.TryGetValue(key, out entry))
			{
				return false;
			}
			return !entry.Value.IsNil;
		}

		public override uint GetLeafNodeId(BinaryId key)
		{
			return 1u;
		}

		public override object ToDiagnosticDump()
		{
			DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable("Key", "BSN", "Value");
			foreach (BxStoreIndexEntry entry in Entries)
			{
				diagnosticDumpTable.AddRow(entry.KeyDiagnosticObject ?? ((object)entry.Key), entry.Bsn, entry.ValueDiagnosticObject ?? entry.Value.ValueData);
			}
			return diagnosticDumpTable;
		}
	}

	public class BlobCollectionInfoEntry : IDiagnosticDumpable
	{
		public IList<ulong> StorageTokens { get; private set; }

		public ulong BsnBlobsStart { get; private set; }

		public Atom BlobCollectionInfo { get; private set; }

		public object DiagnosticObject { get; set; }

		public FormattedString DiagnosticDumpName => "BlobCollectionInfo";

		public BlobCollectionInfoEntry(Atom data, DumpReport report = null)
		{
			EntryElement entryElement = EntryElement.Read(data, 0uL);
			StorageTokens = ((entryElement.FirstStorageToken == 0) ? new ulong[0] : ((entryElement.AdditionalStorageTokens == null) ? new ulong[1] { entryElement.FirstStorageToken } : new ulong[1] { entryElement.FirstStorageToken }.Concat(entryElement.AdditionalStorageTokens))).ToList();
			BsnBlobsStart = entryElement.BsnBlobsStart;
			BlobCollectionInfo = entryElement.BlobCollectionInfo;
		}

		public BlobCollectionInfoEntry()
		{
			StorageTokens = new ulong[0];
			BlobCollectionInfo = Atom.Empty;
		}

		public object ToDiagnosticDump()
		{
			DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
			diagnosticDumpTable.AddRow("Storage Tokens", StorageTokens);
			diagnosticDumpTable.AddRow("BSN Blobs Start", BsnBlobsStart);
			diagnosticDumpTable.AddRow("Blob Collection Info", DiagnosticObject ?? new BytesDump(BlobCollectionInfo, readAll: true));
			return diagnosticDumpTable;
		}
	}

	public class BxStoreImpl : BxStore
	{
		private class ReaderImpl : BxStoreReader
		{
			private readonly BxStoreImpl _bxStoreImpl;

			public ReaderImpl(BxStoreImpl bxStoreImpl)
			{
				_bxStoreImpl = bxStoreImpl;
			}

			public override void ExecuteQuery(IEnumerable<StoreQuery> queries, TransactionContext transactionContext = TransactionContext.Normal)
			{
				BxStoreDump bxStoreDump = _bxStoreImpl._bxStoreDump;
				if (transactionContext != TransactionContext.Normal)
				{
					throw new NotSupportedException();
				}
				checked
				{
					foreach (StoreQuery item in queries.Where((StoreQuery x) => x != null))
					{
						IdCompressionInfoQuery idCompressionInfoQuery = item as IdCompressionInfoQuery;
						ChangesQuery changesQuery = item as ChangesQuery;
						IndexQuery indexQuery = item as IndexQuery;
						BlobCollectionInfoQuery blobCollectionInfoQuery = item as BlobCollectionInfoQuery;
						BlobCollectionQuery blobCollectionQuery = item as BlobCollectionQuery;
						MultiSessionModificationsQuery multiSessionModificationsQuery = item as MultiSessionModificationsQuery;
						SupplementalStorageObjectQuery supplementalStorageObjectQuery = item as SupplementalStorageObjectQuery;
						if (idCompressionInfoQuery != null)
						{
							idCompressionInfoQuery.IdCompressionInfo = bxStoreDump.IdCompressionInfo;
							continue;
						}
						if (changesQuery != null)
						{
							throw new NotSupportedException();
						}
						if (indexQuery != null)
						{
							if (bxStoreDump.TryGetIndex(indexQuery.IndexId, out var index) && index.TryGetEntry(indexQuery.Key, out var entry))
							{
								indexQuery.Entry = entry;
							}
						}
						else if (blobCollectionInfoQuery != null)
						{
							if (bxStoreDump.TryGetBlobCollection(blobCollectionInfoQuery.BlobCollectionId, out var blobCollection) && blobCollection.BlobCollectionInfo != null)
							{
								blobCollectionInfoQuery.BlobCollectionInfo = blobCollection.BlobCollectionInfo.BlobCollectionInfo;
							}
						}
						else if (blobCollectionQuery != null)
						{
							if (!bxStoreDump.TryGetBlobCollection(blobCollectionQuery.BlobCollectionId, out var blobCollection2))
							{
								continue;
							}
							Builder<Blob> val = ImmutableList.CreateBuilder<Blob>();
							bool isCollectionIncomplete = false;
							long num = (long)((blobCollectionQuery.BlobQuota != 0) ? blobCollectionQuery.BlobQuota : 9223372036854775807uL);
							foreach (BxStoreDumpBlob blob in blobCollection2.Blobs)
							{
								if (blob.Bsn > blobCollectionQuery.OnlyWithBsnAbove && (!(blobCollectionQuery.BsnsOfBlobsToExclude != null) || !blobCollectionQuery.BsnsOfBlobsToExclude.Contains(blob.Bsn)))
								{
									num -= blob.Data.Length;
									if (num <= 0 && (!blobCollectionQuery.AlwaysReturnAtLeastOneBlob || val.Count > 0))
									{
										isCollectionIncomplete = true;
										break;
									}
									val.Add((Blob)blob);
								}
							}
							blobCollectionQuery.QueriedBlobCollection = new BlobCollection(blobCollection2.BlobCollectionId, val.ToImmutable(), blobCollection2.ChangeFrequency.HasValue ? blobCollection2.ChangeFrequency.Value : BlobChangeFrequency.Unknown, isCollectionIncomplete);
						}
						else
						{
							if (multiSessionModificationsQuery != null)
							{
								throw new NotSupportedException();
							}
							if (supplementalStorageObjectQuery == null)
							{
								throw new NotSupportedException();
							}
							supplementalStorageObjectQuery.Object = ((IEnumerable<SupplementalStoreObject>)bxStoreDump.SupplementalStoreObjects).FirstOrDefault((SupplementalStoreObject x) => x.GetType() == supplementalStorageObjectQuery.ObjectType);
						}
					}
				}
			}

			public override ulong GetCurrentStoreBsn(TransactionContext transactionContext)
			{
				if (transactionContext != TransactionContext.Normal)
				{
					throw new NotSupportedException();
				}
				return _bxStoreImpl._bxStoreDump.StoreBsn;
			}

			public override IReadOnlyBxIndex GetIndex(BinaryId indexId)
			{
				throw new NotImplementedException();
			}
		}

		private readonly BxStoreDump _bxStoreDump;

		private readonly ArrayGuid _uniqueId;

		private readonly ReaderImpl _reader;

		public override ArrayGuid UniqueId => _uniqueId;

		public override BxStoreReader Reader => _reader;

		public override BxStoreMetrics Metrics => new BxStoreMetrics();

		public override BlobStore UnderlyingBlobStoreForTestsOnly
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		public override BxStoreVersionInfo? StoreVersionInfo => null;

		public BxStoreImpl(BxStoreDump bxStoreDump)
		{
			_bxStoreDump = bxStoreDump;
			_uniqueId = ArrayGuid.NewGuid();
			_reader = new ReaderImpl(this);
		}

		public override BxStoreReader GetSnapshot()
		{
			return _reader;
		}

		public override void RefreshCoherentView()
		{
		}

		public override Update CreateUpdate(StoreUpdateOptions options = null)
		{
			throw new NotSupportedException();
		}
	}

	private readonly DictionaryDupeTracking<BinaryId, BlobCollection> _blobCollections = new DictionaryDupeTracking<BinaryId, BlobCollection>();

	private readonly DictionaryDupeTracking<BinaryId, Index> _indexes;

	private readonly DumpReport _report;

	public FormattedString DiagnosticDumpName => "BxStoreDump";

	public IList<BlobCollection> BlobCollections => _blobCollections.ValueList;

	public bool IsEmpty
	{
		get
		{
			if (_blobCollections.Count == 0)
			{
				return _indexes.Count == 0;
			}
			return false;
		}
	}

	public BxStoreVersion Version { get; private set; }

	public GuidTable GlobalGuidTable { get; private set; }

	public IdCompressionInfo IdCompressionInfo { get; private set; }

	public ImmutableList<SupplementalStoreObject> SupplementalStoreObjects { get; private set; }

	public ulong StoreBsn { get; private set; }

	public BxStore AsBxStore { get; private set; }

	public BxStoreDump(BlobAggregatorDump blobAggregatorDump, TransactionContext transactionContext)
	{
		try
		{
			AsBxStore = new BxStoreImpl(this);
			GlobalGuidTable = blobAggregatorDump.GetGlobalGuidTable(transactionContext);
			IdCompressionInfo = blobAggregatorDump.GetIdCompressionInfo(transactionContext);
			SupplementalStoreObjects = blobAggregatorDump.GetSupplementalStoreObjects(transactionContext);
			Version = BxStoreVersion.BTree;
			_report = new DumpReport("BxStore");
			_report.AddDiagnosticObject("Metrics", new BxStoreReportMetrics());
			_report.MarkChecked();
			using (new PushGlobalGuidTable(GlobalGuidTable))
			{
				Dictionary<BinaryId, BlobAggregatorDump.DumpAggregatorBlob> dictionary = new Dictionary<BinaryId, BlobAggregatorDump.DumpAggregatorBlob>();
				Dictionary<BinaryId, BtreeIndex.BtreeAnalysisInput> btreeInputs = new Dictionary<BinaryId, BtreeIndex.BtreeAnalysisInput>();
				foreach (BlobAggregatorDump.DumpAggregatorBlob containedBlob in blobAggregatorDump.GetBlobs(transactionContext))
				{
					if (containedBlob.Properties.Type == 1)
					{
						BinaryId binaryId = containedBlob.BlobId.BinaryId;
						if (containedBlob.BlobId.Integer != 0)
						{
							_report.AddIssue(DumpReport.IssueSeverity.Unhealthy, "Flat index blob {0} has an invalid integer component of {1}", containedBlob.BlobId.Integer);
						}
						dictionary.Add(binaryId, containedBlob);
						Version = BxStoreVersion.FlatIndex;
					}
					else if (containedBlob.Properties.Type == 2)
					{
						BinaryId indexId = containedBlob.BlobId.BinaryId;
						if (containedBlob.BlobId.Integer != 0)
						{
							_report.AddIssue(DumpReport.IssueSeverity.Unhealthy, "B-tree index root {0} has an invalid integer component of {1}", containedBlob.BlobId.Integer);
						}
						_report.AddIssueOnException(delegate
						{
							BlobAggregatorDump.DumpAggregatorBlob dumpAggregatorBlob = containedBlob;
							IndexRoot root = (IndexRoot)(dumpAggregatorBlob.DiagnosticObject = new IndexRoot(indexId, dumpAggregatorBlob));
							btreeInputs.GetAddIfNot(indexId).SetRoot(root);
						}, "Exception deserializing b-tree root for index {0}", indexId);
					}
					else if (containedBlob.Properties.Type == 3 || containedBlob.Properties.Type == 4)
					{
						BinaryId indexId2 = containedBlob.BlobId.BinaryId;
						uint nodeId = containedBlob.BlobId.Integer;
						if (nodeId == 0)
						{
							_report.AddIssue(DumpReport.IssueSeverity.Unhealthy, "B-tree node type occupying index root id");
						}
						_report.AddIssueOnException(delegate
						{
							BPlusTreeNodeData bPlusTreeNodeData = CobaltSerializable.Deserialize<BPlusTreeNodeData>(containedBlob.Data);
							containedBlob.DiagnosticObject = BtreeIndex.NodeDataToDiagnosticDumpObject(bPlusTreeNodeData, IndexManager.GetKnownIndexType(indexId2));
							btreeInputs.GetAddIfNot(indexId2).AddNode(nodeId, containedBlob.StorageToken, bPlusTreeNodeData);
						}, "Exception deserializing b-tree node for index {0}", indexId2);
					}
					else if (containedBlob.Properties.Type == 0)
					{
						BlobStore.BlobId blobId = new BlobStore.BlobId(containedBlob.BlobId.BinaryId, containedBlob.BlobId.Integer);
						BlobCollection addIfNot = ((IDictionary<BinaryId, BlobCollection>)_blobCollections).GetAddIfNot(containedBlob.BlobId.BinaryId, (Func<BlobCollection>)(() => new BlobCollection(containedBlob.BlobId.BinaryId)));
						if (addIfNot.ChangeFrequency.HasValue && addIfNot.ChangeFrequency != containedBlob.Properties.ChangeFrequency)
						{
							_report.AddIssue("BxStore.Blob {0} has a change frequency that differs from its containing collection", blobId);
						}
						else
						{
							addIfNot.ChangeFrequency = containedBlob.Properties.ChangeFrequency;
						}
						addIfNot.AddBlob(new BxStoreDumpBlob(blobId.Integer, containedBlob));
					}
					else
					{
						_report.AddIssue("Unrecognized contained blob type {0} (not a BxStore based blob). BlobId {1}", containedBlob.Properties.Type, containedBlob.BlobId);
					}
				}
				_indexes = new DictionaryDupeTracking<BinaryId, Index>();
				foreach (KeyValuePair<BinaryId, BtreeIndex.BtreeAnalysisInput> item in btreeInputs)
				{
					_indexes.Add(item.Key, new BtreeIndex(item.Key, item.Value, _report));
				}
				foreach (KeyValuePair<BinaryId, BlobAggregatorDump.DumpAggregatorBlob> item2 in dictionary)
				{
					FlatIndex flatIndex = new FlatIndex(item2.Key, item2.Value.Data, _report);
					item2.Value.DiagnosticObject = flatIndex;
					_indexes.Add(item2.Key, flatIndex);
				}
				DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
				foreach (Index value3 in _indexes.Values)
				{
					diagnosticDumpTable.AddRow(value3.ReadableIndexId, value3);
				}
				_report.AddDiagnosticObject("Indexes", diagnosticDumpTable);
				_indexes.TryGetValue(BxStoreOnBlobStoreNew.BlobCollectionIndexId, out var value);
				if (value != null)
				{
					foreach (Index.BxStoreIndexEntry entry in value.Entries)
					{
						BinaryId key = entry.Key;
						if (entry.Value.ValueData == null)
						{
							_report.AddIssue("Blob collection {0}, null data found for entry", key);
							continue;
						}
						BlobCollectionInfoEntry blobCollectionInfo = (BlobCollectionInfoEntry)(entry.ValueDiagnosticObject = new BlobCollectionInfoEntry(entry.Value.ValueData, _report));
						if (!_blobCollections.TryGetValue(key, out var value2))
						{
							value2 = new BlobCollection(key);
							_blobCollections.Add(key, value2);
						}
						if (value2.BlobCollectionInfo == null)
						{
							value2.BlobCollectionInfo = blobCollectionInfo;
							continue;
						}
						_report.AddIssue("Duplicate blob collection info for blob collection {0}. Ignoring this blob collection info.", key);
					}
					BinaryId[] array = (from x in _blobCollections
						where x.Value.BlobCollectionInfo == null
						select x.Key).ToArray();
					if (array.Length > 0)
					{
						BinaryId[] array2 = array;
						foreach (BinaryId binaryId2 in array2)
						{
							_report.AddIssue(new DumpReport.Issue(DumpReport.IssueSeverity.Unhealthy, $"Blob collection {binaryId2} has no BlobCollectionInfo."));
						}
					}
				}
				else if (_blobCollections.Count > 0)
				{
					_report.AddIssue("No blob collection index found, expected since blobs exist");
				}
				foreach (BlobCollection value4 in _blobCollections.Values)
				{
					if (value4.BlobCollectionInfo == null)
					{
						_report.AddIssue("Blob collection found without blob collection index entry: Id={0}", value4.BlobCollectionId);
					}
				}
				foreach (Index duplicateValue in _indexes.DuplicateValues)
				{
					_report.AddIssue("IndexId {0} is duplicated.", duplicateValue.IndexId);
				}
				foreach (BlobCollection value5 in _blobCollections.Values)
				{
					value5.CheckHealth(_report);
					value5.CalculateMetrics(_report.GetObject<BxStoreReportMetrics>());
				}
				StoreBsn = blobAggregatorDump.GetStoreBsn(transactionContext);
				_report.GetObject<BxStoreReportMetrics>().IndexCount = _indexes.Count;
				_report.GetObject<BxStoreReportMetrics>().BlobCollectionCount = _blobCollections.Count;
			}
		}
		catch (Exception exception)
		{
			_report.AddIssue("Creating a BxStoreAnalysis failed.", exception);
		}
	}

	public override DumpReport GetReport(Progress progress)
	{
		return _report;
	}

	public object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
		diagnosticDumpTable.AddRow("Indexes", _indexes.Values);
		diagnosticDumpTable.AddRow("Blob Collections", BlobCollections);
		return diagnosticDumpTable;
	}

	public bool TryGetBlobCollection(BinaryId blobCollectionId, out BlobCollection blobCollection)
	{
		return _blobCollections.TryGetValue(blobCollectionId, out blobCollection);
	}

	public bool TryGetIndex(BinaryId indexId, out Index index)
	{
		return _indexes.TryGetValue(indexId, out index);
	}
}
