using System;
using System.Collections.Immutable;
using Cobalt.Base.IO;
using Cobalt.BinarySerialization;
using Cobalt.BitTwiddle;

namespace Cobalt.StreamObjects.QueryChangesRequest;

internal class QueryChangesRequestSO : StreamObject
{
	public const uint TypeId = 81u;

	public bool FailIfUnsupportedFilter { get; set; }

	public bool AllowFragments { get; set; }

	public bool Deprecated_Never_Used_ExcludeObjectData { get; set; }

	public bool IncludeFilteredOutInKnowledge { get; set; }

	public bool AllowFragmentsO15 { get; set; }

	public bool RoundInputKnowledgeToWholeCellChanges { get; set; }

	public bool ReturnFileHash { get; set; }

	public bool CheckForFileExists { get; set; }

	public bool UserContentEquivalentVersionOk { get; set; }

	public ulong ReservedMustBeZero { get; set; }

	public ImmutableList<ContentPropertyNamespaceAndId> ContentPropertiesToReturn { get; set; }

	public override uint TheTypeId => 81u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		BitReader bitReader = new BitReader(reader);
		FailIfUnsupportedFilter = bitReader.ReadBits(1) != 0;
		AllowFragments = bitReader.ReadBits(1) != 0;
		Deprecated_Never_Used_ExcludeObjectData = bitReader.ReadBits(1) != 0;
		IncludeFilteredOutInKnowledge = bitReader.ReadBits(1) != 0;
		AllowFragmentsO15 = bitReader.ReadBits(1) != 0;
		RoundInputKnowledgeToWholeCellChanges = bitReader.ReadBits(1) != 0;
		ReturnFileHash = bitReader.ReadBits(1) != 0;
		CheckForFileExists = bitReader.ReadBits(1) != 0;
		if (!bitReader.CanRead(1, positionEndOfItems))
		{
			return;
		}
		UserContentEquivalentVersionOk = bitReader.ReadBits(1) != 0;
		if (!bitReader.CanRead(7, positionEndOfItems))
		{
			return;
		}
		ReservedMustBeZero = bitReader.ReadBits(7);
		if (reader.LogicalPosition < positionEndOfItems)
		{
			int num = Primitives.ReadInt32Count(reader);
			Builder<ContentPropertyNamespaceAndId> val = ImmutableList.CreateBuilder<ContentPropertyNamespaceAndId>();
			for (int i = 0; i < num; i = checked(i + 1))
			{
				ContentPropertyNamespaceAndId contentPropertyNamespaceAndId = ContentPropertyNamespaceAndId.ReadFromBinary(reader);
				val.Add(contentPropertyNamespaceAndId);
			}
			ContentPropertiesToReturn = val.ToImmutable();
		}
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		BitWriter bitWriter = new BitWriter(writer);
		bitWriter.WriteBits((ulong)(FailIfUnsupportedFilter ? 1 : 0), 1);
		bitWriter.WriteBits((ulong)(AllowFragments ? 1 : 0), 1);
		bitWriter.WriteBits((ulong)(Deprecated_Never_Used_ExcludeObjectData ? 1 : 0), 1);
		bitWriter.WriteBits((ulong)(IncludeFilteredOutInKnowledge ? 1 : 0), 1);
		bitWriter.WriteBits((ulong)(AllowFragmentsO15 ? 1 : 0), 1);
		bitWriter.WriteBits((ulong)(RoundInputKnowledgeToWholeCellChanges ? 1 : 0), 1);
		bitWriter.WriteBits((ulong)(ReturnFileHash ? 1 : 0), 1);
		bitWriter.WriteBits((ulong)(CheckForFileExists ? 1 : 0), 1);
		bitWriter.WriteBits((ulong)(UserContentEquivalentVersionOk ? 1 : 0), 1);
		bitWriter.WriteBits(ReservedMustBeZero, 7);
		if (ContentPropertiesToReturn != null)
		{
			UInt64BinarySerializer.WriteToBinary(writer, checked((ulong)ContentPropertiesToReturn.Count));
			Enumerator<ContentPropertyNamespaceAndId> enumerator = ContentPropertiesToReturn.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					ContentPropertyNamespaceAndId current = enumerator.Current;
					ContentPropertyNamespaceAndId.WriteToBinary(writer, current);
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
			if (ContentPropertiesToReturn != null)
			{
				num += UInt64BinarySerializer.GetBinarySerializedSize((ulong)ContentPropertiesToReturn.Count);
				Enumerator<ContentPropertyNamespaceAndId> enumerator = ContentPropertiesToReturn.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						ContentPropertyNamespaceAndId current = enumerator.Current;
						num += ContentPropertyNamespaceAndId.GetBinarySerializedSize(current);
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
			return num + 2;
		}
	}
}
