using System;
using Cobalt.Base.IO;
using Cobalt.Compression;

namespace Cobalt.Zip;

public class ZipItem
{
	private ZipLocalFileHeader _zipLocalFileHeader;

	private Atom _fileData;

	private ZipDataDescriptor _zipDataDescriptor;

	public string FileName => _zipLocalFileHeader.FileName;

	public uint Length => checked(_zipLocalFileHeader.Length + (uint)_fileData.Length + (_zipLocalFileHeader.UsesDataDescriptor ? _zipDataDescriptor.Length : 0));

	public ZipCompressionMethod CompressionMethod => _zipLocalFileHeader.CompressionMethod;

	public ZipDeflateCompressionOption DeflateCompressionOption => _zipLocalFileHeader.DeflateCompressionOption;

	public uint UncompressedSize
	{
		get
		{
			if (!_zipLocalFileHeader.UsesDataDescriptor)
			{
				return _zipLocalFileHeader.UncompressedSize;
			}
			return _zipDataDescriptor.UncompressedSize;
		}
	}

	public uint Crc32
	{
		get
		{
			if (!_zipLocalFileHeader.UsesDataDescriptor)
			{
				return _zipLocalFileHeader.Crc32;
			}
			return _zipDataDescriptor.Crc32;
		}
	}

	public bool IsFolderItem { get; private set; }

	public bool IsVolumeLabel { get; private set; }

	public Atom FileData => _fileData;

	internal ZipLocalFileHeader LocalFileHeader => _zipLocalFileHeader;

	public static ZipItem CreateFromCentralDirectoryHeader(ZipCentralDirectoryFileHeader cdHeader, CobaltRandomAccessBinaryReader reader)
	{
		ZipItem zipItem = new ZipItem();
		zipItem.Read(reader, cdHeader);
		return zipItem;
	}

	public static ZipItem CreateFromUncompressedData(string fileName, Atom uncompressedFileData, bool compressFileData = false, bool useDataDescriptor = false)
	{
		if (!compressFileData)
		{
			return new ZipItem(fileName, uncompressedFileData, useDataDescriptor);
		}
		Atom compressedFileData = DeflateCompression.Compress(uncompressedFileData);
		uint uncompressedFileCrc = ComputeChecksum(uncompressedFileData);
		long length = uncompressedFileData.Length;
		ValidateFileDataLength(length);
		return new ZipItem(fileName, compressedFileData, ZipDeflateCompressionOption.Maximum, uncompressedFileCrc, checked((uint)length), useDataDescriptor);
	}

	public static ZipItem CreateFromCompressedData(string fileName, Atom compressedFileData, ZipDeflateCompressionOption compressionOption, uint uncompressedFileCrc, long uncompressedFileSize, bool useDataDescriptor = false)
	{
		ValidateFileDataLength(uncompressedFileSize);
		return new ZipItem(fileName, compressedFileData, compressionOption, uncompressedFileCrc, checked((uint)uncompressedFileSize), useDataDescriptor);
	}

	private ZipItem(string fileName, Atom uncompressedFileData, bool useDataDescriptor)
	{
		InitializeFileHeaderAndData(fileName, uncompressedFileData, useDataDescriptor);
		_zipLocalFileHeader.UsesDeflateCompression = false;
		uint crc = ComputeChecksum(uncompressedFileData);
		uint uncompressedSize = checked((uint)uncompressedFileData.Length);
		if (!useDataDescriptor)
		{
			_zipLocalFileHeader.Crc32 = crc;
			_zipLocalFileHeader.UncompressedSize = uncompressedSize;
		}
		else
		{
			_zipDataDescriptor.Crc32 = crc;
			_zipDataDescriptor.UncompressedSize = uncompressedSize;
		}
	}

