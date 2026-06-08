using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Cobalt.AllMetrics;
using Cobalt.Base;
using Cobalt.Base.Graphing;
using Cobalt.Base.IO;
using Cobalt.BlobStorage;
using Cobalt.PerformanceTracing;
using Cobalt.StreamStorage;

namespace Cobalt;

public class GenericFdaStreamNew : SmartSizingBytesBase, IDiagnosticDumpable
{
	public class XorHashError : IDiagnosticDumpable
	{
		public ObjectId ObjectId { get; private set; }

		public ulong Offset { get; private set; }

		public byte[] StoredHash { get; private set; }

		public byte[] ComputedHash { get; private set; }

		public FormattedString DiagnosticDumpName => "XorHashError";

		public XorHashError(ObjectId objectId, ulong offset, byte[] storedHash, byte[] computedHash)
		{
			ObjectId = objectId;
			Offset = offset;
			StoredHash = storedHash;
			ComputedHash = computedHash;
		}

		public object ToDiagnosticDump()
		{
			DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
			diagnosticDumpTable.AddRow("ObjectId", ObjectId);
			diagnosticDumpTable.AddRow("Offset", Offset);
			diagnosticDumpTable.AddRow("StoredHash (binary)", new BytesDump(StoredHash, readAll: true));
			diagnosticDumpTable.AddRow("StoredHash (base64)", Convert.ToBase64String(StoredHash));
			diagnosticDumpTable.AddRow("ComputedHash (binary)", new BytesDump(ComputedHash, readAll: true));
			diagnosticDumpTable.AddRow("ComputedHash (base64)", Convert.ToBase64String(ComputedHash));
			return diagnosticDumpTable;
		}
	}

	private class DataReader : Atom
	{
		private readonly GenericFdaStreamNew _genericFdaStream;

