using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Cobalt.AllMetrics;
using Cobalt.Base;
using Cobalt.Base.Collections;
using Cobalt.Base.Graphing;
using Cobalt.Base.IO;
using Cobalt.CellStorage;
using Cobalt.PerformanceTracing;
using Cobalt.Serialization;
using Cobalt.SerializationElements;
using Cobalt.StreamObjects;
using Cobalt.StreamObjects.GenericFdaGraph.IntermediateNode;

namespace Cobalt;

public class GenericFdaGraphNew : CellGraphNew
{
	public new class Config : CellGraphNew.Config
	{
		public ulong ObjectBatchSize { get; set; }

		public bool ComputeDataHashes { get; set; }

		public Config()
		{
			ObjectBatchSize = 1048576uL;
			ComputeDataHashes = false;
		}
	}

	public class GenericFdaCell : CellGraphCellNode
	{
		public class IntermediateNodeTraverser
		{
			private readonly Stack<IntermediateNode> _stack = new Stack<IntermediateNode>();

			public IntermediateNodeTraverser(GenericFdaCell root)
			{
				foreach (CellGraphNodeNew child in root.Children)
				{
					_stack.Push((IntermediateNode)child);
				}
			}

			public IntermediateNode Next()
			{
				if (_stack.Count == 0)
				{
					return null;
				}
				IntermediateNode intermediateNode = _stack.Pop();
				if (!intermediateNode.IsFinalIntermediate)
				{
					foreach (CellGraphNodeNew child in intermediateNode.Children)
					{
						if (child is IntermediateNode)
						{
							_stack.Push((IntermediateNode)child);
						}
					}
				}
				return intermediateNode;
			}
		}

		private readonly ulong _objectBatchSize;

		public GenericFdaCell(CellId cellId, bool isLoading, ulong objectBatchSize)
			: base(cellId, isLoading)
		{
			_objectBatchSize = objectBatchSize;
		}

		public IntermediateNode GetRoot(RootId rootId)
		{
			return GetRootObject<IntermediateNode>(rootId);
		}

		public IntermediateNode GetRootCreateIfNotFound(RootId rootId)
		{
			return GetRootObjectCreateIfNotFound<IntermediateNode>(rootId, expectSingleRoot: false);
		}

		public void EnsureRootIsIntermediate(RootId rootId)
		{
			IntermediateNode rootObjectCreateIfNotFound = GetRootObjectCreateIfNotFound<IntermediateNode>(rootId, expectSingleRoot: false);
			if (rootObjectCreateIfNotFound != null && rootObjectCreateIfNotFound.IsFinalIntermediate)
			{
				IntermediateNode intermediateNode = new IntermediateNode();
				intermediateNode.ChangeFrequency = ObjectChangeFrequency.Frequent;
				WithRootObject(rootId, intermediateNode);
				intermediateNode.AddSingleChild(rootObjectCreateIfNotFound);
			}
		}

		public override CellGraphObjectNode LoadObject(CellId cellId, CellObject cellObject)
		{
			ObjectPartition objectPartition = cellObject.GetObjectPartition(PartitionId.Default);
			if (objectPartition.CellReferences.Count != 0)
			{
				throw new ErrorExceptionTag(34939787u, ErrorValue.FdaSchemaInvalid);
			}
			if (GenericFdaObjectId.IsNoneLeafOrIntermediateObjectId(cellObject.ObjectId))
			{
				if (!(objectPartition.TheData is ObjectPartition.InlineData inlineData))
				{
					throw new ErrorExceptionTag(34939788u, ErrorValue.FdaSchemaInvalid, "All data must be inlined");
				}
				if (inlineData.Data.Length >= 16 && new ArrayGuid(new CobaltRandomAccessBinaryReader(inlineData.Data, 0L).ReadBytes(16)) == StaticGuids.MultiSessionUpdateNodeSignature)
				{
					return new MultiSessionUpdateNode(cellId, cellObject);
				}
			}
			if (objectPartition.ObjectReferences.Count == 0)
			{
				return new LeafDataNode(cellId, cellObject);
			}
			return new IntermediateNode(cellId, cellObject);
		}

		protected override void OnBeforeChildConnect(CellGraphNodeNew child)
		{
			base.OnBeforeChildConnect(child);
			if (!(child is IntermediateNode))
			{
				throw new ErrorExceptionTag(34939789u, base.TheGraph.SchemaError);
			}
		}

		public void CalculateFetchObjectBatches()
		{
			List<List<CellGraphObjectNode>> list = new List<List<CellGraphObjectNode>>();
			List<CellGraphObjectNode> list2 = new List<CellGraphObjectNode>();
			ulong num = 0uL;
			IntermediateNodeTraverser intermediateNodeTraverser = new IntermediateNodeTraverser(this);
			IntermediateNode intermediateNode;
			do
			{
				intermediateNode = intermediateNodeTraverser.Next();
				if (intermediateNode != null && intermediateNode.IsFinalIntermediate)
				{
					num = checked(num + intermediateNode.Size);
					list2.Add(intermediateNode.SingleChild<LeafDataNode>());
				}
				if (intermediateNode == null || num > _objectBatchSize)
				{
					list.Add(list2);
					list2 = new List<CellGraphObjectNode>();
					num = 0uL;
				}
			}
			while (intermediateNode != null);
			SetObjectFetchBatches(list);
		}
	}

	public class MultiSessionUpdateNode : CellGraphObjectNodeWithEnsureLoaded
	{
		private static readonly TimeSpan Timeout = TimeSpan.FromMinutes(15.0);

		private UnitOfChangeAnalyzer _analyzer;

		private Atom _pendingData;

		private ulong _pendingDataStreamPostitionStart;

		private ulong _analysisInPendingDataStreamPostitionStart;

		private Range _currentChunkLocation;

		public GenericFdaIncrementalShreddingMetrics MetricsForIncremental;

		public bool IsFinished
		{
			get
			{
				if (GetPendingChild() == null)
				{
					return PendingDataRange.IsNil;
				}
				return false;
			}
		}

		public bool IsPendingDataComplete { get; private set; }

		public Range PendingDataRange
		{
			get
			{
				if (_pendingData == null)
				{
					return Range.Nil;
				}
				return Range.CreateFromFirstAndSize(_pendingDataStreamPostitionStart, checked((ulong)_pendingData.Length));
			}
		}

		public ArrayGuid SessionId { get; private set; }

		public ulong? ExpectedFinalLength { get; set; }

		public long SessionExpirationTicks { get; set; }

		public DateTime SessionExpirationDateTime => new DateTime(SessionExpirationTicks, DateTimeKind.Utc);

		public bool HasSessionExpired
		{
			get
			{
				if (SessionExpirationTicks == 0)
				{
					return true;
				}
				DateTime sessionExpirationDateTime = SessionExpirationDateTime;
				return DateTimeNow.GetUtc() > sessionExpirationDateTime;
			}
		}

		public MultiSessionUpdateNode(ArrayGuid sessionId, DateTime utcExpiration, UnitOfChangeAnalyzer analyzer)
			: base(GenericFdaObjectId.AllocateNonLeafOrIntermediateObjectId())
		{
			SessionId = sessionId;
			SessionExpirationTicks = utcExpiration.Ticks;
			_analyzer = analyzer;
			MetricsForIncremental = new GenericFdaIncrementalShreddingMetrics();
		}

		public MultiSessionUpdateNode(ArrayGuid sessionId, UnitOfChangeAnalyzer analyzer)
			: this(sessionId, DateTimeNow.GetUtc() + Timeout, analyzer)
		{
		}

		public MultiSessionUpdateNode(CellId cellId, CellObject cellObject)
			: base(cellId, cellObject)
		{
		}