	private ZipItem(string fileName, Atom compressedFileData, ZipDeflateCompressionOption compressionOption, uint uncompressedFileCrc, uint uncompressedFileSize, bool useDataDescriptor)
	{
		InitializeFileHeaderAndData(fileName, compressedFileData, useDataDescriptor);
		_zipLocalFileHeader.UsesDeflateCompression = true;
		if (!useDataDescriptor)
		{
			_zipLocalFileHeader.Crc32 = uncompressedFileCrc;
			_zipLocalFileHeader.UncompressedSize = uncompressedFileSize;
		}
		else
		{
			_zipDataDescriptor.Crc32 = uncompressedFileCrc;
			_zipDataDescriptor.UncompressedSize = uncompressedFileSize;
		}
		_zipLocalFileHeader.DeflateCompressionOption = compressionOption;
	}

	private ZipItem()
	{
	}

	public ZipCentralDirectoryFileHeader CreateCentralDirectoryFileHeader(uint relativeOffsetOfLocalHeader, string fileComment = "")
	{
		ZipCentralDirectoryFileHeader zipCentralDirectoryFileHeader = new ZipCentralDirectoryFileHeader(_zipLocalFileHeader);
		zipCentralDirectoryFileHeader.RelativeOffsetOfLocalHeader = relativeOffsetOfLocalHeader;
		zipCentralDirectoryFileHeader.FileComment = fileComment;
		ZipCentralDirectoryFileHeader result = zipCentralDirectoryFileHeader;
		if (IsFolderItem || IsVolumeLabel)
		{
			throw new NotSupportedException("Writing a zip archive with folder items or volume labels is not supported. Why is this necessary?");
		}
		return result;
	}

	public void Write(CobaltBinaryWriter writer)
	{
		_zipLocalFileHeader.Write(writer);
		writer.WriteAtom(_fileData);
		if (_zipLocalFileHeader.UsesDataDescriptor)
		{
			_zipDataDescriptor.Write(writer);
		}
	}

	public Atom WriteLocalFileHeader()
	{
		using AtomBuilder atomBuilder = new AtomBuilder();
		using CobaltBinaryWriter cobaltBinaryWriter = new CobaltBinaryWriter(atomBuilder);
		_zipLocalFileHeader.Write(cobaltBinaryWriter);
		cobaltBinaryWriter.Flush();
		return atomBuilder.FinishBuild();
	}

	private void Read(CobaltRandomAccessBinaryReader reader, ZipCentralDirectoryFileHeader cdHeader)
	{
		if (reader.Position != cdHeader.RelativeOffsetOfLocalHeader)
		{
			reader.Position = cdHeader.RelativeOffsetOfLocalHeader;
		}
		_zipLocalFileHeader = new ZipLocalFileHeader();
		_zipLocalFileHeader.Read(reader);
		CheckForConsistency(_zipLocalFileHeader, cdHeader);
		CheckForUnsupportedFeatures(_zipLocalFileHeader);
		_fileData = reader.ReadAtom(cdHeader.CompressedSize);
		if (_zipLocalFileHeader.UsesDataDescriptor)
		{
			_zipDataDescriptor = new ZipDataDescriptor();
			_zipDataDescriptor.Read(reader);
			CheckForConsistency(_zipDataDescriptor, cdHeader);
		}
		if (cdHeader.FileAttributeCompatibility == ZipFileAttributeCompatibility.MsDos)
		{
			MsDosFileAttributes externalFileAttributes = (MsDosFileAttributes)cdHeader.ExternalFileAttributes;
			if ((externalFileAttributes & MsDosFileAttributes.Subdirectory) != 0)
			{
				IsFolderItem = true;
			}
			if ((externalFileAttributes & MsDosFileAttributes.VolumeLabel) != 0)
			{
				IsVolumeLabel = true;
			}
		}
	}

