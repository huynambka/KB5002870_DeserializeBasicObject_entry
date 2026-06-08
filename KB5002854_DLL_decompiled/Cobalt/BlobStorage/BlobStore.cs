using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Cobalt.AllMetrics;
using Cobalt.Base;
using Cobalt.Base.Collections;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.BlobStorage;

public abstract class BlobStore : StoreBase<BlobStore, StoreReader>
{
	public class BlobCache
	{
		private readonly Dictionary<BinaryId, List<Blob>> _blobs;

		private readonly Dictionary<BinaryId, List<BlobId>> _notFoundBlobIds;

		public IdCompressionInfo IdCompressionInfo { get; private set; }

		public bool HasIdCompressionInfo => IdCompressionInfo != null;

		public BlobCache()
		{
			_blobs = new Dictionary<BinaryId, List<Blob>>();
			_notFoundBlobIds = new Dictionary<BinaryId, List<BlobId>>();
		}

		public BlobCache(BlobCache blobCache)
		{
			_blobs = blobCache._blobs.ToDictionary((KeyValuePair<BinaryId, List<Blob>> kv) => kv.Key, (KeyValuePair<BinaryId, List<Blob>> kv) => new List<Blob>(kv.Value));
			_notFoundBlobIds = blobCache._notFoundBlobIds.ToDictionary((KeyValuePair<BinaryId, List<BlobId>> kv) => kv.Key, (KeyValuePair<BinaryId, List<BlobId>> kv) => new List<BlobId>(kv.Value));
			IdCompressionInfo = blobCache.IdCompressionInfo;
		}

		public void CacheQueryResults(IEnumerable<StoreQuery> queries)
		{
			foreach (StoreQuery query in queries)
			{
				if (query is BlobQuery)
				{
					BlobQuery blobQuery = (BlobQuery)query;
					if (blobQuery.QueriedBlob != null)
					{
						List<Blob> addIfNot = _blobs.GetAddIfNot(blobQuery.BlobId.BinaryId);
						if (addIfNot.All((Blob x) => x.BlobId != blobQuery.BlobId))
						{
							addIfNot.Add(blobQuery.QueriedBlob);
						}
					}
					else
					{
						List<BlobId> addIfNot2 = _notFoundBlobIds.GetAddIfNot(blobQuery.BlobId.BinaryId);
						if (addIfNot2.All((BlobId x) => x != blobQuery.BlobId))
						{
							addIfNot2.Add(blobQuery.BlobId);
						}
					}
				}
				else if (query is ChangesQuery)
				{
					_ = (ChangesQuery)query;
				}
				else if (query is IdCompressionInfoQuery)
				{
					IdCompressionInfoQuery idCompressionInfoQuery = (IdCompressionInfoQuery)query;
					IdCompressionInfo = idCompressionInfoQuery.IdCompressionInfo;
				}
			}
		}

		public bool TryGetBlob(BlobId blobId, out Blob blob)
		{
			if (_blobs.TryGetValue(blobId.BinaryId, out var value))
			{
				blob = value.FirstOrDefault((Blob x) => x.BlobId == blobId);
				if (blob != null)
				{
					return true;
				}
			}
			blob = null;
			if (_notFoundBlobIds.TryGetValue(blobId.BinaryId, out var value2) && value2.Contains(blobId))
			{
				return true;
			}
			return false;
		}

		public bool TryGetBlobs(BinaryId id, out ImmutableList<Blob> blobs, out ImmutableList<BlobId> notFoundBlobIds)
		{
			_blobs.TryGetValue(id, out var value);
			_notFoundBlobIds.TryGetValue(id, out var value2);
			blobs = ImmutableList.ToImmutableList<Blob>((IEnumerable<Blob>)value);
			notFoundBlobIds = ImmutableList.ToImmutableList<BlobId>((IEnumerable<BlobId>)value2);
			return true;
		}

