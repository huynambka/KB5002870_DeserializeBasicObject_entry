using Cobalt.BitTwiddle;

namespace Cobalt.StreamObjects;

internal class StreamObjectHeaderStandard32 : StreamObjectHeaderStandard
{
	public static readonly BitField FieldTypeId = new BitField(14, 3);

	public static readonly BitField FieldLengthInBytes = new BitField(15, 17);
}
