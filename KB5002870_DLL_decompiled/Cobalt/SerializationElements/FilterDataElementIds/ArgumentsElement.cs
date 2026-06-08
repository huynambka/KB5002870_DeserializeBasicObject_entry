using System;
using System.Collections.Immutable;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.BinarySerialization;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.FilterDataElementIds;

public class ArgumentsElement : SerializationElementManual
{
	public ImmutableList<DataElementId> DataElementIds { get; set; }

	public static ArgumentsElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		ArgumentsElement argumentsElement = new ArgumentsElement();
		argumentsElement.ReadFromReader(new BinarySerializationReader(reader));
		return argumentsElement;
	}

	public static ArgumentsElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ArgumentsElement argumentsElement = new ArgumentsElement();
		argumentsElement.ReadFromReader(binarySerializationReader);
		return argumentsElement;
	}

	public static ArgumentsElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ArgumentsElement argumentsElement = new ArgumentsElement();
		argumentsElement.ReadFromReader(binarySerializationReader);
		return argumentsElement;
	}

	public static ArgumentsElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ArgumentsElement argumentsElement = new ArgumentsElement();
		argumentsElement.ReadFromReader(binarySerializationReader);
		return argumentsElement;
	}

	public static ArgumentsElement Deserialize(SerializationReader reader)
	{
		ArgumentsElement argumentsElement = new ArgumentsElement();
		argumentsElement.ReadFromReader(reader);
		return argumentsElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
		{
			int num = Primitives.ReadInt32Count(reader);
			Builder<DataElementId> val = ImmutableList.CreateBuilder<DataElementId>();
			for (int i = 0; i < num; i = checked(i + 1))
			{
				DataElementId dataElementId = DataElementId.ReadFromBinary(reader);
				val.Add(dataElementId);
			}
			DataElementIds = val.ToImmutable();
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		if (DataElementIds != null)
		{
			UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, checked((ulong)DataElementIds.Count));
			Enumerator<DataElementId> enumerator = DataElementIds.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					DataElementId current = enumerator.Current;
					DataElementId.WriteToBinary(binaryWriter.BinaryWriter, current);
				}
				return;
			}
			finally
			{
				((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
			}
		}
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, 0uL);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				if (DataElementIds != null)
				{
					num += UInt64BinarySerializer.GetBinarySerializedSize((ulong)DataElementIds.Count);
					Enumerator<DataElementId> enumerator = DataElementIds.GetEnumerator();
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
				return num;
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