		public bool ContainsBlob(BlobId blobId)
		{
			if (_blobs.TryGetValue(blobId.BinaryId, out var value) && value.Any((Blob x) => x.BlobId == blobId))
			{
				return true;
			}
			if (_notFoundBlobIds.TryGetValue(blobId.BinaryId, out var value2))
			{
				return value2.Contains(blobId);
			}
			return false;
		}

		public bool ContainsBlobs(BinaryId id)
		{
			if (!_blobs.ContainsKey(id))
			{
				return _notFoundBlobIds.ContainsKey(id);
			}
			return true;
		}
	}

	public class BlobList<TBlob> where TBlob : Blob
	{
		private readonly HashSet<BlobId> _blobIds;

		private readonly List<TBlob> _rootBlobs;

		private readonly List<TBlob> _aggregatableBlobs;

		private readonly Dictionary<Tuple<BlobId, BlobTag, BlobChangeFrequency>, TBlob> _nonAggregatableBlobs;

		public IEnumerable<TBlob> RootBlobs => _rootBlobs;

		public IEnumerable<TBlob> NonAggregatableBlobs => _nonAggregatableBlobs.Values;

		public int Count => _blobIds.Count;

		public BlobList()
		{
			_blobIds = new HashSet<BlobId>();
			_rootBlobs = new List<TBlob>();
			_aggregatableBlobs = new List<TBlob>();
			_nonAggregatableBlobs = new Dictionary<Tuple<BlobId, BlobTag, BlobChangeFrequency>, TBlob>();
		}

		public void Add(TBlob blob)
		{
			if (Contains(blob.BlobId))
			{
				throw new InvalidOperationException();
			}
			if (blob.Properties.NonAggregatable)
			{
				_nonAggregatableBlobs.Add(new Tuple<BlobId, BlobTag, BlobChangeFrequency>(blob.BlobId, blob.Properties.Tag, blob.Properties.ChangeFrequency), blob);
			}
			else if (blob.Properties.StoreInRoot)
			{
				_rootBlobs.Add(blob);
			}
			else
			{
				_aggregatableBlobs.Add(blob);
			}
			_blobIds.Add(blob.BlobId);
		}

		public void AddRange(IEnumerable<TBlob> blobs)
		{
			foreach (TBlob blob in blobs)
			{
				Add(blob);
			}
		}

		public bool Contains(BlobId blobId)
		{
			return _blobIds.Contains(blobId);
		}

		public IEnumerable<TBlob> GetSorted()
		{
			return from blob in RootBlobs.Concat(_aggregatableBlobs)
				orderby blob.Properties.LocalityId, blob.Data.Length descending
				select blob;
		}

		public void Clear()
		{
			_blobIds.Clear();
			_rootBlobs.Clear();
			_aggregatableBlobs.Clear();
			_nonAggregatableBlobs.Clear();
		}
	}

	public abstract class BlobGrouping
	{
		private class RootBlobGroupingImpl : BlobGrouping
		{
			public override bool IsRootBlobGrouping => true;

			public override bool Contains(byte blobType, BlobChangeFrequency blobChangeFrequency, BlobTag blobTag, bool rootBlob)
			{
				return rootBlob;
			}

			public override string ToString()
			{
				return "Root Grouping";
			}
		}

		private class NonRootBlobGroupingImpl : BlobGrouping
		{
			public override bool IsRootBlobGrouping => false;

			public override bool Contains(byte blobType, BlobChangeFrequency blobChangeFrequency, BlobTag blobTag, bool rootBlob)
			{
				return !rootBlob;
			}

			public override string ToString()
			{
				return "Non-root Grouping";
			}
		}

		public static BlobGrouping RootGrouping = new RootBlobGroupingImpl();

		public static BlobGrouping NonRootGrouping = new NonRootBlobGroupingImpl();

		public abstract bool IsRootBlobGrouping { get; }

		public bool Contains(Blob blob)
		{
			return Contains(blob.Properties.Type, blob.Properties.ChangeFrequency, blob.Properties.Tag, blob.Properties.StoreInRoot);
		}

		public abstract bool Contains(byte blobType, BlobChangeFrequency blobChangeFrequency, BlobTag blobTag, bool rootBlob);
	}

