using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Cobalt.AllMetrics;
using Cobalt.Base;
using Cobalt.Base.Collections;
using Cobalt.Base.IO;
using Cobalt.PerformanceTracing;
using Cobalt.Serialization;
using Cobalt.SerializationElements;
using Cobalt.StreamObjects;
using Cobalt.StreamObjects.GenericFdaGraph.IntermediateNode;

namespace Cobalt;

public class GenericFdaGraph : CellGraph
{
	public new class Config : CellGraph.Config
	{
		public ulong ObjectBatchSize { get; set; }

		public bool ComputeDataHashes { get; set; }

		public bool SingleUseOnFailure
		{
			get
			{
				return base.OpportunisticallyReserveIds;
			}
			set
			{
				base.OpportunisticallyReserveIds = value;
			}
		}

		public Config()
		{
			ObjectBatchSize = 1048576uL;
			ComputeDataHashes = false;
		}
	}

	public class GenericFdaCell : CellNode
	{
		public class IntermediateNodeTraverser
		{
			private readonly Stack<IntermediateNode> _stack = new Stack<IntermediateNode>();

			public IntermediateNodeTraverser(GenericFdaCell root)
			{
				foreach (CellGraphNode child in root.Children)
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
					foreach (CellGraphNode child in intermediateNode.Children)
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

		public GenericFdaCell(CellId cellId, ulong objectBatchSize)
			: base(cellId)
		{
			_objectBatchSize = objectBatchSize;
		}

		public IntermediateNode GetRootObject(RootId rootId)
		{
			return GetRootObjectCreateIfNotFound<IntermediateNode>(rootId, expectSingleRoot: false);
		}

		public void EnsureRootIsIntermediate(RootId rootId)
		{
			IntermediateNode rootObjectCreateIfNotFound = GetRootObjectCreateIfNotFound<IntermediateNode>(rootId, expectSingleRoot: false);
			if (rootObjectCreateIfNotFound != null && rootObjectCreateIfNotFound.IsFinalIntermediate)
			{
				IntermediateNode intermediateNode = base.TheCellGraph.CreateObject<IntermediateNode>();
				intermediateNode.ChangeFrequency = ObjectChangeFrequency.Frequent;
				SetRootObject(rootId, intermediateNode);
				intermediateNode.AddSingleChild(rootObjectCreateIfNotFound);
			}
		}

		public override ObjectNode OnCreateChildNodeForLoad(ObjectNode parent, ObjectId childObjectId, ObjectLoadState objectLoadState)
		{
			if (objectLoadState.GetCountOfCellReferencesForPartition(PartitionId.Default) != 0)
			{
				throw new ErrorExceptionTag(23660323u, ErrorValue.FdaSchemaInvalid);
			}
			if (GenericFdaObjectId.IsNoneLeafOrIntermediateObjectId(childObjectId))
			{
				Atom dataForPartition = objectLoadState.GetDataForPartition(PartitionId.Default);
				if (dataForPartition.Length >= 16 && new ArrayGuid(new CobaltRandomAccessBinaryReader(dataForPartition, 0L).ReadBytes(16)) == StaticGuids.MultiSessionUpdateNodeSignature)
				{
					return new MultiSessionUpdateNode(childObjectId);
				}
			}
			if (objectLoadState.GetCountOfObjectReferencesForPartition(PartitionId.Default) == 0)
			{
				return new LeafDataNode(childObjectId);
			}
			return new IntermediateNode(childObjectId);
		}

		public override bool OnVerifyValidRoot(RootId rootId, ObjectNode objNode)
		{
			return objNode is IntermediateNode;
		}

		public void CalculateFetchObjectBatches()
		{
			List<List<ObjectNode>> list = new List<List<ObjectNode>>();
			List<ObjectNode> list2 = new List<ObjectNode>();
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
					list2 = new List<ObjectNode>();
					num = 0uL;
				}
			}
			while (intermediateNode != null);
			SetObjectFetchBatches(list);
		}
	}

