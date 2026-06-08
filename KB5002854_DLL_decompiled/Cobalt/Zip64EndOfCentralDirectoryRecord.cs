using Cobalt.Base.IO;

namespace Cobalt;

public class Zip64EndOfCentralDirectoryRecord
{
	public const uint Zip64EndOfCentralDirectoryRecordSignature = 101075792u;

	public const uint SizeInBytes = 56u;

	public uint Zip64EndOfCentralDirSignature;

	public ulong SizeOfZip64EndOfCentralDirectoryRecord;

	public ushort VersionMadeBy;

	public ushort VersionNeededToExtract;

	public uint NumberOfThisDisk;

	public uint NumberOfTheDiskWithTheStartOfTheCentralDirectory;

	public ulong TotalNumberOfEntriesInTheCentralDirectoryOnThisDisk;

	public ulong TotalNumberOfEntriesInTheCentralDirectory;

	public ulong SizeOfTheCentralDirectory;

	public ulong OffsetOfStartOfCentralDirectoryWithRespectToTheStartingDiskMumber;

	public static Zip64EndOfCentralDirectoryRecord CreateAndLoad(CobaltRandomAccessBinaryReader binaryReader)
	{
		Zip64EndOfCentralDirectoryRecord zip64EndOfCentralDirectoryRecord = new Zip64EndOfCentralDirectoryRecord();
		zip64EndOfCentralDirectoryRecord.Zip64EndOfCentralDirSignature = binaryReader.ReadUInt32();
		zip64EndOfCentralDirectoryRecord.SizeOfZip64EndOfCentralDirectoryRecord = binaryReader.ReadUInt64();
		zip64EndOfCentralDirectoryRecord.VersionMadeBy = binaryReader.ReadUInt16();
		zip64EndOfCentralDirectoryRecord.VersionNeededToExtract = binaryReader.ReadUInt16();
		zip64EndOfCentralDirectoryRecord.NumberOfThisDisk = binaryReader.ReadUInt32();
		zip64EndOfCentralDirectoryRecord.NumberOfTheDiskWithTheStartOfTheCentralDirectory = binaryReader.ReadUInt32();
		zip64EndOfCentralDirectoryRecord.TotalNumberOfEntriesInTheCentralDirectoryOnThisDisk = binaryReader.ReadUInt64();
		zip64EndOfCentralDirectoryRecord.TotalNumberOfEntriesInTheCentralDirectory = binaryReader.ReadUInt64();
		zip64EndOfCentralDirectoryRecord.SizeOfTheCentralDirectory = binaryReader.ReadUInt64();
		zip64EndOfCentralDirectoryRecord.OffsetOfStartOfCentralDirectoryWithRespectToTheStartingDiskMumber = binaryReader.ReadUInt64();
		return zip64EndOfCentralDirectoryRecord;
	}
}
