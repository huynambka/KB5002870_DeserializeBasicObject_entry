using Cobalt.Base.IO;

namespace Cobalt;

public class ZipCentralDirectoryFileHeader
{
	public const uint ZipCentralDirectoryFileHeaderSignature = 33639248u;

	public const uint SizeInBytes = 46u;

	public uint CentralFileHeaderSignature;

	public ushort VersionMadeBy;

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

	public ushort FileCommentLength;

	public uint DiskNumberStart;

	public ushort InternalFileAttributes;

	public uint ExternalFileAttributes;

	public ulong RelativeOffsetOfLocalHeader;

	public static ZipCentralDirectoryFileHeader CreateAndLoad(CobaltRandomAccessBinaryReader binaryReader)
	{
		ZipCentralDirectoryFileHeader zipCentralDirectoryFileHeader = new ZipCentralDirectoryFileHeader();
		zipCentralDirectoryFileHeader.Load(binaryReader);
		return zipCentralDirectoryFileHeader;
	}

	public void Load(CobaltRandomAccessBinaryReader binaryReader)
	{
		CentralFileHeaderSignature = binaryReader.ReadUInt32();
		VersionMadeBy = binaryReader.ReadUInt16();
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
		FileCommentLength = binaryReader.ReadUInt16();
		DiskNumberStart = binaryReader.ReadUInt16();
		InternalFileAttributes = binaryReader.ReadUInt16();
		ExternalFileAttributes = binaryReader.ReadUInt32();
		RelativeOffsetOfLocalHeader = binaryReader.ReadUInt32();
	}
}
