using System;
using System.IO;

namespace Cobalt.Zip;

public class ZipDataDescriptor : IZipRecord
{
	public uint Crc32;

	public uint CompressedSize;

	public uint UncompressedSize;

	public ZipRecordSignature Signature => ZipRecordSignature.DataDescriptor;

	public uint Length => 16u;

	public void Write(BinaryWriter writer)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		writer.Write((uint)Signature);
		writer.Write(Crc32);
		writer.Write(CompressedSize);
		writer.Write(UncompressedSize);
	}

	public void Read(BinaryReader reader)
	{
		if (reader == null)
		{
			throw new ArgumentNullException("reader");
		}
		uint num = reader.ReadUInt32();
		if (num == 134695760)
		{
			Crc32 = reader.ReadUInt32();
		}
		else
		{
			Crc32 = num;
		}
		CompressedSize = reader.ReadUInt32();
		UncompressedSize = reader.ReadUInt32();
	}
}
