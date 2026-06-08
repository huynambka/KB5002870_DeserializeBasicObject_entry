using Cobalt.BitTwiddle;

namespace Cobalt.StreamObjects;

internal class StreamObjectHeaderTerminator16 : StreamObjectHeaderTerminator
{
	public static readonly BitField FieldTypeId = new BitField(14, 2);
}
