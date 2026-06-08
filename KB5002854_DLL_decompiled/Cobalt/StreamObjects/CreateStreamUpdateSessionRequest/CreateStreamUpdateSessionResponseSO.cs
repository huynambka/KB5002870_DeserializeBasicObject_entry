using System;
using System.Collections.Immutable;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.BinarySerialization;

namespace Cobalt.StreamObjects.CreateStreamUpdateSessionRequest;

internal class CreateStreamUpdateSessionResponseSO : StreamObject
{
	public const uint TypeId = 58u;

	public ArrayGuid SessionId { get; set; }

	public DateTime ExpirationDateTime { get; set; }

	public ImmutableList<Range> NextExpectedRanges { get; set; }

	public ulong ExpectedFinalLength { get; set; }

	public Atom CoherencyToken { get; set; }

	public override uint TheTypeId => 58u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		SessionId = ArrayGuid.ReadFromBinary(reader);
		ExpirationDateTime = DateTimeBinarySerializer.ReadFromBinary(reader);
		int num = Primitives.ReadInt32Count(reader);
		Builder<Range> val = ImmutableList.CreateBuilder<Range>();
		for (int i = 0; i < num; i = checked(i + 1))
		{
			Range range = Range.ReadFromBinary(reader);
			val.Add(range);
		}
		NextExpectedRanges = val.ToImmutable();
		ExpectedFinalLength = UInt64BinarySerializer.ReadFromBinary(reader);
		CoherencyToken = Atom.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		ArrayGuid.WriteToBinary(writer, SessionId);
		DateTimeBinarySerializer.WriteToBinary(writer, ExpirationDateTime);
		if (NextExpectedRanges != null)
		{
			UInt64BinarySerializer.WriteToBinary(writer, checked((ulong)NextExpectedRanges.Count));
			Enumerator<Range> enumerator = NextExpectedRanges.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					Range current = enumerator.Current;
					Range.WriteToBinary(writer, current);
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
		UInt64BinarySerializer.WriteToBinary(writer, ExpectedFinalLength);
		Atom.WriteToBinary(writer, CoherencyToken);
	}

	public override ulong SizeItems()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		ulong num = 0uL;
		checked
		{
			num += ArrayGuid.GetBinarySerializedSize(SessionId);
			num += DateTimeBinarySerializer.GetBinarySerializedSize(ExpirationDateTime);
			if (NextExpectedRanges != null)
			{
				num += UInt64BinarySerializer.GetBinarySerializedSize((ulong)NextExpectedRanges.Count);
				Enumerator<Range> enumerator = NextExpectedRanges.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						Range current = enumerator.Current;
						num += Range.GetBinarySerializedSize(current);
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
			num += UInt64BinarySerializer.GetBinarySerializedSize(ExpectedFinalLength);
			return num + Atom.GetBinarySerializedSize(CoherencyToken);
		}
	}
}
