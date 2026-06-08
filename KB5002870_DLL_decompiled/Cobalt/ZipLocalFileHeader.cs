using System.IO;
using Cobalt.Base.IO;

namespace Cobalt;

public class ZipLocalFileHeader
{
	public const uint ZipLocalFileHeaderSignature = 67324752u;

	public const uint ZipCentralDirectorySignature = 33639248u;

	public const uint SizeInBytes = 30u;

	public const ushort GeneralBit_HasDataDescriptor = 8;

	public uint LocalFileHeaderSignature;

	public ushort VersionNeededToExtract;

	public ushort GeneralPurposeBitFlag;

	public ushort CompressionMethod;

	public ushort LastModFileTime;

	public ushort LastModFileDate;

	public uint Crc32;

	public ulong CompressedSize;

	public ulong UncompressedSize;

	public ushort FileNameLength;

	public ushort ExtraFieldLength;

	public static ZipLocalFileHeader CreateAndLoad(CobaltRandomAccessBinaryReader binaryReader)
	{
		ZipLocalFileHeader zipLocalFileHeader = new ZipLocalFileHeader();
		zipLocalFileHeader.Load(binaryReader);
		return zipLocalFileHeader;
	}

	public void Load(BinaryReader binaryReader)
	{
		LocalFileHeaderSignature = binaryReader.ReadUInt32();
		VersionNeededToExtract = binaryReader.ReadUInt16();
		GeneralPurposeBitFlag = binaryReader.ReadUInt16();
		CompressionMethod = binaryReader.ReadUInt16();
		LastModFileTime = binaryReader.ReadUInt16();
		LastModFileDate = binaryReader.ReadUInt16();
		Crc32 = binaryReader.ReadUInt32();
		CompressedSize = binaryReader.ReadUInt32();
		UncompressedSize = binaryReader.ReadUInt32();
		FileNameLength = binaryReader.ReadUInt16();
		ExtraFieldLength = binaryReader.ReadUInt16();
	}

	public bool FHasDataDescriptor()
	{
		return (GeneralPurposeBitFlag & 8) != 0;
	}
}
