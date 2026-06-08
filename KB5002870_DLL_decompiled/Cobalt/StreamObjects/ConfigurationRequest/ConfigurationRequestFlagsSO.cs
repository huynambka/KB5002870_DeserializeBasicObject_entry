using Cobalt.Base.IO;
using Cobalt.BitTwiddle;

namespace Cobalt.StreamObjects.ConfigurationRequest;

internal class ConfigurationRequestFlagsSO : StreamObject
{
	public const uint TypeId = 123u;

	public bool EnabledForRead { get; set; }

	public bool EnabledForReadSet { get; set; }

	public bool EnabledForWrite { get; set; }

	public bool EnabledForWriteSet { get; set; }

	public ulong ReservedMustbeZero { get; set; }

	public override uint TheTypeId => 123u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		BitReader bitReader = new BitReader(reader);
		EnabledForRead = bitReader.ReadBits(1) != 0;
		EnabledForReadSet = bitReader.ReadBits(1) != 0;
		EnabledForWrite = bitReader.ReadBits(1) != 0;
		EnabledForWriteSet = bitReader.ReadBits(1) != 0;
		ReservedMustbeZero = bitReader.ReadBits(60);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		BitWriter bitWriter = new BitWriter(writer);
		bitWriter.WriteBits((ulong)(EnabledForRead ? 1 : 0), 1);
		bitWriter.WriteBits((ulong)(EnabledForReadSet ? 1 : 0), 1);
		bitWriter.WriteBits((ulong)(EnabledForWrite ? 1 : 0), 1);
		bitWriter.WriteBits((ulong)(EnabledForWriteSet ? 1 : 0), 1);
		bitWriter.WriteBits(ReservedMustbeZero, 60);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		return checked(num + 8);
	}
}
