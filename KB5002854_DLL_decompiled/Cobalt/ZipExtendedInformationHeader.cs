using System.IO;
using Cobalt.Base.IO;

namespace Cobalt;

public class ZipExtendedInformationHeader
{
	public const ushort Zip64ExtendedInformationTypeTag = 1;

	public ushort HeaderID;

	public ushort DataSize;

	public static ZipExtendedInformationHeader CreateAndLoad(CobaltRandomAccessBinaryReader binaryReader)
	{
		ZipExtendedInformationHeader zipExtendedInformationHeader = new ZipExtendedInformationHeader();
		zipExtendedInformationHeader.Load(binaryReader);
		return zipExtendedInformationHeader;
	}

	public void Load(BinaryReader binaryReader)
	{
		HeaderID = binaryReader.ReadUInt16();
		DataSize = binaryReader.ReadUInt16();
	}
}