	private void InitializeFileHeaderAndData(string fileName, Atom fileData, bool useDataDescriptor)
	{
		_zipLocalFileHeader = new ZipLocalFileHeader(useCompression: false, useDataDescriptor)
		{
			FileName = fileName
		};
		ValidateFileDataLength(fileData.Length);
		uint compressedSize = checked((uint)fileData.Length);
		if (!useDataDescriptor)
		{
			_zipLocalFileHeader.CompressedSize = compressedSize;
			_zipDataDescriptor = null;
		}
		else
		{
			_zipDataDescriptor = new ZipDataDescriptor
			{
				CompressedSize = compressedSize
			};
		}
		_fileData = fileData;
	}

	private static void ValidateFileDataLength(long length)
	{
		if (length < 0)
		{
			throw new Exception("The length can't be cast to UInt32 if it is signed. Why is Length < 0?");
		}
		if (length > uint.MaxValue)
		{
			throw new NotImplementedException("The given file is too large to archive without Zip64 support, which has not been implemented yet.");
		}
	}

	private static uint ComputeChecksum(Atom fileData)
	{
		ZipCrc32 zipCrc = new ZipCrc32();
		return zipCrc.ComputeChecksum(fileData);
	}

	private static void CheckForUnsupportedFeatures(ZipFileHeader localHeader)
	{
		switch (localHeader.VersionNeededToExtract)
		{
		case ZipMinimumFeatureVersion.Version45:
			throw new NotImplementedException();
		default:
			throw new NotSupportedException("This Zip item uses a feature that is not supported.");
		case ZipMinimumFeatureVersion.Default:
		case ZipMinimumFeatureVersion.Version11:
		case ZipMinimumFeatureVersion.Version20:
			if (localHeader.UsesEncryption)
			{
				throw new NotSupportedException("This Zip item uses encryption, which is not supported.");
			}
			break;
		}
	}

	private static void CheckForConsistency(ZipLocalFileHeader localHeader, ZipCentralDirectoryFileHeader cdHeader)
	{
		if (localHeader == null)
		{
			throw new ArgumentNullException("localHeader");
		}
		if (cdHeader == null)
		{
			throw new ArgumentNullException("cdHeader");
		}
		if (localHeader.VersionNeededToExtract != cdHeader.VersionNeededToExtract)
		{
			throw new Exception("This zip item has an inconsistent verion requirement.");
		}
		if (localHeader.GeneralPurposeBitFlag != cdHeader.GeneralPurposeBitFlag)
		{
			throw new Exception("This zip item has an inconsistent general purpose bit flags.");
		}
		if (localHeader.CompressionMethod != cdHeader.CompressionMethod)
		{
			throw new Exception("This zip item has an inconsistent compression method.");
		}
		if (!localHeader.UsesDataDescriptor)
		{
			if (localHeader.Crc32 != cdHeader.Crc32)
			{
				throw new Exception("This zip item has an inconsistent CRC field.");
			}
			if (localHeader.CompressedSize != cdHeader.CompressedSize)
			{
				throw new Exception("This zip item has an inconsistent compressed size field.");
			}
			if (localHeader.UncompressedSize != cdHeader.UncompressedSize)
			{
				throw new Exception("This zip item has an inconsistent uncompressed size field.");
			}
		}
		if (localHeader.FileName != cdHeader.FileName)
		{
			throw new Exception("This zip item has an inconsistent file name.");
		}
	}

	private void CheckForConsistency(ZipDataDescriptor dataDescriptor, ZipCentralDirectoryFileHeader cdHeader)
	{
		if (dataDescriptor == null)
		{
			throw new ArgumentNullException("dataDescriptor");
		}
		if (cdHeader == null)
		{
			throw new ArgumentNullException("cdHeader");
		}
		if (dataDescriptor.Crc32 != cdHeader.Crc32)
		{
			throw new Exception("This zip item has an inconsistent CRC field.");
		}
		if (dataDescriptor.CompressedSize != cdHeader.CompressedSize)
		{
			throw new Exception("This zip item has an inconsistent compressed size field.");
		}
		if (dataDescriptor.UncompressedSize != cdHeader.UncompressedSize)
		{
			throw new Exception("This zip item has an inconsistent uncompressed size field.");
		}
	}
}
