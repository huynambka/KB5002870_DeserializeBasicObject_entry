using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Cobalt.Base.Collections;
using Cobalt.Base.IO;
using Cobalt.PerformanceTracing;
using Cobalt.Serialization;
using Cobalt.SerializationElements.HostBlob;
using Cobalt.SerializationElements.IdCompressionInfo;

namespace Cobalt.BlobStorage;

public class HostBlob : IDiagnosticDumpable
{
	public class Builder
	{
		public const ulong PerBlobOverheadBytes = 40uL;

		public const ulong HostBlobOverHeadBytes = 16uL;

		public const ulong RootOverHeadBytes = 1024uL;

		private readonly ulong _hostBlobId;

		private BlobTag _blobTag;

		private BlobChangeFrequency _changeFrequency;

		private readonly ulong _targetSize;

		private readonly bool _isExceedingTargetBlobSizeFatal;

		private readonly BlobCommitType _blobCommitType;

		private bool _areTagAndFrequencySet;

		private readonly List<BlobAggregatorBlob> _blobs;

		private readonly int _numBlobsBefore;

		private readonly ulong _writeCorrelationId;

		private readonly bool _fromMultiSessionUpdate;

		private bool _finished;

		private IdCompressionInfo _idCompressionInfo;

		private BlackBox _blackBox;

		private StoreMap _storeMap;

		public ulong HostBlobId => _hostBlobId;

		public IList<BlobAggregatorBlob> Blobs => _blobs.AsReadOnly();

		public IdCompressionInfo IdCompressionInfo
		{
			get
			{
				return _idCompressionInfo;
			}
			set
			{
				_idCompressionInfo = value;
			}
		}

		public BlackBox BlackBox
		{
			get
			{
				return _blackBox;
			}
			set
			{
				_blackBox = value;
			}
		}

		public StoreMap StoreMap
		{
			get
			{
				return _storeMap;
			}
			set
			{
				_storeMap = value;
			}
		}

		public ulong CurrentSize
		{
			get
			{
				checked
				{
					ulong num = 16 + _blobs.TotalEstimatedBlobsSize();
					if (BlobAggregator.IsRootHostBlob(HostBlobId))
					{
						num += 1024;
					}
					return num;
				}
			}
		}

		public Builder(ulong id, TransactionContext transactionContext, ulong targetSize, bool isExceedingTargetBlobSizeFatal = false, BlobTag blobTag = BlobTag.Nil, bool areTagAndFrequencySet = false, IdCompressionInfo idCompressionInfo = null, BlackBox blackBox = null, int numBlobsBefore = 0, ulong writeCorrelationId = 0uL)
		{
			if (id == 1 || (id == 2 && !HostServices.Current.BlobAggregatorMultiSessionRootAllocatedForUserBlobs))
			{
				blobTag = BlobTag.General;
			}
			_hostBlobId = id;
			_blobTag = blobTag;
			_areTagAndFrequencySet = areTagAndFrequencySet;
			_blobCommitType = ((transactionContext == TransactionContext.MultiSession) ? BlobCommitType.MultiSessionUpdateBlob : BlobCommitType.CommittedBlob);
			_idCompressionInfo = idCompressionInfo;
			_blackBox = blackBox;
			_blobs = new List<BlobAggregatorBlob>();
			_numBlobsBefore = numBlobsBefore;
			_writeCorrelationId = writeCorrelationId;
			_fromMultiSessionUpdate = transactionContext == TransactionContext.MultiSession;
			_targetSize = targetSize;
			_isExceedingTargetBlobSizeFatal = isExceedingTargetBlobSizeFatal;
		}

