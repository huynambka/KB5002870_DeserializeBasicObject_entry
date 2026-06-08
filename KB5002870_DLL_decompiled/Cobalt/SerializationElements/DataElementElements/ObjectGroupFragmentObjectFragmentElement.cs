using System;
using System.Collections.Immutable;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.BinarySerialization;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.DataElementElements;

public class ObjectGroupFragmentObjectFragmentElement : SerializationElementManual
{
	public ObjectId ObjectId { get; set; }

	public ulong PartitionId { get; set; }

	public ulong ChangeFrequency { get; set; }

	public ImmutableList<ObjectId> ObjectReferences { get; set; }

	public ImmutableList<CellId> CellReferences { get; set; }

	public ulong DataSize { get; set; }

	public Range FragmentRange { get; set; }

	public Atom FragmentData { get; set; }

	public static ObjectGroupFragmentObjectFragmentElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		ObjectGroupFragmentObjectFragmentElement objectGroupFragmentObjectFragmentElement = new ObjectGroupFragmentObjectFragmentElement();
		objectGroupFragmentObjectFragmentElement.ReadFromReader(new BinarySerializationReader(reader));
		return objectGroupFragmentObjectFragmentElement;
	}

	public static ObjectGroupFragmentObjectFragmentElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ObjectGroupFragmentObjectFragmentElement objectGroupFragmentObjectFragmentElement = new ObjectGroupFragmentObjectFragmentElement();
		objectGroupFragmentObjectFragmentElement.ReadFromReader(binarySerializationReader);
		return objectGroupFragmentObjectFragmentElement;
	}

	public static ObjectGroupFragmentObjectFragmentElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ObjectGroupFragmentObjectFragmentElement objectGroupFragmentObjectFragmentElement = new ObjectGroupFragmentObjectFragmentElement();
		objectGroupFragmentObjectFragmentElement.ReadFromReader(binarySerializationReader);
		return objectGroupFragmentObjectFragmentElement;
	}

	public static ObjectGroupFragmentObjectFragmentElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ObjectGroupFragmentObjectFragmentElement objectGroupFragmentObjectFragmentElement = new ObjectGroupFragmentObjectFragmentElement();
		objectGroupFragmentObjectFragmentElement.ReadFromReader(binarySerializationReader);
		return objectGroupFragmentObjectFragmentElement;
	}

	public static ObjectGroupFragmentObjectFragmentElement Deserialize(SerializationReader reader)
	{
		ObjectGroupFragmentObjectFragmentElement objectGroupFragmentObjectFragmentElement = new ObjectGroupFragmentObjectFragmentElement();
		objectGroupFragmentObjectFragmentElement.ReadFromReader(reader);
		return objectGroupFragmentObjectFragmentElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId != 0 || reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		ObjectId = ObjectId.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		PartitionId = UInt64BinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		ChangeFrequency = UInt64BinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		int num = Primitives.ReadInt32Count(reader);
		Builder<ObjectId> val = ImmutableList.CreateBuilder<ObjectId>();
		checked
		{
			for (int i = 0; i < num; i++)
			{
				ObjectId objectId = ObjectId.ReadFromBinary(reader);
				val.Add(objectId);
			}
			ObjectReferences = val.ToImmutable();
			if (reader.LogicalPosition >= positionEndOfItems)
			{
				return;
			}
			int num2 = Primitives.ReadInt32Count(reader);
			Builder<CellId> val2 = ImmutableList.CreateBuilder<CellId>();
			for (int j = 0; j < num2; j++)
			{
				CellId cellId = CellId.ReadFromBinary(reader);
				val2.Add(cellId);
			}
			CellReferences = val2.ToImmutable();
			if (reader.LogicalPosition >= positionEndOfItems)
			{
				return;
			}
			DataSize = UInt64BinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				FragmentRange = Range.ReadFromBinary(reader);
				if (reader.LogicalPosition < positionEndOfItems)
				{
					FragmentData = Atom.ReadFromBinary(reader);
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
		ObjectId.WriteToBinary(binaryWriter.BinaryWriter, ObjectId);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, PartitionId);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, ChangeFrequency);
		checked
		{
			if (ObjectReferences != null)
			{
				UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, (ulong)ObjectReferences.Count);
				Enumerator<ObjectId> enumerator = ObjectReferences.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						ObjectId current = enumerator.Current;
						ObjectId.WriteToBinary(binaryWriter.BinaryWriter, current);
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
			if (CellReferences != null)
			{
				UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, (ulong)CellReferences.Count);
				Enumerator<CellId> enumerator2 = CellReferences.GetEnumerator();
				try
				{
					while (enumerator2.MoveNext())
					{
						CellId current2 = enumerator2.Current;
						CellId.WriteToBinary(binaryWriter.BinaryWriter, current2);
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
			UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, DataSize);
			Range.WriteToBinary(binaryWriter.BinaryWriter, FragmentRange);
			Atom.WriteToBinary(binaryWriter.BinaryWriter, FragmentData);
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
				num += ObjectId.GetBinarySerializedSize(ObjectId);
				num += UInt64BinarySerializer.GetBinarySerializedSize(PartitionId);
				num += UInt64BinarySerializer.GetBinarySerializedSize(ChangeFrequency);
				if (ObjectReferences != null)
				{
					num += UInt64BinarySerializer.GetBinarySerializedSize((ulong)ObjectReferences.Count);
					Enumerator<ObjectId> enumerator = ObjectReferences.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							ObjectId current = enumerator.Current;
							num += ObjectId.GetBinarySerializedSize(current);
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
				if (CellReferences != null)
				{
					num += UInt64BinarySerializer.GetBinarySerializedSize((ulong)CellReferences.Count);
					Enumerator<CellId> enumerator2 = CellReferences.GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							CellId current2 = enumerator2.Current;
							num += CellId.GetBinarySerializedSize(current2);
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
				num += UInt64BinarySerializer.GetBinarySerializedSize(DataSize);
				num += Range.GetBinarySerializedSize(FragmentRange);
				return num + Atom.GetBinarySerializedSize(FragmentData);
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
