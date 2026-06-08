using System;
using System.Collections.Immutable;
using Cobalt.Base;
using Cobalt.Serialization;

namespace Cobalt.StreamStorage;

public class CompositeBlobNodeMetadata : StreamNodeBaseMetadata
{
	public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 4u);

	public ImmutableList<DataElementId> DataElementRefs { get; set; }

	public ImmutableList<byte[]> IndexNodeRefs { get; set; }

	public CompositeBlobNodeMetadata()
	{
	}

	protected override void Serialize(PolymorphicTypeSerializationWriter polyWriter)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		base.Serialize(polyWriter);
		PolymorphicTypeSerializationWriter.OurWriter writer = polyWriter.GetWriter();
		IBinarySerializationWriter binarySerializationWriter = writer;
		if (binarySerializationWriter == null)
		{
			throw new NotSupportedException();
		}
		ulong num = 0uL;
		checked
		{
			if (DataElementRefs != null)
			{
				num += UInt64BinarySerializer.GetBinarySerializedSize((uint)DataElementRefs.Count);
				Enumerator<DataElementId> enumerator = DataElementRefs.GetEnumerator();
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
			if (IndexNodeRefs != null)
			{
				num += UInt64BinarySerializer.GetBinarySerializedSize((uint)IndexNodeRefs.Count);
				Enumerator<byte[]> enumerator2 = IndexNodeRefs.GetEnumerator();
				try
				{
					while (enumerator2.MoveNext())
					{
						byte[] current2 = enumerator2.Current;
						num += ByteArrayBinarySerializer.GetBinarySerializedSize(current2);
					}
				}
				finally
				{
					((IDisposable)enumerator2/*cast due to .constrained prefix*/).Dispose();
				}
			}
			else
			{
				num += UInt64BinarySerializer.GetBinarySerializedSize(0uL);
			}
			binarySerializationWriter.WriteBeginItemGroup(0, num);
			if (DataElementRefs != null)
			{
				UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, (uint)DataElementRefs.Count);
				Enumerator<DataElementId> enumerator3 = DataElementRefs.GetEnumerator();
				try
				{
					while (enumerator3.MoveNext())
					{
						DataElementId current3 = enumerator3.Current;
						DataElementId.WriteToBinary(binarySerializationWriter.BinaryWriter, current3);
					}
				}
				finally
				{
					((IDisposable)enumerator3/*cast due to .constrained prefix*/).Dispose();
				}
			}
			else
			{
				UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, 0uL);
			}
			if (IndexNodeRefs != null)
			{
				UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, (uint)IndexNodeRefs.Count);
				Enumerator<byte[]> enumerator4 = IndexNodeRefs.GetEnumerator();
				try
				{
					while (enumerator4.MoveNext())
					{
						byte[] current4 = enumerator4.Current;
						ByteArrayBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, current4);
					}
				}
				finally
				{
					((IDisposable)enumerator4/*cast due to .constrained prefix*/).Dispose();
				}
			}
			else
			{
				UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, 0uL);
			}
			writer.Finish();
		}
	}

	public CompositeBlobNodeMetadata(PolymorphicTypeSerializationReader polyReader)
		: base(polyReader)
	{
		SerializationReader nextReader = polyReader.GetNextReader();
		checked
		{
			BinaryItemGroupReader binaryItemGroupReader;
			while ((binaryItemGroupReader = (BinaryItemGroupReader)nextReader.ReadNextItemGroup()) != null)
			{
				int itemGroupId = binaryItemGroupReader.ItemGroupId;
				if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
				{
					ulong num = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					Builder<DataElementId> val = ImmutableList.CreateBuilder<DataElementId>();
					for (ulong num2 = 0uL; num2 < num; num2++)
					{
						DataElementId dataElementId = DataElementId.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						val.Add(dataElementId);
					}
					DataElementRefs = val.ToImmutable();
					if (binaryItemGroupReader.MoreItems)
					{
						ulong num3 = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						Builder<byte[]> val2 = ImmutableList.CreateBuilder<byte[]>();
						for (ulong num4 = 0uL; num4 < num3; num4++)
						{
							byte[] array = ByteArrayBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
							val2.Add(array);
						}
						IndexNodeRefs = val2.ToImmutable();
					}
				}
				binaryItemGroupReader.EnsureFinished();
			}
		}
	}
}
