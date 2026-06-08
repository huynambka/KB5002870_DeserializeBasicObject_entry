using System;
using System.Collections.Immutable;
using Cobalt.Base.IO;
using Cobalt.BinarySerialization;
using Cobalt.BitTwiddle;

namespace Cobalt.StreamObjects.PutChangesRequest;

internal class PutChangesResponseSO : StreamObject
{
	public const uint TypeId = 135u;

	public DataElementId AppliedStorageIndexId { get; set; }

	public ImmutableList<DataElementId> DataElementsAdded { get; set; }

	public Atom PreChangeVersionToken { get; set; }

	public bool PreChangeVersionTokenIsRestorable { get; set; }

	public ulong ReservedMustBeZero { get; set; }

	public override uint TheTypeId => 135u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		BitReader bitReader = new BitReader(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		AppliedStorageIndexId = DataElementId.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		int num = Primitives.ReadInt32Count(reader);
		Builder<DataElementId> val = ImmutableList.CreateBuilder<DataElementId>();
		for (int i = 0; i < num; i = checked(i + 1))
		{
			DataElementId dataElementId = DataElementId.ReadFromBinary(reader);
			val.Add(dataElementId);
		}
		DataElementsAdded = val.ToImmutable();
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		PreChangeVersionToken = Atom.ReadFromBinary(reader);
		if (bitReader.CanRead(1, positionEndOfItems))
		{
			PreChangeVersionTokenIsRestorable = bitReader.ReadBits(1) != 0;
			if (bitReader.CanRead(7, positionEndOfItems))
			{
				ReservedMustBeZero = bitReader.ReadBits(7);
			}
		}
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		BitWriter bitWriter = new BitWriter(writer);
		DataElementId.WriteToBinary(writer, AppliedStorageIndexId);
		if (DataElementsAdded != null)
		{
			UInt64BinarySerializer.WriteToBinary(writer, checked((ulong)DataElementsAdded.Count));
			Enumerator<DataElementId> enumerator = DataElementsAdded.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					DataElementId current = enumerator.Current;
					DataElementId.WriteToBinary(writer, current);
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
			}
		}
		else
		{
			UInt64BinarySerializer.WriteToBinary(writer, 0uL);
		}
		Atom.WriteToBinary(writer, PreChangeVersionToken);
		bitWriter.WriteBits((ulong)(PreChangeVersionTokenIsRestorable ? 1 : 0), 1);
		bitWriter.WriteBits(ReservedMustBeZero, 7);
	}

	public override ulong SizeItems()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		ulong num = 0uL;
		checked
		{
			num += DataElementId.GetBinarySerializedSize(AppliedStorageIndexId);
			if (DataElementsAdded != null)
			{
				num += UInt64BinarySerializer.GetBinarySerializedSize((ulong)DataElementsAdded.Count);
				Enumerator<DataElementId> enumerator = DataElementsAdded.GetEnumerator();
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
			num += Atom.GetBinarySerializedSize(PreChangeVersionToken);
			return num + 1;
		}
	}
}
