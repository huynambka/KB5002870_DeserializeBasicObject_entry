using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.PerformanceTracing;
using Cobalt.Serialization;
using Cobalt.SerializationElements.HostBlob;
using Cobalt.SerializationElements.IdCompressionInfo;

namespace Cobalt.BlobStorage;

public class AggregatorHostBlob : ICobaltSerializable
{
	public class Builder
	{
		public const ulong PerBlobOverheadBytes = 40uL;

		public const ulong HostBlobOverHeadBytes = 16uL;

		public const ulong RootOverHeadBytes = 1024uL;

		protected readonly BlobAggregatorNew.BlobGroupingPacker.PackingSettings _packingSettings;

		protected bool _areTagAndFrequencySet;

		public ulong HostBlobId { get; private set; }

		public BlobTag Tag { get; set; }

		public BlobChangeFrequency ChangeFrequency { get; set; }

		public Builder<BlobStore.BlobId, AggregatorBlob> BlobDictionary { get; private set; }

		public IEnumerable<AggregatorBlob> Blobs => BlobDictionary.Values;

		public ulong TargetSize { get; private set; }

		public ulong WriteCorrelationId { get; set; }

		public bool FromMultiSessionUpdate { get; private set; }

		public BlobCommitType CommitType { get; private set; }

		public ulong CurrentSize { get; private set; }

		public Builder(ulong id, TransactionContext transactionContext, BlobAggregatorNew.BlobGroupingPacker.PackingSettings packingSettings)
		{
			HostBlobId = id;
			CommitType = ((transactionContext == TransactionContext.MultiSession) ? BlobCommitType.MultiSessionUpdateBlob : BlobCommitType.CommittedBlob);
			FromMultiSessionUpdate = transactionContext == TransactionContext.MultiSession;
			TargetSize = packingSettings.TargetBlobSize;
			WriteCorrelationId = packingSettings.WriteCorrelationId;
			if (BlobAggregatorNew.IsRootHostBlob(id))
			{
				Tag = BlobTag.General;
				CurrentSize = 1024uL;
			}
			BlobDictionary = ImmutableDictionary.CreateBuilder<BlobStore.BlobId, AggregatorBlob>();
			_packingSettings = packingSettings;
		}

		public virtual AggregatorHostBlob FinishBuild(ulong bsn)
		{
			return new AggregatorHostBlob(HostBlobId, bsn, Tag, ChangeFrequency, BlobDictionary.ToImmutable(), TargetSize, WriteCorrelationId, FromMultiSessionUpdate, CommitType, wasInferredFromEmpty: false);
		}

		public void UpdateBlob(AggregatorBlob blob)
		{
			checked
			{
				AggregatorBlob aggregatorBlob = default(AggregatorBlob);
				if (BlobDictionary.TryGetValue(blob.BlobId, ref aggregatorBlob))
				{
					BlobDictionary.Remove(blob.BlobId);
					CurrentSize -= (_packingSettings.PackBasedOnDataSizesOnly ? ((ulong)aggregatorBlob.Data.Length) : aggregatorBlob.EstimatedSize);
				}
				if (!_areTagAndFrequencySet)
				{
					if (!BlobAggregator.IsRootHostBlob(HostBlobId) || blob.Properties.StoreInRoot)
					{
						Tag = blob.Properties.Tag;
						ChangeFrequency = blob.Properties.ChangeFrequency;
						_areTagAndFrequencySet = true;
					}
				}
				else
				{
					BlobAggregator.IsRootHostBlob(HostBlobId);
				}
				AggregatorBlob aggregatorBlob2 = new AggregatorBlob(blob.BlobId, blob.Bsn, HostBlobId, blob.Data, blob.Properties, blob.WriteCorrelationId, blob.FromMultiSessionUpdate);
				BlobDictionary.Add(aggregatorBlob2.BlobId, aggregatorBlob2);
				CurrentSize += (_packingSettings.PackBasedOnDataSizesOnly ? ((ulong)aggregatorBlob2.Data.Length) : aggregatorBlob2.EstimatedSize);
			}
		}
	}

	private class HostBlobBinaryHeader : BinaryHeader
	{
		public static readonly BinaryHeader Singleton = new HostBlobBinaryHeader();

