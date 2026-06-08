using System;
using System.Collections.Immutable;
using Cobalt.Base;
using Cobalt.Serialization;

namespace Cobalt;

[Request(RequestCategory.Cell)]
[RequestSupportsCProtocol]
public class PutDataElementsRequest : RequestBase<PutDataElementsRequest.InputType, PutDataElementsRequest.OutputType>
{
	[AutoRandomFromFields]
	[RequestInput]
	public class InputType : RequestInputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 69u);

		public DataElementId StorageIndexId { get; set; }

		public DataElementId StorageIndexIdExpected { get; set; }

		public bool ImplyNullExpectedIfNoMapping { get; set; }

		public bool RequireStorageMappingsRooted { get; set; }

		public bool FavorCoherencyFailureOverNotFound { get; set; }

		public bool ExtendedCoherencyUpdate { get; set; }

		public Knowledge ClientKnowledge { get; set; }

		public PutChangesRequest.Type PutChangesType { get; set; }

		public LockId? LockId { get; set; }

		public bool ReturnAppliedStorageIndexIdEntries { get; set; }

		public bool ReturnDataElementsAdded { get; set; }

		public bool CoherencyCheckOnlyAppliedIndexEntries { get; set; }

		public bool FullFileReplacePut { get; set; }

		public FileHash ExpectedFinalDataHash { get; set; }

		public VersioningBehavior RequestedVersioningBehavior { get; set; }

		public InputType()
		{
		}

		public override void AddToRequestInRequestBatch(RequestBatch requestBatch, uint requestId)
		{
			PutDataElementsRequest putDataElementsRequest = requestBatch.CreateRequest<PutDataElementsRequest>();
			putDataElementsRequest.Input = this;
		}

		protected override void Serialize(PolymorphicTypeSerializationWriter polyWriter)
		{
			base.Serialize(polyWriter);
			PolymorphicTypeSerializationWriter.OurWriter writer = polyWriter.GetWriter();
			IBinarySerializationWriter binarySerializationWriter = writer;
			if (binarySerializationWriter == null)
			{
				throw new NotSupportedException();
			}
			ushort num = 0;
			checked
			{
				num = (ushort)(num | (CoherencyCheckOnlyAppliedIndexEntries ? 128 : 0));
				num = (ushort)(num | (ImplyNullExpectedIfNoMapping ? 1 : 0));
				num = (ushort)(num | (ReturnDataElementsAdded ? 32 : 0));
				num = (ushort)(num | (RequireStorageMappingsRooted ? 2 : 0));
				num = (ushort)(num | (FullFileReplacePut ? 256 : 0));
				num = (ushort)(num | (ReturnAppliedStorageIndexIdEntries ? 16 : 0));
				num = (ushort)(num | (ExtendedCoherencyUpdate ? 8 : 0));
				num = (ushort)(num | (FavorCoherencyFailureOverNotFound ? 4 : 0));
				ulong num2 = 0uL;
				num2 += DataElementId.GetBinarySerializedSize(StorageIndexId);
				num2 += DataElementId.GetBinarySerializedSize(StorageIndexIdExpected);
				num2 += UInt64BinarySerializer.GetBinarySerializedSize(unchecked((ulong)PutChangesType));
				num2++;
				if (LockId.HasValue)
				{
					num2 += Cobalt.Base.LockId.GetBinarySerializedSize(LockId.Value);
				}
				num2 += UInt64BinarySerializer.GetBinarySerializedSize(unchecked((ulong)RequestedVersioningBehavior));
				num2 += 2;
				binarySerializationWriter.WriteBeginItemGroup(0, num2);
				DataElementId.WriteToBinary(binarySerializationWriter.BinaryWriter, StorageIndexId);
				DataElementId.WriteToBinary(binarySerializationWriter.BinaryWriter, StorageIndexIdExpected);
			}
			UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, (ulong)PutChangesType);
			if (LockId.HasValue)
			{
				binarySerializationWriter.BinaryWriter.Write((byte)1);
				Cobalt.Base.LockId.WriteToBinary(binarySerializationWriter.BinaryWriter, LockId.Value);
			}
			else
			{
				binarySerializationWriter.BinaryWriter.Write((byte)0);
			}
			UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, (ulong)RequestedVersioningBehavior);
			binarySerializationWriter.BinaryWriter.Write(num);
			if (ClientKnowledge != null)
			{
				ClientKnowledge.Serialize(writer, 2);
			}
			if (ExpectedFinalDataHash != null)
			{
				ExpectedFinalDataHash.Serialize(writer, 3);
			}
			writer.Finish();
		}

		public InputType(PolymorphicTypeSerializationReader polyReader)
			: base(polyReader)
		{
			SerializationReader nextReader = polyReader.GetNextReader();
			BinaryItemGroupReader binaryItemGroupReader;
			while ((binaryItemGroupReader = (BinaryItemGroupReader)nextReader.ReadNextItemGroup()) != null)
			{
				int itemGroupId = binaryItemGroupReader.ItemGroupId;
				if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
				{
					StorageIndexId = DataElementId.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					if (binaryItemGroupReader.MoreItems)
					{
						StorageIndexIdExpected = DataElementId.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						if (binaryItemGroupReader.MoreItems)
						{
							ulong num = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
							PutChangesType = (PutChangesRequest.Type)checked((uint)num);
							if (binaryItemGroupReader.MoreItems)
							{
								if (binaryItemGroupReader.BinaryReader.ReadByte() > 0)
								{
									LockId = Cobalt.Base.LockId.ReadFromBinary(binaryItemGroupReader.BinaryReader);
								}
								if (binaryItemGroupReader.MoreItems)
								{
									ulong num2 = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
									RequestedVersioningBehavior = (VersioningBehavior)checked((uint)num2);
									if (binaryItemGroupReader.MoreItems)
									{
										ushort num3 = binaryItemGroupReader.BinaryReader.ReadUInt16();
										ImplyNullExpectedIfNoMapping = (num3 & 1) > 0;
										RequireStorageMappingsRooted = (num3 & 2) > 0;
										FavorCoherencyFailureOverNotFound = (num3 & 4) > 0;
										ExtendedCoherencyUpdate = (num3 & 8) > 0;
										ReturnAppliedStorageIndexIdEntries = (num3 & 0x10) > 0;
										ReturnDataElementsAdded = (num3 & 0x20) > 0;
										CoherencyCheckOnlyAppliedIndexEntries = (num3 & 0x80) > 0;
										FullFileReplacePut = (num3 & 0x100) > 0;
									}
								}
							}
						}
					}
				}
				binaryItemGroupReader.EnsureFinished();
			}
			SerializationReader serializationReader;
			while ((serializationReader = nextReader.ReadNextChild()) != null)
			{
				switch (serializationReader.ElementId)
				{
				case 2:
					ClientKnowledge = Knowledge.Deserialize((BinarySerializationReader)serializationReader);
					break;
				case 3:
					ExpectedFinalDataHash = FileHash.Deserialize((BinarySerializationReader)serializationReader);
					break;
				}
			}
		}

		protected InputType(InputType source)
			: base(source)
		{
			StorageIndexId = source.StorageIndexId;
			StorageIndexIdExpected = source.StorageIndexIdExpected;
			ImplyNullExpectedIfNoMapping = source.ImplyNullExpectedIfNoMapping;
			RequireStorageMappingsRooted = source.RequireStorageMappingsRooted;
			FavorCoherencyFailureOverNotFound = source.FavorCoherencyFailureOverNotFound;
			ExtendedCoherencyUpdate = source.ExtendedCoherencyUpdate;
			ClientKnowledge = ((source.ClientKnowledge != null) ? ((Knowledge)source.ClientKnowledge.Clone()) : null);
			PutChangesType = source.PutChangesType;
			LockId = source.LockId;
			ReturnAppliedStorageIndexIdEntries = source.ReturnAppliedStorageIndexIdEntries;
			ReturnDataElementsAdded = source.ReturnDataElementsAdded;
			CoherencyCheckOnlyAppliedIndexEntries = source.CoherencyCheckOnlyAppliedIndexEntries;
			FullFileReplacePut = source.FullFileReplacePut;
			ExpectedFinalDataHash = ((source.ExpectedFinalDataHash != null) ? ((FileHash)source.ExpectedFinalDataHash.Clone()) : null);
			RequestedVersioningBehavior = source.RequestedVersioningBehavior;
		}

		public override object Clone()
		{
			return new InputType(this);
		}
	}

	[AutoRandomFromFields]
	[RequestOutput]
	public class OutputType : RequestOutputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 69u);

		public Knowledge ResultantKnowledge { get; set; }

		public DataElementId AppliedStorageIndexId { get; set; }

		public ImmutableList<DataElementId> DataElementsAdd { get; set; }

		public VersionToken PreChangeVersionToken { get; set; }

		public bool PreChangeVersionTokenIsRestorable { get; set; }

		public OutputType()
		{
		}

		public override void AddToRequestInRequestBatch(RequestBatch requestBatch, uint requestId)
		{
			Request request = requestBatch.GetRequest(requestId);
			request.OutputObject = this;
		}

		protected override void Serialize(PolymorphicTypeSerializationWriter polyWriter)
		{
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			base.Serialize(polyWriter);
			PolymorphicTypeSerializationWriter.OurWriter writer = polyWriter.GetWriter();
			IBinarySerializationWriter binarySerializationWriter = writer;
			if (binarySerializationWriter == null)
			{
				throw new NotSupportedException();
			}
			byte b = 0;
			checked
			{
				b = (byte)(b | (PreChangeVersionTokenIsRestorable ? 1 : 0));
				ulong num = 0uL;
				num += DataElementId.GetBinarySerializedSize(AppliedStorageIndexId);
				if (DataElementsAdd != null)
				{
					num += UInt64BinarySerializer.GetBinarySerializedSize((uint)DataElementsAdd.Count);
					Enumerator<DataElementId> enumerator = DataElementsAdd.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							DataElementId current = enumerator.Current;
							num += DataElementId.GetBinarySerializedSize(current);
						}
					}
					finally
					{
						((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
					}
				}
				else
				{
					num += UInt64BinarySerializer.GetBinarySerializedSize(0uL);
				}
				num++;
				binarySerializationWriter.WriteBeginItemGroup(0, num);
				DataElementId.WriteToBinary(binarySerializationWriter.BinaryWriter, AppliedStorageIndexId);
				if (DataElementsAdd != null)
				{
					UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, (uint)DataElementsAdd.Count);
					Enumerator<DataElementId> enumerator2 = DataElementsAdd.GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							DataElementId current2 = enumerator2.Current;
							DataElementId.WriteToBinary(binarySerializationWriter.BinaryWriter, current2);
						}
					}
					finally
					{
						((IDisposable)enumerator2/*cast due to .constrained prefix*/).Dispose();
					}
				}
				else
				{
					UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, 0uL);
				}
				binarySerializationWriter.BinaryWriter.Write(b);
				if (ResultantKnowledge != null)
				{
					ResultantKnowledge.Serialize(writer, 2);
				}
				if (PreChangeVersionToken != null)
				{
					PreChangeVersionToken.Serialize(writer, 3);
				}
				writer.Finish();
			}
		}

		public OutputType(PolymorphicTypeSerializationReader polyReader)
			: base(polyReader)
		{
			SerializationReader nextReader = polyReader.GetNextReader();
			BinaryItemGroupReader binaryItemGroupReader;
			while ((binaryItemGroupReader = (BinaryItemGroupReader)nextReader.ReadNextItemGroup()) != null)
			{
				int itemGroupId = binaryItemGroupReader.ItemGroupId;
				if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
				{
					AppliedStorageIndexId = DataElementId.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					if (binaryItemGroupReader.MoreItems)
					{
						ulong num = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						Builder<DataElementId> val = ImmutableList.CreateBuilder<DataElementId>();
						for (ulong num2 = 0uL; num2 < num; num2 = checked(num2 + 1))
						{
							DataElementId dataElementId = DataElementId.ReadFromBinary(binaryItemGroupReader.BinaryReader);
							val.Add(dataElementId);
						}
						DataElementsAdd = val.ToImmutable();
						if (binaryItemGroupReader.MoreItems)
						{
							byte b = binaryItemGroupReader.BinaryReader.ReadByte();
							PreChangeVersionTokenIsRestorable = (b & 1) > 0;
						}
					}
				}
				binaryItemGroupReader.EnsureFinished();
			}
			SerializationReader serializationReader;
			while ((serializationReader = nextReader.ReadNextChild()) != null)
			{
				switch (serializationReader.ElementId)
				{
				case 2:
					ResultantKnowledge = Knowledge.Deserialize((BinarySerializationReader)serializationReader);
					break;
				case 3:
					PreChangeVersionToken = VersionToken.Deserialize((BinarySerializationReader)serializationReader);
					break;
				}
			}
		}

		protected OutputType(OutputType source)
			: base(source)
		{
			ResultantKnowledge = ((source.ResultantKnowledge != null) ? ((Knowledge)source.ResultantKnowledge.Clone()) : null);
			AppliedStorageIndexId = source.AppliedStorageIndexId;
			DataElementsAdd = source.DataElementsAdd;
			PreChangeVersionToken = ((source.PreChangeVersionToken != null) ? ((VersionToken)source.PreChangeVersionToken.Clone()) : null);
			PreChangeVersionTokenIsRestorable = source.PreChangeVersionTokenIsRestorable;
		}

		public override object Clone()
		{
			return new OutputType(this);
		}
	}

	public override RequestKind Kind => RequestKind.PutDataElementsRequest;

	public override bool FailOnFileNotFound => false;

	public override bool TargetsSpecificPartition => true;

	public override bool HasSideEffects => true;
}
