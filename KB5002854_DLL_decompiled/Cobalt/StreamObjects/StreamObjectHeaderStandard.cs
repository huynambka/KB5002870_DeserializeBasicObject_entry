using Cobalt.BitTwiddle;

namespace Cobalt.StreamObjects;

internal class StreamObjectHeaderStandard : StreamObjectHeaderBase
{
	public static readonly BitField FieldIs32Bit = new BitField(1, 1);

	public static readonly BitField FieldIsCompound = new BitField(1, 2);
}
