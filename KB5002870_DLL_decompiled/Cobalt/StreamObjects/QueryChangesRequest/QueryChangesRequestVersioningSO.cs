using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.QueryChangesRequest;

internal class QueryChangesRequestVersioningSO : StreamObject
{
	public const uint TypeId = 48u;

	public uint MajorVersion { get; set; }

	public uint MinorVersion { get; set; }

	public Atom VersionToken { get; set; }

	public override uint TheTypeId => 48u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		MajorVersion = UInt32BinarySerializer.ReadFromBinary(reader);
		MinorVersion = UInt32BinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition < positionEndOfItems)
		{
			VersionToken = Atom.ReadFromBinary(reader);
		}
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		UInt32BinarySerializer.WriteToBinary(writer, MajorVersion);
		UInt32BinarySerializer.WriteToBinary(writer, MinorVersion);
		Atom.WriteToBinary(writer, VersionToken);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		checked
		{
			num += UInt32BinarySerializer.GetBinarySerializedSize(MajorVersion);
			num += UInt32BinarySerializer.GetBinarySerializedSize(MinorVersion);
			return num + Atom.GetBinarySerializedSize(VersionToken);
		}
	}
}
