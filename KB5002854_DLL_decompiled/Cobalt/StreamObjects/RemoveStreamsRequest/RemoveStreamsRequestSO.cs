using System;
using System.Collections.Immutable;
using Cobalt.Base.IO;
using Cobalt.BinarySerialization;

namespace Cobalt.StreamObjects.RemoveStreamsRequest;

internal class RemoveStreamsRequestSO : StreamObject
{
	public const uint TypeId = 156u;

	public ImmutableList<string> StreamOrScopePaths { get; set; }

	public override uint TheTypeId => 156u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		int num = Primitives.ReadInt32Count(reader);
		Builder<string> val = ImmutableList.CreateBuilder<string>();
		for (int i = 0; i < num; i = checked(i + 1))
		{
			string text = StringBinarySerializer.ReadFromBinary(reader);
			val.Add(text);
		}
		StreamOrScopePaths = val.ToImmutable();
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (StreamOrScopePaths != null)
		{
			UInt64BinarySerializer.WriteToBinary(writer, checked((ulong)StreamOrScopePaths.Count));
			Enumerator<string> enumerator = StreamOrScopePaths.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					string current = enumerator.Current;
					StringBinarySerializer.WriteToBinary(writer, current);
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
			if (StreamOrScopePaths != null)
			{
				num += UInt64BinarySerializer.GetBinarySerializedSize((ulong)StreamOrScopePaths.Count);
				Enumerator<string> enumerator = StreamOrScopePaths.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						string current = enumerator.Current;
						num += StringBinarySerializer.GetBinarySerializedSize(current);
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
