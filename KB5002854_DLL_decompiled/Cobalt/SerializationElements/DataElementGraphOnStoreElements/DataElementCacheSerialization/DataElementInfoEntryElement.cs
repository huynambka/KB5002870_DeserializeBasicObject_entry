using System;
using System.Collections.Immutable;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.BinarySerialization;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.DataElementGraphOnStoreElements.DataElementCacheSerialization;

public class DataElementInfoEntryElement : SerializationElementManual
{
	public ulong RefCount { get; set; }

	public ulong DataElementType { get; set; }

	public ulong SerializedSize { get; set; }

	public ImmutableList<DataElementId> DataElementRefs { get; set; }

	public ImmutableList<byte[]> IndexNodeRefs { get; set; }

	public ulong IntegerOfStoreAssignedSerialNumber { get; set; }

	public uint Crc32Checksum { get; set; }

	public static DataElementInfoEntryElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		DataElementInfoEntryElement dataElementInfoEntryElement = new DataElementInfoEntryElement();
		dataElementInfoEntryElement.ReadFromReader(new BinarySerializationReader(reader));
		return dataElementInfoEntryElement;
	}

	public static DataElementInfoEntryElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		DataElementInfoEntryElement dataElementInfoEntryElement = new DataElementInfoEntryElement();
		dataElementInfoEntryElement.ReadFromReader(binarySerializationReader);
		return dataElementInfoEntryElement;
	}

	public static DataElementInfoEntryElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		DataElementInfoEntryElement dataElementInfoEntryElement = new DataElementInfoEntryElement();
		dataElementInfoEntryElement.ReadFromReader(binarySerializationReader);
		return dataElementInfoEntryElement;
	}

	public static DataElementInfoEntryElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		DataElementInfoEntryElement dataElementInfoEntryElement = new DataElementInfoEntryElement();
		dataElementInfoEntryElement.ReadFromReader(binarySerializationReader);
		return dataElementInfoEntryElement;
	}

	public static DataElementInfoEntryElement Deserialize(SerializationReader reader)
	{
		DataElementInfoEntryElement dataElementInfoEntryElement = new DataElementInfoEntryElement();
		dataElementInfoEntryElement.ReadFromReader(reader);
		return dataElementInfoEntryElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId != 0 || reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		RefCount = UInt64BinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		DataElementType = UInt64BinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		SerializedSize = UInt64BinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		int num = Primitives.ReadInt32Count(reader);
		Builder<DataElementId> val = ImmutableList.CreateBuilder<DataElementId>();
		checked
		{
			for (int i = 0; i < num; i++)
			{
				DataElementId dataElementId = DataElementId.ReadFromBinary(reader);
				val.Add(dataElementId);
			}
			DataElementRefs = val.ToImmutable();
			if (reader.LogicalPosition >= positionEndOfItems)
			{
				return;
			}
			int num2 = Primitives.ReadInt32Count(reader);
			Builder<byte[]> val2 = ImmutableList.CreateBuilder<byte[]>();
			for (int j = 0; j < num2; j++)
			{
				byte[] array = ByteArrayBinarySerializer.ReadFromBinary(reader);
				val2.Add(array);
			}
			IndexNodeRefs = val2.ToImmutable();
			if (reader.LogicalPosition < positionEndOfItems)
			{
				IntegerOfStoreAssignedSerialNumber = UInt64BinarySerializer.ReadFromBinary(reader);
				if (reader.LogicalPosition < positionEndOfItems)
				{
					Crc32Checksum = UInt32BinarySerializer.ReadFromBinary(reader);
				}
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, RefCount);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, DataElementType);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, SerializedSize);
		checked
		{
			if (DataElementRefs != null)
			{
				UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, (ulong)DataElementRefs.Count);
				Enumerator<DataElementId> enumerator = DataElementRefs.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						DataElementId current = enumerator.Current;
						DataElementId.WriteToBinary(binaryWriter.BinaryWriter, current);
					}
				}
				finally
				{
					((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
				}
			}
			else
			{
				UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, 0uL);
			}
			if (IndexNodeRefs != null)
			{
				UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, (ulong)IndexNodeRefs.Count);
				Enumerator<byte[]> enumerator2 = IndexNodeRefs.GetEnumerator();
				try
				{
					while (enumerator2.MoveNext())
					{
						byte[] current2 = enumerator2.Current;
						ByteArrayBinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, current2);
					}
				}
				finally
				{
					((IDisposable)enumerator2/*cast due to .constrained prefix*/).Dispose();
				}
			}
			else
			{
				UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, 0uL);
			}
			UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, IntegerOfStoreAssignedSerialNumber);
			UInt32BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, Crc32Checksum);
		}
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += UInt64BinarySerializer.GetBinarySerializedSize(RefCount);
				num += UInt64BinarySerializer.GetBinarySerializedSize(DataElementType);
				num += UInt64BinarySerializer.GetBinarySerializedSize(SerializedSize);
				if (DataElementRefs != null)
				{
					num += UInt64BinarySerializer.GetBinarySerializedSize((ulong)DataElementRefs.Count);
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
					num += UInt64BinarySerializer.GetBinarySerializedSize((ulong)IndexNodeRefs.Count);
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
				num += UInt64BinarySerializer.GetBinarySerializedSize(IntegerOfStoreAssignedSerialNumber);
				return num + UInt32BinarySerializer.GetBinarySerializedSize(Crc32Checksum);
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
