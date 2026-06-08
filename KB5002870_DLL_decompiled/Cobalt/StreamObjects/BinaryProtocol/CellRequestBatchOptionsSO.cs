using Cobalt.Base.IO;
using Cobalt.BitTwiddle;

namespace Cobalt.StreamObjects.BinaryProtocol;

internal class CellRequestBatchOptionsSO : StreamObject
{
	public const uint TypeId = 141u;

	public bool ReturnVersionIdKnowledge { get; set; }

	public bool NonGenericSchema { get; set; }

	public ulong ReservedMustBeZero { get; set; }

	public override uint TheTypeId => 141u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		BitReader bitReader = new BitReader(reader);
		ReturnVersionIdKnowledge = bitReader.ReadBits(1) != 0;
		NonGenericSchema = bitReader.ReadBits(1) != 0;
		ReservedMustBeZero = bitReader.ReadBits(6);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		BitWriter bitWriter = new BitWriter(writer);
		bitWriter.WriteBits((ulong)(ReturnVersionIdKnowledge ? 1 : 0), 1);
		bitWriter.WriteBits((ulong)(NonGenericSchema ? 1 : 0), 1);
		bitWriter.WriteBits(ReservedMustBeZero, 6);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		return checked(num + 1);
	}
}
