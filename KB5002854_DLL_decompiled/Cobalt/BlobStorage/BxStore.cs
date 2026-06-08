using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.Linq;
using Cobalt.AllMetrics;
using Cobalt.Base;
using Cobalt.Base.Collections;
using Cobalt.Base.IO;
using Cobalt.Serialization;
using Cobalt.SerializationElements.BxStore.BlobCollectionIndexValue;

namespace Cobalt.BlobStorage;

public abstract class BxStore : StoreBase<BxStore, BxStoreReader>
{
	public class Blob : IEquatable<Blob>
	{
		public uint BlobId { get; private set; }

		public ulong Bsn { get; private set; }

		public Atom Data { get; private set; }

		public BlobProperties Properties { get; private set; }

		public Blob(uint blobId, ulong bsn, Atom data, BlobProperties properties = null)
		{
			BlobId = blobId;
			Bsn = bsn;
			Data = data;
			Properties = properties ?? BlobProperties.Default;
		}

		public Blob(BlobStore.Blob blobStoreBlob)
		{
			BlobId = blobStoreBlob.BlobId.Integer;
			Bsn = blobStoreBlob.Bsn;
			Data = blobStoreBlob.Data;
			Properties = new BlobProperties(blobStoreBlob.Properties);
		}

		public override int GetHashCode()
		{
			return Hashing.Hash(BlobId.GetHashCode(), Hashing.Hash(Bsn));
		}

		public bool Equals(Blob other)
		{
			if (BlobId == other.BlobId && Bsn == other.Bsn)
			{
				return Bytes.AreEqualBytes(Data, other.Data);
			}
			return false;
		}
	}

	public class BlobProperties : IDiagnosticDumpable
	{
		public static readonly BlobProperties Default = new BlobProperties();

		public BlobTag Tag { get; private set; }

		public uint LocalityId { get; private set; }

		public uint ReadLatencyPriority { get; private set; }

		public bool NonAggregatable { get; private set; }

		public bool IsMutable { get; private set; }

		public FormattedString DiagnosticDumpName => "BlobProperties";

		public BlobProperties(BlobTag tag = BlobTag.General, uint localityId = 0u, uint readLatencyPriority = uint.MaxValue, bool nonAggregatable = false, bool isMutable = false)
		{
			Tag = tag;
			LocalityId = localityId;
			ReadLatencyPriority = readLatencyPriority;
			NonAggregatable = nonAggregatable;
			IsMutable = isMutable;
		}

		public BlobProperties(BlobStore.BlobProperties properties)
		{
			Tag = properties.Tag;
			LocalityId = properties.LocalityId;
			ReadLatencyPriority = properties.ReadLatencyPriority;
			NonAggregatable = properties.NonAggregatable;
			IsMutable = properties.StoreInRoot;
		}

		public object ToDiagnosticDump()
		{
			DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
			diagnosticDumpTable.AddRow("Tag", Tag);
			diagnosticDumpTable.AddRow("LocalityId", LocalityId);
			diagnosticDumpTable.AddRow("ReadLatencyPriority", ReadLatencyPriority);
			diagnosticDumpTable.AddRow("NonAggregatable", NonAggregatable);
			diagnosticDumpTable.AddRow("IsMutable", IsMutable);
			return diagnosticDumpTable;
		}
	}

	public class BlobCollection : IEquatable<BlobCollection>
	{
		public BinaryId BlobCollectionId { get; private set; }

		public ImmutableList<Blob> Blobs { get; private set; }

		public BlobChangeFrequency ChangeFrequency { get; private set; }

		public bool IsCollectionIncomplete { get; set; }

		public Atom Data => ((IEnumerable<Blob>)Blobs).FirstOrDefault()?.Data;

		public ulong TotalData => ((IEnumerable<Blob>)Blobs).Aggregate(0uL, (ulong acc, Blob subBlob) => checked(acc + (ulong)subBlob.Data.Length));

		public BlobCollection(BinaryId blobCollectionId, ImmutableList<Blob> blobs, BlobChangeFrequency changeFrequency, bool isCollectionIncomplete)
		{
			if (blobCollectionId.IsNil || blobs == null)
			{
				throw new ArgumentException();
			}
			BlobCollectionId = blobCollectionId;
			Blobs = blobs;
			ChangeFrequency = changeFrequency;
			IsCollectionIncomplete = isCollectionIncomplete;
		}

