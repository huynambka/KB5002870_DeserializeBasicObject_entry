using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.BlobStorage;

public class AggregatorRootHostBlob : AggregatorHostBlob
{
	public class RootBuilder : Builder
	{
		public Dictionary<Type, SupplementalStoreObject> SupplementalStoreObjects { get; set; }

		public IdCompressionInfo IdCompressionInfo { get; set; }

		public BlackBox BlackBox { get; set; }

		public StoreMap StoreMap { get; set; }

		public Builder<AggregatorHostBlob> Embedded { get; private set; }

		public RootBuilder(ulong id, TransactionContext transactionContext, BlobAggregatorNew.BlobGroupingPacker.PackingSettings packingSettings)
			: base(id, transactionContext, packingSettings)
		{
			SupplementalStoreObjects = new Dictionary<Type, SupplementalStoreObject>();
			Embedded = ImmutableList.CreateBuilder<AggregatorHostBlob>();
		}

		public override AggregatorHostBlob FinishBuild(ulong bsn)
		{
			return new AggregatorRootHostBlob(base.HostBlobId, bsn, base.Tag, base.ChangeFrequency, base.BlobDictionary.ToImmutable(), base.TargetSize, base.WriteCorrelationId, base.FromMultiSessionUpdate, base.CommitType, wasInferredFromEmpty: false, new AggregatorVersionInfo(_packingSettings.InitialPackingVersion, AggregatorPackingVersion.August2017), _packingSettings.FlushGenerationNumber, ImmutableList.ToImmutableList<SupplementalStoreObject>((IEnumerable<SupplementalStoreObject>)SupplementalStoreObjects.Values), IdCompressionInfo, BlackBox, StoreMap, Embedded.ToImmutable());
		}
	}

	private class RootHostBlobBinaryHeader : BinaryHeader
	{
		public static readonly BinaryHeader Singleton = new RootHostBlobBinaryHeader();

		private readonly byte[] _signature = BitConverter.GetBytes(6905504233093220097L);

		public override byte[] Signature => _signature;

		public override ushort VersionNumber => 1;

		public override ushort VersionNumberOldestCompatible => 1;

		public override ushort OldestVersionNumberWeCanParse => 1;

		public override bool HasVersionNumbers => true;
	}

	public AggregatorVersionInfo VersionInfo { get; private set; }

	public ulong FlushGenerationNumber { get; private set; }

	public ImmutableList<SupplementalStoreObject> SupplementalStoreObjects { get; private set; }

	public IdCompressionInfo IdCompressionInfo { get; private set; }

	public BlackBox BlackBox { get; private set; }

	public StoreMap StoreMap { get; private set; }

	public ImmutableList<AggregatorHostBlob> Embedded { get; private set; }

