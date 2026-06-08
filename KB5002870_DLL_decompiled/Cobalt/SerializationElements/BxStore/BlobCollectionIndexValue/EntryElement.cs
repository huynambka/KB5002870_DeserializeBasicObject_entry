using System;
using System.Collections.Generic;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.BinarySerialization;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.BxStore.BlobCollectionIndexValue;

public class EntryElement : SerializationElementManual
{
	public ulong FirstStorageToken { get; set; }

	public Atom BlobCollectionInfo { get; set; }

	public ulong ReservedMustBeZero { get; set; }

	public List<ulong> AdditionalStorageTokens { get; set; }

	public ulong BsnBlobsStart { get; set; }

	public static EntryElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		EntryElement entryElement = new EntryElement();
		entryElement.ReadFromReader(new BinarySerializationReader(reader));
		return entryElement;
	}

	public static EntryElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		EntryElement entryElement = new EntryElement();
		entryElement.ReadFromReader(binarySerializationReader);
		return entryElement;
	}

	public static EntryElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		EntryElement entryElement = new EntryElement();
		entryElement.ReadFromReader(binarySerializationReader);
		return entryElement;
	}

	public static EntryElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		EntryElement entryElement = new EntryElement();
		entryElement.ReadFromReader(binarySerializationReader);
		return entryElement;
	}

	public static EntryElement Deserialize(SerializationReader reader)
	{
		EntryElement entryElement = new EntryElement();
		entryElement.ReadFromReader(reader);
		return entryElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId != 0 || reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		FirstStorageToken = UInt64BinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		BlobCollectionInfo = Atom.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		ReservedMustBeZero = UInt64BinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition < positionEndOfItems)
		{
			int num = Primitives.ReadInt32Count(reader);
			AdditionalStorageTokens = new List<ulong>(num);
			for (int i = 0; i < num; i = checked(i + 1))
			{
				ulong item = UInt64BinarySerializer.ReadFromBinary(reader);
				AdditionalStorageTokens.Add(item);
			}
			if (reader.LogicalPosition < positionEndOfItems)
			{
				BsnBlobsStart = UInt64BinarySerializer.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, FirstStorageToken);
		Atom.WriteToBinary(binaryWriter.BinaryWriter, BlobCollectionInfo);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, ReservedMustBeZero);
		if (AdditionalStorageTokens != null)
		{
			UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, checked((ulong)AdditionalStorageTokens.Count));
			foreach (ulong additionalStorageToken in AdditionalStorageTokens)
			{
				UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, additionalStorageToken);
			}
		}
		else
		{
			UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, 0uL);
		}
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, BsnBlobsStart);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += UInt64BinarySerializer.GetBinarySerializedSize(FirstStorageToken);
				num += Atom.GetBinarySerializedSize(BlobCollectionInfo);
				num += UInt64BinarySerializer.GetBinarySerializedSize(ReservedMustBeZero);
				if (AdditionalStorageTokens != null)
				{
					num += UInt64BinarySerializer.GetBinarySerializedSize((ulong)AdditionalStorageTokens.Count);
					foreach (ulong additionalStorageToken in AdditionalStorageTokens)
					{
						num += UInt64BinarySerializer.GetBinarySerializedSize(additionalStorageToken);
					}
				}
				else
				{
					num += UInt64BinarySerializer.GetBinarySerializedSize(0uL);
				}
				return num + UInt64BinarySerializer.GetBinarySerializedSize(BsnBlobsStart);
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