		public BlobCollection(BinaryId blobCollectionId, Blob blob, BlobChangeFrequency changeFrequency, bool isCollectionIncomplete)
		{
			if (blobCollectionId.IsNil || blob == null)
			{
				throw new ArgumentException();
			}
			BlobCollectionId = blobCollectionId;
			Blobs = ImmutableList.Create<Blob>(blob);
			ChangeFrequency = changeFrequency;
			IsCollectionIncomplete = isCollectionIncomplete;
		}

		public Blob GetBlob(uint id)
		{
			return ((IEnumerable<Blob>)Blobs).FirstOrDefault((Blob blob) => blob.BlobId == id);
		}

		public bool ContainsBlob(uint id)
		{
			return ((IEnumerable<Blob>)Blobs).Any((Blob blob) => blob.BlobId == id);
		}

		public BlobCollection AddBlob(Blob blobToAdd)
		{
			if (!IsCollectionIncomplete)
			{
				throw new InvalidOperationException("Cannot add a blob to a complete BlobCollection");
			}
			return new BlobCollection(BlobCollectionId, Blobs.Add(blobToAdd), ChangeFrequency, isCollectionIncomplete: true);
		}

		public bool Equals(BlobCollection other, bool exhaustive)
		{
			if (BlobCollectionId != other.BlobCollectionId || IsCollectionIncomplete != other.IsCollectionIncomplete)
			{
				return false;
			}
			if (!exhaustive)
			{
				return true;
			}
			if (ChangeFrequency != other.ChangeFrequency)
			{
				return false;
			}
			return ((IEnumerable<Blob>)Blobs).OrderBy((Blob blob) => blob.BlobId).SequenceEqual(((IEnumerable<Blob>)other.Blobs).OrderBy((Blob blob) => blob.BlobId));
		}

		public bool Equals(BlobCollection other)
		{
			return Equals(other, exhaustive: false);
		}
	}

	public class IndexEntry : IEquatable<IndexEntry>, IDiagnosticDumpable
	{
		public BinaryId Key { get; private set; }

		public IndexValue Value { get; private set; }

		public ulong Bsn { get; private set; }

		public virtual FormattedString DiagnosticDumpName => "IndexEntry";

		public IndexEntry(BinaryId key, IndexValue value, ulong bsn)
		{
			Key = key;
			Value = value;
			Bsn = bsn;
		}

		public bool Equals(IndexEntry other)
		{
			if (Key == other.Key && Value == other.Value)
			{
				return Bsn == other.Bsn;
			}
			return false;
		}

		public virtual object ToDiagnosticDump()
		{
			DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
			diagnosticDumpTable.AddRow("Key", Key);
			diagnosticDumpTable.AddRow("Value", Value);
			diagnosticDumpTable.AddRow("BSN", Bsn);
			return diagnosticDumpTable;
		}
	}

	public struct IndexValue : IEquatable<IndexValue>, IDiagnosticDumpable
	{
		public static readonly IndexValue Nil = new IndexValue(null);

		private readonly Atom _valueData;

		public Atom ValueData => _valueData;

		public bool IsNil => _valueData == null;

		public FormattedString DiagnosticDumpName => "Index Value";

		public IndexValue(Atom valueData)
		{
			_valueData = valueData;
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
			return Equals((IndexValue)right);
		}

		public bool Equals(IndexValue other)
		{
			return Bytes.AreEqualBytes(_valueData, other._valueData);
		}

		public override int GetHashCode()
		{
			if (_valueData == null)
			{
				return 0;
			}
			return _valueData.GetHashCode();
		}

		public static bool operator ==(IndexValue compare1, IndexValue compare2)
		{
			return compare1.Equals(compare2);
		}

		public static bool operator !=(IndexValue compare1, IndexValue compare2)
		{
			return !compare1.Equals(compare2);
		}

		public override string ToString()
		{
			return _valueData.ToString();
		}

		public object ToDiagnosticDump()
		{
			return _valueData;
		}
	}

	[BinarySerializerForThisType(typeof(BinarySerializer))]
	public struct IndexValueAndBsn : IEquatable<IndexValueAndBsn>, IDiagnosticDumpable
	{
		public class BinarySerializer : IBinarySerializer<IndexValueAndBsn>
		{
			public void WriteToBinary(CobaltBinaryWriter writer, IndexValueAndBsn value)
			{
				Atom.WriteToBinary(writer, value.Value.ValueData);
				UInt64BinarySerializer.WriteToBinary(writer, value.Bsn);
			}

