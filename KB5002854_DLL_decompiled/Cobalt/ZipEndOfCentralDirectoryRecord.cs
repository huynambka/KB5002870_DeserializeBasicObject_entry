using Cobalt.Base.IO;

namespace Cobalt;

public class ZipEndOfCentralDirectoryRecord
{
	public const uint ZipEndOfCentralDirectoryRecordSignature = 101010256u;

	public const uint SizeInBytes = 22u;

	public uint EndOfCentralDirSignature;

	public ushort NumberOfThisDisk;

	public ushort NumberOfTheDiskWithTheStartOfTheCentralDirectory;

	public ushort TotalNumberOfEntriesInTheCentralDirectoryOnThisDisk;

	public ushort TotalNumberOfEntriesInTheCentralDirectory;

	public uint SizeOfTheCentralDirectory;

	public uint OffsetOfStartOfCentralDirectoryWithRespectToTheStartingDiskNumber;

	public ushort ZIPFileCommentLength;

	public static ZipEndOfCentralDirectoryRecord CreateAndLoad(CobaltRandomAccessBinaryReader binaryReader)
	{
		ZipEndOfCentralDirectoryRecord zipEndOfCentralDirectoryRecord = new ZipEndOfCentralDirectoryRecord();
		zipEndOfCentralDirectoryRecord.EndOfCentralDirSignature = binaryReader.ReadUInt32();
		zipEndOfCentralDirectoryRecord.NumberOfThisDisk = binaryReader.ReadUInt16();
		zipEndOfCentralDirectoryRecord.NumberOfTheDiskWithTheStartOfTheCentralDirectory = binaryReader.ReadUInt16();
		zipEndOfCentralDirectoryRecord.TotalNumberOfEntriesInTheCentralDirectoryOnThisDisk = binaryReader.ReadUInt16();
		zipEndOfCentralDirectoryRecord.TotalNumberOfEntriesInTheCentralDirectory = binaryReader.ReadUInt16();
		zipEndOfCentralDirectoryRecord.SizeOfTheCentralDirectory = binaryReader.ReadUInt32();
		zipEndOfCentralDirectoryRecord.OffsetOfStartOfCentralDirectoryWithRespectToTheStartingDiskNumber = binaryReader.ReadUInt32();
		zipEndOfCentralDirectoryRecord.ZIPFileCommentLength = binaryReader.ReadUInt16();
		return zipEndOfCentralDirectoryRecord;
	}
}
