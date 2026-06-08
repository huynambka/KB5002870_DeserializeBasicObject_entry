using Cobalt.BitTwiddle;

namespace Cobalt.StreamObjects;

internal class StreamObjectHeaderTerminator : StreamObjectHeaderBase
{
	public static readonly BitField FieldIs16Bit = new BitField(1, 1);
}
