using System;
using System.IO;
using System.Text;
using Cobalt.Base.IO;

namespace Cobalt.Zip;

public class ZipEndOfCentralDirectoryRecord : IZipRecord
{
	private const ZipLanguageEncoding LanguageEncoding = ZipLanguageEncoding.Ibm437;

	public ushort DiskNumber;

	public ushort CentralDirectoryDiskNumber;

	public ushort CentralDirectoryLengthOnThisDisk;

	public ushort CentralDirectoryLength;

	public uint CentralDirectorySize;

	public uint CentralDirectoryOffsetOnDisk;

	private string _zipFileComment = string.Empty;

	public ZipRecordSignature Signature => ZipRecordSignature.EndOfCentralDirectory;

	public string ZipFileComment
	{
		get
		{
			return _zipFileComment;
		}
		set
		{
			int byteCount = Encoding.GetEncoding(437).GetByteCount(value);
			if (byteCount > 65535)
			{
				throw new ArgumentOutOfRangeException();
			}
			_zipFileComment = value;
		}
	}

	public ushort ZipFileCommentLength => checked((ushort)Encoding.GetEncoding(437).GetByteCount(ZipFileComment));

	public uint Length => checked((uint)(22 + ZipFileCommentLength));

	public static ZipEndOfCentralDirectoryRecord FindAndRead(CobaltRandomAccessBinaryReader reader)
	{
		ZipEndOfCentralDirectoryRecord zipEndOfCentralDirectoryRecord = new ZipEndOfCentralDirectoryRecord();
		if (!SeekBackwardToEndOfCentralDirectoryRecord(reader))
		{
			throw new Exception("Could not find the Zip End of Central Directory Record.");
		}
		zipEndOfCentralDirectoryRecord.Read(reader);
		return zipEndOfCentralDirectoryRecord;
	}

	public void Write(BinaryWriter writer)
	{
		writer.Write((uint)Signature);
		writer.Write(DiskNumber);
		writer.Write(CentralDirectoryDiskNumber);
		writer.Write(CentralDirectoryLengthOnThisDisk);
		writer.Write(CentralDirectoryLength);
		writer.Write(CentralDirectorySize);
		writer.Write(CentralDirectoryOffsetOnDisk);
		writer.Write(ZipFileCommentLength);
		writer.Write(Encoding.GetEncoding(437).GetBytes(ZipFileComment));
	}

	public void Read(BinaryReader reader)
	{
		if (reader.ReadUInt32() != (uint)Signature)
		{
			throw new Exception("The reader is not positioned at a Zip End of Central Directory Record.");
		}
		DiskNumber = reader.ReadUInt16();
		CentralDirectoryDiskNumber = reader.ReadUInt16();
		CentralDirectoryLengthOnThisDisk = reader.ReadUInt16();
		CentralDirectoryLength = reader.ReadUInt16();
		CentralDirectorySize = reader.ReadUInt32();
		CentralDirectoryOffsetOnDisk = reader.ReadUInt32();
		ushort count = reader.ReadUInt16();
		byte[] bytes = reader.ReadBytes(count);
		ZipFileComment = Encoding.GetEncoding(437).GetString(bytes);
	}

	private static bool SeekBackwardToEndOfCentralDirectoryRecord(CobaltRandomAccessBinaryReader reader)
	{
		reader.Position = checked(reader.Length - 22);
		ZipRecordSignature value = (ZipRecordSignature)reader.PeekUInt32().Value;
		if (value == ZipRecordSignature.EndOfCentralDirectory)
		{
			return true;
		}
		checked
		{
			int num = (int)Math.Min(65535L, reader.LogicalPosition);
			reader.Position = reader.LogicalPosition - num;
			byte[] array = reader.ReadBytes(num);
			int num2 = num - 4;
			do
			{
				if (!BitConverter.IsLittleEndian)
				{
					Array.Reverse(array, num2, 4);
				}
				value = unchecked((ZipRecordSignature)BitConverter.ToUInt32(array, num2));
				num2 -= 4;
			}
			while (num2 >= 0 && value != ZipRecordSignature.EndOfCentralDirectory);
			reader.Position = reader.LogicalPosition - num + num2;
		}
		value = (ZipRecordSignature)reader.PeekUInt32().Value;
		return value == ZipRecordSignature.EndOfCentralDirectory;
	}
}
