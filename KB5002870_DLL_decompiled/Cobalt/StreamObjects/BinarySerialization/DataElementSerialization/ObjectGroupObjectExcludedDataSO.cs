using System;
using System.Collections.Immutable;
using Cobalt.Base.IO;
using Cobalt.BinarySerialization;

namespace Cobalt.StreamObjects.BinarySerialization.DataElementSerialization;

internal class ObjectGroupObjectExcludedDataSO : StreamObject
{
	public const uint TypeId = 3u;

	public ImmutableList<ObjectId> ObjectIdReferences { get; set; }

	public ImmutableList<CellId> CellIdReferences { get; set; }

	public ulong ObjectDataSize { get; set; }

	public override uint TheTypeId => 3u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		int num = Primitives.ReadInt32Count(reader);
		Builder<ObjectId> val = ImmutableList.CreateBuilder<ObjectId>();
		checked
		{
			for (int i = 0; i < num; i++)
			{
				ObjectId objectId = ObjectId.ReadFromBinary(reader);
				val.Add(objectId);
			}
			ObjectIdReferences = val.ToImmutable();
			int num2 = Primitives.ReadInt32Count(reader);
			Builder<CellId> val2 = ImmutableList.CreateBuilder<CellId>();
			for (int j = 0; j < num2; j++)
			{
				CellId cellId = CellId.ReadFromBinary(reader);
				val2.Add(cellId);
			}
			CellIdReferences = val2.ToImmutable();
			ObjectDataSize = UInt64BinarySerializer.ReadFromBinary(reader);
		}
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		checked
		{
			if (ObjectIdReferences != null)
			{
				UInt64BinarySerializer.WriteToBinary(writer, (ulong)ObjectIdReferences.Count);
				Enumerator<ObjectId> enumerator = ObjectIdReferences.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						ObjectId current = enumerator.Current;
						ObjectId.WriteToBinary(writer, current);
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
			if (CellIdReferences != null)
			{
				UInt64BinarySerializer.WriteToBinary(writer, (ulong)CellIdReferences.Count);
				Enumerator<CellId> enumerator2 = CellIdReferences.GetEnumerator();
				try
				{
					while (enumerator2.MoveNext())
					{
						CellId current2 = enumerator2.Current;
						CellId.WriteToBinary(writer, current2);
					}
				}
				finally
				{
					((IDisposable)enumerator2/*cast due to .constrained prefix*/).Dispose();
				}
			}
			else
			{
				UInt64BinarySerializer.WriteToBinary(writer, 0uL);
			}
			UInt64BinarySerializer.WriteToBinary(writer, ObjectDataSize);
		}
	}

	public override ulong SizeItems()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		ulong num = 0uL;
		checked
		{
			if (ObjectIdReferences != null)
			{
				num += UInt64BinarySerializer.GetBinarySerializedSize((ulong)ObjectIdReferences.Count);
				Enumerator<ObjectId> enumerator = ObjectIdReferences.GetEnumerator();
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
			if (CellIdReferences != null)
			{
				num += UInt64BinarySerializer.GetBinarySerializedSize((ulong)CellIdReferences.Count);
				Enumerator<CellId> enumerator2 = CellIdReferences.GetEnumerator();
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
			return num + UInt64BinarySerializer.GetBinarySerializedSize(ObjectDataSize);
		}
	}
}