		public override long Length
		{
			get
			{
				using (ComponentTracer.Create(ComponentId.GenericFda, "Length", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\Fda\\GenericFdaNew.cs", 1198))
				{
					return (_genericFdaStream.RootNode != null) ? checked((long)_genericFdaStream.RootNode.Size) : 0;
				}
			}
		}

		public DataReader(GenericFdaStreamNew genericFdaStream)
		{
			_genericFdaStream = genericFdaStream;
		}

		public override int Read(Range rangeToRead, byte[] buffer, int offset)
		{
			using (ComponentTracer.Create(ComponentId.GenericFda, Log.Level.VerboseEx, "Read", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\Fda\\GenericFdaNew.cs", 1166))
			{
				if (_genericFdaStream.RootNode == null || rangeToRead.Length == 0 || rangeToRead.Max > _genericFdaStream.RootNode.Size)
				{
					throw new CatastrophicBugException("OnReadFromBackingStore must only be invoked for known data");
				}
				_genericFdaStream.RootNode.FindData(rangeToRead, 0uL, regenerateNodeSignatures: false, out var leafDataNode, out var leafNodeAbsoluteRange);
				if (leafDataNode == null)
				{
					throw new ErrorExceptionTag(34939785u, ErrorValue.FdaSchemaInvalid, "FindData must find a leaf node");
				}
				Range range = Range.Intersection(leafNodeAbsoluteRange, rangeToRead);
				return checked(leafDataNode.Data.Read((long)(range.Min - leafNodeAbsoluteRange.Min), buffer, offset, (int)range.Length));
			}
		}
	}

	private Range _lastRead;

	private StreamStorageOperationResult _readOperation;

	private readonly GenericFdaNew _genericFda;

	private readonly RootId _rootId;

	private bool _haveAccessedRoot;

	public ExtendedGuid StreamId => _rootId.Value;

	public GenericFdaNew TheGenericFda => _genericFda;

	public bool IsMultiSessionPending
	{
		get
		{
			_genericFda.Refresh(onlyIfFirstTime: true, allowSchemaChange: true);
			if (RootNode != null)
			{
				return RootNode.IsMultiSessionPending;
			}
			return false;
		}
	}

	public ArrayGuid MultiSessionId
	{
		get
		{
			_genericFda.Refresh(onlyIfFirstTime: true, allowSchemaChange: true);
			if (RootNode == null)
			{
				return ArrayGuid.Empty;
			}
			return RootNode.MultiSessionId;
		}
	}

	public ulong MultiSessionLength
	{
		get
		{
			_genericFda.Refresh(onlyIfFirstTime: true, allowSchemaChange: true);
			if (RootNode == null)
			{
				return 0uL;
			}
			return RootNode.MultiSessionSize;
		}
	}

	public ulong? MultiSessionExpectedFinalLength
	{
		get
		{
			_genericFda.Refresh(onlyIfFirstTime: true, allowSchemaChange: true);
			if (RootNode == null)
			{
				return 0uL;
			}
			return RootNode.MultiSessionExpectedFinalLength;
		}
	}

	public DateTime MultiSessionExpirationDateTime
	{
		get
		{
			_genericFda.Refresh(onlyIfFirstTime: true, allowSchemaChange: true);
			if (RootNode == null)
			{
				return DateTime.MinValue;
			}
			return RootNode.MultiSessionExpirationDateTime;
		}
	}

	public override bool CanRead => true;

	public override bool CanWrite => true;

	public FormattedString DiagnosticDumpName => string.Format("Stream: {0}", (StreamId == GenericFdaNew.ContentStreamId) ? "Content" : $"StreamId: {StreamId}");

	private GenericFdaGraphNew.GenericFdaCell RootCell => _genericFda.RootCell;

	private GenericFdaGraphNew.IntermediateNode RootNode
	{
		get
		{
			_haveAccessedRoot = true;
			return RootCell.GetRoot(_rootId);
		}
	}

	private GenericFdaGraphNew.IntermediateNode RootNodeCreateIfNotFound
	{
		get
		{
			_haveAccessedRoot = true;
			return RootCell.GetRootCreateIfNotFound(_rootId);
		}
	}

	public GenericFdaStreamNew(GenericFdaNew genericFda, ExtendedGuid streamId)
	{
		genericFda.AddStream(this);
		_genericFda = genericFda;
		_rootId = new RootId(streamId);
	}

	public void CopyFrom(Bytes data, out GenericFdaShreddingMetrics metrics, UnitOfChangeAnalysis.Config config = null)
	{
		if (data == null)
		{
			throw new ArgumentNullException("data");
		}
		using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.GenericFda, Log.Level.Verbose, "GenericFdaStream.CopyFrom ({0} bytes)", data.Length.ToString(CultureInfo.InvariantCulture)))
		{
			_genericFda.Refresh(onlyIfFirstTime: true, allowSchemaChange: true);
			RootCell.EnsureRootIsIntermediate(_rootId);
			RootNodeCreateIfNotFound.CopyDataIn(data, out metrics, config);
			SetLengthInternal(checked((ulong)data.Length));
		}
	}

	public void CopyFrom(Bytes data, IList<UnitOfChange> unitOfChanges)
	{
		using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.GenericFda, Log.Level.Verbose, "GenericFdaStream.CopyFrom ({0} bytes)", data.Length.ToString(CultureInfo.InvariantCulture)))
		{
			_genericFda.Refresh(onlyIfFirstTime: true, allowSchemaChange: true);
			RootCell.EnsureRootIsIntermediate(_rootId);
			RootNode.CopyDataIn(data, unitOfChanges);
			SetLengthInternal(checked((ulong)data.Length));
		}
	}

	public void CopyFrom(Bytes data, UnitOfChangeAnalysis.Config config = null)
	{
		CopyFrom(data, out var _, config);
	}

