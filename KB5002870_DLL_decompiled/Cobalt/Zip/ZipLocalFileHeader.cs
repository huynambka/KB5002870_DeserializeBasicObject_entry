using System;
using System.IO;
using System.Text;

namespace Cobalt.Zip;

public class ZipLocalFileHeader : ZipFileHeader
{
	private uint _crc32;

	private uint _compressedSize;

	private uint _uncompressedSize;

	public override ZipRecordSignature Signature => ZipRecordSignature.LocalFileHeader;

	public override uint Crc32
	{
		get
		{
			return _crc32;
		}
		set
		{
			if (base.UsesDataDescriptor && value != 0)
			{
				throw new InvalidOperationException("You cannot set the CRC-32 field if using a Zip Data Descriptor.");
			}
			_crc32 = value;
		}
	}

	public override uint CompressedSize
	{
		get
		{
			return _compressedSize;
		}
		set
		{
			if (base.UsesDataDescriptor && value != 0)
			{
				throw new InvalidOperationException("You cannot set the Compressed Size field if using a Zip Data Descriptor.");
			}
			_compressedSize = value;
		}
	}

	public override uint UncompressedSize
	{
		get
		{
			return _uncompressedSize;
		}
		set
		{
			if (base.UsesDataDescriptor && value != 0)
			{
				throw new InvalidOperationException("You cannot set the Uncompressed Size field if using a Zip Data Descriptor.");
			}
			_uncompressedSize = value;
		}
	}

	public override uint Length => checked((uint)(30 + base.FileNameLength + base.ExtraFieldLength));

	public ZipLocalFileHeader(bool useCompression = false, bool useDataDescriptor = false)
		: base(useCompression, useDataDescriptor)
	{
	}

	public override void Write(BinaryWriter writer)
	{
		if (base.UsesDataDescriptor)
		{
			if (Crc32 != 0)
			{
				throw new InvalidOperationException("Cannot write this Zip Local File Header; the CRC-32 field is invalid.");
			}
			if (CompressedSize != 0)
			{
				throw new InvalidOperationException("Cannot write this Zip Local File Header; the Compressed Size field is invalid.");
			}
			if (UncompressedSize != 0)
			{
				throw new InvalidOperationException("Cannot write this Zip Local File Header; the Uncompressed Size field is invalid.");
			}
		}
		writer.Write((uint)Signature);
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
		writer.Write(Encoding.GetEncoding((int)LanguageEncoding).GetBytes(base.FileName));
		writer.Write(base.ExtraField);
	}

	public override void Read(BinaryReader reader)
	{
		if (reader.ReadUInt32() != (uint)Signature)
		{
			throw new Exception("The reader is not positioned at a Zip Local File Header.");
		}
		VersionNeededToExtract = (ZipMinimumFeatureVersion)checked((byte)reader.ReadUInt16());
		base.GeneralPurposeBitFlag = (ZipGeneralPurposeBitFlag)reader.ReadUInt16();
		CompressionMethod = (ZipCompressionMethod)reader.ReadUInt16();
		LastModFileTime = reader.ReadUInt16();
		LastModFileDate = reader.ReadUInt16();
		_crc32 = reader.ReadUInt32();
		_compressedSize = reader.ReadUInt32();
		_uncompressedSize = reader.ReadUInt32();
		ushort count = reader.ReadUInt16();
		ushort count2 = reader.ReadUInt16();
		byte[] bytes = reader.ReadBytes(count);
		base.FileName = Encoding.GetEncoding((int)LanguageEncoding).GetString(bytes);
		base.ExtraField = reader.ReadBytes(count2);
	}
}
