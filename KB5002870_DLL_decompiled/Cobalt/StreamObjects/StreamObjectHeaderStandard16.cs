using Cobalt.BitTwiddle;

namespace Cobalt.StreamObjects;

internal class StreamObjectHeaderStandard16 : StreamObjectHeaderStandard
{
	public static readonly BitField FieldTypeId = new BitField(6, 3);

	public static readonly BitField FieldLengthInBytes = new BitField(7, 9);
}
