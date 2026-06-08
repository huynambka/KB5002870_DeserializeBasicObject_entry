using System;
using System.IO;
using System.Text;

namespace Cobalt.Zip;

public class ZipCentralDirectoryFileHeader : ZipFileHeader
{
	private const int BitsPerByte = 8;

	public ushort VersionMadeBy;

	public ushort DiskNumberStart;

	public ushort InternalFileAttributes;

	public uint ExternalFileAttributes;

	public uint RelativeOffsetOfLocalHeader;

	private string _fileComment = string.Empty;

	public override ZipRecordSignature Signature => ZipRecordSignature.CentralDirectoryFileHeader;

	public string FileComment
	{
		get
		{
			return _fileComment;
		}
		set
		{
			int byteCount = Encoding.GetEncoding((int)LanguageEncoding).GetByteCount(value);
			if (byteCount > 65535)
			{
				throw new ArgumentOutOfRangeException();
			}
			_fileComment = value;
		}
	}

	public ushort FileCommentLength
	{
		get
		{
			checked
			{
				return (ushort)Encoding.GetEncoding(unchecked((int)LanguageEncoding)).GetByteCount(FileComment);
			}
		}
	}

	public ZipFileAttributeCompatibility FileAttributeCompatibility
	{
		get
		{
			return (ZipFileAttributeCompatibility)checked((byte)(VersionMadeBy >> 8));
		}
		set
		{
			checked
			{
				VersionMadeBy &= 0xFF;
				VersionMadeBy |= (ushort)unchecked((int)((uint)value << 8));
			}
		}
	}

	public ZipMinimumFeatureVersion ZipSpecificationVersion
	{
		get
		{
			return (ZipMinimumFeatureVersion)checked((byte)(VersionMadeBy & 0xFF));
		}
		set
		{
			checked
			{
				VersionMadeBy &= 0xFF00;
				VersionMadeBy = (ushort)unchecked((int)VersionMadeBy | (int)value);
			}
		}
	}

	public override uint Length => checked((uint)(46 + base.FileNameLength + base.ExtraFieldLength + FileCommentLength));

	public ZipCentralDirectoryFileHeader(bool useCompression = false, bool useDataDescriptor = false)
		: base(useCompression, useDataDescriptor)
	{
		VersionMadeBy = GenerateVersionMadeBy();
	}

	public ZipCentralDirectoryFileHeader(ZipCentralDirectoryFileHeader other)
		: base(other)
	{
		VersionMadeBy = other.VersionMadeBy;
		DiskNumberStart = other.DiskNumberStart;
		InternalFileAttributes = other.InternalFileAttributes;
		ExternalFileAttributes = other.ExternalFileAttributes;
		RelativeOffsetOfLocalHeader = other.RelativeOffsetOfLocalHeader;
		FileComment = other.FileComment;
	}

	public ZipCentralDirectoryFileHeader(ZipFileHeader other)
		: base(other)
	{
		VersionMadeBy = GenerateVersionMadeBy();
	}

	public override void Write(BinaryWriter writer)
	{
		writer.Write((uint)Signature);
		writer.Write(VersionMadeBy);
		writer.Write((ushort)VersionNeededToExtract);
		writer.Write((ushort)base.GeneralPurposeBitFlag);
		writer.Write((ushort)CompressionMethod);
		writer.Write(LastModFileTime);
		writer.Write(LastModFileDate);
		writer.Write(Crc32);
		writer.Write(CompressedSize);
		writer.Write(UncompressedSize);
		writer.Write(base.FileNameLength);
		writer.Write(base.ExtraFieldLength);
		writer.Write(FileCommentLength);
		writer.Write(DiskNumberStart);
		writer.Write(InternalFileAttributes);
		writer.Write(ExternalFileAttributes);
		writer.Write(RelativeOffsetOfLocalHeader);
		writer.Write(Encoding.GetEncoding((int)LanguageEncoding).GetBytes(base.FileName));
		writer.Write(base.ExtraField);
		writer.Write(Encoding.GetEncoding((int)LanguageEncoding).GetBytes(FileComment));
	}

	public override void Read(BinaryReader reader)
	{
		if (reader.ReadUInt32() != (uint)Signature)
		{
			throw new Exception("The reader is not positioned at a Zip Central Directory File Header.");
		}
		VersionMadeBy = reader.ReadUInt16();
		VersionNeededToExtract = (ZipMinimumFeatureVersion)checked((byte)reader.ReadUInt16());
		base.GeneralPurposeBitFlag = (ZipGeneralPurposeBitFlag)reader.ReadUInt16();
		CompressionMethod = (ZipCompressionMethod)reader.ReadUInt16();
		LastModFileTime = reader.ReadUInt16();
		LastModFileDate = reader.ReadUInt16();
		Crc32 = reader.ReadUInt32();
		CompressedSize = reader.ReadUInt32();
		UncompressedSize = reader.ReadUInt32();
		ushort count = reader.ReadUInt16();
		ushort count2 = reader.ReadUInt16();
		ushort count3 = reader.ReadUInt16();
		DiskNumberStart = reader.ReadUInt16();
		InternalFileAttributes = reader.ReadUInt16();
		ExternalFileAttributes = reader.ReadUInt32();
		RelativeOffsetOfLocalHeader = reader.ReadUInt32();
		byte[] bytes = reader.ReadBytes(count);
		base.FileName = Encoding.GetEncoding((int)LanguageEncoding).GetString(bytes);
		base.ExtraField = reader.ReadBytes(count2);
		bytes = reader.ReadBytes(count3);
		FileComment = Encoding.GetEncoding((int)LanguageEncoding).GetString(bytes);
	}

	private static ushort GenerateVersionMadeBy(ZipFileAttributeCompatibility attrCompat = ZipFileAttributeCompatibility.MsDos, ZipMinimumFeatureVersion featureVersion = ZipMinimumFeatureVersion.Default)
	{
		checked
		{
			return (ushort)unchecked((int)((uint)attrCompat << 8) | (int)featureVersion);
		}
	}
}
