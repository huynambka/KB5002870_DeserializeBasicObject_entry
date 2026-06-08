using Cobalt.Base.IO;
using Cobalt.BitTwiddle;

namespace Cobalt.StreamObjects.BinaryProtocol.UserAgentSerialization;

internal class UserAgentBuildNumberSO : StreamObject
{
	public const uint TypeId = 79u;

	public ulong BuildNumber { get; set; }

	public override uint TheTypeId => 79u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		BitReader bitReader = new BitReader(reader);
		BuildNumber = bitReader.ReadBits(32);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		BitWriter bitWriter = new BitWriter(writer);
		bitWriter.WriteBits(BuildNumber, 32);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		return checked(num + 4);
	}
}