	public class BlobGroupings : IEnumerable<BlobGrouping>, IEnumerable
	{
		private readonly List<BlobGrouping> _blobGroupings;

		public BlobGrouping RootGrouping { get; private set; }

		public BlobGroupings(params BlobGrouping[] blobGroupings)
		{
			_blobGroupings = new List<BlobGrouping>(blobGroupings);
			RootGrouping = _blobGroupings.Single((BlobGrouping x) => x.IsRootBlobGrouping);
		}

		public BlobGrouping Get(Blob blob)
		{
			BlobGrouping blobGrouping = null;
			foreach (BlobGrouping blobGrouping2 in _blobGroupings)
			{
				if (blobGrouping2.Contains(blob))
				{
					if (blobGrouping != null)
					{
						throw new ShipAssertFailedException("BlobGroupings are not mutually exclusive");
					}
					blobGrouping = blobGrouping2;
				}
			}
			if (blobGrouping == null)
			{
				throw new InvalidOperationException("No grouping found");
			}
			return blobGrouping;
		}

		public BlobGrouping Get(byte blobType, BlobChangeFrequency blobChangeFrequency, BlobTag blobTag, bool rootBlob)
		{
			BlobGrouping blobGrouping = null;
			foreach (BlobGrouping blobGrouping2 in _blobGroupings)
			{
				if (blobGrouping2.Contains(blobType, blobChangeFrequency, blobTag, rootBlob))
				{
					if (blobGrouping != null)
					{
						throw new ShipAssertFailedException("BlobGroupings are not mutually exclusive");
					}
					blobGrouping = blobGrouping2;
				}
			}
			if (blobGrouping == null)
			{
				throw new InvalidOperationException("No grouping found");
			}
			return blobGrouping;
		}

		public IEnumerator<BlobGrouping> GetEnumerator()
		{
			return _blobGroupings.GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}
	}

	[AutoRandomUsingConstructor]
	public struct BlobId : IEquatable<BlobId>, IComparable<BlobId>, IBinaryPrimitive
	{
		private readonly BinaryId _binaryId;

		private readonly uint _integer;

		public BinaryId BinaryId => _binaryId;

		public uint Integer => _integer;

		public bool IsNil
		{
			get
			{
				if (BinaryId.IsNil)
				{
					return Integer == 0;
				}
				return false;
			}
		}

		public static BlobId Nil => new BlobId(BinaryId.Nil, 0u);

		[AutoRandomConstructor]
		public BlobId(BinaryId binaryId, uint integer)
		{
			_binaryId = binaryId;
			_integer = integer;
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
			return Equals((BlobId)right);
		}

		public bool Equals(BlobId other)
		{
			if (Integer == other.Integer)
			{
				return BinaryId.Equals(other.BinaryId);
			}
			return false;
		}

		public override int GetHashCode()
		{
			return Hashing.CombineHashes(BinaryId.GetHashCode(), Hashing.Hash(Integer));
		}

		public static bool operator ==(BlobId compare1, BlobId compare2)
		{
			return compare1.Equals(compare2);
		}

		public static bool operator !=(BlobId compare1, BlobId compare2)
		{
			return !compare1.Equals(compare2);
		}

		public int CompareTo(BlobId other)
		{
			if (Integer < other.Integer)
			{
				return -1;
			}
			if (Integer > other.Integer)
			{
				return 1;
			}
			return BinaryId.CompareTo(other.BinaryId);
		}

		public override string ToString()
		{
			return string.Concat("{", BinaryId, ",", Integer, "}");
		}

		public static BlobId New()
		{
			return new BlobId(BinaryId.New(), 0u);
		}

		public static BlobId ReadFromBinary(CobaltBinaryReader reader)
		{
			return new BlobId(BinaryId.ReadFromBinary(reader), UInt32BinarySerializer.ReadFromBinary(reader));
		}