		public HostBlob FinishBuild(HostBlobStore.Update update, GuidTable guidTable, out int numBlobsBefore, out int numBlobsNow)
		{
			if (_finished)
			{
				throw new InvalidOperationException("Finished has been called");
			}
			Atom atom;
			using (new PushIdNamespace(IdNamespace))
			{
				using (new PushGlobalGuidTable(guidTable))
				{
					AtomBuilder atomBuilder = new AtomBuilder();
					BinarySerializationWriter binarySerializationWriter = new BinarySerializationWriter(atomBuilder);
					HostBlobElement hostBlobElement = new HostBlobElement();
					hostBlobElement.Frequency = (ulong)_changeFrequency;
					hostBlobElement.Tag = BlobTagToUInt64(_blobTag);
					hostBlobElement.TargetSize = _targetSize;
					hostBlobElement.HostBlobId = _hostBlobId;
					hostBlobElement.WriteCorrelationId = _writeCorrelationId;
					hostBlobElement.FromMultiSessionUpdate = _fromMultiSessionUpdate;
					HostBlobElement element = hostBlobElement;
					binarySerializationWriter.WriteStart(element);
					if (_idCompressionInfo != null)
					{
						_idCompressionInfo.Serialize(binarySerializationWriter, 0);
					}
					if (_blackBox != null)
					{
						_blackBox.Serialize(binarySerializationWriter, 5);
					}
					if (_storeMap != null)
					{
						_storeMap.Serialize(binarySerializationWriter, 6);
					}
					ContainedBlobsElement element2 = new ContainedBlobsElement();
					binarySerializationWriter.WriteStart(element2);
					foreach (BlobAggregatorBlob blob2 in _blobs)
					{
						if (blob2.Properties.StoreInRoot)
						{
							binarySerializationWriter.Write(new ContainedBlobElement
							{
								BlobIdExtendedGuid = blob2.BlobId.BinaryId,
								BlobIdInteger = blob2.BlobId.Integer,
								BlobSequenceNumber = blob2.Bsn,
								BlobType = blob2.Properties.Type,
								BlobChangeFrequency = (ulong)blob2.Properties.ChangeFrequency,
								BlobTag = BlobTagToUInt64(blob2.Properties.Tag),
								Data = NoCopyAtom.CreateWithKillSwitch(blob2.Data),
								LocalityId = blob2.Properties.LocalityId,
								WriteCorrelationId = blob2.WriteCorrelationId,
								FromMultiSessionUpdate = blob2.FromMultiSessionUpdate
							});
						}
						else if (blob2.Properties.NonAggregatable && HostServices.Current.HackWriteNonAggregatableBlobProperty())
						{
							binarySerializationWriter.Write(new ContainedNonAggregatableBlobElement
							{
								BlobIdExtendedGuid = blob2.BlobId.BinaryId,
								BlobIdInteger = blob2.BlobId.Integer,
								BlobSequenceNumber = blob2.Bsn,
								BlobType = blob2.Properties.Type,
								BlobChangeFrequency = (ulong)blob2.Properties.ChangeFrequency,
								BlobTag = BlobTagToUInt64(blob2.Properties.Tag),
								Data = NoCopyAtom.CreateWithKillSwitch(blob2.Data),
								LocalityId = blob2.Properties.LocalityId,
								WriteCorrelationId = blob2.WriteCorrelationId,
								FromMultiSessionUpdate = blob2.FromMultiSessionUpdate
							});
						}
						else
						{
							binarySerializationWriter.Write(new ContainedMoveableBlobElement
							{
								BlobIdExtendedGuid = blob2.BlobId.BinaryId,
								BlobIdInteger = blob2.BlobId.Integer,
								BlobSequenceNumber = blob2.Bsn,
								BlobType = blob2.Properties.Type,
								BlobChangeFrequency = (ulong)blob2.Properties.ChangeFrequency,
								BlobTag = BlobTagToUInt64(blob2.Properties.Tag),
								Data = NoCopyAtom.CreateWithKillSwitch(blob2.Data),
								LocalityId = blob2.Properties.LocalityId,
								WriteCorrelationId = blob2.WriteCorrelationId,
								FromMultiSessionUpdate = blob2.FromMultiSessionUpdate
							});
						}
					}
					binarySerializationWriter.WriteEnd(element2);
					binarySerializationWriter.WriteEnd(element);
					binarySerializationWriter.Flush();
					atom = atomBuilder.FinishBuild();
				}
			}
			checked
			{
				if (Log.IsEnabled(ComponentId.BlobAggregator, Log.Level.VerboseEx))
				{
					long num = _blobs.Aggregate(0L, (long x, BlobAggregatorBlob y) => x + y.Data.Length);
					Log.WriteTag(35129365u, ComponentId.BlobAggregator, Log.Level.VerboseEx, "HostBlobSize={0}, DataSize={1}", atom.Length.ToString(CultureInfo.InvariantCulture), num.ToString(CultureInfo.InvariantCulture));
				}
				if (_isExceedingTargetBlobSizeFatal && atom.Length > (long)_targetSize)
				{
					long num2 = _blobs.Aggregate(0L, (long x, BlobAggregatorBlob y) => x + y.Data.Length);
					Log.WriteTag(35129366u, ComponentId.BlobAggregator, Log.Level.Error, "Target size exceeded. TargetSize = {0}, HostBlobSize={1}, DataSize={2}", _targetSize, atom.Length.ToString(CultureInfo.InvariantCulture), num2.ToString(CultureInfo.InvariantCulture));
				}
				HostBlobStore.Blob blob = update.PutBlob(HostBlobId, atom, _changeFrequency, _blobTag);
				HostBlob result = new HostBlob(blob, _changeFrequency, _blobTag, _blobCommitType, _targetSize, _blobs, guidTable);
				numBlobsBefore = _numBlobsBefore;
				numBlobsNow = _blobs.Count;
				_finished = true;
				return result;
			}
		}