			public IndexValueAndBsn ReadFromBinary(CobaltBinaryReader reader)
			{
				return new IndexValueAndBsn(new IndexValue(Atom.ReadFromBinary(reader)), UInt64BinarySerializer.ReadFromBinary(reader));
			}

			public ulong GetBinarySerializedSize(IndexValueAndBsn value)
			{
				return checked(Atom.GetBinarySerializedSize(value.Value.ValueData) + UInt64BinarySerializer.GetBinarySerializedSize(value.Bsn));
			}
		}

		private readonly IndexValue _value;

		private readonly ulong _bsn;

		public IndexValue Value => _value;

		public ulong Bsn => _bsn;

		public FormattedString DiagnosticDumpName => "IndexValueAndBsn";

		public IndexValueAndBsn(IndexValue value, ulong bsn)
		{
			_value = value;
			_bsn = bsn;
		}

		public IndexValueAndBsn(Atom value, ulong bsn)
		{
			_value = new IndexValue(value);
			_bsn = bsn;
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
			return Equals((IndexValueAndBsn)right);
		}

		public bool Equals(IndexValueAndBsn other)
		{
			if (_value.Equals(other._value))
			{
				return _bsn == other._bsn;
			}
			return false;
		}

		public override int GetHashCode()
		{
			return Hashing.CombineHashes(_value.GetHashCode(), Hashing.Hash(_bsn));
		}

		public static bool operator ==(IndexValueAndBsn compare1, IndexValueAndBsn compare2)
		{
			return compare1.Equals(compare2);
		}

		public static bool operator !=(IndexValueAndBsn compare1, IndexValueAndBsn compare2)
		{
			return !compare1.Equals(compare2);
		}

		public override string ToString()
		{
			return $"{_value}:{_bsn}";
		}

		public object ToDiagnosticDump()
		{
			DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
			diagnosticDumpTable.AddRow("Value", _value);
			diagnosticDumpTable.AddRow("BSN", _bsn);
			return diagnosticDumpTable;
		}
	}

	protected struct BlobCollectionIndexValue : IEquatable<BlobCollectionIndexValue>
	{
		private static readonly IdNamespace IdNamespace = new IdNamespace { 
		{
			typeof(EntryElement),
			1
		} };

		private readonly System.Collections.Immutable.ImmutableArray<ulong> _storageTokens;

		private readonly ulong _bsnBlobsStart;

		private readonly Atom _blobCollectionInfo;

		public System.Collections.Immutable.ImmutableArray<ulong> StorageTokens => _storageTokens;

		public ulong BsnBlobsStart => _bsnBlobsStart;

		public Atom BlobCollectionInfo => _blobCollectionInfo;

		public BlobCollectionIndexValue(System.Collections.Immutable.ImmutableArray<ulong> storageTokensForSequentialBlobs, Atom blobCollectionInfo, ulong bsnBlobsStart)
		{
			if ((System.Collections.Immutable.ImmutableArray<ulong>?)storageTokensForSequentialBlobs == (System.Collections.Immutable.ImmutableArray<ulong>?)null)
			{
				throw new ArgumentNullException("storageTokensForSequentialBlobs");
			}
			_storageTokens = storageTokensForSequentialBlobs;
			_bsnBlobsStart = bsnBlobsStart;
			_blobCollectionInfo = blobCollectionInfo ?? Atom.Empty;
		}

		public BlobCollectionIndexValue(BlobCollectionIndexValue value, Atom blobCollectionInfo)
		{
			_storageTokens = value._storageTokens;
			_bsnBlobsStart = value._bsnBlobsStart;
			_blobCollectionInfo = blobCollectionInfo ?? Atom.Empty;
		}

		public BlobCollectionIndexValue(BlobCollectionIndexValue value, System.Collections.Immutable.ImmutableArray<ulong> storageTokensForSequentialBlobs)
		{
			_storageTokens = storageTokensForSequentialBlobs;
			_bsnBlobsStart = value._bsnBlobsStart;
			_blobCollectionInfo = value._blobCollectionInfo;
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
			return (BlobCollectionIndexValue)right == this;
		}