		protected override Atom SaveData()
		{
			AtomBuilder atomBuilder = new AtomBuilder();
			CobaltBinaryWriter cobaltBinaryWriter = new CobaltBinaryWriter(atomBuilder);
			cobaltBinaryWriter.Write(StaticGuids.MultiSessionUpdateNodeSignature);
			cobaltBinaryWriter.Flush();
			BinarySerializationWriter binarySerializationWriter = new BinarySerializationWriter(atomBuilder);
			binarySerializationWriter.Write(new MultiSessionObjectNodeElement
			{
				SessionId = SessionId,
				SessionExpirationTicks = checked((ulong)SessionExpirationTicks),
				IsPendingDataComplete = IsPendingDataComplete,
				UnitOfChangeAnalyzer = _analyzer,
				PendingData = _pendingData,
				DataStreamPostitionStart = _pendingDataStreamPostitionStart,
				AnalysisStreamPostitionStart = _analysisInPendingDataStreamPostitionStart,
				PendingChunkPosition = _currentChunkLocation,
				Metrics = MetricsForIncremental,
				UseExpectedFinalLength = ExpectedFinalLength.HasValue,
				ExpectedFinalLength = (ExpectedFinalLength ?? 0)
			}, 1);
			binarySerializationWriter.Flush();
			return atomBuilder.FinishBuild();
		}

		protected override NodeContents GetContents2()
		{
			throw new NotImplementedException();
		}

		protected override void OnLoadNodeState()
		{
			MultiSessionObjectNodeElement multiSessionObjectNodeElement = MultiSessionObjectNodeElement.Read(StaticGuids.MultiSessionUpdateNodeSignature, LoadData(PartitionId.Default));
			SessionId = multiSessionObjectNodeElement.SessionId;
			SessionExpirationTicks = checked((long)multiSessionObjectNodeElement.SessionExpirationTicks);
			IsPendingDataComplete = multiSessionObjectNodeElement.IsPendingDataComplete;
			_analyzer = multiSessionObjectNodeElement.UnitOfChangeAnalyzer;
			_pendingData = multiSessionObjectNodeElement.PendingData;
			_pendingDataStreamPostitionStart = multiSessionObjectNodeElement.DataStreamPostitionStart;
			_analysisInPendingDataStreamPostitionStart = multiSessionObjectNodeElement.AnalysisStreamPostitionStart;
			_currentChunkLocation = multiSessionObjectNodeElement.PendingChunkPosition;
			MetricsForIncremental = multiSessionObjectNodeElement.Metrics;
			ExpectedFinalLength = (multiSessionObjectNodeElement.UseExpectedFinalLength ? new ulong?(multiSessionObjectNodeElement.ExpectedFinalLength) : ((ulong?)null));
		}

		public void AppendData(Atom data, bool dataComplete)
		{
			if (IsPendingDataComplete)
			{
				throw new InvalidOperationException("Data is complete");
			}
			SessionExpirationTicks = (DateTimeNow.GetUtc() + Timeout).Ticks;
			MarkDirty(DirtyReason.NodeContent);
			Atom atom = Atom.CreateFromStream(new StreamFromBytes(data));
			_pendingData = Atom.CreateFromAtoms(_pendingData, atom);
			IsPendingDataComplete = dataComplete;
			HashSet<IntermediateNode> multiSessionChildren = new HashSet<IntermediateNode>(base.Children.OfType<IntermediateNode>());
			if (base.Parents.Count != 1)
			{
				throw new ErrorExceptionTag(34939790u, ErrorValue.FdaSchemaInvalid);
			}
			IEnumerable<IntermediateNode> enumerable = from c in base.Parents.Single().Children.OfType<IntermediateNode>()
				where !multiSessionChildren.Contains(c)
				select c;
			Dictionary<byte[], SingleValueOptimizedList<IntermediateNode>> dictionary = new Dictionary<byte[], SingleValueOptimizedList<IntermediateNode>>(ByteArrayComparer.Instance);
			foreach (IntermediateNode item in enumerable)
			{
				if (item.Signature != null)
				{
					SingleValueOptimizedList<IntermediateNode> addIfNot = dictionary.GetAddIfNot(item.Signature);
					addIfNot.Add(item);
				}
			}
			while (TryAddChildForNextChunk(dictionary))
			{
			}
		}

		public ulong GetLength()
		{
			return checked(base.Children.OfType<IntermediateNode>().Aggregate(0uL, (ulong acc, IntermediateNode child) => acc + child.MultiSessionSize) + base.Children.OfType<LeafDataNode>().Aggregate(0uL, (ulong acc, LeafDataNode child) => acc + child.Size) + ((_pendingData != null) ? ((ulong)_pendingData.Length) : 0));
		}

		private Range GetPendingChildRange()
		{
			IntermediateNode pendingChild = GetPendingChild();
			if (pendingChild == null)
			{
				return Range.Nil;
			}
			ulong num = checked((from child in base.Children.OfType<IntermediateNode>()
				where !child.IsMultiSessionPending
				select child).Aggregate(0uL, (ulong acc, IntermediateNode child) => acc + child.Size) + base.Children.OfType<LeafDataNode>().Aggregate(0uL, (ulong acc, LeafDataNode child) => acc + child.Size));
			return Range.CreateFromFirstAndSize(num, pendingChild.MultiSessionSize);
		}

		private bool TryAddChildForNextChunk(Dictionary<byte[], SingleValueOptimizedList<IntermediateNode>> signatureToExisitingNodes)
		{
			checked
			{
				long num = (long)_analysisInPendingDataStreamPostitionStart - (long)_pendingDataStreamPostitionStart;
				if (num < 0 || num > _pendingData.Length)
				{
					throw new ErrorExceptionTag(34939791u, ErrorValue.InternalImplementationFailure40);
				}
				CobaltRandomAccessBinaryReader cobaltRandomAccessBinaryReader = new CobaltRandomAccessBinaryReader(_pendingData, num);
				FindNextChunkResult findNextChunkResult = _analyzer.FindNextChunk(cobaltRandomAccessBinaryReader, IsPendingDataComplete);
				ulong num2 = (ulong)cobaltRandomAccessBinaryReader.LogicalPosition;
				if (_pendingDataStreamPostitionStart + num2 > PendingDataRange.Max)
				{
					throw new CatastrophicBugException("Attempt to move analysis cursor beyond available data");
				}
				_analysisInPendingDataStreamPostitionStart = _pendingDataStreamPostitionStart + num2;
				if (findNextChunkResult is FoundChunkResult)
				{
					FoundChunkResult foundChunkResult = findNextChunkResult as FoundChunkResult;
					SetCurrentChunkLocation(foundChunkResult.Location, foundChunkResult.CreateAnalyzer);
					GenericFdaShreddingMetrics metrics = new GenericFdaShreddingMetrics();
					CellGraphObjectNode cellGraphObjectNode = FinalizeCurrentChunk(metrics);
					ulong num3 = 0uL;
					if (cellGraphObjectNode is LeafDataNode)
					{
						num3 = ((LeafDataNode)cellGraphObjectNode).Size;
					}
					bool flag = base.Parents.Count == 1;
					if (cellGraphObjectNode is LeafDataNode && (flag || base.Children.Any((CellGraphNodeNew c) => c is LeafDataNode || c is IntermediateNode) || !foundChunkResult.IsLastChunk))
					{
						LeafDataNode leafDataNode = cellGraphObjectNode as LeafDataNode;
						IntermediateNode intermediateNode = new IntermediateNode();
						intermediateNode.AddSingleLeaf(leafDataNode);
						cellGraphObjectNode = intermediateNode;
					}
					if (cellGraphObjectNode is IntermediateNode intermediateNode2)
					{
						intermediateNode2.Signature = foundChunkResult.Signature;
						if (((GenericFdaGraphNew)base.TheGraph).TheConfig is Config { ComputeDataHashes: not false })
						{
							intermediateNode2.GetLeafNodeDataHash(DataHashComputeOption.ComputeUnhashedNodes);
						}
					}
					if (signatureToExisitingNodes.TryGetValue(foundChunkResult.Signature, out var value) && value.Count > 0)
					{
						IntermediateNode intermediateNode3 = value[0];
						value.RemoveAt(0);
						if (intermediateNode3.Size != foundChunkResult.Location.Length)
						{
							throw new ErrorExceptionTag(34939792u, ErrorValue.InternalImplementationFailure38);
						}
						AddChild(intermediateNode3);
						MetricsForIncremental.ExistingSubgraphsMaintained++;
						MetricsForIncremental.ExistingDataMaintained += intermediateNode3.Size;
					}
					else
					{
						AddChild(cellGraphObjectNode);
						MetricsForIncremental.NewNodesAdded++;
						MetricsForIncremental.NewDataCopied += num3;
						if (Log.IsEnabled(ComponentId.GenericFda, Log.Level.VerboseEx))
						{
							Log.WriteTag(34939793u, ComponentId.GenericFda, Log.Level.VerboseEx, "OGF: ObjectToFilename({0}), frequency={1}", cellGraphObjectNode.ObjectId, cellGraphObjectNode.ChangeFrequency.ToString());
						}
					}
					return true;
				}
				if (findNextChunkResult is NeedMoreDataResult)
				{
					NeedMoreDataResult needMoreDataResult = findNextChunkResult as NeedMoreDataResult;
					if (!needMoreDataResult.MinimumNextUnitOfChange.IsNil)
					{
						SetCurrentChunkLocation(needMoreDataResult.MinimumNextUnitOfChange, needMoreDataResult.CreateAnalyzer);
					}
					return false;
				}
				if (findNextChunkResult is NoMoreChunksResult)
				{
					return false;
				}
				throw new NotSupportedException();
			}
		}