		public void UpdateBlob(BlobAggregatorBlob blob)
		{
			if (_finished)
			{
				throw new InvalidOperationException("Finished has been called");
			}
			BlobAggregatorBlob blobAggregatorBlob = _blobs.FirstOrDefault((BlobAggregatorBlob x) => x.BlobId == blob.BlobId);
			if (blobAggregatorBlob != null)
			{
				int num = _blobs.RemoveAll((BlobAggregatorBlob x) => x.BlobId == blob.BlobId);
				if (num > 1)
				{
					throw new ErrorExceptionTag(35129367u, ErrorValue.InternalImplementationFailure33);
				}
			}
			if (!_areTagAndFrequencySet)
			{
				if (!BlobAggregator.IsRootHostBlob(HostBlobId) || blob.Properties.StoreInRoot)
				{
					_blobTag = blob.Properties.Tag;
					_changeFrequency = blob.Properties.ChangeFrequency;
					_areTagAndFrequencySet = true;
				}
			}
			else
			{
				BlobAggregator.IsRootHostBlob(HostBlobId);
			}
			_blobs.Add(new BlobAggregatorBlob(blob.BlobId, blob.Bsn, HostBlobId, blob.Data, blob.Properties, blob.WriteCorrelationId, blob.FromMultiSessionUpdate));
		}

		public int RemoveBlob(BlobStore.BlobId blobId)
		{
			int num = _blobs.RemoveAll((BlobAggregatorBlob x) => x.BlobId == blobId);
			if (num > 1)
			{
				Log.WriteTag(35129368u, ComponentId.BlobAggregator, Log.Level.Critical, "InternalImplementationFailure RemoveBlob encountered multiple blobs with same id");
				throw new ErrorExceptionTag(35129369u, ErrorValue.InternalImplementationFailure4, "InternalImplementationFailure RemoveBlob encountered multiple blobs with same id");
			}
			return num;
		}
	}

	private readonly ulong _hostBlobId;

	private readonly ulong _bsn;

	private readonly Atom _blobData;

	private GuidTable _guidTable;

	private bool _haveLoadedHeader;

	private ContainedBlobsElement _containedBlobsElementForEnsureBlobs;

	private HashSet<BlobStore.BlobId> _loggedReadBlobsForMetrics = new HashSet<BlobStore.BlobId>();

	private BlobChangeFrequency _frequency;

	private BlobTag _tag;

	private readonly BlobCommitType _commitType;

	private ulong _targetSize;

	private readonly bool _inferredFromEmpty;

	private IdCompressionInfo _idCompressionInfo;

	private BlackBox _blackBox;

	private StoreMap _storeMap;

	private List<BlobAggregatorBlob> _blobs;

	private static readonly IdNamespace IdNamespace = new IdNamespace
	{
		{
			typeof(HostBlobElement),
			1
		},
		{
			typeof(ContainedBlobsElement),
			2
		},
		{
			typeof(ContainedBlobElement),
			3
		},
		{
			typeof(IdCompressionInfoElement),
			4
		},
		{
			typeof(ContainedMoveableBlobElement),
			5
		},
		{
			typeof(ContainedNonAggregatableBlobElement),
			6
		}
	};

	public ulong HostBlobId => _hostBlobId;

	public ulong Bsn => _bsn;

	public BlobChangeFrequency ChangeFrequency
	{
		get
		{
			EnsureLoadedHeader();
			return _frequency;
		}
	}

	public BlobTag Tag
	{
		get
		{
			EnsureLoadedHeader();
			return _tag;
		}
	}

	public BlobCommitType CommitType => _commitType;

