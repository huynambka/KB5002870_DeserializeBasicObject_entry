namespace Cobalt.BitTwiddle;

public class BitField
{
	public readonly int BitLength;

	public readonly int BitPosition;

	public readonly ulong MaxValue;

	public BitField(int bitLength)
		: this(bitLength, 0)
	{
	}

	public BitField(int bitLength, int bitPosition)
	{
		BitLength = bitLength;
		BitPosition = bitPosition;
		MaxValue = Utils.MaxValueForBitCount(bitLength);
	}

	public BitField(int bitLength, BitField fieldBefore)
		: this(bitLength, checked(fieldBefore.BitPosition + fieldBefore.BitLength))
	{
	}
}