	public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 2u);

	static AggregatorRootHostBlob()
	{
		TypeFactory<CobaltBaseTypeFactory>.Register();
		TypeFactory<CobaltCoreTypeFactory>.Register();
	}

	public static AggregatorRootHostBlob CreateEmptyRoot(ulong hostBlobId, BlobCommitType commitType, IdCompressionInfo idCompressionInfo = null)
	{
		return new AggregatorRootHostBlob(hostBlobId, 0uL, BlobTag.General, BlobChangeFrequency.Frequent, ImmutableDictionary<BlobStore.BlobId, AggregatorBlob>.Empty, 0uL, 0uL, fromMultiSessionUpdate: false, BlobCommitType.CommittedBlob, wasInferredFromEmpty: true, AggregatorVersionInfo.Current, 0uL, ImmutableList<SupplementalStoreObject>.Empty, idCompressionInfo ?? new IdCompressionInfo(), BlackBox.Empty, null, null);
	}

	public static ulong GetFlushGenerationNumber(HostBlobStore.Blob blob)
	{
		if (!BlobAggregatorNew.IsRootHostBlob(blob.HostBlobId))
		{
			throw new ArgumentOutOfRangeException();
		}
		if (!RootHostBlobBinaryHeader.Singleton.Check(blob.Data))
		{
			return 0uL;
		}
		RootHostBlobSerializationHeader rootHostBlobSerializationHeader = CobaltSerializable.Deserialize<RootHostBlobSerializationHeader>(blob.Data, RootHostBlobBinaryHeader.Singleton);
		return rootHostBlobSerializationHeader.FlushGenerationNumber;
	}

	public static AggregatorRootHostBlob LoadExistingRoot(HostBlobStore.Blob blob)
	{
		if (!BlobAggregatorNew.IsRootHostBlob(blob.HostBlobId))
		{
			throw new ArgumentOutOfRangeException();
		}
		if (!RootHostBlobBinaryHeader.Singleton.Check(blob.Data))
		{
			return (AggregatorRootHostBlob)AggregatorHostBlob.LoadLegacyAggregatorFormat(blob, null);
		}
		RootHostBlobSerializationHeader rootHostBlobSerializationHeader = CobaltSerializable.Deserialize<RootHostBlobSerializationHeader>(blob.Data, RootHostBlobBinaryHeader.Singleton);
		using (new PushGlobalGuidTable((rootHostBlobSerializationHeader.IdCompressionInfo != null) ? rootHostBlobSerializationHeader.IdCompressionInfo.GuidTable : null))
		{
			AggregatorRootHostBlob aggregatorRootHostBlob = (AggregatorRootHostBlob)CobaltSerializable.Deserialize<AggregatorHostBlob>(rootHostBlobSerializationHeader.SerializedBlobData);
			aggregatorRootHostBlob.CommitType = blob.CommitType;
			aggregatorRootHostBlob.IdCompressionInfo = rootHostBlobSerializationHeader.IdCompressionInfo;
			aggregatorRootHostBlob.FlushGenerationNumber = rootHostBlobSerializationHeader.FlushGenerationNumber;
			return aggregatorRootHostBlob;
		}
	}

	public static IdCompressionInfo LoadIdCompressionInfo(HostBlobStore.Blob blob)
	{
		if (!BlobAggregatorNew.IsRootHostBlob(blob.HostBlobId))
		{
			throw new ArgumentOutOfRangeException();
		}
		if (!RootHostBlobBinaryHeader.Singleton.Check(blob.Data))
		{
			return AggregatorHostBlob.LoadIdCompressionInfoFromLegacyAggregatorFormat(blob);
		}
		RootHostBlobSerializationHeader rootHostBlobSerializationHeader = CobaltSerializable.Deserialize<RootHostBlobSerializationHeader>(blob.Data, RootHostBlobBinaryHeader.Singleton);
		return rootHostBlobSerializationHeader.IdCompressionInfo;
	}

	public static bool IsNewFormat(HostBlobStore.Blob blob)
	{
		return RootHostBlobBinaryHeader.Singleton.Check(blob.Data);
	}

	internal AggregatorRootHostBlob(ulong hostBlobId, ulong bsn, BlobTag tag, BlobChangeFrequency changeFrequency, ImmutableDictionary<BlobStore.BlobId, AggregatorBlob> blobs, ulong targetSize, ulong writeCorrelationId, bool fromMultiSessionUpdate, BlobCommitType commitType, bool wasInferredFromEmpty, AggregatorVersionInfo versionInfo, ulong flushGenerationNumber, ImmutableList<SupplementalStoreObject> supplementalStoreObjects, IdCompressionInfo idCompressionInfo, BlackBox blackBox, StoreMap storeMap, ImmutableList<AggregatorHostBlob> embedded)
		: base(hostBlobId, bsn, tag, changeFrequency, blobs, targetSize, writeCorrelationId, fromMultiSessionUpdate, commitType, wasInferredFromEmpty)
	{
		VersionInfo = versionInfo;
		FlushGenerationNumber = flushGenerationNumber;
		SupplementalStoreObjects = supplementalStoreObjects ?? ImmutableList<SupplementalStoreObject>.Empty;
		IdCompressionInfo = idCompressionInfo;
		BlackBox = blackBox;
		StoreMap = storeMap;
		Embedded = embedded ?? ImmutableList<AggregatorHostBlob>.Empty;
	}

	public override Atom Serialize()
	{
		RootHostBlobSerializationHeader rootHostBlobSerializationHeader = new RootHostBlobSerializationHeader();
		rootHostBlobSerializationHeader.IdCompressionInfo = IdCompressionInfo;
		rootHostBlobSerializationHeader.SerializedBlobData = CobaltSerializable.Serialize(this);
		rootHostBlobSerializationHeader.FlushGenerationNumber = FlushGenerationNumber;
		return CobaltSerializable.Serialize(rootHostBlobSerializationHeader, RootHostBlobBinaryHeader.Singleton);
	}

	public AggregatorRootHostBlob()
	{
	}

	protected override void Serialize(PolymorphicTypeSerializationWriter polyWriter)
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		base.Serialize(polyWriter);
		PolymorphicTypeSerializationWriter.OurWriter writer = polyWriter.GetWriter();
		IBinarySerializationWriter binarySerializationWriter = writer;
		if (binarySerializationWriter == null)
		{
			throw new NotSupportedException();
		}
		ulong num = 0uL;
		num = checked(num + AggregatorVersionInfo.GetBinarySerializedSize(VersionInfo));
		binarySerializationWriter.WriteBeginItemGroup(0, num);
		AggregatorVersionInfo.WriteToBinary(binarySerializationWriter.BinaryWriter, VersionInfo);
		if (BlackBox != null)
		{
			BlackBox.Serialize(writer, 3);
		}
		if (StoreMap != null)
		{
			StoreMap.Serialize(writer, 4);
		}
		writer.WriteBeginElement(5);
		if (Embedded != null)
		{
			Enumerator<AggregatorHostBlob> enumerator = Embedded.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					enumerator.Current?.Serialize(writer, 1, 0);
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
			}
		}
		writer.WriteEndElement();
		writer.WriteBeginElement(6);
		if (SupplementalStoreObjects != null)
		{
			Enumerator<SupplementalStoreObject> enumerator2 = SupplementalStoreObjects.GetEnumerator();
			try
			{
				while (enumerator2.MoveNext())
				{
					enumerator2.Current?.Serialize(writer, 1, 0);
				}
			}
			finally
			{
				((IDisposable)enumerator2/*cast due to .constrained prefix*/).Dispose();
			}
		}
		writer.WriteEndElement();
		writer.Finish();
	}

	public AggregatorRootHostBlob(PolymorphicTypeSerializationReader polyReader)
		: base(polyReader)
	{
		SerializationReader nextReader = polyReader.GetNextReader();
		BinaryItemGroupReader binaryItemGroupReader;
		while ((binaryItemGroupReader = (BinaryItemGroupReader)nextReader.ReadNextItemGroup()) != null)
		{
			int itemGroupId = binaryItemGroupReader.ItemGroupId;
			if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
			{
				VersionInfo = AggregatorVersionInfo.ReadFromBinary(binaryItemGroupReader.BinaryReader);
			}
			binaryItemGroupReader.EnsureFinished();
		}
		Embedded = ImmutableList<AggregatorHostBlob>.Empty;
		SupplementalStoreObjects = ImmutableList<SupplementalStoreObject>.Empty;
		SerializationReader serializationReader;
		while ((serializationReader = nextReader.ReadNextChild()) != null)
		{
			switch (serializationReader.ElementId)
			{
			case 3:
				BlackBox = BlackBox.Deserialize((BinarySerializationReader)serializationReader);
				break;
			case 4:
				StoreMap = StoreMap.Deserialize((BinarySerializationReader)serializationReader);
				break;
			case 5:
			{
				Builder<AggregatorHostBlob> val2 = ImmutableList.CreateBuilder<AggregatorHostBlob>();
				serializationReader.SkipRemainingItemGroups();
				SerializationReader serializationReader3;
				while ((serializationReader3 = serializationReader.ReadNextChild()) != null)
				{
					if (serializationReader3.ElementId == 1)
					{
						AggregatorHostBlob aggregatorHostBlob = AggregatorHostBlob.Deserialize((BinarySerializationReader)serializationReader3);
						val2.Add(aggregatorHostBlob);
					}
				}
				Embedded = val2.ToImmutable();
				break;
			}
			case 6:
			{
				Builder<SupplementalStoreObject> val = ImmutableList.CreateBuilder<SupplementalStoreObject>();
				serializationReader.SkipRemainingItemGroups();
				SerializationReader serializationReader2;
				while ((serializationReader2 = serializationReader.ReadNextChild()) != null)
				{
					if (serializationReader2.ElementId == 1)
					{
						SupplementalStoreObject supplementalStoreObject = SupplementalStoreObject.Deserialize((BinarySerializationReader)serializationReader2);
						val.Add(supplementalStoreObject);
					}
				}
				SupplementalStoreObjects = val.ToImmutable();
				break;
			}
			}
		}
	}
}
