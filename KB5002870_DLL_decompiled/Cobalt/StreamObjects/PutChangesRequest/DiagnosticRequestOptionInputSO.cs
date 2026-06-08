using Cobalt.Base.IO;
using Cobalt.BitTwiddle;

namespace Cobalt.StreamObjects.PutChangesRequest;

internal class DiagnosticRequestOptionInputSO : StreamObject
{
	public const uint TypeId = 138u;

	public bool ForceChainOptimization { get; set; }

	public ulong ReservedMustBeZero { get; set; }

	public override uint TheTypeId => 138u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		BitReader bitReader = new BitReader(reader);
		ForceChainOptimization = bitReader.ReadBits(1) != 0;
		ReservedMustBeZero = bitReader.ReadBits(7);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		BitWriter bitWriter = new BitWriter(writer);
		bitWriter.WriteBits((ulong)(ForceChainOptimization ? 1 : 0), 1);
		bitWriter.WriteBits(ReservedMustBeZero, 7);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		return checked(num + 1);
	}
}