	public ulong TargetSize
	{
		get
		{
			EnsureLoadedHeader();
			return _targetSize;
		}
	}

	public ulong Size
	{
		get
		{
			if (_blobData == null)
			{
				return 0uL;
			}
			return checked((ulong)_blobData.Length);
		}
	}

	public IList<BlobAggregatorBlob> Blobs
	{
		get
		{
			EnsureBlobs();
			return _blobs;
		}
	}

	public bool IsNew { get; private set; }

	public IdCompressionInfo IdCompressionInfo
	{
		get
		{
			EnsureLoadedHeader();
			return _idCompressionInfo;
		}
	}

	public BlackBox BlackBox
	{
		get
		{
			EnsureLoadedHeader();
			return _blackBox;
		}
	}

	public StoreMap StoreMap
	{
		get
		{
			EnsureLoadedHeader();
			return _storeMap;
		}
	}

	public bool WasInferredFromEmpty => _inferredFromEmpty;

	public FormattedString DiagnosticDumpName => "HostBlob Contents";

	public static HostBlob FromNew(ulong id, BlobCommitType blobCommitType, BlobTag blobTag = BlobTag.Nil)
	{
		return new HostBlob(id, blobTag, blobCommitType, isNew: true);
	}

	public static HostBlob FromNew(ulong id, GuidTable guidTable, BlobCommitType blobCommitType)
	{
		return new HostBlob(id, guidTable, blobCommitType, isNew: true);
	}

	public static HostBlob FromExisting(HostBlobStore.Blob blob, GuidTable guidTable)
	{
		return new HostBlob(blob, guidTable);
	}

	public BlobStore.Blob GetBlob(BlobStore.BlobId blobId, bool logBlobRead = false)
	{
		EnsureBlobs();
		if (!_blobs.FindFirst(out var found, (BlobStore.Blob x) => x.BlobId == blobId))
		{
			return null;
		}
		if (logBlobRead)
		{
			LogMetricsForReadBlob(found);
		}
		return found;
	}

	public IEnumerable<BlobStore.Blob> QueryChanges(ulong bsnSince, BlobTagExcludeFilter excludeFilter)
	{
		EnsureBlobs();
		return _blobs.Where((BlobAggregatorBlob x) => x.Bsn > bsnSince && !excludeFilter.ShouldExcludeBlobWithTag(x.Properties.Tag));
	}

	public bool DiagnosticCheckEquivalent(HostBlobStore.Blob blob)
	{
		if (blob.HostBlobId == HostBlobId && blob.Bsn == Bsn && blob.ChangeFrequency == ChangeFrequency)
		{
			return blob.Tag == Tag;
		}
		return false;
	}

