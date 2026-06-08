using System;
using System.Collections.Immutable;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.BinarySerialization;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.DataElementElements;

public class CompositeStreamBlobDataElementElement : SerializationElementManual
{
	public ulong Length { get; set; }

	public byte[] XorHash { get; set; }

	public ImmutableList<DataElementId> ChildDataElements { get; set; }

	public ImmutableList<IndexNodeId> ChildKeys { get; set; }

	public static CompositeStreamBlobDataElementElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		CompositeStreamBlobDataElementElement compositeStreamBlobDataElementElement = new CompositeStreamBlobDataElementElement();
		compositeStreamBlobDataElementElement.ReadFromReader(new BinarySerializationReader(reader));
		return compositeStreamBlobDataElementElement;
	}

	public static CompositeStreamBlobDataElementElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		CompositeStreamBlobDataElementElement compositeStreamBlobDataElementElement = new CompositeStreamBlobDataElementElement();
		compositeStreamBlobDataElementElement.ReadFromReader(binarySerializationReader);
		return compositeStreamBlobDataElementElement;
	}

	public static CompositeStreamBlobDataElementElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		CompositeStreamBlobDataElementElement compositeStreamBlobDataElementElement = new CompositeStreamBlobDataElementElement();
		compositeStreamBlobDataElementElement.ReadFromReader(binarySerializationReader);
		return compositeStreamBlobDataElementElement;
	}

	public static CompositeStreamBlobDataElementElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		CompositeStreamBlobDataElementElement compositeStreamBlobDataElementElement = new CompositeStreamBlobDataElementElement();
		compositeStreamBlobDataElementElement.ReadFromReader(binarySerializationReader);
		return compositeStreamBlobDataElementElement;
	}

	public static CompositeStreamBlobDataElementElement Deserialize(SerializationReader reader)
	{
		CompositeStreamBlobDataElementElement compositeStreamBlobDataElementElement = new CompositeStreamBlobDataElementElement();
		compositeStreamBlobDataElementElement.ReadFromReader(reader);
		return compositeStreamBlobDataElementElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId != 0 || reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		Length = UInt64BinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		XorHash = ByteArrayBinarySerializer.ReadFromBinary(reader);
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
			ChildDataElements = val.ToImmutable();
			if (reader.LogicalPosition < positionEndOfItems)
			{
				int num2 = Primitives.ReadInt32Count(reader);
				Builder<IndexNodeId> val2 = ImmutableList.CreateBuilder<IndexNodeId>();
				for (int j = 0; j < num2; j++)
				{
					IndexNodeId indexNodeId = IndexNodeId.ReadFromBinary(reader);
					val2.Add(indexNodeId);
				}
				ChildKeys = val2.ToImmutable();
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, Length);
		ByteArrayBinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, XorHash);
		checked
		{
			if (ChildDataElements != null)
			{
				UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, (ulong)ChildDataElements.Count);
				Enumerator<DataElementId> enumerator = ChildDataElements.GetEnumerator();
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
			if (ChildKeys != null)
			{
				UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, (ulong)ChildKeys.Count);
				Enumerator<IndexNodeId> enumerator2 = ChildKeys.GetEnumerator();
				try
				{
					while (enumerator2.MoveNext())
					{
						IndexNodeId current2 = enumerator2.Current;
						IndexNodeId.WriteToBinary(binaryWriter.BinaryWriter, current2);
					}
					return;
				}
				finally
				{
					((IDisposable)enumerator2/*cast due to .constrained prefix*/).Dispose();
				}
			}
			UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, 0uL);
		}
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += UInt64BinarySerializer.GetBinarySerializedSize(Length);
				num += ByteArrayBinarySerializer.GetBinarySerializedSize(XorHash);
				if (ChildDataElements != null)
				{
					num += UInt64BinarySerializer.GetBinarySerializedSize((ulong)ChildDataElements.Count);
					Enumerator<DataElementId> enumerator = ChildDataElements.GetEnumerator();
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
				if (ChildKeys != null)
				{
					num += UInt64BinarySerializer.GetBinarySerializedSize((ulong)ChildKeys.Count);
					Enumerator<IndexNodeId> enumerator2 = ChildKeys.GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							IndexNodeId current2 = enumerator2.Current;
							num += IndexNodeId.GetBinarySerializedSize(current2);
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
				return num;
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