	public void StartMultiSessionCopy(ArrayGuid sessionId, UnitOfChangeAnalyzer analyzer = null)
	{
		using (ComponentTracer.Create(ComponentId.GenericFda, Log.Level.Verbose, "StartMultiSessionCopy", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\Fda\\GenericFdaNew.cs", 588))
		{
			_genericFda.Refresh(onlyIfFirstTime: true, allowSchemaChange: true);
			RootCell.EnsureRootIsIntermediate(_rootId);
			RootNodeCreateIfNotFound.StartMultiSessionCopy(sessionId, analyzer ?? new RootAnalyzer());
		}
	}

	public void CommitMultiSessionCopy(ArrayGuid sessionId, GenericFdaShreddingMetrics metrics = null)
	{
		using (ComponentTracer.Create(ComponentId.GenericFda, Log.Level.Verbose, "CommitMultiSessionCopy", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\Fda\\GenericFdaNew.cs", 606))
		{
			_genericFda.Refresh(onlyIfFirstTime: true, allowSchemaChange: true);
			RootCell.EnsureRootIsIntermediate(_rootId);
			RootNodeCreateIfNotFound.CommitMultiSessionCopy(sessionId, metrics);
		}
	}

	public void AbortMultiSessionCopy(ArrayGuid sessionId)
	{
		using (ComponentTracer.Create(ComponentId.GenericFda, Log.Level.Verbose, "AbortMultiSessionCopy", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\Fda\\GenericFdaNew.cs", 621))
		{
			_genericFda.Refresh(onlyIfFirstTime: true, allowSchemaChange: true);
			RootCell.EnsureRootIsIntermediate(_rootId);
			RootNodeCreateIfNotFound.AbortMultiSessionCopy(sessionId);
		}
	}

	public void AddToMultiSessionCopy(ArrayGuid sessionId, Range streamRange, Atom data, ulong? expectedFinalLength)
	{
		if (data == null)
		{
			throw new ArgumentNullException("data");
		}
		using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.GenericFda, Log.Level.Verbose, "GenericFda AddToMultiSessionCopy ({0} range, {1} bytes)", streamRange, data.Length.ToString(CultureInfo.InvariantCulture)))
		{
			_genericFda.Refresh(onlyIfFirstTime: true, allowSchemaChange: true);
			RootCell.EnsureRootIsIntermediate(_rootId);
			RootNodeCreateIfNotFound.VerifyMultiSessionExpectedFinalLength(sessionId, expectedFinalLength);
			using (new LogScope(ComponentId.GenericFda, Log.Level.Verbose, Log.LogFlags.LogElapsedTime, "Adding to RootNode"))
			{
				RootNodeCreateIfNotFound.AddToMultiSessionCopy(sessionId, streamRange, data);
			}
		}
	}

	public IList<Tuple<Bytes, Range>> GetLeafDataAndPositions()
	{
		using (ComponentTracer.Create(ComponentId.GenericFda, Log.Level.Verbose, "GetLeafDataAndPositions", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\Fda\\GenericFdaNew.cs", 729))
		{
			List<Tuple<Bytes, Range>> list = new List<Tuple<Bytes, Range>>();
			if (RootNode != null)
			{
				ulong num = 0uL;
				foreach (GenericFdaGraphNew.LeafDataNode item in RootNode.GetDepthFirstTraverser().OfType<GenericFdaGraphNew.LeafDataNode>())
				{
					list.Add(new Tuple<Bytes, Range>(item.Data, Range.CreateFromFirstAndSize(num, item.Size)));
					num = checked(num + item.Size);
				}
			}
			return list;
		}
	}

	public IList<UnitOfChange> GetUnitsOfChange()
	{
		using (ComponentTracer.Create(ComponentId.GenericFda, Log.Level.Verbose, "GetUnitsOfChange", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\Fda\\GenericFdaNew.cs", 752))
		{
			List<UnitOfChange> list = new List<UnitOfChange>();
			if (RootNode != null)
			{
				ulong num = 0uL;
				foreach (GenericFdaGraphNew.IntermediateNode item in RootNode.GetDepthFirstTraverser().OfType<GenericFdaGraphNew.IntermediateNode>())
				{
					if (item.IsFinalIntermediate && item.Size != 0)
					{
						list.Add(new UnitOfChange(Range.CreateFromFirstAndSize(num, item.Size), item.Signature));
						num = checked(num + item.Size);
					}
				}
			}
			return list;
		}
	}

	public byte[] GetDataHashForCommittedGraph(out bool success, DataHashComputeOption dataHashCompute = DataHashComputeOption.ComputeNothing, DataHashingMetrics hashingMetrics = null)
	{
		using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.GenericFda, Log.Level.Verbose, "GetDataHashForCommittedGraph start: DataHashComputeOptions={0}", dataHashCompute.ToString()))
		{
			QuickXorHash.AggregatingFileHash aggregatingFileHash = new QuickXorHash.AggregatingFileHash(160, 11);
			success = RootNodeCreateIfNotFound.CalculateSubtreeDataHash(aggregatingFileHash, 0uL, dataHashCompute, cacheChildrenOffsets: true, hashingMetrics);
			byte[] result = null;
			if (success)
			{
				result = aggregatingFileHash.FinalizeHash(checked((ulong)Length));
			}
			if (success)
			{
				Log.WriteTag(34939783u, ComponentId.FileHashing, Log.Level.VerboseEx, "File hash successfully computed. FileHash withheld from logging due to PII constraints");
			}
			return result;
		}
	}

	public IEnumerable<XorHashError> GetCachedHashErrors()
	{
		using (ComponentTracer.Create(ComponentId.GenericFda, Log.Level.Verbose, "GetCachedHashErrors", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\Fda\\GenericFdaNew.cs", 814))
		{
			List<XorHashError> list = new List<XorHashError>();
			if (RootNode != null)
			{
				RootNode.GetCachedHashErrors(list, 0uL);
			}
			return list;
		}
	}

	public byte[] GetXorHash()
	{
		bool success;
		byte[] dataHashForCommittedGraph = GetDataHashForCommittedGraph(out success, DataHashComputeOption.ComputeUnhashedNodes);
		if (!success)
		{
			return null;
		}
		return dataHashForCommittedGraph;
	}

	internal void OnAfterRefresh()
	{
		InvalidateLength();
	}

	internal void OnBeforeCommitChanges()
	{
		if (_haveAccessedRoot && RootNode != null && RootNode.TheMultiSessionUpdateNode == null)
		{
			RootNode.EnsureSize(checked((ulong)Length));
			RootNode.EnsureSubTreeSchemaValid();
		}
	}

	public override void Flush()
	{
		if (_readOperation != null && InstrumentationScope.Current != null)
		{
			InstrumentationScope.Current.AddOperationResult(_readOperation);
		}
		_readOperation = null;
	}

	protected override ulong OnGetNewLength()
	{
		return OnBackingStoreLength();
	}

	protected override ulong OnBackingStoreLength()
	{
		using (ComponentTracer.Create(ComponentId.GenericFda, "OnBackingStoreLength", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\Fda\\GenericFdaNew.cs", 948))
		{
			EnsureReadOperationResult();
			return (RootNode != null) ? RootNode.Size : 0;
		}
	}

	protected override int OnReadFromBackingStore(Range rangeToRead, byte[] buffer, int offset)
	{
		checked
		{
			using (ComponentTracer.Create(ComponentId.GenericFda, Log.Level.VerboseEx, "OnReadFromBackingStore", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\Fda\\GenericFdaNew.cs", 957))
			{
				if (RootNode == null || rangeToRead.Length == 0 || rangeToRead.Max > RootNode.Size)
				{
					throw new CatastrophicBugException("OnReadFromBackingStore must only be invoked for known data");
				}
				if (InstrumentationScope.Current != null)
				{
					if (_lastRead.Max != rangeToRead.First && _readOperation != null)
					{
						InstrumentationScope.Current.AddOperationResult(_readOperation);
						_readOperation = null;
					}
					EnsureReadOperationResult();
				}
				RootNode.FindData(rangeToRead, 0uL, regenerateNodeSignatures: false, out var leafDataNode, out var leafNodeAbsoluteRange);
				if (leafDataNode == null)
				{
					throw new ErrorExceptionTag(34939784u, ErrorValue.FdaSchemaInvalid, "FindData must find a leaf node");
				}
				if (PushToCallContext<PushStreamAccessHints>.CurrentInstance != null)
				{
					StreamAccessHints streamAccessHints = PushToCallContext<PushStreamAccessHints>.CurrentInstance.StreamAccessHints;
					if (rangeToRead.Intersects(streamAccessHints.ReadRange))
					{
						ulong length = Range.CreateFromMinMax(rangeToRead.Min, Math.Max(rangeToRead.Max, streamAccessHints.ReadRange.Max)).Length;
						ulong num = 0uL;
						List<CellGraphObjectNode> list = new List<CellGraphObjectNode>();
						foreach (GenericFdaGraphNew.LeafDataNode item in new DepthFirstTraverser<CellGraphNodeNew>(leafDataNode.GetIteratorFromRoot()).OfType<GenericFdaGraphNew.LeafDataNode>())
						{
							if (!(item.Parents.FirstOrDefault() is GenericFdaGraphNew.IntermediateNode intermediateNode))
							{
								throw new ErrorExceptionTag(36226914u, ErrorValue.FdaSchemaInvalid);
							}
							if (num < length)
							{
								num += intermediateNode.Size;
								list.Add(item);
								continue;
							}
							break;
						}
						RootCell.SetObjectFetchBatches(new List<CellGraphObjectNode>[1] { list });
					}
				}
				Range range = Range.Intersection(leafNodeAbsoluteRange, rangeToRead);
				int num2 = leafDataNode.Data.Read((long)(range.Min - leafNodeAbsoluteRange.Min), buffer, offset, (int)range.Length);
				_lastRead = Range.CreateFromFirstAndSize(range.Min, num2);
				if (_readOperation != null)
				{
					_readOperation.BytesReadWritten += (uint)num2;
				}
				return num2;
			}
		}
	}

	private void EnsureReadOperationResult()
	{
		if (_readOperation == null)
		{
			_readOperation = new StreamStorageOperationResult(StreamStorageOperationKind.GetStreamData)
			{
				StreamLengthBefore = RootNode.Size,
				StreamLengthAfter = RootNode.Size,
				StreamPath = new StreamPath(FilePartitionId.Content, StreamId),
				StoreSchema = BxStoreUser.StoreSchema.CellStorage,
				StoreVersionInfo = BxStoreVersionInfo.Original,
				CountOfStreams = TheGenericFda.CountOfStreams
			};
		}
	}

	protected override void OnGrowBackingStore(ulong size)
	{
		using (ComponentTracer.Create(ComponentId.GenericFda, Log.Level.VerboseEx, "OnGrowBackingStore", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\Fda\\GenericFdaNew.cs", 1060))
		{
			if (size > RootNodeCreateIfNotFound.Size)
			{
				RootCell.EnsureRootIsIntermediate(_rootId);
				ulong size2 = checked(size - RootNodeCreateIfNotFound.Size);
				RootNodeCreateIfNotFound.AddEmptyChild(size2);
			}
		}
	}

	protected override void OnWriteToBackingStore(Range rangeToWrite, byte[] buffer, int offset)
	{
		checked
		{
			using (ComponentTracer.Create(ComponentId.GenericFda, Log.Level.VerboseEx, "OnWriteToBackingStore", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\Fda\\GenericFdaNew.cs", 1077))
			{
				if (RootNodeCreateIfNotFound == null || rangeToWrite.Length == 0 || rangeToWrite.Max > RootNodeCreateIfNotFound.Size)
				{
					throw new CatastrophicBugException("OnWriteFromBackingStore must only be invoked for known data");
				}
				while (rangeToWrite.Length != 0)
				{
					RootNodeCreateIfNotFound.FindData(rangeToWrite, 0uL, regenerateNodeSignatures: true, out var leafDataNode, out var leafNodeAbsoluteRange);
					if (leafDataNode == null)
					{
						throw new CatastrophicBugException("Empty space should have been added prior to lookup");
					}
					Range range = Range.Intersection(leafNodeAbsoluteRange, rangeToWrite);
					long num = (long)range.First - (long)leafNodeAbsoluteRange.First;
					int num2 = (int)range.Length;
					if (buffer != null)
					{
						leafDataNode.Data.Write(num, buffer, offset, num2);
						offset += num2;
					}
					else
					{
						CobaltBinaryWriter cobaltBinaryWriter = new CobaltBinaryWriter(new StreamFromBytes(leafDataNode.Data, (ulong)num));
						for (int i = 0; i < num2; i++)
						{
							cobaltBinaryWriter.Write((byte)0);
						}
						cobaltBinaryWriter.Flush();
					}
					rangeToWrite = Range.CreateFromMinMax(range.Max, rangeToWrite.Max);
				}
			}
		}
	}

	public override void EnsureConnected()
	{
		_genericFda.Refresh(onlyIfFirstTime: true);
	}

	public object ToDiagnosticDump()
	{
		byte[] xorHash = GetXorHash();
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
		diagnosticDumpTable.AddRow("Length", Length);
		diagnosticDumpTable.AddRow("RevisionId", RootCell.CurrentRevisionId);
		diagnosticDumpTable.AddRow("Hash", new BytesDump(xorHash, readAll: true, 80));
		return diagnosticDumpTable;
	}
}