		public bool Equals(BlobCollectionIndexValue other)
		{
			if (ImmutableArrayExtensions.SequenceEqual<ulong, ulong>(StorageTokens, other.StorageTokens, (IEqualityComparer<ulong>)null) && BsnBlobsStart == other.BsnBlobsStart)
			{
				return Bytes.AreEqualBytes(_blobCollectionInfo, other._blobCollectionInfo);
			}
			return false;
		}

		public override int GetHashCode()
		{
			return Hashing.CombineHashes(_blobCollectionInfo.GetHashCode(), Hashing.Hash(((IEnumerable<ulong>)(object)StorageTokens).Concat(new ulong[1] { _bsnBlobsStart })));
		}

		public static bool operator ==(BlobCollectionIndexValue compare1, BlobCollectionIndexValue compare2)
		{
			return compare1.Equals(compare2);
		}

		public static bool operator !=(BlobCollectionIndexValue compare1, BlobCollectionIndexValue compare2)
		{
			return !compare1.Equals(compare2);
		}

		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "StorageTokens:{0}, BsnBlobsStart:{1}, Data:{2}", new object[3]
			{
				string.Join(",", (IEnumerable<ulong>)(object)StorageTokens),
				_bsnBlobsStart,
				_blobCollectionInfo
			});
		}

		public Atom Serialize()
		{
			using (new PushIdNamespace(IdNamespace))
			{
				BinarySerializationWriter binarySerializationWriter = new BinarySerializationWriter();
				EntryElement entryElement = new EntryElement();
				entryElement.BlobCollectionInfo = _blobCollectionInfo;
				entryElement.FirstStorageToken = ImmutableArrayExtensions.FirstOrDefault<ulong>(_storageTokens);
				entryElement.AdditionalStorageTokens = new List<ulong>(((IEnumerable<ulong>)(object)_storageTokens).Skip(1));
				entryElement.BsnBlobsStart = _bsnBlobsStart;
				EntryElement element = entryElement;
				binarySerializationWriter.Write(element);
				return binarySerializationWriter.FinishAndGetAtom();
			}
		}

		public static BlobCollectionIndexValue Deserialize(Atom array)
		{
			using (new PushIdNamespace(IdNamespace))
			{
				EntryElement entryElement = EntryElement.Read(array, 0uL);
				System.Collections.Immutable.ImmutableArray<ulong> storageTokensForSequentialBlobs;
				if (entryElement.FirstStorageToken != 0)
				{
					storageTokensForSequentialBlobs = ((entryElement.AdditionalStorageTokens == null) ? System.Collections.Immutable.ImmutableArray.Create<ulong>(entryElement.FirstStorageToken) : System.Collections.Immutable.ImmutableArray.CreateRange<ulong>(entryElement.FirstStorageToken.AsEnumerable().Concat(entryElement.AdditionalStorageTokens)));
				}
				else
				{
					if (entryElement.AdditionalStorageTokens != null && entryElement.AdditionalStorageTokens.Count != 0)
					{
						throw new ErrorExceptionTag(23861136u, ErrorValue.BxStoreCorruptAdditionalStorageTokensWhenNoFirst);
					}
					storageTokensForSequentialBlobs = System.Collections.Immutable.ImmutableArray<ulong>.Empty;
				}
				return new BlobCollectionIndexValue(storageTokensForSequentialBlobs, entryElement.BlobCollectionInfo, entryElement.BsnBlobsStart);
			}
		}
	}

	public class BlobCollectionQuery : StoreQuery
	{
		public BinaryId BlobCollectionId { get; set; }

		public ulong OnlyWithBsnAbove { get; set; }

		public ulong BlobQuota { get; set; }

		public bool AlwaysReturnAtLeastOneBlob { get; set; }

		public RangeSet BsnsOfBlobsToExclude { get; set; }

		public BlobCollection QueriedBlobCollection { get; set; }

		public bool IsIncomplete { get; set; }

		public T QueriedBlobCollectionAsObject<T>() where T : class, ICobaltSerializable
		{
			if (QueriedBlobCollection == null)
			{
				return null;
			}
			if (QueriedBlobCollection.Blobs.Count != 1)
			{
				throw new ErrorExceptionTag(36966923u, ErrorValue.BxStoreBlobCollectionWithSingleBlobExpected);
			}
			return CobaltSerializable.Deserialize<T>(QueriedBlobCollection.Blobs[0].Data);
		}
	}

	public class ChangesQuery : StoreQuery
	{
		public ulong BsnQuery { get; set; }

		public BinaryId IndexIdQuery { get; set; }

		public bool IndexChangesOnly { get; set; }

		public BlobTagExcludeFilter ExcludeFilter { get; set; }

		public ulong? BlobBytesQuota { get; set; }

		public ICollection<BlobCollection> QueriedBlobCollections { get; set; }

		public ICollection<IndexEntry> QueriedIndexChanges { get; set; }

		public ulong UpdatedBsn { get; set; }

		public bool AreChangesIncomplete { get; set; }
	}

	public class IndexQuery : StoreQuery
	{
		public BinaryId IndexId { get; set; }

		public BinaryId Key { get; set; }

		public IndexEntry Entry { get; set; }
	}

	public class BlobCollectionInfoQuery : StoreQuery
	{
		public BinaryId BlobCollectionId { get; set; }

		public Atom BlobCollectionInfo { get; set; }
	}

	public class MultiSessionModificationsQuery : StoreQuery
	{
		public BinaryId IndexId { get; set; }

		public BinaryId[] BlobCollectionIds { get; set; }

		public BinaryId[] Keys { get; set; }
	}

	public abstract class Update : UpdateBase
	{
		public delegate void CommitEventHandler(object sender, EventArgs e);

		public abstract ulong StartBsn { get; }

		public abstract TransactionContext TransactionContext { get; }

		public abstract IdCompressionInfo IdCompressionInfo { get; set; }

		public abstract BlackBoxWriter BlackBoxWriter { get; }

		public event CommitEventHandler CommitEvent;

		protected Update(BxStore bxStore)
			: base(bxStore)
		{
		}

		public abstract IWriteableBxIndex GetIndex(BinaryId indexId);

		public abstract void DeleteIndex(BinaryId indexId);

		public abstract void PutBlobCollection(BinaryId blobCollectionId, ImmutableList<Blob> blobs, BlobChangeFrequency changeFrequency, Atom blobCollectionInfo, bool updateExistingCollection = false);

		public void PutBlobCollection(BinaryId blobCollectionId, BlobChangeFrequency changeFrequency, Atom blobCollectionInfo, bool updateExistingCollection, params Blob[] blobs)
		{
			PutBlobCollection(blobCollectionId, ImmutableList.Create<Blob>(blobs), changeFrequency, blobCollectionInfo, updateExistingCollection);
		}

		public void PutObjectAsBlobCollection(BinaryId blobCollectionId, ICobaltSerializable obj, BlobChangeFrequency changeFrequency = BlobChangeFrequency.Frequent)
		{
			Blob blob = new Blob(0u, AllocateBsn(), CobaltSerializable.Serialize(obj), new BlobProperties(BlobTag.General, 0u, uint.MaxValue, nonAggregatable: false, isMutable: true));
			PutBlobCollection(blobCollectionId, ImmutableList.Create<Blob>(blob), changeFrequency, null);
		}

		public abstract void UpdateBlobCollectionInfo(BinaryId blobCollectionId, Atom blobCollectionInfo);

		public abstract void DeleteBlobCollection(IEnumerable<BinaryId> blobs);

		public abstract void DeleteAllExistingState();

		public abstract IndexEntry UpdateIndex(BinaryId indexId, BinaryId key, IndexValue value, ulong bsnToAssign = 0uL);

		public abstract void CommitMultiSessionUpdateBlob(BinaryId blobCollectionId);

		public abstract void CommitMultiSessionIndexUpdate(BinaryId indexId, BinaryId key);

		public abstract ulong AllocateBsn();

		public void Commit(out ulong bsnStart, out ulong bsnFinish, IEnumerable<BlobTag> blobOrdering = null)
		{
			OnCommit(out bsnStart, out bsnFinish, blobOrdering);
			if (this.CommitEvent != null)
			{
				this.CommitEvent(this, null);
			}
			base.Store.IncreaseRuntimeChangeCount();
		}

		public override void Commit()
		{
			Commit(out var _, out var _);
		}

		protected abstract void OnCommit(out ulong bsnStart, out ulong bsnFinish, IEnumerable<BlobTag> blobOrdering = null);
	}

	public abstract BxStoreMetrics Metrics { get; }

	public abstract BlobStore UnderlyingBlobStoreForTestsOnly { get; }

	public abstract BxStoreVersionInfo? StoreVersionInfo { get; }

	public abstract Update CreateUpdate(StoreUpdateOptions options = null);
}
