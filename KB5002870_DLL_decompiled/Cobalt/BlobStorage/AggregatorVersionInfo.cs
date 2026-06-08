using System;
using Cobalt.Base.IO;

namespace Cobalt.BlobStorage;

public struct AggregatorVersionInfo : IBinaryPrimitive
{
	private const int BitsForPackingVersionNumbers = 5;

	public static readonly AggregatorVersionInfo Original = new AggregatorVersionInfo(AggregatorPackingVersion.Original, AggregatorPackingVersion.Original);

	public static readonly AggregatorVersionInfo Current = new AggregatorVersionInfo(AggregatorPackingVersion.August2017, AggregatorPackingVersion.August2017);

	private readonly ushort _value;

	public AggregatorPackingVersion InitialPackingVersion => (AggregatorPackingVersion)(checked((uint)Utils.MaxValueForBitCount(5)) & _value);

	public AggregatorPackingVersion CurrentPackingVersion => (AggregatorPackingVersion)checked((uint)((uint)Utils.MaxValueForBitCount(5) & (_value >> 5)));

	public AggregatorVersionInfo(ushort value)
	{
		_value = value;
	}

	public AggregatorVersionInfo(AggregatorPackingVersion initialPackingVersion, AggregatorPackingVersion currentPackingVersion)
	{
		if ((uint)initialPackingVersion > checked((uint)Utils.MaxValueForBitCount(5)))
		{
			throw new ArgumentOutOfRangeException();
		}
		if ((uint)currentPackingVersion > checked((uint)Utils.MaxValueForBitCount(5)))
		{
			throw new ArgumentOutOfRangeException();
		}
		_value = checked((ushort)(((ushort)initialPackingVersion & (uint)Utils.MaxValueForBitCount(5)) | (((ushort)currentPackingVersion & (uint)Utils.MaxValueForBitCount(5)) << 5)));
	}

	public static implicit operator ushort(AggregatorVersionInfo versionInfo)
	{
		return versionInfo._value;
	}

	public override string ToString()
	{
		return $"Initial: {InitialPackingVersion}, Current: {CurrentPackingVersion}";
	}

	public static AggregatorVersionInfo ReadFromBinary(CobaltBinaryReader reader)
	{
		return new AggregatorVersionInfo(UInt16BinarySerializer.ReadFromBinary(reader));
	}

	public static void WriteToBinary(CobaltBinaryWriter writer, AggregatorVersionInfo value)
	{
		UInt16BinarySerializer.WriteToBinary(writer, value);
	}

	public static ulong GetBinarySerializedSize(AggregatorVersionInfo value)
	{
		return UInt16BinarySerializer.GetBinarySerializedSize(value);
	}
}
