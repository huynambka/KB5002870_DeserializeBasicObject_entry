using System;
using System.Collections.Immutable;
using Cobalt.Base.IO;
using Cobalt.BinarySerialization;

namespace Cobalt.StreamObjects.BinarySerialization.BinaryLegacyFilterSerialization;

internal class FilterArgDataElementIdsSO : StreamObject
{
	public const uint TypeId = 84u;

	public ImmutableList<DataElementId> DataElementIds { get; set; }

	public override uint TheTypeId => 84u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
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

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (DataElementIds != null)
		{
			UInt64BinarySerializer.WriteToBinary(writer, checked((ulong)DataElementIds.Count));
			Enumerator<DataElementId> enumerator = DataElementIds.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					DataElementId current = enumerator.Current;
					DataElementId.WriteToBinary(writer, current);
				}
				return;
			}
			finally
			{
				((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
			}
		}
		UInt64BinarySerializer.WriteToBinary(writer, 0uL);
	}

	public override ulong SizeItems()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		ulong num = 0uL;
		checked
		{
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
	}
}
