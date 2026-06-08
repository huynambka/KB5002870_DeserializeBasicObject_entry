using System;
using System.Collections.Immutable;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.BinarySerialization;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.DataElementElements;

public class TestDataElementElement : SerializationElementManual
{
	public string Text { get; set; }

	public ImmutableList<DataElementId> ChildDataElements { get; set; }

	public ImmutableList<IndexNodeId> ChildKeys { get; set; }

	public static TestDataElementElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		TestDataElementElement testDataElementElement = new TestDataElementElement();
		testDataElementElement.ReadFromReader(new BinarySerializationReader(reader));
		return testDataElementElement;
	}

	public static TestDataElementElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		TestDataElementElement testDataElementElement = new TestDataElementElement();
		testDataElementElement.ReadFromReader(binarySerializationReader);
		return testDataElementElement;
	}

	public static TestDataElementElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		TestDataElementElement testDataElementElement = new TestDataElementElement();
		testDataElementElement.ReadFromReader(binarySerializationReader);
		return testDataElementElement;
	}

	public static TestDataElementElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		TestDataElementElement testDataElementElement = new TestDataElementElement();
		testDataElementElement.ReadFromReader(binarySerializationReader);
		return testDataElementElement;
	}

	public static TestDataElementElement Deserialize(SerializationReader reader)
	{
		TestDataElementElement testDataElementElement = new TestDataElementElement();
		testDataElementElement.ReadFromReader(reader);
		return testDataElementElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId != 0 || reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		Text = StringBinarySerializer.ReadFromBinary(reader);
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
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		StringBinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, Text);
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
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += StringBinarySerializer.GetBinarySerializedSize(Text);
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