		public static void WriteToBinary(CobaltBinaryWriter writer, BlobId value)
		{
			BinaryId.WriteToBinary(writer, value.BinaryId);
			UInt32BinarySerializer.WriteToBinary(writer, value.Integer);
		}

		public static ulong GetBinarySerializedSize(BlobId value)
		{
			return checked(BinaryId.GetBinarySerializedSize(value.BinaryId) + UInt32BinarySerializer.GetBinarySerializedSize(value.Integer));
		}
	}

	public class Blob
	{
		public BlobId BlobId { get; protected set; }

		public ulong Bsn { get; protected set; }

		public ulong StorageToken { get; protected set; }

		public Atom Data { get; protected set; }

		public BlobProperties Properties { get; protected set; }

		public Blob(BlobId blobId, ulong bsn, ulong storageToken, Atom data, BlobProperties properties)
		{
			if (blobId.IsNil || data == null)
			{
				throw new ArgumentException("Invalid StoredBlob arguments");
			}
			BlobId = blobId;
			Bsn = bsn;
			StorageToken = storageToken;
			Data = data;
			Properties = properties ?? BlobProperties.Default;
		}

		public override string ToString()
		{
			return ToString(includeStorageToken: true);
		}

		public string ToString(bool includeStorageToken)
		{
			if (includeStorageToken)
			{
				return $"BlobId={BlobId}, BSN={Bsn}, StorageToken={StorageToken}";
			}
			return $"BlobId={BlobId}, BSN={Bsn}";
		}

		protected Blob()
		{
		}
	}

	public class BlobProperties : IEquatable<BlobProperties>, ICobaltSerializable
	{
		public static readonly BlobProperties Default = new BlobProperties();

		public byte Type { get; private set; }

		public BlobChangeFrequency ChangeFrequency { get; private set; }

		public BlobTag Tag { get; private set; }

		public bool NonAggregatable { get; private set; }

		public bool StoreInRoot { get; private set; }

		public uint LocalityId { get; private set; }

		public uint ReadLatencyPriority { get; private set; }

		public virtual uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 1u);

		public BlobProperties(byte type = 0, BlobChangeFrequency changeFrequency = BlobChangeFrequency.Frequent, BlobTag tag = BlobTag.General, bool nonAggregatable = false, bool storeInRoot = false, uint localityId = 0u, uint readLatencyPriority = uint.MaxValue)
		{
			if (storeInRoot && nonAggregatable)
			{
				throw new ArgumentException("Blobs in the root blob must be aggregatable.");
			}
			Type = type;
			ChangeFrequency = changeFrequency;
			Tag = tag;
			NonAggregatable = nonAggregatable;
			StoreInRoot = storeInRoot;
			LocalityId = localityId;
			ReadLatencyPriority = readLatencyPriority;
		}

		public BlobProperties(BxStore.BlobProperties properties, byte type = 0, BlobChangeFrequency changeFrequency = BlobChangeFrequency.Frequent)
		{
			Type = type;
			ChangeFrequency = changeFrequency;
			Tag = properties.Tag;
			NonAggregatable = properties.NonAggregatable;
			StoreInRoot = properties.IsMutable;
			LocalityId = properties.LocalityId;
			ReadLatencyPriority = properties.ReadLatencyPriority;
			if (StoreInRoot && NonAggregatable)
			{
				throw new ArgumentException("Blobs in the root blob must be aggregatable.");
			}
		}

		public override string ToString()
		{
			return string.Join(", ", Utils.Array<string>($"Type:{Type}", ChangeFrequency.ToString(), Tag.ToString(), NonAggregatable ? "NonAggregatable" : null, StoreInRoot ? "StoreInRoot" : null, (LocalityId != 0) ? $"LocalityId:{LocalityId}" : null, (ReadLatencyPriority != uint.MaxValue) ? $"ReadLatencyPriority:{LocalityId}" : null));
		}

