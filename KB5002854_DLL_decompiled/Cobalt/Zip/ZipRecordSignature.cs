namespace Cobalt.Zip;

public enum ZipRecordSignature : uint
{
	LocalFileHeader = 67324752u,
	ArchiveExtraDataRecord = 134630224u,
	DataDescriptor = 134695760u,
	CentralDirectoryFileHeader = 33639248u,
	DigitalSignatureRecord = 84233040u,
	Zip64EndOfCentralDirectory = 101075792u,
	Zip64EndOfCentralDirectoryLocator = 117853008u,
	EndOfCentralDirectory = 101010256u
}
