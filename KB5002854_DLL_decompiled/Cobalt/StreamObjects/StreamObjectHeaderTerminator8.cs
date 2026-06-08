using Cobalt.BitTwiddle;

namespace Cobalt.StreamObjects;

internal class StreamObjectHeaderTerminator8 : StreamObjectHeaderTerminator
{
	public static readonly BitField FieldTypeId = new BitField(6, 2);
}