		public bool Equals(BlobProperties other)
		{
			if (object.ReferenceEquals(null, other))
			{
				return false;
			}
			if (object.ReferenceEquals(this, other))
			{
				return true;
			}
			if (Type == other.Type && ChangeFrequency == other.ChangeFrequency && Tag == other.Tag && NonAggregatable == other.NonAggregatable && StoreInRoot == other.StoreInRoot && LocalityId == other.LocalityId)
			{
				return ReadLatencyPriority == other.ReadLatencyPriority;
			}
			return false;
		}

		public override bool Equals(object obj)
		{
			if (object.ReferenceEquals(null, obj))
			{
				return false;
			}
			if (object.ReferenceEquals(this, obj))
			{
				return true;
			}
			if (obj.GetType() != GetType())
			{
				return false;
			}
			return Equals((BlobProperties)obj);
		}

		public override int GetHashCode()
		{
			int hashCode = Type.GetHashCode();
			hashCode = (hashCode * 397) ^ (int)ChangeFrequency;
			hashCode = (hashCode * 397) ^ (int)Tag;
			hashCode = (hashCode * 397) ^ NonAggregatable.GetHashCode();
			hashCode = (hashCode * 397) ^ StoreInRoot.GetHashCode();
			hashCode = (hashCode * 397) ^ (int)LocalityId;
			return (hashCode * 397) ^ (int)ReadLatencyPriority;
		}

		public static bool operator ==(BlobProperties left, BlobProperties right)
		{
			return object.Equals(left, right);
		}

		public static bool operator !=(BlobProperties left, BlobProperties right)
		{
			return !object.Equals(left, right);
		}

		public BlobProperties()
		{
			ChangeFrequency = BlobChangeFrequency.Frequent;
			Tag = BlobTag.General;
			ReadLatencyPriority = uint.MaxValue;
		}

		public virtual void Serialize(SerializationWriter writer, int idOfRootElement, int scope)
		{
			PolymorphicTypeSerializationWriter polymorphicTypeSerializationWriter = new PolymorphicTypeSerializationWriter((IBinarySerializationWriter)writer, idOfRootElement, TypeId);
			Serialize(polymorphicTypeSerializationWriter);
			polymorphicTypeSerializationWriter.Finish();
		}