	public class MultiSessionUpdateNode : BasicObjectNode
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

		public MultiSessionUpdateNode(ObjectId objectId)
			: base(objectId)
		{
		}

		public override void OnSaveObject(ObjectSaveState objectSaveState)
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
			objectSaveState.SetDataForPartition(PartitionId.Default, atomBuilder.FinishBuild());
		}

		public override void OnLoadObject(ObjectLoadState objectLoadState)
		{
			MultiSessionObjectNodeElement multiSessionObjectNodeElement = MultiSessionObjectNodeElement.Read(StaticGuids.MultiSessionUpdateNodeSignature, objectLoadState.GetDataForPartition(PartitionId.Default));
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
			SetDirty();
			Atom atom = Atom.CreateFromStream(new StreamFromBytes(data));
			_pendingData = Atom.CreateFromAtoms(_pendingData, atom);
			IsPendingDataComplete = dataComplete;
			HashSet<IntermediateNode> multiSessionChildren = new HashSet<IntermediateNode>(base.Children.OfType<IntermediateNode>());
			if (base.Parents.Count != 1)
			{
				throw new ErrorExceptionTag(23660352u, ErrorValue.FdaSchemaInvalid);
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
			if (Flight.IsActive(3718))
			{
				while (TryAddChildForNextChunk(dictionary))
				{
				}
			}
			else
			{
				while (TryAddChildForNextChunkDeprecated(dictionary))
				{
				}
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
					throw new ErrorExceptionTag(23660353u, ErrorValue.InternalImplementationFailure40);
				}
				CobaltStream cobaltStream = new CobaltStreamFromAtom(_pendingData, num);
				if (Flight.IsActive(3718) && _analyzer == null)
				{
					_analyzer = (ZipUnitOfChangeAnalyzer.IsZipFileFormat(cobaltStream) ? ((UnitOfChangeAnalyzer)new ZipIncrementalAnalyzer(new UnitOfChangeAnalysis.Config())) : ((UnitOfChangeAnalyzer)new FixedChunkAnalyzer(new UnitOfChangeAnalysis.Config())));
				}
				FindNextChunkResult findNextChunkResult = _analyzer.FindNextChunk(cobaltStream, IsPendingDataComplete);
				ulong num2 = (ulong)cobaltStream.LogicalPosition;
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
					ObjectNode objectNode = FinalizeCurrentChunk(metrics);
					ulong num3 = 0uL;
					if (objectNode is LeafDataNode)
					{
						num3 = ((LeafDataNode)objectNode).Size;
					}
					bool flag = base.Parents.Count == 1;
					if (objectNode is LeafDataNode && (flag || base.Children.Any((CellGraphNode c) => c is LeafDataNode || c is IntermediateNode) || !foundChunkResult.IsLastChunk))
					{
						LeafDataNode leafDataNode = objectNode as LeafDataNode;
						IntermediateNode intermediateNode = new IntermediateNode(GenericFdaObjectId.AllocateLeafOrIntermediateObjectId());
						intermediateNode.AddSingleLeaf(leafDataNode);
						objectNode = intermediateNode;
					}
					if (objectNode is IntermediateNode intermediateNode2)
					{
						intermediateNode2.Signature = foundChunkResult.Signature;
						if (((GenericFdaGraph)base.TheGraph).TheConfig is Config { ComputeDataHashes: not false } && intermediateNode2.IsFinalIntermediate)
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
							throw new ErrorExceptionTag(23660354u, ErrorValue.InternalImplementationFailure38);
						}
						AddChild(intermediateNode3);
						MetricsForIncremental.ExistingSubgraphsMaintained++;
						MetricsForIncremental.ExistingDataMaintained += intermediateNode3.Size;
					}
					else
					{
						AddChild(objectNode);
						MetricsForIncremental.NewNodesAdded++;
						MetricsForIncremental.NewDataCopied += num3;
						if (Log.IsEnabled(ComponentId.GenericFda, Log.Level.VerboseEx))
						{
							Log.WriteTag(23660355u, ComponentId.GenericFda, Log.Level.VerboseEx, "OGF: ObjectToFilename({0}), frequency={1}", objectNode.ObjectId, objectNode.ChangeFrequency.ToString());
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
				if (findNextChunkResult is NotSupportedFormatResult)
				{
					_analyzer = new FixedChunkAnalyzer(new UnitOfChangeAnalysis.Config(), (long)_analysisInPendingDataStreamPostitionStart);
					return true;
				}
				throw new NotSupportedException();
			}
		}

		private bool TryAddChildForNextChunkDeprecated(Dictionary<byte[], SingleValueOptimizedList<IntermediateNode>> signatureToExisitingNodes)
		{
			checked
			{
				long num = (long)_analysisInPendingDataStreamPostitionStart - (long)_pendingDataStreamPostitionStart;
				if (num < 0 || num > _pendingData.Length)
				{
					throw new ErrorExceptionTag(36975311u, ErrorValue.InternalImplementationFailure40);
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
					ObjectNode objectNode = FinalizeCurrentChunk(metrics);
					ulong num3 = 0uL;
					if (objectNode is LeafDataNode)
					{
						num3 = ((LeafDataNode)objectNode).Size;
					}
					bool flag = base.Parents.Count == 1;
					if (objectNode is LeafDataNode && (flag || base.Children.Any((CellGraphNode c) => c is LeafDataNode || c is IntermediateNode) || !foundChunkResult.IsLastChunk))
					{
						LeafDataNode leafDataNode = objectNode as LeafDataNode;
						IntermediateNode intermediateNode = new IntermediateNode(GenericFdaObjectId.AllocateLeafOrIntermediateObjectId());
						intermediateNode.AddSingleLeaf(leafDataNode);
						objectNode = intermediateNode;
					}
					if (objectNode is IntermediateNode intermediateNode2)
					{
						intermediateNode2.Signature = foundChunkResult.Signature;
						if (((GenericFdaGraph)base.TheGraph).TheConfig is Config { ComputeDataHashes: not false })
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
							throw new ErrorExceptionTag(36975312u, ErrorValue.InternalImplementationFailure38);
						}
						AddChild(intermediateNode3);
						MetricsForIncremental.ExistingSubgraphsMaintained++;
						MetricsForIncremental.ExistingDataMaintained += intermediateNode3.Size;
					}
					else
					{
						AddChild(objectNode);
						MetricsForIncremental.NewNodesAdded++;
						MetricsForIncremental.NewDataCopied += num3;
						if (Log.IsEnabled(ComponentId.GenericFda, Log.Level.VerboseEx))
						{
							Log.WriteTag(36975313u, ComponentId.GenericFda, Log.Level.VerboseEx, "OGF: ObjectToFilename({0}), frequency={1}", objectNode.ObjectId, objectNode.ChangeFrequency.ToString());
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

		private ObjectNode FinalizeCurrentChunk(GenericFdaShreddingMetrics metrics)
		{
			if (_currentChunkLocation.IsNil)
			{
				throw new InvalidOperationException();
			}
			IntermediateNode pendingChild = GetPendingChild();
			ObjectNode result;
			if (pendingChild != null)
			{
				pendingChild.CommitMultiSessionCopy(ArrayGuid.Empty, metrics);
				DisconnectChild(pendingChild);
				result = pendingChild;
			}
			else
			{
				LeafDataNode leafDataNode = new LeafDataNode(GenericFdaObjectId.AllocateLeafOrIntermediateObjectId());
				leafDataNode.SetSize(_currentChunkLocation.Length);
				RemoveDataFromPending(_currentChunkLocation).CopyTo(leafDataNode.DataForWrite);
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
			if (ChildObjects.LastOrDefault() is IntermediateNode { IsMultiSessionPending: not false } intermediateNode)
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
			IntermediateNode intermediateNode2 = new IntermediateNode(GenericFdaObjectId.AllocateLeafOrIntermediateObjectId());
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

	public class IntermediateNode : BasicObjectNode, IDiagnosticDumpable
	{
		private List<ulong> _childMaxOffsetsCacheOnlyUseInPropertyAccessor;

		private int _childMaxOffsetsCacheChangeCount;

		private Tuple<Range, LeafDataNode> _lastLookupCacheOnlyUseInPropertyAccessor;

		private int _lastLookupCacheCellChangeCount;

		private ulong _size;

		private byte[] _signature;

		private bool _isFinalIntermediate;

		private bool _generateNewSignatureOnCommit;

		private byte[] _dataHash;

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
					_size = value;
					SetDirty();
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
				_signature = value;
				SetDirty();
			}
		}

		public bool GenerateNewSignatureOnCommit
		{
			get
			{
				return _generateNewSignatureOnCommit;
			}
			set
			{
				if (value)
				{
					EnsureLoaded();
					_generateNewSignatureOnCommit = true;
					SetDirty();
				}
				else
				{
					_generateNewSignatureOnCommit = false;
				}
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
				_isFinalIntermediate = value;
				SetDirty();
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
				CellNode parentCell = base.ParentCell;
				if (parentCell == null || parentCell.CellChangeCount != _lastLookupCacheCellChangeCount)
				{
					return null;
				}
				return _lastLookupCacheOnlyUseInPropertyAccessor;
			}
			set
			{
				if (base.ParentCell != null)
				{
					_lastLookupCacheOnlyUseInPropertyAccessor = value;
					_lastLookupCacheCellChangeCount = base.ParentCell.CellChangeCount;
				}
			}
		}

		public IntermediateNode(ObjectId objectId)
			: base(objectId)
		{
			SetDelayLoad();
		}

		public bool CalculateSubtreeDataHash(QuickXorHash.AggregatingFileHash fileHash, ulong absoluteOffset, DataHashComputeOption dataHashCompute = DataHashComputeOption.ComputeNothing, bool cacheChildrenOffsets = true, DataHashingMetrics hashingMetrics = null)
		{
			checked
			{
				using (ComponentTracer.Create(ComponentId.GenericFda, Log.Level.Verbose, "CalculateSubtreeDataHash", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\Fda\\GenericFda.cs", 2352))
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

		public void GetCachedHashErrors(List<GenericFdaStream.XorHashError> errors, ulong position)
		{
			EnsureLoaded();
			if (IsFinalIntermediate)
			{
				LeafDataNode leafDataNode = SingleChild<LeafDataNode>();
				QuickXorHash quickXorHash = new QuickXorHash(includeLength: false);
				byte[] array = quickXorHash.ComputeHash(new StreamFromBytes(leafDataNode.DataForRead));
				if (_dataHash != null && !array.SequenceEqual(_dataHash))
				{
					errors.Add(new GenericFdaStream.XorHashError(base.ObjectId, position, _dataHash, array));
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
				if (dataHashCompute == DataHashComputeOption.RecomputeEverything || (dataHashCompute == DataHashComputeOption.ComputeUnhashedNodes && _dataHash == null) || (dataHashCompute == DataHashComputeOption.ComputeUnhashedNodesThatAreAlreadyLoaded && _dataHash == null && leafDataNode.PersistedObjectLoadState != null && !leafDataNode.PersistedObjectLoadState.HasIncompleteState) || (dataHashCompute == DataHashComputeOption.RecomputeIfLoadedOrUnhashed && (_dataHash == null || (leafDataNode.PersistedObjectLoadState != null && !leafDataNode.PersistedObjectLoadState.HasIncompleteState))))
				{
					Log.WriteTag(23660356u, ComponentId.FileHashing, Log.Level.Verbose, "Hashing data for leaf node OID={0} of intermediate node OID={1}", leafDataNode.ObjectId, base.ObjectId);
					SetDirty();
					ComputeDataHash(leafDataNode.DataForRead);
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
						GenerateNewSignatureOnCommit = true;
					}
					leafDataNode = leafDataNode2;
					leafNodeAbsoluteRange = range;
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
						GenerateNewSignatureOnCommit = true;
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
				LeafDataNode leafDataNode = base.TheCellGraph.CreateObject<LeafDataNode>();
				leafDataNode.SetSize(size);
				IsFinalIntermediate = true;
				AddChild(leafDataNode);
			}
			else
			{
				IntermediateNode intermediateNode = base.TheCellGraph.CreateObject<IntermediateNode>();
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
			if (CountOfChildObjects > 0)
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
					UpdateChildren(list, Enumerable.Empty<CellNode>());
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
			if (!Flight.IsActive(3718) && analyzer == null)
			{
				throw new ArgumentNullException();
			}
			if (TheMultiSessionUpdateNode != null && TheMultiSessionUpdateNode.SessionId != sessionId)
			{
				if (!forcePrempt && !TheMultiSessionUpdateNode.HasSessionExpired)
				{
					throw new ErrorExceptionTag(23660358u, ErrorValue.StreamUpdateSessionAlreadyInProgress);
				}
				DisconnectChildrenOfType(typeof(MultiSessionUpdateNode));
			}
			if (TheMultiSessionUpdateNode == null)
			{
				MultiSessionUpdateNode objectNode = new MultiSessionUpdateNode(sessionId, analyzer);
				AddChild(objectNode);
			}
		}

		public void CommitMultiSessionCopy(ArrayGuid sessionId, GenericFdaShreddingMetrics metrics)
		{
			EnsureLoaded();
			if (TheMultiSessionUpdateNode == null || TheMultiSessionUpdateNode.SessionId != sessionId)
			{
				throw new ErrorExceptionTag(23660359u, ErrorValue.StreamUpdateSessionNotFound);
			}
			TheMultiSessionUpdateNode.AppendData(Atom.Empty, dataComplete: true);
			if (!TheMultiSessionUpdateNode.IsFinished)
			{
				throw new ErrorExceptionTag(23660360u, ErrorValue.InternalImplementationFailure39);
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
					metrics.FirstLevelUnitsOfChange = TheMultiSessionUpdateNode.CountOfChildObjects;
				}
				Dictionary<IntermediateNode, Tuple<bool, byte[]>> dictionary = TheMultiSessionUpdateNode.ChildObjects.OfType<IntermediateNode>().ToDictionary((IntermediateNode x) => x, (IntermediateNode x) => new Tuple<bool, byte[]>(x.IsDirty, x.HashIfPresentAndLoaded));
				UpdateChildren(TheMultiSessionUpdateNode.ChildObjects, Enumerable.Empty<CellNode>());
				foreach (IntermediateNode item in ChildObjects.OfType<IntermediateNode>())
				{
					if (!dictionary.TryGetValue(item, out var value))
					{
						throw new ErrorExceptionTag(23660361u, ErrorValue.InternalImplementationFailure44);
					}
					if (value.Item2 != null)
					{
						item.RestoreHashInternal(value.Item2);
					}
					if (!value.Item1)
					{
						item.ClearDirtyInternal();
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
				throw new ErrorExceptionTag(23660362u, ErrorValue.StreamUpdateSessionNotFound);
			}
			DisconnectChildrenOfType(typeof(MultiSessionUpdateNode));
		}

		public void AddToMultiSessionCopy(ArrayGuid sessionId, Range streamRange, Atom data)
		{
			EnsureLoaded();
			if (TheMultiSessionUpdateNode == null || TheMultiSessionUpdateNode.SessionId != sessionId)
			{
				throw new ErrorExceptionTag(23660363u, ErrorValue.StreamUpdateSessionNotFound);
			}
			Atom data2 = data;
			checked
			{
				if (!streamRange.IsNil)
				{
					Range range = Range.CreateFromFirstAndSize(0, TheMultiSessionUpdateNode.GetLength());
					if (streamRange.Length != (ulong)data.Length)
					{
						throw new ErrorExceptionTag(23660364u, ErrorValue.InvalidArgument);
					}
					if (streamRange.Min > range.Max)
					{
						throw new ErrorExceptionTag(23660365u, ErrorValue.CannotAddDataNonContiguousData);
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
				throw new ErrorExceptionTag(23660366u, ErrorValue.StreamUpdateSessionNotFound);
			}
			if (TheMultiSessionUpdateNode.ExpectedFinalLength.HasValue)
			{
				if (expectedFinalLength.HasValue && expectedFinalLength != TheMultiSessionUpdateNode.ExpectedFinalLength)
				{
					throw new ErrorExceptionTag(23660367u, ErrorValue.StreamUpdateSessionLengthMismatch);
				}
			}
			else
			{
				TheMultiSessionUpdateNode.ExpectedFinalLength = expectedFinalLength;
			}
		}

		private void CopyDataInInternal(Bytes data, int pass, IList<UnitOfChange> explicitUnitOfChanges, ObjectChangeFrequency nodeChangeFrequency, GenericFdaShreddingMetrics metrics, UnitOfChangeAnalysis.Config config)
		{
			checked
			{
				using (ComponentTracer.Create(ComponentId.GenericFda, Log.Level.Verbose, "CopyDataInInternal", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\Fda\\GenericFda.cs", 3028))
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
					IList<UnitOfChange> list = explicitUnitOfChanges ?? UnitOfChangeAnalysis.Analyze(data, pass, config);
					if (data.Length > 0 && list.Count == 0)
					{
						throw new CatastrophicBugException("Unit of change analyzer failed to return any units of change");
					}
					if (pass == 1)
					{
						metrics.FirstLevelUnitsOfChange = list.Count;
						metrics.PreviousFileSize = Size;
						metrics.NewFileSize = (ulong)data.Length;
					}
					bool flag = ((GenericFdaGraph)base.TheGraph).TheConfig is Config config2 && config2.ComputeDataHashes;
					List<ObjectNode> list2 = new List<ObjectNode>(list.Count);
					if (pass > 1)
					{
						if (list.Count == 1)
						{
							if (list[0].Location.Length != (ulong)data.Length)
							{
								throw new ErrorExceptionTag(23660369u, ErrorValue.InternalImplementationFailure29, "Unit of change analysis returned inconsistent chunks based on input");
							}
							LeafDataNode leafDataNode = base.TheCellGraph.CreateObject<LeafDataNode>();
							leafDataNode.ChangeFrequency = nodeChangeFrequency;
							string text = "";
							if (list[0].Location.Length >= 1048576)
							{
								leafDataNode.ChangeFrequency = ObjectChangeFrequency.Solo;
							}
							IsFinalIntermediate = true;
							leafDataNode.WriteData(data);
							list2.Add(leafDataNode);
							metrics.NewDataCopied += leafDataNode.Size;
							if (Log.IsEnabled(ComponentId.GenericFda, Log.Level.VerboseEx))
							{
								Log.WriteTag(23660370u, ComponentId.GenericFda, Log.Level.VerboseEx, "OGF: ObjectToFilename({0}|{1}), frequency={2}", leafDataNode.ObjectId.ToString(), text, leafDataNode.ChangeFrequency.ToString());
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
								IntermediateNode intermediateNode = base.TheCellGraph.CreateObject<IntermediateNode>();
								intermediateNode.Signature = item.Signature;
								intermediateNode.Size = item.Location.Length;
								intermediateNode.ChangeFrequency = nodeChangeFrequency;
								string text2 = "";
								AddChild(intermediateNode);
								list2.Add(intermediateNode);
								metrics.NewNodesAdded++;
								intermediateNode.CopyDataInInternal(new BytesRange(data, item.Location), pass + 1, null, nodeChangeFrequency, metrics, config);
								if (Log.IsEnabled(ComponentId.GenericFda, Log.Level.VerboseEx))
								{
									Log.WriteTag(23660371u, ComponentId.GenericFda, Log.Level.VerboseEx, "OGF: ObjectToFilename({0}|{1}), frequency={2}", intermediateNode.ObjectId.ToString(), text2, intermediateNode.ChangeFrequency.ToString());
								}
							}
						}
					}
					else
					{
						base.ChangeFrequency = nodeChangeFrequency;
						base.Description = "root";
						if (Log.IsEnabled(ComponentId.GenericFda, Log.Level.VerboseEx))
						{
							Log.WriteTag(23660372u, ComponentId.GenericFda, Log.Level.VerboseEx, "OGF: ObjectToFilename({0}|{1}), frequency={2}", base.ObjectId.ToString(), "root", base.ChangeFrequency.ToString());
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
											array = quickXorHash.ComputeHash(new StreamFromBytes(new BytesRange(data, item3.Location)));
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
											throw new ErrorExceptionTag(23660373u, ErrorValue.InternalImplementationFailure38);
										}
										list2.Add(intermediateNode2);
										metrics.ExistingSubgraphsMaintained++;
										metrics.ExistingDataMaintained += intermediateNode2.Size;
										continue;
									}
								}
							}
							IntermediateNode intermediateNode3 = base.TheCellGraph.CreateObject<IntermediateNode>();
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
								Log.WriteTag(23660374u, ComponentId.GenericFda, Log.Level.VerboseEx, "OGF: ObjectToFilename({0}|{1}), frequency={2}", intermediateNode3.ObjectId.ToString(), text3, intermediateNode3.ChangeFrequency.ToString());
							}
							BytesRange bytesRange = new BytesRange(data, item3.Location);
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
					UpdateChildren(list2, Enumerable.Empty<CellNode>());
				}
			}
		}

		private void AddFinal(Bytes data, ObjectChangeFrequency nodeChangeFrequency, GenericFdaShreddingMetrics metrics)
		{
			List<ObjectNode> list = new List<ObjectNode>(1);
			LeafDataNode leafDataNode = base.TheCellGraph.CreateObject<LeafDataNode>();
			leafDataNode.ChangeFrequency = nodeChangeFrequency;
			string text = "";
			if (data.Length >= 1048576)
			{
				leafDataNode.ChangeFrequency = ObjectChangeFrequency.Solo;
			}
			IsFinalIntermediate = true;
			leafDataNode.WriteData(data);
			list.Add(leafDataNode);
			checked
			{
				metrics.NewDataCopied += leafDataNode.Size;
				if (Log.IsEnabled(ComponentId.GenericFda, Log.Level.VerboseEx))
				{
					Log.WriteTag(36709580u, ComponentId.GenericFda, Log.Level.VerboseEx, "OGF: ObjectToFilename({0}|{1}), frequency={2}", leafDataNode.ObjectId.ToString(), text, leafDataNode.ChangeFrequency.ToString());
				}
				UpdateChildren(list, Enumerable.Empty<CellNode>());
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

		public override bool OnIsOkChild(CellGraphNode node)
		{
			if (!(node is LeafDataNode) && !(node is IntermediateNode))
			{
				return node is MultiSessionUpdateNode;
			}
			return true;
		}

		public override void SetDirty()
		{
			if (!base.IsDirty)
			{
				InvalidateHash();
			}
			base.SetDirty();
		}

		public override void OnLoadObject(ObjectLoadState objectLoadState)
		{
			Atom atom = ((base.PersistedObjectLoadState != null) ? base.PersistedObjectLoadState.GetDataForPartition(PartitionId.Default) : Atom.Empty);
			_size = 0uL;
			_signature = null;
			if (atom.Length == 0)
			{
				return;
			}
			StreamObjectParser streamObjectParser = new StreamObjectParser(atom, 0u);
			if (!streamObjectParser.MoveNext())
			{
				throw new ErrorExceptionTag(23660375u, ErrorValue.FdaSchemaInvalid);
			}
			if (streamObjectParser.TypeIdOfCurrent == 31)
			{
				_isFinalIntermediate = true;
			}
			else
			{
				if (streamObjectParser.TypeIdOfCurrent != 32)
				{
					throw new ErrorExceptionTag(23660376u, ErrorValue.FdaSchemaInvalid);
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
						throw new ErrorExceptionTag(23660377u, ErrorValue.FdaSchemaInvalid);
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
						throw new ErrorExceptionTag(23660378u, ErrorValue.FdaSchemaInvalid);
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
						throw new ErrorExceptionTag(23660379u, ErrorValue.FdaSchemaInvalid);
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
				throw new ErrorExceptionTag(23660380u, ErrorValue.FdaSchemaInvalid);
			}
			int count = base.Children.Count;
			if (count == 0)
			{
				throw new ErrorExceptionTag(23660381u, ErrorValue.FdaSchemaInvalid);
			}
			if (!_isFinalIntermediate || count == 1)
			{
				return;
			}
			throw new ErrorExceptionTag(23660382u, ErrorValue.FdaSchemaInvalid);
		}

		public override void OnSaveObject(ObjectSaveState objectSaveState)
		{
			if (_generateNewSignatureOnCommit)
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
				if (_dataHash == null && (base.TheGraph as GenericFdaGraph).TheConfig is Config { ComputeDataHashes: not false })
				{
					LeafDataNode leafDataNode = SingleChild<LeafDataNode>();
					ComputeDataHash(leafDataNode.IsDirty ? leafDataNode.DataForWrite : leafDataNode.DataForRead);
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
			objectSaveState.SetDataForPartition(PartitionId.Default, atomBuilder.FinishBuild());
		}

		public override void OnClearDirtyState()
		{
			_generateNewSignatureOnCommit = false;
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
			CellNode parentCell = base.ParentCell;
			if (_childMaxOffsetsCacheOnlyUseInPropertyAccessor == null || parentCell == null || _childMaxOffsetsCacheChangeCount != parentCell.CellChangeCount)
			{
				if (createIfNull)
				{
					_childMaxOffsetsCacheOnlyUseInPropertyAccessor = new List<ulong>(capacity);
					if (parentCell != null)
					{
						_childMaxOffsetsCacheChangeCount = parentCell.CellChangeCount;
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

	public class LeafDataNode : BinaryObjectNode, IDiagnosticDumpable
	{
		public ulong Size => checked((ulong)base.DataForRead.Length);

		public FormattedString DiagnosticDumpName => "Leaf Node";

		public LeafDataNode(ObjectId objectId)
			: base(objectId)
		{
		}

		public override bool OnIsOkChild(CellGraphNode node)
		{
			return false;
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

	public GenericFdaCell RootCell => base.Root.GetRootCell(RootId.Default, RootCellId, (CellGraph cellGraph, CellId cellId) => new GenericFdaCell(RootCellId, _config.ObjectBatchSize), expectSingleRoot: true);

	internal static CellId RootCellId => new CellId(StaticGuids.GenericFdaRootCell1, StaticGuids.GenericFdaRootCell2);

	public GenericFdaGraph(ICobaltGraphEndpoint endpoint, FilePartitionId partitionId, Config config = null)
		: base(endpoint, GenericFda.SchemaId, new Error(ErrorValue.FdaSchemaInvalid), config, newGraph: false, partitionId)
	{
		_config = config ?? new Config();
	}

	public GenericFdaGraph(ICobaltGraphEndpoint endpoint, Config config = null)
		: this(endpoint, FilePartitionId.Content, config)
	{
	}

	public GenericFdaGraph(DataElementGraph dataElementGraph, Config config = null)
		: base(dataElementGraph, GenericFda.SchemaId, new Error(ErrorValue.FdaSchemaInvalid), config)
	{
		_config = config ?? new Config();
	}

	protected override CellNode OnInstantiateRootCell(RootAndCellId rootAndCellId)
	{
		if (rootAndCellId.RootId != RootId.Default || rootAndCellId.CellId != RootCellId)
		{
			throw new ErrorExceptionTag(23660322u, ErrorValue.FdaSchemaInvalid);
		}
		return new GenericFdaCell(RootCellId, _config.ObjectBatchSize);
	}
}