		private void SetCurrentChunkLocation(Range range, Func<UnitOfChangeAnalyzer> createAnalyzer)
		{
			if (!_currentChunkLocation.IsNil && (_currentChunkLocation.Min != range.Min || _currentChunkLocation.Max > range.Max))
			{
				throw new ArgumentOutOfRangeException();
			}
			Range pendingChildRange = GetPendingChildRange();
			Range range2 = Range.Union(pendingChildRange, PendingDataRange);
			if (range.Min != range2.Min || !range2.Contains(range))
			{
				throw new ArgumentOutOfRangeException();
			}
			if (createAnalyzer != null)
			{
				Range range3 = Range.Intersection(range, PendingDataRange);
				if (!range3.IsNil)
				{
					IntermediateNode pendingChild = GetPendingChild(createIfNone: true, createAnalyzer);
					pendingChild.AddToMultiSessionCopy(ArrayGuid.Empty, Range.Nil, RemoveDataFromPending(range3));
				}
			}
			_currentChunkLocation = range;
		}

		private CellGraphObjectNode FinalizeCurrentChunk(GenericFdaShreddingMetrics metrics)
		{
			if (_currentChunkLocation.IsNil)
			{
				throw new InvalidOperationException();
			}
			IntermediateNode pendingChild = GetPendingChild();
			CellGraphObjectNode result;
			if (pendingChild != null)
			{
				pendingChild.CommitMultiSessionCopy(ArrayGuid.Empty, metrics);
				DisconnectChild(pendingChild);
				result = pendingChild;
			}
			else
			{
				LeafDataNode leafDataNode = new LeafDataNode();
				leafDataNode.SetSize(_currentChunkLocation.Length);
				RemoveDataFromPending(_currentChunkLocation).CopyTo(leafDataNode.Data);
				leafDataNode.ChangeFrequency = ObjectChangeFrequency.Frequent;
				if (_currentChunkLocation.Length >= 1048576)
				{
					leafDataNode.ChangeFrequency = ObjectChangeFrequency.Solo;
				}
				result = leafDataNode;
			}
			_currentChunkLocation = Range.Nil;
			return result;
		}

		private IntermediateNode GetPendingChild(bool createIfNone = false, Func<UnitOfChangeAnalyzer> createAnalyzer = null)
		{
			if (base.Children.LastOrDefault() is IntermediateNode { IsMultiSessionPending: not false } intermediateNode)
			{
				return intermediateNode;
			}
			if (!createIfNone)
			{
				return null;
			}
			if (createAnalyzer == null)
			{
				throw new ArgumentNullException("createAnalyzer");
			}
			IntermediateNode intermediateNode2 = new IntermediateNode();
			intermediateNode2.StartMultiSessionCopy(ArrayGuid.Empty, createAnalyzer(), forcePrempt: true);
			AddChild(intermediateNode2);
			return intermediateNode2;
		}

		private Atom RemoveDataFromPending(Range range)
		{
			if (range.Min != _pendingDataStreamPostitionStart)
			{
				throw new ArgumentException("Can only remove from beginning");
			}
			checked
			{
				if (range.Length > (ulong)_pendingData.Length)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (_pendingDataStreamPostitionStart + range.Length > _analysisInPendingDataStreamPostitionStart)
				{
					throw new ArgumentException("Request would remove unanalyzed data");
				}
				Atom result = _pendingData.MakeAtom(Range.CreateFromFirstAndSize(0, range.Length));
				_pendingData = _pendingData.MakeAtom(Range.CreateFromMinMax(range.Length, (ulong)_pendingData.Length));
				_pendingDataStreamPostitionStart += range.Length;
				return result;
			}
		}
	}

	public class IntermediateNode : CellGraphObjectNodeWithEnsureLoaded, IDiagnosticDumpable
	{
		public class NodeContents : PersistedGraph<BinaryId, CellGraphNodeNew, CellGraphNew, CellGraphCellNode, RootId, CellGraphUpdate>.NodeContents
		{
			private readonly byte[] _dataHash;

			private readonly byte[] _signature;

			private readonly ulong _size;

			private readonly bool _isFinalIntermediate;

			public NodeContents(IntermediateNode node)
			{
				_dataHash = node._dataHash;
				_signature = node._signature;
				_size = node._size;
				_isFinalIntermediate = node._isFinalIntermediate;
			}

			public override int GetHashCode2()
			{
				return Hashing.CombineHashes(Hashing.Hash(_dataHash), Hashing.Hash(_signature), Hashing.Hash(_size), Hashing.Hash(_isFinalIntermediate));
			}

			public override bool Equals(PersistedGraph<BinaryId, CellGraphNodeNew, CellGraphNew, CellGraphCellNode, RootId, CellGraphUpdate>.NodeContents other)
			{
				if (!(other is NodeContents nodeContents))
				{
					return false;
				}
				if (ByteArrayUtils.AreEqualBytes(_dataHash, nodeContents._dataHash) && ByteArrayUtils.AreEqualBytes(_signature, nodeContents._signature) && _size == nodeContents._size)
				{
					return _isFinalIntermediate == nodeContents._isFinalIntermediate;
				}
				return false;
			}
		}

		private class UpdateData
		{
			public bool GenerateNewSignatureOnCommit { get; set; }
		}

		private List<ulong> _childMaxOffsetsCacheOnlyUseInPropertyAccessor;

		private int _childMaxOffsetsCacheChangeCount;

		private Tuple<Range, LeafDataNode> _lastLookupCacheOnlyUseInPropertyAccessor;

		private int _lastLookupCacheCellChangeCount;

		private ulong _size;

		private byte[] _signature;

		private bool _isFinalIntermediate;

		private byte[] _dataHash;

		public string Description { get; set; }

		public ulong Size
		{
			get
			{
				EnsureLoaded();
				return _size;
			}
			private set
			{
				EnsureLoaded();
				if (_size != value)
				{
					MarkDirty(DirtyReason.NodeContent);
					_size = value;
				}
			}
		}

		public ArrayGuid MultiSessionId
		{
			get
			{
				if (TheMultiSessionUpdateNode != null)
				{
					return TheMultiSessionUpdateNode.SessionId;
				}
				return ArrayGuid.Empty;
			}
		}

		public ulong MultiSessionSize
		{
			get
			{
				if (TheMultiSessionUpdateNode != null)
				{
					return TheMultiSessionUpdateNode.GetLength();
				}
				return Size;
			}
		}

		public ulong? MultiSessionExpectedFinalLength
		{
			get
			{
				if (TheMultiSessionUpdateNode != null)
				{
					return TheMultiSessionUpdateNode.ExpectedFinalLength;
				}
				return null;
			}
		}

		public DateTime MultiSessionExpirationDateTime
		{
			get
			{
				if (TheMultiSessionUpdateNode != null)
				{
					return TheMultiSessionUpdateNode.SessionExpirationDateTime;
				}
				return DateTime.MinValue;
			}
		}