		private readonly byte[] _signature = BitConverter.GetBytes(1102989125603970328L);

		public override byte[] Signature => _signature;

		public override ushort VersionNumber => 1;

		public override ushort VersionNumberOldestCompatible => 1;

		public override ushort OldestVersionNumberWeCanParse => 1;

		public override bool HasVersionNumbers => true;
	}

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

	private ulong? _maxBsn;

	public ulong HostBlobId { get; private set; }

	public ulong Bsn { get; private set; }

	public BlobTag Tag { get; private set; }

	public BlobChangeFrequency ChangeFrequency { get; private set; }

	public ImmutableDictionary<BlobStore.BlobId, AggregatorBlob> BlobDictionary { get; private set; }

	public IEnumerable<AggregatorBlob> Blobs => BlobDictionary.Values;

	public ulong TotalEstimatedStoredBlobSize => Blobs.Aggregate(0uL, (ulong acc, AggregatorBlob x) => checked(acc + x.EstimatedSize));

	public ulong TotalBlobSize => Blobs.Aggregate(0uL, (ulong acc, AggregatorBlob x) => checked(acc + (ulong)x.Data.Length));

	public ulong TargetSize { get; private set; }

	public ulong WriteCorrelationId { get; private set; }

	public bool FromMultiSessionUpdate { get; private set; }

	public BlobCommitType CommitType { get; protected set; }

	public bool WasInferredFromNotExist { get; private set; }

	public ulong MaxBsn
	{
		get
		{
			if (!_maxBsn.HasValue)
			{
				_maxBsn = ((BlobDictionary.Count > 0) ? BlobDictionary.Values.Select((AggregatorBlob x) => x.Bsn).Max() : 0);
			}
			return _maxBsn.Value;
		}
	}