	public object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
		diagnosticDumpTable.AddRow("Id Compression Info", IdCompressionInfo);
		diagnosticDumpTable.AddRow("# Contained Blobs", Blobs.Count);
		List<BlobStore.Blob> list = new List<BlobStore.Blob>(Blobs);
		list.Sort((BlobStore.Blob blob1, BlobStore.Blob blob2) => blob1.BlobId.CompareTo(blob2.BlobId));
		diagnosticDumpTable.AddRow("Contained Blobs", list);
		return diagnosticDumpTable;
	}

	private HostBlob(HostBlobStore.Blob blob, GuidTable guidTable)
	{
		_hostBlobId = blob.HostBlobId;
		_bsn = blob.Bsn;
		_commitType = blob.CommitType;
		_blobData = blob.Data;
		_guidTable = guidTable;
		MetricCollector.NumericAdd("BlobAggregator.HostBlobBytesRead", blob.Data.Length);
	}

	private HostBlob(ulong id, BlobTag blobTag, BlobCommitType commitType, bool isNew)
	{
		if (id == 1 && commitType != BlobCommitType.CommittedBlob)
		{
			throw new CatastrophicBugException();
		}
		if (id == 2 && !HostServices.Current.BlobAggregatorMultiSessionRootAllocatedForUserBlobs && commitType != BlobCommitType.MultiSessionUpdateBlob)
		{
			throw new CatastrophicBugException();
		}
		if (id == 1 || (id == 2 && !HostServices.Current.BlobAggregatorMultiSessionRootAllocatedForUserBlobs))
		{
			blobTag = BlobTag.General;
		}
		_hostBlobId = id;
		_commitType = commitType;
		_haveLoadedHeader = true;
		_blobs = new List<BlobAggregatorBlob>();
		_inferredFromEmpty = true;
		_tag = blobTag;
		IsNew = isNew;
	}

	private HostBlob(ulong id, GuidTable guidTable, BlobCommitType commitType, bool isNew)
		: this(id, BlobTag.Nil, commitType, isNew)
	{
		_guidTable = guidTable;
	}

	private HostBlob(HostBlobStore.Blob blob, BlobChangeFrequency frequency, BlobTag tag, BlobCommitType commitType, ulong targetSize, List<BlobAggregatorBlob> containedBlobs, GuidTable guidTable)
	{
		_hostBlobId = blob.HostBlobId;
		_bsn = blob.Bsn;
		_blobData = blob.Data;
		_frequency = frequency;
		_tag = tag;
		_commitType = commitType;
		_targetSize = targetSize;
		_blobs = containedBlobs;
		_guidTable = guidTable;
	}

	private void EnsureLoadedHeader()
	{
		if (_haveLoadedHeader)
		{
			return;
		}
		if (_blobData == null)
		{
			_haveLoadedHeader = true;
			return;
		}
		using (ComponentTracer.Create(ComponentId.BlobAggregator, Log.Level.VerboseEx, "EnsureLoadedHeader", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\Legacy\\BlobAggregator.cs", 3060))
		{
			using (new PushIdNamespace(IdNamespace))
			{
				using PushGlobalGuidTable pushGlobalGuidTable = new PushGlobalGuidTable();
				HostBlobElement hostBlobElement = HostBlobElement.Read(_blobData, 0uL);
				_frequency = (BlobChangeFrequency)checked((uint)hostBlobElement.Frequency);
				_tag = UInt64ToBlobTag(hostBlobElement.Tag);
				_targetSize = hostBlobElement.TargetSize;
				foreach (SerializationElementManual.ChildHelper item in hostBlobElement.ReadAllChildren())
				{
					if (item.Is<IdCompressionInfoElement>())
					{
						_idCompressionInfo = IdCompressionInfo.FromSerialization(IdCompressionInfoElement.Deserialize(item.GetReader()));
						_guidTable = _idCompressionInfo.GuidTable;
						pushGlobalGuidTable.GuidTable = _guidTable;
					}
					if (item.Is<BlackBox.BlackBoxRootElement>())
					{
						_blackBox = BlackBox.Deserialize(item.GetReader());
					}
					if (item.Is<StoreMapSerializationElement>())
					{
						_storeMap = StoreMap.Deserialize(item.GetReader());
					}
					if (item.Is<ContainedBlobsElement>())
					{
						_containedBlobsElementForEnsureBlobs = ContainedBlobsElement.Deserialize(item.GetReader());
						break;
					}
				}
				if (_containedBlobsElementForEnsureBlobs == null)
				{
					SerializationElement.ThrowExpectedNotFound();
				}
				_haveLoadedHeader = true;
			}
		}
	}

	private void EnsureBlobs()
	{
		if (_blobs != null)
		{
			return;
		}
		EnsureLoadedHeader();
		if (_blobData == null)
		{
			_blobs = new List<BlobAggregatorBlob>();
			return;
		}
		List<BlobAggregatorBlob> list = new List<BlobAggregatorBlob>();
		using (ComponentTracer.Create(ComponentId.BlobAggregator, Log.Level.VerboseEx, "EnsureBlobs", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\Legacy\\BlobAggregator.cs", 3120))
		{
			using (new PushGlobalGuidTable(_guidTable))
			{
				using (new PushIdNamespace(IdNamespace))
				{
					foreach (SerializationElement child in _containedBlobsElementForEnsureBlobs.Children)
					{
						BlobAggregatorBlob blobAggregatorBlob = null;
						if (child is ContainedBlobElement containedBlobElement)
						{
							BlobStore.BlobProperties properties = new BlobStore.BlobProperties(checked((byte)containedBlobElement.BlobType), (BlobChangeFrequency)checked((uint)containedBlobElement.BlobChangeFrequency), UInt64ToBlobTag(containedBlobElement.BlobTag), nonAggregatable: false, BlobAggregator.IsRootHostBlob(_hostBlobId));
							blobAggregatorBlob = new BlobAggregatorBlob(new BlobStore.BlobId(containedBlobElement.BlobIdExtendedGuid, checked((uint)containedBlobElement.BlobIdInteger)), containedBlobElement.BlobSequenceNumber, _hostBlobId, containedBlobElement.Data, properties, containedBlobElement.WriteCorrelationId, containedBlobElement.FromMultiSessionUpdate);
						}
						ContainedMoveableBlobElement containedMoveableBlobElement = child as ContainedMoveableBlobElement;
						if (blobAggregatorBlob == null && containedMoveableBlobElement != null)
						{
							BlobStore.BlobProperties properties2 = new BlobStore.BlobProperties(checked((byte)containedMoveableBlobElement.BlobType), (BlobChangeFrequency)checked((uint)containedMoveableBlobElement.BlobChangeFrequency), UInt64ToBlobTag(containedMoveableBlobElement.BlobTag));
							blobAggregatorBlob = new BlobAggregatorBlob(new BlobStore.BlobId(containedMoveableBlobElement.BlobIdExtendedGuid, checked((uint)containedMoveableBlobElement.BlobIdInteger)), containedMoveableBlobElement.BlobSequenceNumber, _hostBlobId, containedMoveableBlobElement.Data, properties2, containedMoveableBlobElement.WriteCorrelationId, containedMoveableBlobElement.FromMultiSessionUpdate);
						}
						ContainedNonAggregatableBlobElement containedNonAggregatableBlobElement = child as ContainedNonAggregatableBlobElement;
						if (blobAggregatorBlob == null && containedNonAggregatableBlobElement != null)
						{
							BlobStore.BlobProperties properties3 = new BlobStore.BlobProperties(checked((byte)containedNonAggregatableBlobElement.BlobType), (BlobChangeFrequency)checked((uint)containedNonAggregatableBlobElement.BlobChangeFrequency), UInt64ToBlobTag(containedNonAggregatableBlobElement.BlobTag), nonAggregatable: true);
							blobAggregatorBlob = new BlobAggregatorBlob(new BlobStore.BlobId(containedNonAggregatableBlobElement.BlobIdExtendedGuid, checked((uint)containedNonAggregatableBlobElement.BlobIdInteger)), containedNonAggregatableBlobElement.BlobSequenceNumber, _hostBlobId, containedNonAggregatableBlobElement.Data, properties3, containedNonAggregatableBlobElement.WriteCorrelationId, containedNonAggregatableBlobElement.FromMultiSessionUpdate);
						}
						if (blobAggregatorBlob != null)
						{
							if (blobAggregatorBlob.Bsn >= Bsn)
							{
								string message = $"StoreCorrupt contained blob BSN {blobAggregatorBlob.Bsn} is > host blob BSN {Bsn}";
								Log.WriteTag(35129370u, ComponentId.BlobAggregator, Log.Level.Critical, message);
								throw new ErrorExceptionTag(35129371u, ErrorValue.AggregatorCorruptContainedBsnGreaterHostBsn, message);
							}
							list.Add(blobAggregatorBlob);
						}
					}
				}
			}
		}
		_blobs = list;
		_containedBlobsElementForEnsureBlobs = null;
	}

	private static ulong BlobTagToUInt64(BlobTag blobTag)
	{
		return blobTag switch
		{
			BlobTag.General => 0uL, 
			BlobTag.HashedData => 2uL, 
			BlobTag.LeafOrOdbData => 1uL, 
			BlobTag.HashedData | BlobTag.LeafOrOdbData => 4uL, 
			_ => throw new NotSupportedException(), 
		};
	}

	private static BlobTag UInt64ToBlobTag(ulong blobTag)
	{
		if ((long)blobTag <= 5L && (long)blobTag >= 0L)
		{
			switch (blobTag)
			{
			case 0uL:
			case 3uL:
			case 5uL:
				return BlobTag.General;
			case 2uL:
				return BlobTag.HashedData;
			case 1uL:
				return BlobTag.LeafOrOdbData;
			case 4uL:
				return BlobTag.HashedData | BlobTag.LeafOrOdbData;
			}
		}
		throw new ErrorExceptionTag(35129372u, ErrorValue.InvalidSerialization);
	}

	public void LogMetricsForReadBlob(BlobStore.Blob blob)
	{
		if (!_loggedReadBlobsForMetrics.Contains(blob.BlobId))
		{
			MetricCollector.NumericAdd("BlobAggregator.HostBlobBytesUsed", blob.Data.Length);
			_loggedReadBlobsForMetrics.Add(blob.BlobId);
		}
	}
}
