using Cobalt.BitTwiddle;

namespace Cobalt.StreamObjects;

internal class StreamObjectHeaderBase
{
	public static readonly BitField FieldIsTerminator = new BitField(1, 0);
}
