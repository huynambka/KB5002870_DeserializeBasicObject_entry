using System;
using System.IO;
using System.Text;

namespace Cobalt.Zip;

public abstract class ZipFileHeader : IZipRecord
{
	private const ZipGeneralPurposeBitFlag CompressionOptionBitMask = ZipGeneralPurposeBitFlag.CompressionOption1 | ZipGeneralPurposeBitFlag.CompressionOption2;

	public ZipMinimumFeatureVersion VersionNeededToExtract;

	public ZipCompressionMethod CompressionMethod;

	public ushort LastModFileTime;

	public ushort LastModFileDate;

	private string _fileName = string.Empty;

	private byte[] _extraField = new byte[0];

	protected ZipLanguageEncoding LanguageEncoding = ZipLanguageEncoding.Ibm437;

	public abstract ZipRecordSignature Signature { get; }

	public ZipGeneralPurposeBitFlag GeneralPurposeBitFlag { get; protected set; }

	public virtual uint Crc32 { get; set; }

	public virtual uint CompressedSize { get; set; }

	public virtual uint UncompressedSize { get; set; }

	public string FileName
	{
		get
		{
			return _fileName;
		}
		set
		{
			if (value.StartsWith("/"))
			{
				throw new ArgumentException("The file name field in Zip files must not start with a slash.");
			}
			int byteCount = Encoding.GetEncoding((int)LanguageEncoding).GetByteCount(value);
			if (byteCount > 65535)
			{
				throw new ArgumentOutOfRangeException();
			}
			_fileName = value;
		}
	}

	public ushort FileNameLength
	{
		get
		{
			checked
			{
				return (ushort)Encoding.GetEncoding(unchecked((int)LanguageEncoding)).GetByteCount(FileName);
			}
		}
	}

	public byte[] ExtraField
	{
		get
		{
			byte[] array = new byte[_extraField.Length];
			Array.Copy(_extraField, array, _extraField.Length);
			return array;
		}
		set
		{
			if (value.Length > 65535)
			{
				throw new ArgumentOutOfRangeException();
			}
			_extraField = value;
		}
	}

	public ushort ExtraFieldLength => checked((ushort)ExtraField.Length);

	public bool UsesEncryption
	{
		get
		{
			checked
			{
				return (ushort)unchecked((int)(GeneralPurposeBitFlag & ZipGeneralPurposeBitFlag.Encryption)) != 0;
			}
		}
	}

	public bool UsesDataDescriptor
	{
		get
		{
			checked
			{
				return (ushort)unchecked((int)(GeneralPurposeBitFlag & ZipGeneralPurposeBitFlag.DataDescriptor)) != 0;
			}
		}
		set
		{
			if (value)
			{
				GeneralPurposeBitFlag = (ZipGeneralPurposeBitFlag)checked((ushort)unchecked((int)(GeneralPurposeBitFlag | ZipGeneralPurposeBitFlag.DataDescriptor)));
			}
			else
			{
				GeneralPurposeBitFlag = (ZipGeneralPurposeBitFlag)checked((ushort)unchecked((int)(GeneralPurposeBitFlag & ~ZipGeneralPurposeBitFlag.DataDescriptor)));
			}
		}
	}

	public bool UsesDeflateCompression
	{
		get
		{
			return CompressionMethod == ZipCompressionMethod.Deflate;
		}
		set
		{
			CompressionMethod = (value ? ZipCompressionMethod.Deflate : ZipCompressionMethod.None);
			VersionNeededToExtract = GenerateVersionNeededToExtractField(value);
		}
	}

	public ZipDeflateCompressionOption DeflateCompressionOption
	{
		get
		{
			int num;
			checked
			{
				num = (ushort)unchecked((int)(GeneralPurposeBitFlag & (ZipGeneralPurposeBitFlag.CompressionOption1 | ZipGeneralPurposeBitFlag.CompressionOption2)));
			}
			return (ZipDeflateCompressionOption)checked((ushort)num);
		}
		set
		{
			GeneralPurposeBitFlag = (ZipGeneralPurposeBitFlag)checked((ushort)unchecked((int)(GeneralPurposeBitFlag & ~(ZipGeneralPurposeBitFlag.CompressionOption1 | ZipGeneralPurposeBitFlag.CompressionOption2))));
			ZipGeneralPurposeBitFlag zipGeneralPurposeBitFlag = (ZipGeneralPurposeBitFlag)checked((ushort)unchecked((int)(value & ZipDeflateCompressionOption.SuperFast)));
			GeneralPurposeBitFlag = (ZipGeneralPurposeBitFlag)checked((ushort)unchecked((int)(GeneralPurposeBitFlag | zipGeneralPurposeBitFlag)));
		}
	}

	public abstract uint Length { get; }

	public abstract void Write(BinaryWriter writer);

	public abstract void Read(BinaryReader reader);

	public override string ToString()
	{
		return FileName;
	}

	protected ZipFileHeader(bool useCompression = false, bool useDataDescriptor = false)
	{
		if (useCompression)
		{
			UsesDeflateCompression = true;
		}
		if (useDataDescriptor)
		{
			UsesDataDescriptor = true;
		}
		LastModFileDate = GenerateLastModFileDate();
		LastModFileTime = GenerateLastModFileTime();
	}

	protected ZipFileHeader(ZipFileHeader other)
	{
		VersionNeededToExtract = other.VersionNeededToExtract;
		GeneralPurposeBitFlag = other.GeneralPurposeBitFlag;
		CompressionMethod = other.CompressionMethod;
		LastModFileTime = other.LastModFileTime;
		LastModFileDate = other.LastModFileDate;
		Crc32 = other.Crc32;
		CompressedSize = other.CompressedSize;
		UncompressedSize = other.UncompressedSize;
		FileName = other.FileName;
		ExtraField = other.ExtraField;
	}

	private static ZipMinimumFeatureVersion GenerateVersionNeededToExtractField(bool isFileDataCompressed)
	{
		if (!isFileDataCompressed)
		{
			return ZipMinimumFeatureVersion.Default;
		}
		return ZipMinimumFeatureVersion.Version20;
	}

	private static ushort GenerateLastModFileDate()
	{
		return 33;
	}

	private static ushort GenerateLastModFileTime()
	{
		return 0;
	}
}