	public virtual uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 1u);

	public static AggregatorHostBlob LoadExisting(HostBlobStore.Blob blob, IdCompressionInfo idCompressionInfo)
	{
		if (BlobAggregatorNew.IsRootHostBlob(blob.HostBlobId))
		{
			return AggregatorRootHostBlob.LoadExistingRoot(blob);
		}
		using (new PushGlobalGuidTable(idCompressionInfo?.GuidTable))
		{
			if (HostBlobBinaryHeader.Singleton.Check(blob.Data))
			{
				AggregatorHostBlob aggregatorHostBlob = CobaltSerializable.Deserialize<AggregatorHostBlob>(blob.Data, HostBlobBinaryHeader.Singleton);
				aggregatorHostBlob.CommitType = blob.CommitType;
				return aggregatorHostBlob;
			}
			return LoadLegacyAggregatorFormat(blob, idCompressionInfo);
		}
	}

	protected static AggregatorHostBlob LoadLegacyAggregatorFormat(HostBlobStore.Blob hostBlob, IdCompressionInfo idCompressionInfoX)
	{
		using (ComponentTracer.Create(ComponentId.BlobAggregator, Log.Level.VerboseEx, "LoadLegacyAggregatorFormat", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\BlobStorage\\BlobAggregatorNew.cs", 2348))
		{
			using (new PushIdNamespace(IdNamespace))
			{
				using PushGlobalGuidTable pushGlobalGuidTable = new PushGlobalGuidTable(idCompressionInfoX?.GuidTable);
				HostBlobElement hostBlobElement = HostBlobElement.Read(hostBlob.Data, 0uL);
				Builder<BlobStore.BlobId, AggregatorBlob> val = null;
				IdCompressionInfo idCompressionInfo = null;
				BlackBox blackBox = null;
				StoreMap storeMap = null;
				foreach (SerializationElementManual.ChildHelper item in hostBlobElement.ReadAllChildren())
				{
					if (item.Is<IdCompressionInfoElement>())
					{
						idCompressionInfo = IdCompressionInfo.FromSerialization(IdCompressionInfoElement.Deserialize(item.GetReader()));
						pushGlobalGuidTable.GuidTable = idCompressionInfo.GuidTable;
					}
					if (item.Is<BlackBox.BlackBoxRootElement>())
					{
						blackBox = BlackBox.Deserialize(item.GetReader());
					}
					if (item.Is<StoreMapSerializationElement>())
					{
						storeMap = StoreMap.Deserialize(item.GetReader());
					}
					if (!item.Is<ContainedBlobsElement>())
					{
						continue;
					}
					ContainedBlobsElement containedBlobsElement = ContainedBlobsElement.Deserialize(item.GetReader());
					val = ImmutableDictionary.CreateBuilder<BlobStore.BlobId, AggregatorBlob>();
					foreach (SerializationElement child in containedBlobsElement.Children)
					{
						AggregatorBlob aggregatorBlob = null;
						if (child is ContainedBlobElement containedBlobElement)
						{
							BlobStore.BlobProperties properties = new BlobStore.BlobProperties(checked((byte)containedBlobElement.BlobType), (BlobChangeFrequency)checked((uint)containedBlobElement.BlobChangeFrequency), UInt64ToBlobTag(containedBlobElement.BlobTag), nonAggregatable: false, BlobAggregator.IsRootHostBlob(hostBlob.HostBlobId));
							aggregatorBlob = new AggregatorBlob(new BlobStore.BlobId(containedBlobElement.BlobIdExtendedGuid, checked((uint)containedBlobElement.BlobIdInteger)), containedBlobElement.BlobSequenceNumber, hostBlob.HostBlobId, containedBlobElement.Data, properties, containedBlobElement.WriteCorrelationId, containedBlobElement.FromMultiSessionUpdate);
						}
						ContainedMoveableBlobElement containedMoveableBlobElement = child as ContainedMoveableBlobElement;
						if (aggregatorBlob == null && containedMoveableBlobElement != null)
						{
							BlobStore.BlobProperties properties2 = new BlobStore.BlobProperties(checked((byte)containedMoveableBlobElement.BlobType), (BlobChangeFrequency)checked((uint)containedMoveableBlobElement.BlobChangeFrequency), UInt64ToBlobTag(containedMoveableBlobElement.BlobTag));
							aggregatorBlob = new AggregatorBlob(new BlobStore.BlobId(containedMoveableBlobElement.BlobIdExtendedGuid, checked((uint)containedMoveableBlobElement.BlobIdInteger)), containedMoveableBlobElement.BlobSequenceNumber, hostBlob.HostBlobId, containedMoveableBlobElement.Data, properties2, containedMoveableBlobElement.WriteCorrelationId, containedMoveableBlobElement.FromMultiSessionUpdate);
						}
						ContainedNonAggregatableBlobElement containedNonAggregatableBlobElement = child as ContainedNonAggregatableBlobElement;
						if (aggregatorBlob == null && containedNonAggregatableBlobElement != null)
						{
							BlobStore.BlobProperties properties3 = new BlobStore.BlobProperties(checked((byte)containedNonAggregatableBlobElement.BlobType), (BlobChangeFrequency)checked((uint)containedNonAggregatableBlobElement.BlobChangeFrequency), UInt64ToBlobTag(containedNonAggregatableBlobElement.BlobTag), nonAggregatable: true);
							aggregatorBlob = new AggregatorBlob(new BlobStore.BlobId(containedNonAggregatableBlobElement.BlobIdExtendedGuid, checked((uint)containedNonAggregatableBlobElement.BlobIdInteger)), containedNonAggregatableBlobElement.BlobSequenceNumber, hostBlob.HostBlobId, containedNonAggregatableBlobElement.Data, properties3, containedNonAggregatableBlobElement.WriteCorrelationId, containedNonAggregatableBlobElement.FromMultiSessionUpdate);
						}
						if (aggregatorBlob != null)
						{
							if (aggregatorBlob.Bsn >= hostBlob.Bsn)
							{
								string message = $"StoreCorrupt contained blob BSN {aggregatorBlob.Bsn} is > host blob BSN {hostBlob.Bsn}";
								Log.WriteTag(24146449u, ComponentId.BlobAggregator, Log.Level.Critical, message);
								throw new ErrorExceptionTag(24146450u, ErrorValue.AggregatorCorruptContainedBsnGreaterHostBsn, message);
							}
							val.Add(aggregatorBlob.BlobId, aggregatorBlob);
						}
					}
					break;
				}
				if (val == null)
				{
					SerializationElement.ThrowExpectedNotFound();
				}
				if (BlobAggregatorNew.IsRootHostBlob(hostBlob.HostBlobId))
				{
					ulong hostBlobId = hostBlob.HostBlobId;
					ulong bsn = hostBlob.Bsn;
					BlobTag tag = UInt64ToBlobTag(hostBlobElement.Tag);
					uint changeFrequency = checked((uint)hostBlobElement.Frequency);
					ImmutableDictionary<BlobStore.BlobId, AggregatorBlob> blobs = val.ToImmutable();
					ulong targetSize = hostBlobElement.TargetSize;
					ulong writeCorrelationId = hostBlobElement.WriteCorrelationId;
					bool fromMultiSessionUpdate = hostBlobElement.FromMultiSessionUpdate;
					AggregatorVersionInfo versionInfo = new AggregatorVersionInfo(AggregatorPackingVersion.Original, AggregatorPackingVersion.Original);
					long flushGenerationNumber = 0L;
					ImmutableList<SupplementalStoreObject> empty = ImmutableList<SupplementalStoreObject>.Empty;
					IdCompressionInfo idCompressionInfo2 = idCompressionInfo;
					StoreMap storeMap2 = storeMap;
					return new AggregatorRootHostBlob(hostBlobId, bsn, tag, (BlobChangeFrequency)changeFrequency, blobs, targetSize, writeCorrelationId, fromMultiSessionUpdate, BlobCommitType.CommittedBlob, wasInferredFromEmpty: false, versionInfo, (ulong)flushGenerationNumber, empty, idCompressionInfo2, blackBox, storeMap2, null);
				}
				return new AggregatorHostBlob(hostBlob.HostBlobId, hostBlob.Bsn, UInt64ToBlobTag(hostBlobElement.Tag), (BlobChangeFrequency)checked((uint)hostBlobElement.Frequency), val.ToImmutable(), hostBlobElement.TargetSize, hostBlobElement.WriteCorrelationId, hostBlobElement.FromMultiSessionUpdate, BlobCommitType.CommittedBlob, wasInferredFromEmpty: false);
			}
		}
	}

	protected static IdCompressionInfo LoadIdCompressionInfoFromLegacyAggregatorFormat(HostBlobStore.Blob hostBlob)
	{
		using (ComponentTracer.Create(ComponentId.BlobAggregator, Log.Level.VerboseEx, "LoadIdCompressionInfoFromLegacyAggregatorFormat", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\BlobStorage\\BlobAggregatorNew.cs", 2514))
		{
			using (new PushIdNamespace(IdNamespace))
			{
				HostBlobElement hostBlobElement = HostBlobElement.Read(hostBlob.Data, 0uL);
				foreach (SerializationElementManual.ChildHelper item in hostBlobElement.ReadAllChildren())
				{
					if (item.Is<IdCompressionInfoElement>())
					{
						return IdCompressionInfo.FromSerialization(IdCompressionInfoElement.Deserialize(item.GetReader()));
					}
				}
				return null;
			}
		}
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
		throw new ErrorExceptionTag(24146451u, ErrorValue.InvalidSerialization);
	}

	public static AggregatorHostBlob CreateEmpty(ulong hostBlobId, BlobCommitType commitType)
	{
		if (BlobAggregatorNew.IsRootHostBlob(hostBlobId))
		{
			return AggregatorRootHostBlob.CreateEmptyRoot(hostBlobId, commitType);
		}
		return new AggregatorHostBlob(hostBlobId, 0uL, BlobTag.General, BlobChangeFrequency.Frequent, ImmutableDictionary<BlobStore.BlobId, AggregatorBlob>.Empty, 0uL, 0uL, fromMultiSessionUpdate: false, commitType, wasInferredFromEmpty: true);
	}

	protected AggregatorHostBlob(ulong hostBlobId, ulong bsn, BlobTag tag, BlobChangeFrequency changeFrequency, ImmutableDictionary<BlobStore.BlobId, AggregatorBlob> blobs, ulong targetSize, ulong writeCorrelationId, bool fromMultiSessionUpdate, BlobCommitType commitType, bool wasInferredFromEmpty)
	{
		HostBlobId = hostBlobId;
		Bsn = bsn;
		TargetSize = targetSize;
		Tag = tag;
		ChangeFrequency = changeFrequency;
		WriteCorrelationId = writeCorrelationId;
		FromMultiSessionUpdate = fromMultiSessionUpdate;
		BlobDictionary = blobs;
		CommitType = commitType;
		WasInferredFromNotExist = wasInferredFromEmpty;
	}

	public BlobStore.Blob GetBlob(BlobStore.BlobId blobId)
	{
		AggregatorBlob result = default(AggregatorBlob);
		if (!BlobDictionary.TryGetValue(blobId, ref result))
		{
			return null;
		}
		return result;
	}

	public BlobStore.BlobGrouping GetBlobGrouping(BlobStore.BlobGroupings blobGroupings)
	{
		if (BlobAggregatorNew.IsRootHostBlob(HostBlobId))
		{
			return BlobStore.BlobGrouping.RootGrouping;
		}
		if (BlobDictionary.Count < 1)
		{
			throw new InvalidOperationException("Cannot determine BlobGrouping for empty host blob");
		}
		BlobStore.BlobGrouping[] array = Blobs.Select(blobGroupings.Get).Distinct().ToArray();
		if (array.Length > 1)
		{
			throw new ShipAssertFailedException("Defined blob groupings are incompatible with store state");
		}
		return array[0];
	}

	public virtual Atom Serialize()
	{
		return CobaltSerializable.Serialize(this, HostBlobBinaryHeader.Singleton);
	}

	public void SerializeToUpdate(HostBlobStore.Update update)
	{
		update.PutBlob(HostBlobId, Bsn, Serialize(), ChangeFrequency, Tag);
		if (Log.IsEnabled(ComponentId.BlobAggregator, Log.Level.VerboseEx))
		{
			Log.WriteCollection(ComponentId.BlobAggregator, Log.Level.VerboseEx, "Writing HostBlobId={0} to HostBlobStoreUpdate", (IEnumerable<KeyValuePair<BlobStore.BlobId, AggregatorBlob>>)BlobDictionary);
		}
	}

	public AggregatorHostBlob()
	{
	}

	public virtual void Serialize(SerializationWriter writer, int idOfRootElement, int scope)
	{
		PolymorphicTypeSerializationWriter polymorphicTypeSerializationWriter = new PolymorphicTypeSerializationWriter((IBinarySerializationWriter)writer, idOfRootElement, TypeId);
		Serialize(polymorphicTypeSerializationWriter);
		polymorphicTypeSerializationWriter.Finish();
	}

	protected virtual void Serialize(PolymorphicTypeSerializationWriter polyWriter)
	{
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		PolymorphicTypeSerializationWriter.OurWriter writer = polyWriter.GetWriter();
		IBinarySerializationWriter binarySerializationWriter = writer;
		if (binarySerializationWriter == null)
		{
			throw new NotSupportedException();
		}
		byte b = 0;
		checked
		{
			b = (byte)(b | (FromMultiSessionUpdate ? 1 : 0));
			ulong num = 0uL;
			num += UInt64BinarySerializer.GetBinarySerializedSize(HostBlobId);
			num += UInt64BinarySerializer.GetBinarySerializedSize(unchecked((ulong)Tag));
			num += UInt64BinarySerializer.GetBinarySerializedSize(unchecked((ulong)ChangeFrequency));
			num += UInt64BinarySerializer.GetBinarySerializedSize(TargetSize);
			num += UInt64BinarySerializer.GetBinarySerializedSize(WriteCorrelationId);
			num++;
			num += UInt64BinarySerializer.GetBinarySerializedSize(Bsn);
			binarySerializationWriter.WriteBeginItemGroup(0, num);
			UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, HostBlobId);
		}
		UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, (ulong)Tag);
		UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, (ulong)ChangeFrequency);
		UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, TargetSize);
		UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, WriteCorrelationId);
		binarySerializationWriter.BinaryWriter.Write(b);
		UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, Bsn);
		writer.WriteBeginElement(2);
		if (BlobDictionary != null)
		{
			Enumerator<BlobStore.BlobId, AggregatorBlob> enumerator = BlobDictionary.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					KeyValuePair<BlobStore.BlobId, AggregatorBlob> current = enumerator.Current;
					writer.WriteBeginElement(1);
					ulong num2 = 0uL;
					num2 = checked(num2 + BlobStore.BlobId.GetBinarySerializedSize(current.Key));
					((IBinarySerializationWriter)writer).WriteBeginItemGroup(0, num2);
					BlobStore.BlobId.WriteToBinary(((IBinarySerializationWriter)writer).BinaryWriter, current.Key);
					current.Value.Serialize(writer, 1, 0);
					writer.WriteEndElement();
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
			}
		}
		writer.WriteEndElement();
		writer.Finish();
	}

	public static AggregatorHostBlob Deserialize(SerializationReader reader)
	{
		PolymorphicTypeSerializationReader polymorphicTypeSerializationReader = new PolymorphicTypeSerializationReader(reader);
		return (AggregatorHostBlob)TypeFactoryRegistry.CreateInstance(typeof(AggregatorHostBlob), polymorphicTypeSerializationReader.TypeId, polymorphicTypeSerializationReader);
	}

	public AggregatorHostBlob(PolymorphicTypeSerializationReader polyReader)
	{
		SerializationReader nextReader = polyReader.GetNextReader();
		BinaryItemGroupReader binaryItemGroupReader;
		while ((binaryItemGroupReader = (BinaryItemGroupReader)nextReader.ReadNextItemGroup()) != null)
		{
			int itemGroupId = binaryItemGroupReader.ItemGroupId;
			if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
			{
				HostBlobId = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
				if (binaryItemGroupReader.MoreItems)
				{
					ulong num = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					Tag = (BlobTag)checked((uint)num);
					if (binaryItemGroupReader.MoreItems)
					{
						ulong num2 = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						ChangeFrequency = (BlobChangeFrequency)checked((uint)num2);
						if (binaryItemGroupReader.MoreItems)
						{
							TargetSize = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
							if (binaryItemGroupReader.MoreItems)
							{
								WriteCorrelationId = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
								if (binaryItemGroupReader.MoreItems)
								{
									byte b = binaryItemGroupReader.BinaryReader.ReadByte();
									if (binaryItemGroupReader.MoreItems)
									{
										Bsn = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
										FromMultiSessionUpdate = (b & 1) > 0;
									}
								}
							}
						}
					}
				}
			}
			binaryItemGroupReader.EnsureFinished();
		}
		BlobDictionary = ImmutableDictionary<BlobStore.BlobId, AggregatorBlob>.Empty;
		SerializationReader serializationReader;
		while ((serializationReader = nextReader.ReadNextChild()) != null)
		{
			int elementId = serializationReader.ElementId;
			if (elementId != 2)
			{
				continue;
			}
			Builder<BlobStore.BlobId, AggregatorBlob> val = ImmutableDictionary.CreateBuilder<BlobStore.BlobId, AggregatorBlob>();
			serializationReader.SkipRemainingItemGroups();
			SerializationReader serializationReader2;
			while ((serializationReader2 = serializationReader.ReadNextChild()) != null)
			{
				if (serializationReader2.ElementId == 1)
				{
					BinaryItemGroupReader binaryItemGroupReader2 = (BinaryItemGroupReader)serializationReader2.SkipToItemGroup(0);
					BlobStore.BlobId key = BlobStore.BlobId.ReadFromBinary(binaryItemGroupReader2.BinaryReader);
					serializationReader2.SkipRemainingItemGroups();
					SerializationReader serializationReader3 = serializationReader2.ReadAndExpectNextChild(1);
					AggregatorBlob value = AggregatorBlob.Deserialize((BinarySerializationReader)serializationReader3);
					serializationReader2.EnsureReadFinished();
					KeyValuePair<BlobStore.BlobId, AggregatorBlob> keyValuePair = new KeyValuePair<BlobStore.BlobId, AggregatorBlob>(key, value);
					val.Add(keyValuePair.Key, keyValuePair.Value);
				}
			}
			BlobDictionary = val.ToImmutable();
		}
	}
}
