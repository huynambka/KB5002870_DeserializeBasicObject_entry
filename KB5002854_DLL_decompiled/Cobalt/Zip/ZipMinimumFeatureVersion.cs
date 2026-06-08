namespace Cobalt.Zip;

public enum ZipMinimumFeatureVersion : byte
{
	Default = 10,
	Version10 = 10,
	Version11 = 11,
	VolumeLabelSupport = 11,
	Version20 = 20,
	FolderSupport = 20,
	DeflateSupport = 20,
	Version45 = 45,
	Zip64Support = 45
}
