using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.PutChangesRequest;

internal class PutChangesResponseSerialNumberReassignAllSO : StreamObject
{
	public const uint TypeId = 69u;

	public SerialNumber SerialNumberMappedAll { get; set; }

	public override uint TheTypeId => 69u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		SerialNumberMappedAll = SerialNumber.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		SerialNumber.WriteToBinary(writer, SerialNumberMappedAll);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		return checked(num + SerialNumber.GetBinarySerializedSize(SerialNumberMappedAll));
	}
}