		protected virtual void Serialize(PolymorphicTypeSerializationWriter polyWriter)
		{
			PolymorphicTypeSerializationWriter.OurWriter writer = polyWriter.GetWriter();
			IBinarySerializationWriter binarySerializationWriter = writer;
			if (binarySerializationWriter == null)
			{
				throw new NotSupportedException();
			}
			byte b = 0;
			checked
			{
				b = (byte)(b | (StoreInRoot ? 2 : 0));
				b = (byte)(b | (NonAggregatable ? 1 : 0));
				ulong num = 0uL;
				num += ByteBinarySerializer.GetBinarySerializedSize(Type);
				num += UInt64BinarySerializer.GetBinarySerializedSize(unchecked((ulong)ChangeFrequency));
				num += UInt64BinarySerializer.GetBinarySerializedSize(unchecked((ulong)Tag));
				num += UInt32BinarySerializer.GetBinarySerializedSize(LocalityId);
				num += UInt32BinarySerializer.GetBinarySerializedSize(ReadLatencyPriority);
				num++;
				binarySerializationWriter.WriteBeginItemGroup(0, num);
				ByteBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, Type);
			}
			UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, (ulong)ChangeFrequency);
			UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, (ulong)Tag);
			UInt32BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, LocalityId);
			UInt32BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, ReadLatencyPriority);
			binarySerializationWriter.BinaryWriter.Write(b);
			writer.Finish();
		}

		public static BlobProperties Deserialize(SerializationReader reader)
		{
			PolymorphicTypeSerializationReader polymorphicTypeSerializationReader = new PolymorphicTypeSerializationReader(reader);
			return (BlobProperties)TypeFactoryRegistry.CreateInstance(typeof(BlobProperties), polymorphicTypeSerializationReader.TypeId, polymorphicTypeSerializationReader);
		}

		public BlobProperties(PolymorphicTypeSerializationReader polyReader)
		{
			SerializationReader nextReader = polyReader.GetNextReader();
			BinaryItemGroupReader binaryItemGroupReader;
			while ((binaryItemGroupReader = (BinaryItemGroupReader)nextReader.ReadNextItemGroup()) != null)
			{
				int itemGroupId = binaryItemGroupReader.ItemGroupId;
				if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
				{
					Type = ByteBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					if (binaryItemGroupReader.MoreItems)
					{
						ulong num = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						ChangeFrequency = (BlobChangeFrequency)checked((uint)num);
						if (binaryItemGroupReader.MoreItems)
						{
							ulong num2 = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
							Tag = (BlobTag)checked((uint)num2);
							if (binaryItemGroupReader.MoreItems)
							{
								LocalityId = UInt32BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
								if (binaryItemGroupReader.MoreItems)
								{
									ReadLatencyPriority = UInt32BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
									if (binaryItemGroupReader.MoreItems)
									{
										byte b = binaryItemGroupReader.BinaryReader.ReadByte();
										NonAggregatable = (b & 1) > 0;
										StoreInRoot = (b & 2) > 0;
									}
								}
							}
						}
					}
				}
				binaryItemGroupReader.EnsureFinished();
			}
		}
	}

	public class BlobQuery : StoreQuery
	{
		public BlobId BlobId { get; set; }

		public ulong StorageToken { get; set; }

		public Blob QueriedBlob { get; set; }
	}

	public class GetBlobsByStorageToken : StoreQuery
	{
		public ulong StorageToken { get; set; }

		public byte? OfBlobType { get; set; }

		public ICollection<Blob> QueriedBlobs { get; set; }
	}

	public class ChangesQuery : StoreQuery
	{
		public ulong WaterlineBsn { get; set; }

		public BlobTagExcludeFilter ExcludeFilter { get; set; }

		public ulong? BlobBytesQuota { get; set; }

		public ICollection<Blob> QueriedBlobs { get; set; }

		public ulong NewWaterlineBsn { get; set; }

		public bool AreChangesIncomplete { get; set; }

		public ChangesQuery()
		{
			BlobBytesQuota = ulong.MaxValue;
		}
	}

	public abstract class Update
	{
		public class FinalizeUpdateResults
		{
			public IDictionary<BlobId, ulong> BlobIdToStorageTokens { get; private set; }

			public FinalizeUpdateResults(IDictionary<BlobId, ulong> blobIdToStorageTokens)
			{
				BlobIdToStorageTokens = blobIdToStorageTokens;
			}

			public FinalizeUpdateResults(IEnumerable<FinalizeUpdateResults> results, bool merge = false)
			{
				BlobIdToStorageTokens = new Dictionary<BlobId, ulong>();
				foreach (KeyValuePair<BlobId, ulong> item in results.WhereNotNull().SelectMany((FinalizeUpdateResults x) => x.BlobIdToStorageTokens))
				{
					if (!merge && BlobIdToStorageTokens.ContainsKey(item.Key))
					{
						throw new ArgumentException();
					}
					BlobIdToStorageTokens[item.Key] = item.Value;
				}
			}

			public FinalizeUpdateResults(bool merge, params FinalizeUpdateResults[] results)
				: this(results, merge)
			{
			}

			public void UpdateStorageToken(BlobId blobId, ref ulong storageToken)
			{
				if (BlobIdToStorageTokens.TryGetValue(blobId, out var value))
				{
					storageToken = value;
				}
			}

			public Blob UpdateStorageTokenInBlob(Blob blob)
			{
				if (!BlobIdToStorageTokens.TryGetValue(blob.BlobId, out var value))
				{
					return blob;
				}
				return new Blob(blob.BlobId, blob.Bsn, value, blob.Data, blob.Properties);
			}

			public void UpdateBlobs(IList<Blob> blobs)
			{
				for (int i = 0; i < blobs.Count; i = checked(i + 1))
				{
					if (BlobIdToStorageTokens.TryGetValue(blobs[i].BlobId, out var value))
					{
						blobs[i] = new Blob(blobs[i].BlobId, blobs[i].Bsn, value, blobs[i].Data, blobs[i].Properties);
					}
				}
			}
		}

		public BlobStore BlobStore { get; private set; }

		public StoreUpdateOptions Options { get; private set; }

		public abstract ulong StartBsn { get; }

		public abstract IdCompressionInfo IdCompressionInfo { get; set; }

		public abstract BlackBoxWriter BlackBoxWriter { get; }

		public TransactionContext TransactionContext => Options.TransactionContext;

		protected Update(BlobStore blobStore, StoreUpdateOptions options)
		{
			BlobStore = blobStore;
			Options = options ?? StoreUpdateOptions.Default;
		}

		public abstract Blob PutBlob(BlobId blobId, Atom data, BlobProperties properties = null, ulong storageTokenIfExisting = 0uL, ulong bsnToAssign = 0uL);

		public abstract void DeleteBlobs(IEnumerable<BlobIdAndStorageToken> blobs);

		public void DeleteBlob(BlobId blobId, ulong storageToken)
		{
			DeleteBlobs(new BlobIdAndStorageToken(blobId, storageToken).AsEnumerable());
		}

		public abstract void CommitMultiSessionUpdateBlob(IEnumerable<BlobIdAndStorageToken> blobs);

		public abstract void DeleteAllExistingState();

		public abstract ulong AllocateBsn();

		public abstract void UpdateSupplementalStoreObject(SupplementalStoreObject supplementalStoreObject);

		public abstract FinalizeUpdateResults FinalizeBlobGrouping(BlobGrouping blobGrouping, IEnumerable<BlobTag> blobOrdering = null, IDictionary<ulong, IList<BlobId>> hostBlobMap = null);

		public virtual FinalizeUpdateResults FinalizeBlobGrouping(params BlobGrouping[] blobGroupings)
		{
			List<FinalizeUpdateResults> list = new List<FinalizeUpdateResults>();
			foreach (BlobGrouping blobGrouping in blobGroupings)
			{
				list.Add(FinalizeBlobGrouping(blobGrouping));
			}
			return new FinalizeUpdateResults(list);
		}

		public void Commit(out ulong bsnStart, out ulong bsnFinish)
		{
			OnCommit(out bsnStart, out bsnFinish);
			BlobStore.IncreaseRuntimeChangeCount();
		}

		public void Commit()
		{
			Commit(out var _, out var _);
		}

		public abstract void Abort();

		protected abstract void OnCommit(out ulong bsnStart, out ulong bsnFinish);
	}

	public class ReaderImpl : StoreReader
	{
		private readonly BlobStore _blobStore;

		public ReaderImpl(BlobStore blobStore)
		{
			_blobStore = blobStore;
		}

		public override void ExecuteQuery(IEnumerable<StoreQuery> queries, TransactionContext transactionContext = TransactionContext.Normal)
		{
			_blobStore.ExecuteQuery(queries, transactionContext);
		}

		public override ulong GetCurrentStoreBsn(TransactionContext transactionContext)
		{
			return _blobStore.GetCurrentStoreBsn(transactionContext);
		}
	}

	public override StoreReader Reader => new ReaderImpl(this);

	public abstract BlobCache Cache { get; }

	public abstract IdCompressionInfo IdCompressionInfo { get; }

	public abstract AggregatorVersionInfo? VersionInfo { get; }

	public abstract BlobStoreMetrics Metrics { get; }

	public abstract Update CreateUpdate(StoreUpdateOptions options = null);

	public abstract bool IsBlobCached(ulong storageToken);

	public abstract void SetBlobGroupings(BlobGroupings blobGroupings);

	public void SetBlobGroupings(params BlobGrouping[] blobGroupings)
	{
		SetBlobGroupings(new BlobGroupings(blobGroupings));
	}

	protected abstract void ExecuteQuery(IEnumerable<StoreQuery> queries, TransactionContext transactionContext = TransactionContext.Normal);

	protected abstract ulong GetCurrentStoreBsn(TransactionContext transactionContext);
}