		public byte[] Signature
		{
			get
			{
				EnsureLoaded();
				return _signature;
			}
			set
			{
				EnsureLoaded();
				MarkDirty(DirtyReason.NodeContent);
				_signature = value;
			}
		}

		public bool IsFinalIntermediate
		{
			get
			{
				EnsureLoaded();
				return _isFinalIntermediate;
			}
			set
			{
				MarkDirty(DirtyReason.NodeContent);
				_isFinalIntermediate = value;
			}
		}

		public ObjectId LeafDataObjectId
		{
			get
			{
				if (!IsFinalIntermediate)
				{
					throw new InvalidOperationException("Not a final intermediate node");
				}
				return SingleChild<LeafDataNode>().ObjectId;
			}
		}

		public bool IsMultiSessionPending => TheMultiSessionUpdateNode != null;

		public MultiSessionUpdateNode TheMultiSessionUpdateNode => SingleChildOfType<MultiSessionUpdateNode>(nullIfNone: true);

		internal byte[] HashIfPresentAndLoaded => _dataHash;

		private bool LeafNodeDataHashAlreadyPresent => _dataHash != null;

		public FormattedString DiagnosticDumpName => "Intermediate Node";

		private Tuple<Range, LeafDataNode> LastLookupCache
		{
			get
			{
				CellGraphCellNode containingCell = GetContainingCell();
				if (containingCell == null || containingCell.CellChangeCount != _lastLookupCacheCellChangeCount)
				{
					return null;
				}
				return _lastLookupCacheOnlyUseInPropertyAccessor;
			}
			set
			{
				CellGraphCellNode containingCell = GetContainingCell();
				if (containingCell != null)
				{
					_lastLookupCacheOnlyUseInPropertyAccessor = value;
					_lastLookupCacheCellChangeCount = containingCell.CellChangeCount;
				}
			}
		}

		public IntermediateNode()
			: base(GenericFdaObjectId.AllocateLeafOrIntermediateObjectId())
		{
		}

		public IntermediateNode(CellId cellId, CellObject cellObject)
			: base(cellId, cellObject)
		{
		}

		public void SetGenerateNewSignatureOnCommit()
		{
			EnsureLoaded();
			MarkDirty(DirtyReason.NodeContent);
			base.TheGraph.Update.GetNodeData<UpdateData>(this).GenerateNewSignatureOnCommit = true;
		}

