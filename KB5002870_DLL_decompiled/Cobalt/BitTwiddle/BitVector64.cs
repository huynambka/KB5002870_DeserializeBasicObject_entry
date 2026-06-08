namespace Cobalt.BitTwiddle;

public struct BitVector64
{
	public readonly ulong Value;

	public readonly int BitCount;

	public ulong this[BitField field] => (Value >> field.BitPosition) & Utils.MaxValueForBitCount(field.BitLength);

	public int BitsRead => BitCount;

	public BitVector64(ulong value, int bitCount)
	{
		Value = value;
		BitCount = bitCount;
	}
}
