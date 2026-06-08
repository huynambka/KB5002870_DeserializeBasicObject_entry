using System;
using Cobalt.Base.IO;
using Cobalt.Zip;

namespace Cobalt.OpcSchema;

internal class PartRootZipArchiveFragmentGenerator
{
	public static ZipArchiveFragment Generate(PartRoot partRoot)
	{
		ZipArchiveFragment zipArchiveFragment = new ZipArchiveFragment();
		ZipItem item = GeneratePartDataZipItem(partRoot);
		zipArchiveFragment.ZipItems.Add(item);
		if (partRoot.Relationships.Count > 0)
		{
			Atom uncompressedFileData = RelationshipsXml.BuildRelationshipsXml(partRoot);
			PartUri partUri = RelationshipsXml.BuildRelationshipsUri(partRoot);
			ZipItem item2 = ZipItem.CreateFromUncompressedData(partUri.MakeZipItemName(), uncompressedFileData, compressFileData: true);
			zipArchiveFragment.ZipItems.Add(item2);
		}
		return zipArchiveFragment;
	}

	private static ZipItem GeneratePartDataZipItem(PartRoot partRoot)
	{
		string fileName = partRoot.Uri.MakeZipItemName();
		Atom compressedDataAsAtom = partRoot.GetCompressedDataAsAtom();
		if (partRoot.CompressionOption == CompressionOption.NotCompressed)
		{
			return ZipItem.CreateFromUncompressedData(fileName, compressedDataAsAtom);
		}
		ZipDeflateCompressionOption compressionOption = MapToZipDeflateCompressionOption(partRoot.CompressionOption);
		return ZipItem.CreateFromCompressedData(fileName, compressedDataAsAtom, compressionOption, partRoot.Crc, partRoot.UncompressedDataSize);
	}

	private static ZipDeflateCompressionOption MapToZipDeflateCompressionOption(CompressionOption opcCompressionOption)
	{
		return opcCompressionOption switch
		{
			CompressionOption.Normal => ZipDeflateCompressionOption.Normal, 
			CompressionOption.Maximum => ZipDeflateCompressionOption.Maximum, 
			CompressionOption.Fast => ZipDeflateCompressionOption.Fast, 
			CompressionOption.SuperFast => ZipDeflateCompressionOption.SuperFast, 
			_ => throw new ArgumentOutOfRangeException("opcCompressionOption"), 
		};
	}
}