		public bool CalculateSubtreeDataHash(QuickXorHash.AggregatingFileHash fileHash, ulong absoluteOffset, DataHashComputeOption dataHashCompute = DataHashComputeOption.ComputeNothing, bool cacheChildrenOffsets = true, DataHashingMetrics hashingMetrics = null)
		{
			checked
			{
				using (ComponentTracer.Create(ComponentId.GenericFda, Log.Level.Verbose, "CalculateSubtreeDataHash", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\Fda\\GenericFdaNew.cs", 2219))
				{
					EnsureLoaded();
					if (IsFinalIntermediate)
					{
						byte[] leafNodeDataHash = GetLeafNodeDataHash(dataHashCompute, hashingMetrics);
						if (leafNodeDataHash == null)
						{
							return false;
						}
						fileHash.ApplyHashOfDataBlock(leafNodeDataHash, absoluteOffset);
						return true;
					}
					IList<IntermediateNode> list = ChildrenAsType<IntermediateNode>();
					List<ulong> list2 = new List<ulong>();
					if (cacheChildrenOffsets)
					{
						list2 = GetChildMaxOffsetsCache(createIfNull: true, list.Count);
					}
					bool result = true;
					for (int i = 0; i < list.Count; i++)
					{
						IntermediateNode intermediateNode = list[i];
						if (intermediateNode.IsFinalIntermediate && !intermediateNode.LeafNodeDataHashAlreadyPresent && dataHashCompute == DataHashComputeOption.ComputeNothing)
						{
							return false;
						}
						ulong num = ((i == 0) ? absoluteOffset : list2[i - 1]);
						if (list2.Count <= i)
						{
							list2.Add(Range.CreateFromFirstAndSize(num, intermediateNode.Size).Max);
						}
						if (!intermediateNode.CalculateSubtreeDataHash(fileHash, num, dataHashCompute, cacheChildrenOffsets, hashingMetrics))
						{
							result = false;
							if (dataHashCompute == DataHashComputeOption.ComputeNothing)
							{
								break;
							}
						}
					}
					return result;
				}
			}
		}

		public void GetCachedHashErrors(List<GenericFdaStreamNew.XorHashError> errors, ulong position)
		{
			EnsureLoaded();
			if (IsFinalIntermediate)
			{
				LeafDataNode leafDataNode = SingleChild<LeafDataNode>();
				QuickXorHash quickXorHash = new QuickXorHash(includeLength: false);
				byte[] array = quickXorHash.ComputeHash(new StreamFromBytes(leafDataNode.Data));
				if (_dataHash != null && !array.SequenceEqual(_dataHash))
				{
					errors.Add(new GenericFdaStreamNew.XorHashError(base.ObjectId, position, _dataHash, array));
				}
				return;
			}
			foreach (IntermediateNode item in ChildrenAsType<IntermediateNode>())
			{
				item.GetCachedHashErrors(errors, position);
				position = checked(position + item.Size);
			}
		}

		internal void InvalidateHash()
		{
			_dataHash = null;
		}

		internal void RestoreHashInternal(byte[] hash)
		{
			_dataHash = hash;
		}

		public byte[] GetLeafNodeDataHash(DataHashComputeOption dataHashCompute = DataHashComputeOption.ComputeNothing, DataHashingMetrics metrics = null)
		{
			EnsureLoaded();
			if (!_isFinalIntermediate)
			{
				throw new InvalidOperationException("Not a final intermediate node");
			}
			LeafDataNode leafDataNode = SingleChild<LeafDataNode>();
			checked
			{
				if (dataHashCompute == DataHashComputeOption.RecomputeEverything || (dataHashCompute == DataHashComputeOption.ComputeUnhashedNodes && _dataHash == null) || (dataHashCompute == DataHashComputeOption.ComputeUnhashedNodesThatAreAlreadyLoaded && _dataHash == null && leafDataNode.IsLoaded) || (dataHashCompute == DataHashComputeOption.RecomputeIfLoadedOrUnhashed && (_dataHash == null || leafDataNode.IsLoaded)))
				{
					Log.WriteTag(34939794u, ComponentId.FileHashing, Log.Level.Verbose, "Hashing data for leaf node OID={0} of intermediate node OID={1}", leafDataNode.ObjectId, base.ObjectId);
					MarkDirty(DirtyReason.NodeContent);
					ComputeDataHash(leafDataNode.Data);
					if (metrics != null)
					{
						metrics.DataHashesComputed++;
					}
				}
				return _dataHash;
			}
		}

		public void FindData(Range absoluteRangeToFind, ulong absoluteOffsetOfThis, bool regenerateNodeSignatures, out LeafDataNode leafDataNode, out Range leafNodeAbsoluteRange)
		{
			FindDataInternal(absoluteRangeToFind, absoluteOffsetOfThis, regenerateNodeSignatures, out leafDataNode, out leafNodeAbsoluteRange);
		}

		private void FindDataInternal(Range absoluteRangeToFind, ulong absoluteOffsetOfThis, bool regenerateNodeSignatures, out LeafDataNode leafDataNode, out Range leafNodeAbsoluteRange)
		{
			EnsureLoaded();
			Range range = Range.CreateFromFirstAndSize(absoluteOffsetOfThis, Size);
			if (IsFinalIntermediate)
			{
				LeafDataNode leafDataNode2 = SingleChild<LeafDataNode>();
				if (range.Intersects(absoluteRangeToFind))
				{
					if (regenerateNodeSignatures)
					{
						SetGenerateNewSignatureOnCommit();
					}
					leafDataNode = leafDataNode2;
					leafNodeAbsoluteRange = range;
					if (leafDataNode.Size != Size)
					{
						throw new ErrorExceptionTag(34939795u, ErrorValue.FdaSchemaInvalid);
					}
				}
				else
				{
					leafDataNode = null;
					leafNodeAbsoluteRange = Range.Nil;
				}
				return;
			}
			if (!regenerateNodeSignatures && LastLookupCache != null)
			{
				Tuple<Range, LeafDataNode> lastLookupCache = LastLookupCache;
				if (lastLookupCache.Item1.Intersects(absoluteRangeToFind) && lastLookupCache.Item1.Contains(absoluteRangeToFind.Min))
				{
					leafDataNode = lastLookupCache.Item2;
					leafNodeAbsoluteRange = lastLookupCache.Item1;
					return;
				}
			}
			IList<IntermediateNode> list = ChildrenAsTypes<IntermediateNode, MultiSessionUpdateNode, IntermediateNode>();
			List<ulong> childMaxOffsetsCache = GetChildMaxOffsetsCache(createIfNull: true, list.Count);
			IntermediateNode intermediateNode = null;
			ulong absoluteOffsetOfThis2 = 0uL;
			checked
			{
				if (absoluteRangeToFind.Min >= childMaxOffsetsCache.LastOrDefault())
				{
					for (int i = childMaxOffsetsCache.Count; i < list.Count; i++)
					{
						IntermediateNode intermediateNode2 = list[i];
						Range range2 = Range.CreateFromFirstAndSize((i > 0) ? childMaxOffsetsCache[i - 1] : absoluteOffsetOfThis, intermediateNode2.Size);
						childMaxOffsetsCache.Add(range2.Max);
						if (absoluteRangeToFind.Intersects(range2))
						{
							intermediateNode = intermediateNode2;
							absoluteOffsetOfThis2 = range2.Min;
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
						intermediateNode = list[num2];
						absoluteOffsetOfThis2 = ((num2 == 0) ? absoluteOffsetOfThis : childMaxOffsetsCache[num2 - 1]);
					}
				}
				if (intermediateNode != null)
				{
					if (regenerateNodeSignatures)
					{
						SetGenerateNewSignatureOnCommit();
					}
					intermediateNode.FindData(absoluteRangeToFind, absoluteOffsetOfThis2, regenerateNodeSignatures, out leafDataNode, out leafNodeAbsoluteRange);
					LastLookupCache = new Tuple<Range, LeafDataNode>(leafNodeAbsoluteRange, leafDataNode);
				}
				else
				{
					leafDataNode = null;
					leafNodeAbsoluteRange = Range.Nil;
				}
			}
		}

		public void AddEmptyChild(ulong size, bool okToMakeFinalIntermediateNode = false)
		{
			EnsureLoaded();
			if (IsFinalIntermediate)
			{
				throw new InvalidOperationException("Cannot add child to final intermediate node");
			}
			CacheChildOffsets();
			if (base.Children.Count == 0 && okToMakeFinalIntermediateNode)
			{
				LeafDataNode leafDataNode = new LeafDataNode();
				leafDataNode.SetSize(size);
				IsFinalIntermediate = true;
				AddChild(leafDataNode);
			}
			else
			{
				IntermediateNode intermediateNode = new IntermediateNode();
				AddChild(intermediateNode);
				intermediateNode.AddEmptyChild(size, okToMakeFinalIntermediateNode: true);
			}
			checked
			{
				Size += size;
			}
		}

		public void AddSingleChild(IntermediateNode intermediateNode)
		{
			if (CountOfChildren > 0)
			{
				throw new InvalidOperationException();
			}
			if (!intermediateNode.IsFinalIntermediate)
			{
				throw new ArgumentException();
			}
			Signature = intermediateNode.Signature;
			Size = intermediateNode.Size;
			AddChild(intermediateNode);
		}

		public void EnsureSubTreeSchemaValid()
		{
			EnsureLoaded();
			if (base.Children.Count == 0)
			{
				AddEmptyChild(0uL);
			}
		}

		public void EnsureSize(ulong requestedSize)
		{
			EnsureLoaded();
			checked
			{
				if (requestedSize > Size)
				{
					ulong size = requestedSize - Size;
					AddEmptyChild(size);
				}
				if (requestedSize >= Size)
				{
					return;
				}
				if (IsFinalIntermediate)
				{
					LeafDataNode leafDataNode = SingleChild<LeafDataNode>();
					leafDataNode.SetSize(requestedSize);
				}
				else
				{
					List<IntermediateNode> list = new List<IntermediateNode>();
					ulong num = 0uL;
					foreach (IntermediateNode item in ChildrenAsType<IntermediateNode>())
					{
						if (num + item.Size <= requestedSize)
						{
							list.Add(item);
							num += item.Size;
							continue;
						}
						ulong num2 = requestedSize - num;
						if (num2 != 0)
						{
							item.EnsureSize(num2);
							list.Add(item);
						}
						break;
					}
					UpdateChildren(list, Enumerable.Empty<CellGraphCellNode>());
				}
				Size = requestedSize;
			}
		}

		public void AddSingleLeaf(LeafDataNode leafDataNode)
		{
			if (base.Children.Any())
			{
				throw new InvalidOperationException();
			}
			Size = leafDataNode.Size;
			IsFinalIntermediate = true;
			AddChild(leafDataNode);
		}

		public void CopyDataIn(Bytes data, out GenericFdaShreddingMetrics metrics, UnitOfChangeAnalysis.Config config = null)
		{
			metrics = new GenericFdaShreddingMetrics();
			CopyDataInInternal(data, 1, null, ObjectChangeFrequency.Solo, metrics, config);
		}

		public void CopyDataIn(Bytes data, IList<UnitOfChange> unitOfChanges)
		{
			GenericFdaShreddingMetrics metrics = new GenericFdaShreddingMetrics();
			CopyDataInInternal(data, 1, unitOfChanges, ObjectChangeFrequency.Solo, metrics, null);
		}

		public void StartMultiSessionCopy(ArrayGuid sessionId, UnitOfChangeAnalyzer analyzer, bool forcePrempt = false)
		{
			EnsureLoaded();
			if (analyzer == null)
			{
				throw new ArgumentNullException();
			}
			if (TheMultiSessionUpdateNode != null && TheMultiSessionUpdateNode.SessionId != sessionId)
			{
				if (!forcePrempt && !TheMultiSessionUpdateNode.HasSessionExpired)
				{
					throw new ErrorExceptionTag(34939796u, ErrorValue.StreamUpdateSessionAlreadyInProgress);
				}
				DisconnectChildrenOfType(typeof(MultiSessionUpdateNode));
			}
			if (TheMultiSessionUpdateNode == null)
			{
				MultiSessionUpdateNode node = new MultiSessionUpdateNode(sessionId, analyzer);
				AddChild(node);
			}
		}

		public void CommitMultiSessionCopy(ArrayGuid sessionId, GenericFdaShreddingMetrics metrics)
		{
			EnsureLoaded();
			if (TheMultiSessionUpdateNode == null || TheMultiSessionUpdateNode.SessionId != sessionId)
			{
				throw new ErrorExceptionTag(34939797u, ErrorValue.StreamUpdateSessionNotFound);
			}
			TheMultiSessionUpdateNode.AppendData(Atom.Empty, dataComplete: true);
			if (!TheMultiSessionUpdateNode.IsFinished)
			{
				throw new ErrorExceptionTag(34939798u, ErrorValue.InternalImplementationFailure39);
			}
			checked
			{
				if (metrics != null)
				{
					metrics.ExistingDataMaintained += TheMultiSessionUpdateNode.MetricsForIncremental.ExistingDataMaintained;
					metrics.NewDataCopied += TheMultiSessionUpdateNode.MetricsForIncremental.NewDataCopied;
					metrics.ExistingSubgraphsMaintained += TheMultiSessionUpdateNode.MetricsForIncremental.ExistingSubgraphsMaintained;
					metrics.NewNodesAdded += TheMultiSessionUpdateNode.MetricsForIncremental.NewNodesAdded;
					metrics.PreviousFileSize = Size;
					metrics.FirstLevelUnitsOfChange = TheMultiSessionUpdateNode.CountOfChildren;
				}
				CellGraphUpdate update = base.TheGraph.Update;
				Dictionary<IntermediateNode, Tuple<bool, byte[]>> dictionary = TheMultiSessionUpdateNode.Children.OfType<IntermediateNode>().ToDictionary((IntermediateNode x) => x, (IntermediateNode x) => new Tuple<bool, byte[]>(update.IsDirty(x), x.HashIfPresentAndLoaded));
				UpdateChildren(TheMultiSessionUpdateNode.Children.OfType<CellGraphObjectNode>(), Enumerable.Empty<CellGraphCellNode>());
				foreach (IntermediateNode item in base.Children.OfType<IntermediateNode>())
				{
					if (!dictionary.TryGetValue(item, out var value))
					{
						throw new ErrorExceptionTag(34939799u, ErrorValue.InternalImplementationFailure44);
					}
					if (value.Item2 != null)
					{
						item.RestoreHashInternal(value.Item2);
					}
					if (!value.Item1)
					{
						update.ClearDirty(item);
					}
				}
				LeafDataNode leafDataNode = SingleChildOfType<LeafDataNode>(nullIfNone: true);
				if (leafDataNode != null)
				{
					Size = leafDataNode.Size;
					IsFinalIntermediate = true;
				}
				else
				{
					Size = base.Children.OfType<IntermediateNode>().Aggregate(0uL, (ulong acc, IntermediateNode child) => acc + child.Size);
					IsFinalIntermediate = false;
				}
				if (metrics != null)
				{
					metrics.NewFileSize = Size;
				}
			}
		}

		public void AbortMultiSessionCopy(ArrayGuid sessionId)
		{
			EnsureLoaded();
			if (TheMultiSessionUpdateNode == null || TheMultiSessionUpdateNode.SessionId != sessionId)
			{
				throw new ErrorExceptionTag(34939800u, ErrorValue.StreamUpdateSessionNotFound);
			}
			DisconnectChildrenOfType(typeof(MultiSessionUpdateNode));
		}

		public void AddToMultiSessionCopy(ArrayGuid sessionId, Range streamRange, Atom data)
		{
			EnsureLoaded();
			if (TheMultiSessionUpdateNode == null || TheMultiSessionUpdateNode.SessionId != sessionId)
			{
				throw new ErrorExceptionTag(34939801u, ErrorValue.StreamUpdateSessionNotFound);
			}
			Atom data2 = data;
			checked
			{
				if (!streamRange.IsNil)
				{
					Range range = Range.CreateFromFirstAndSize(0, TheMultiSessionUpdateNode.GetLength());
					if (streamRange.Length != (ulong)data.Length)
					{
						throw new ErrorExceptionTag(34939802u, ErrorValue.InvalidArgument);
					}
					if (streamRange.Min > range.Max)
					{
						throw new ErrorExceptionTag(34939803u, ErrorValue.CannotAddDataNonContiguousData);
					}
					if (streamRange.Max <= range.Max)
					{
						return;
					}
					data2 = ((streamRange.Min != range.Max) ? data.MakeAtom(Range.CreateFromMinMax(range.Max - streamRange.Min, (ulong)data.Length)) : data);
				}
				TheMultiSessionUpdateNode.AppendData(data2, dataComplete: false);
			}
		}

		public void VerifyMultiSessionExpectedFinalLength(ArrayGuid sessionId, ulong? expectedFinalLength)
		{
			EnsureLoaded();
			if (TheMultiSessionUpdateNode == null || TheMultiSessionUpdateNode.SessionId != sessionId)
			{
				throw new ErrorExceptionTag(34939804u, ErrorValue.StreamUpdateSessionNotFound);
			}
			if (TheMultiSessionUpdateNode.ExpectedFinalLength.HasValue)
			{
				if (expectedFinalLength.HasValue && expectedFinalLength != TheMultiSessionUpdateNode.ExpectedFinalLength)
				{
					throw new ErrorExceptionTag(34939805u, ErrorValue.StreamUpdateSessionLengthMismatch);
				}
			}
			else
			{
				TheMultiSessionUpdateNode.ExpectedFinalLength = expectedFinalLength;
			}
		}

		private void CopyDataInInternal(ByteData data, int pass, IList<UnitOfChange> explicitUnitOfChanges, ObjectChangeFrequency nodeChangeFrequency, GenericFdaShreddingMetrics metrics, UnitOfChangeAnalysis.Config config)
		{
			checked
			{
				using (ComponentTracer.Create(ComponentId.GenericFda, Log.Level.Verbose, "CopyDataInInternal", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\Fda\\GenericFdaNew.cs", 2885))
				{
					EnsureLoaded();
					if (data == null)
					{
						throw new ArgumentNullException("data");
					}
					if (explicitUnitOfChanges != null && pass != 1)
					{
						throw new ArgumentException("If explicit unitOfChanges are passed pass must be 1");
					}
					if (pass < 1)
					{
						throw new ArgumentOutOfRangeException("pass");
					}
					if (pass > 1 && data.Length == 0)
					{
						throw new CatastrophicBugException("Only the first level can accept empty input data");
					}
					IList<UnitOfChange> list = explicitUnitOfChanges ?? UnitOfChangeAnalysis.Analyze(data.GetAsBytes(), pass, config);
					long? length = data.Length;
					if (length.GetValueOrDefault() > 0 && length.HasValue && list.Count == 0)
					{
						throw new CatastrophicBugException("Unit of change analyzer failed to return any units of change");
					}
					if (pass == 1)
					{
						metrics.FirstLevelUnitsOfChange = list.Count;
						metrics.PreviousFileSize = Size;
						metrics.NewFileSize = (ulong)data.Length.Value;
					}
					bool flag = ((GenericFdaGraphNew)base.TheGraph).TheConfig is Config config2 && config2.ComputeDataHashes;
					List<CellGraphObjectNode> list2 = new List<CellGraphObjectNode>(list.Count);
					if (pass > 1)
					{
						if (list.Count == 1)
						{
							if (list[0].Location.Length != (ulong)data.Length.Value)
							{
								throw new ErrorExceptionTag(34939806u, ErrorValue.InternalImplementationFailure29, "Unit of change analysis returned inconsistent chunks based on input");
							}
							LeafDataNode leafDataNode = new LeafDataNode();
							leafDataNode.ChangeFrequency = nodeChangeFrequency;
							string text = "";
							if (list[0].Location.Length >= 1048576)
							{
								leafDataNode.ChangeFrequency = ObjectChangeFrequency.Solo;
							}
							IsFinalIntermediate = true;
							leafDataNode.SetData(data);
							list2.Add(leafDataNode);
							metrics.NewDataCopied += leafDataNode.Size;
							if (Log.IsEnabled(ComponentId.GenericFda, Log.Level.VerboseEx))
							{
								Log.WriteTag(34939807u, ComponentId.GenericFda, Log.Level.VerboseEx, "OGF: ObjectToFilename({0}|{1}), frequency={2}", leafDataNode.ObjectId.ToString(), text, leafDataNode.ChangeFrequency.ToString());
							}
						}
						else
						{
							metrics.TotalUnitsOfChangeCount += list.Count;
							ulong num = 0uL;
							foreach (UnitOfChange item in list)
							{
								if (item.Location.Min != num)
								{
									throw new CatastrophicBugException("Unit of change analysis output contains non-adjacent ranges");
								}
								num = item.Location.Max;
								IntermediateNode intermediateNode = new IntermediateNode();
								intermediateNode.Signature = item.Signature;
								intermediateNode.Size = item.Location.Length;
								intermediateNode.ChangeFrequency = nodeChangeFrequency;
								string text2 = "";
								AddChild(intermediateNode);
								list2.Add(intermediateNode);
								metrics.NewNodesAdded++;
								intermediateNode.CopyDataInInternal(new BytesRange(data.GetAsAtom(), item.Location), pass + 1, null, nodeChangeFrequency, metrics, config);
								if (Log.IsEnabled(ComponentId.GenericFda, Log.Level.VerboseEx))
								{
									Log.WriteTag(34939808u, ComponentId.GenericFda, Log.Level.VerboseEx, "OGF: ObjectToFilename({0}|{1}), frequency={2}", intermediateNode.ObjectId.ToString(), text2, intermediateNode.ChangeFrequency.ToString());
								}
							}
						}
					}
					else
					{
						base.ChangeFrequency = nodeChangeFrequency;
						Description = "root";
						if (Log.IsEnabled(ComponentId.GenericFda, Log.Level.VerboseEx))
						{
							Log.WriteTag(34939809u, ComponentId.GenericFda, Log.Level.VerboseEx, "OGF: ObjectToFilename({0}|{1}), frequency={2}", base.ObjectId.ToString(), "root", base.ChangeFrequency.ToString());
						}
						metrics.TotalUnitsOfChangeCount += list.Count;
						IList<IntermediateNode> list3 = ChildrenAsType<IntermediateNode>();
						Dictionary<byte[], SingleValueOptimizedList<IntermediateNode>> dictionary = new Dictionary<byte[], SingleValueOptimizedList<IntermediateNode>>(list3.Count, ByteArrayComparer.Instance);
						foreach (IntermediateNode item2 in list3)
						{
							if (item2.Signature != null)
							{
								SingleValueOptimizedList<IntermediateNode> addIfNot = dictionary.GetAddIfNot(item2.Signature);
								addIfNot.Add(item2);
							}
						}
						ulong num2 = 4uL;
						ulong num3 = 0uL;
						foreach (UnitOfChange item3 in list)
						{
							if (item3.Location.Min != num3)
							{
								throw new CatastrophicBugException("Unit of change analysis output contains non-adjacent ranges");
							}
							num3 = item3.Location.Max;
							byte[] array = null;
							if (dictionary.TryGetValue(item3.Signature, out var value))
							{
								IntermediateNode intermediateNode2 = null;
								if (value.Count > 0)
								{
									int num4 = -1;
									foreach (IntermediateNode item4 in value)
									{
										num4++;
										byte[] array2 = null;
										byte[] array3 = null;
										if (flag)
										{
											QuickXorHash.AggregatingFileHash aggregatingFileHash = new QuickXorHash.AggregatingFileHash(160, 11);
											if (item4.CalculateSubtreeDataHash(aggregatingFileHash, 0uL, DataHashComputeOption.ComputeUnhashedNodes, cacheChildrenOffsets: false))
											{
												array2 = aggregatingFileHash.FinalizeHash(item4.Size);
											}
											QuickXorHash quickXorHash = new QuickXorHash(includeLength: false);
											array = quickXorHash.ComputeHash(new StreamFromBytes(new BytesRange(data.GetAsBytes(), item3.Location)));
											QuickXorHash.AggregatingFileHash aggregatingFileHash2 = new QuickXorHash.AggregatingFileHash(160, 11);
											aggregatingFileHash2.ApplyHashOfDataBlock(array, 0uL);
											array3 = aggregatingFileHash2.FinalizeHash(item4.Size);
										}
										if (!flag || (array2 != null && array3 != null && array2.SequenceEqual(array3)))
										{
											intermediateNode2 = item4;
											break;
										}
									}
									if (intermediateNode2 != null)
									{
										value.RemoveAt(num4);
										if (intermediateNode2.Size != item3.Location.Length)
										{
											throw new ErrorExceptionTag(34939810u, ErrorValue.InternalImplementationFailure38);
										}
										list2.Add(intermediateNode2);
										metrics.ExistingSubgraphsMaintained++;
										metrics.ExistingDataMaintained += intermediateNode2.Size;
										continue;
									}
								}
							}
							IntermediateNode intermediateNode3 = new IntermediateNode();
							intermediateNode3.Signature = item3.Signature;
							intermediateNode3.Size = item3.Location.Length;
							string text3;
							unchecked
							{
								intermediateNode3.ChangeFrequency = (ObjectChangeFrequency)checked((int)num2++);
								text3 = "";
								AddChild(intermediateNode3);
								list2.Add(intermediateNode3);
							}
							metrics.NewNodesAdded++;
							if (Log.IsEnabled(ComponentId.GenericFda, Log.Level.VerboseEx))
							{
								Log.WriteTag(34939811u, ComponentId.GenericFda, Log.Level.VerboseEx, "OGF: ObjectToFilename({0}|{1}), frequency={2}", intermediateNode3.ObjectId.ToString(), text3, intermediateNode3.ChangeFrequency.ToString());
							}
							BytesRange bytesRange = new BytesRange(data.GetAsAtom(), item3.Location);
							if (explicitUnitOfChanges == null)
							{
								intermediateNode3.CopyDataInInternal(bytesRange, pass + 1, null, intermediateNode3.ChangeFrequency, metrics, config);
							}
							else
							{
								intermediateNode3.AddFinal(bytesRange, intermediateNode3.ChangeFrequency, metrics);
							}
							if (flag && intermediateNode3.IsFinalIntermediate)
							{
								if (array != null)
								{
									intermediateNode3._dataHash = array;
								}
								else
								{
									intermediateNode3.ComputeDataHash(bytesRange);
								}
							}
						}
						Size = num3;
					}
					UpdateChildren(list2, Enumerable.Empty<CellGraphCellNode>());
				}
			}
		}

		private void AddFinal(Bytes data, ObjectChangeFrequency nodeChangeFrequency, GenericFdaShreddingMetrics metrics)
		{
			List<CellGraphObjectNode> list = new List<CellGraphObjectNode>(1);
			LeafDataNode leafDataNode = new LeafDataNode();
			leafDataNode.ChangeFrequency = nodeChangeFrequency;
			string text = "";
			if (data.Length >= 1048576)
			{
				leafDataNode.ChangeFrequency = ObjectChangeFrequency.Solo;
			}
			IsFinalIntermediate = true;
			leafDataNode.SetData(data);
			list.Add(leafDataNode);
			checked
			{
				metrics.NewDataCopied += leafDataNode.Size;
				if (Log.IsEnabled(ComponentId.GenericFda, Log.Level.VerboseEx))
				{
					Log.WriteTag(36709581u, ComponentId.GenericFda, Log.Level.VerboseEx, "OGF: ObjectToFilename({0}|{1}), frequency={2}", leafDataNode.ObjectId.ToString(), text, leafDataNode.ChangeFrequency.ToString());
				}
				UpdateChildren(list, Enumerable.Empty<CellGraphCellNode>());
			}
		}

		private void ComputeDataHash(Bytes dataForWrite)
		{
			if (!IsFinalIntermediate)
			{
				throw new InvalidOperationException("Only final intermediate nodes have data hashes");
			}
			QuickXorHash quickXorHash = new QuickXorHash(includeLength: false);
			_dataHash = quickXorHash.ComputeHash(new StreamFromBytes(dataForWrite));
		}

		private void CacheChildOffsets()
		{
			IList<IntermediateNode> list = ChildrenAsType<IntermediateNode>();
			List<ulong> childMaxOffsetsCache = GetChildMaxOffsetsCache(createIfNull: true, list.Count);
			checked
			{
				for (int i = childMaxOffsetsCache.Count; i < list.Count; i++)
				{
					IntermediateNode intermediateNode = list[i];
					childMaxOffsetsCache.Add(Range.CreateFromFirstAndSize((i > 0) ? childMaxOffsetsCache[i - 1] : 0, intermediateNode.Size).Max);
				}
			}
		}

		protected override void OnBeforeChildConnect(CellGraphNodeNew child)
		{
			if (!(child is LeafDataNode) && !(child is IntermediateNode) && !(child is MultiSessionUpdateNode))
			{
				throw new ErrorExceptionTag(34939840u, base.TheGraph.SchemaError);
			}
			base.OnBeforeChildConnect(child);
		}

		public override void MarkDirty(DirtyReason dirtyReason)
		{
			base.MarkDirty(dirtyReason);
			InvalidateHash();
		}

		protected override PersistedGraph<BinaryId, CellGraphNodeNew, CellGraphNew, CellGraphCellNode, RootId, CellGraphUpdate>.NodeContents GetContents2()
		{
			return new NodeContents(this);
		}

		protected override void OnLoadNodeState()
		{
			Atom atom = LoadData(PartitionId.Default);
			_size = 0uL;
			_signature = null;
			if (atom.Length == 0)
			{
				return;
			}
			StreamObjectParser streamObjectParser = new StreamObjectParser(atom, 0u);
			if (!streamObjectParser.MoveNext())
			{
				throw new ErrorExceptionTag(34939841u, ErrorValue.FdaSchemaInvalid);
			}
			if (streamObjectParser.TypeIdOfCurrent == 31)
			{
				_isFinalIntermediate = true;
			}
			else
			{
				if (streamObjectParser.TypeIdOfCurrent != 32)
				{
					throw new ErrorExceptionTag(34939842u, ErrorValue.FdaSchemaInvalid);
				}
				_isFinalIntermediate = false;
			}
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			while (streamObjectParser.MoveNext())
			{
				switch (streamObjectParser.TypeIdOfCurrent)
				{
				case 33u:
				{
					if (flag)
					{
						throw new ErrorExceptionTag(34939843u, ErrorValue.FdaSchemaInvalid);
					}
					StreamChunkSignatureSO streamChunkSignatureSO = streamObjectParser.Current<StreamChunkSignatureSO>();
					Signature = streamChunkSignatureSO.Signature;
					flag = true;
					break;
				}
				case 34u:
				{
					if (flag2)
					{
						throw new ErrorExceptionTag(34939844u, ErrorValue.FdaSchemaInvalid);
					}
					StreamChunkSizeSO streamChunkSizeSO = streamObjectParser.Current<StreamChunkSizeSO>();
					Size = streamChunkSizeSO.Size;
					flag2 = true;
					break;
				}
				case 47u:
				{
					if (flag3 || !_isFinalIntermediate)
					{
						throw new ErrorExceptionTag(34939845u, ErrorValue.FdaSchemaInvalid);
					}
					StreamChunkLeafDataHashSO streamChunkLeafDataHashSO = streamObjectParser.Current<StreamChunkLeafDataHashSO>();
					_dataHash = streamChunkLeafDataHashSO.Hash;
					flag3 = true;
					break;
				}
				}
			}
			if (!flag || !flag2)
			{
				throw new ErrorExceptionTag(34939846u, ErrorValue.FdaSchemaInvalid);
			}
			int count = base.Children.Count;
			if (count == 0)
			{
				throw new ErrorExceptionTag(34939847u, ErrorValue.FdaSchemaInvalid);
			}
			if (!_isFinalIntermediate || count == 1)
			{
				return;
			}
			throw new ErrorExceptionTag(34939848u, ErrorValue.FdaSchemaInvalid);
		}

		protected override Atom SaveData()
		{
			if (base.TheGraph.Update.GetNodeData<UpdateData>(this).GenerateNewSignatureOnCommit)
			{
				_signature = Utils.CryptoRandom(12);
			}
			AtomBuilder atomBuilder = new AtomBuilder();
			StreamObjectWriter streamObjectWriter = new StreamObjectWriter(atomBuilder);
			StreamObject streamObject = (_isFinalIntermediate ? ((StreamObject)new StreamChunkLeafDataTypeSO()) : ((StreamObject)new StreamChunkIntermediateTypeSO()));
			streamObjectWriter.Write(streamObject);
			StreamChunkSignatureSO streamChunkSignatureSO = new StreamChunkSignatureSO();
			streamChunkSignatureSO.Signature = Signature;
			StreamChunkSignatureSO streamObject2 = streamChunkSignatureSO;
			streamObjectWriter.WriteSingle(streamObject2);
			StreamChunkSizeSO streamChunkSizeSO = new StreamChunkSizeSO();
			streamChunkSizeSO.Size = Size;
			StreamChunkSizeSO streamObject3 = streamChunkSizeSO;
			streamObjectWriter.WriteSingle(streamObject3);
			if (_isFinalIntermediate)
			{
				if (_dataHash == null && base.TheGraph.TheConfig is Config { ComputeDataHashes: not false })
				{
					LeafDataNode leafDataNode = SingleChild<LeafDataNode>();
					ComputeDataHash(leafDataNode.Data);
				}
				if (_dataHash != null)
				{
					StreamChunkLeafDataHashSO streamChunkLeafDataHashSO = new StreamChunkLeafDataHashSO();
					streamChunkLeafDataHashSO.Hash = _dataHash;
					StreamChunkLeafDataHashSO streamObject4 = streamChunkLeafDataHashSO;
					streamObjectWriter.WriteSingle(streamObject4);
				}
			}
			streamObjectWriter.WriteEnd(streamObject);
			streamObjectWriter.Flush();
			return atomBuilder.FinishBuild();
		}

		public object ToDiagnosticDump()
		{
			DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
			diagnosticDumpTable.AddRow("ObjectId", base.ObjectId);
			diagnosticDumpTable.AddRow("Final Intermediate?", IsFinalIntermediate);
			diagnosticDumpTable.AddRow("File Region Size", Size);
			diagnosticDumpTable.AddRow("Signature", BitConverter.ToString(Signature));
			if (IsFinalIntermediate && _dataHash != null)
			{
				diagnosticDumpTable.AddRow("FileDataHash", BitConverter.ToString(_dataHash));
			}
			return diagnosticDumpTable;
		}

		[Conditional("DEBUG")]
		private void AssertValid()
		{
		}

		private List<ulong> GetChildMaxOffsetsCache(bool createIfNull, int capacity)
		{
			CellGraphCellNode containingCell = GetContainingCell();
			if (_childMaxOffsetsCacheOnlyUseInPropertyAccessor == null || containingCell == null || _childMaxOffsetsCacheChangeCount != containingCell.CellChangeCount)
			{
				if (createIfNull)
				{
					_childMaxOffsetsCacheOnlyUseInPropertyAccessor = new List<ulong>(capacity);
					if (containingCell != null)
					{
						_childMaxOffsetsCacheChangeCount = containingCell.CellChangeCount;
					}
				}
				else
				{
					_childMaxOffsetsCacheOnlyUseInPropertyAccessor = null;
				}
			}
			return _childMaxOffsetsCacheOnlyUseInPropertyAccessor;
		}
	}

	public class LeafDataNode : CellGraphRawDataObjectNode, IDiagnosticDumpable
	{
		public string Description { get; set; }

		public ulong Size => checked((ulong)Data.Length);

		public FormattedString DiagnosticDumpName => "Leaf Node";

		public LeafDataNode()
			: base(GenericFdaObjectId.AllocateLeafOrIntermediateObjectId())
		{
		}

		public LeafDataNode(CellId cellId, CellObject cellObject)
			: base(cellId, cellObject)
		{
		}

		public void SetSize(ulong size)
		{
			SetData(Atom.CreateRepeatedByteAtom(size, 0));
		}

		protected override void OnBeforeChildConnect(CellGraphNodeNew child)
		{
			throw new ErrorExceptionTag(34939849u, base.TheGraph.SchemaError);
		}

		public object ToDiagnosticDump()
		{
			DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
			diagnosticDumpTable.AddRow("ObjectId", base.ObjectId);
			diagnosticDumpTable.AddRow("File Region Size", Size);
			return diagnosticDumpTable;
		}
	}

	private readonly Config _config;

	public GenericFdaCell RootCell => GetRootCell(RootId.Default, RootCellId, (CellGraphNew cellGraph, CellId cellId) => new GenericFdaCell(RootCellId, isLoading: false, _config.ObjectBatchSize), expectSingleRoot: true);

	internal static CellId RootCellId => new CellId(StaticGuids.GenericFdaRootCell1, StaticGuids.GenericFdaRootCell2);

	public GenericFdaGraphNew(CellDataElementGraph dataElementGraph, Config config = null)
		: base(dataElementGraph, GenericFdaNew.SchemaId, new Error(ErrorValue.FdaSchemaInvalid), config)
	{
		_config = config ?? new Config();
	}

	protected override CellGraphCellNode OnLoadCell(CellId cellId)
	{
		if (cellId != RootCellId)
		{
			throw new ErrorExceptionTag(34939786u, ErrorValue.FdaSchemaInvalid);
		}
		return new GenericFdaCell(RootCellId, isLoading: true, _config.ObjectBatchSize);
	}
}
