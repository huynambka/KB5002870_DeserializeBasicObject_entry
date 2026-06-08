using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Cobalt.Base.IO;

namespace Cobalt.Zip;

public class ZipArchiveFragment
{
	public uint StartingPosition { get; set; }

	public List<ZipItem> ZipItems { get; private set; }

	public uint Length => checked((uint)ZipItems.Sum((ZipItem zipItem) => zipItem.Length));

	public ZipArchiveFragment(uint startingPosition = 0u)
	{
		StartingPosition = startingPosition;
		ZipItems = new List<ZipItem>();
	}

	public void AddFragment(ZipArchiveFragment other)
	{
		if (other == null)
		{
			throw new ArgumentNullException("other");
		}
		foreach (ZipItem zipItem in other.ZipItems)
		{
			ZipItems.Add(zipItem);
		}
	}

	public void Write(CobaltBinaryWriter writer)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		foreach (ZipItem zipItem in ZipItems)
		{
			zipItem.Write(writer);
		}
	}

	public Atom Write()
	{
		uint num = 0u;
		using AtomBuilder atomBuilder = new AtomBuilder();
		foreach (ZipItem zipItem in ZipItems)
		{
			Atom atom = zipItem.WriteLocalFileHeader();
			atomBuilder.AppendAtom(atom);
			atomBuilder.AppendAtom(zipItem.FileData);
			num = checked(num + Convert.ToUInt32(atom.Length + zipItem.FileData.Length));
		}
		Atom atom2;
		using (AtomBuilder atomBuilder2 = new AtomBuilder())
		{
			using CobaltBinaryWriter cobaltBinaryWriter = new CobaltBinaryWriter(atomBuilder2);
			WriteCentralDirectoryFileHeadersWithEndRecord(cobaltBinaryWriter, num);
			cobaltBinaryWriter.Flush();
			atom2 = atomBuilder2.FinishBuild();
		}
		atomBuilder.AppendAtom(atom2);
		return atomBuilder.FinishBuild();
	}

	private void Read(CobaltRandomAccessBinaryReader reader)
	{
		if (reader == null)
		{
			throw new ArgumentNullException("reader");
		}
		ZipEndOfCentralDirectoryRecord zipEndOfCentralDirectoryRecord = ZipEndOfCentralDirectoryRecord.FindAndRead(reader);
		CheckForUnsupportedFeatures(zipEndOfCentralDirectoryRecord);
		IEnumerable<ZipCentralDirectoryFileHeader> enumerable = ReadZipCentralDirectoryFileHeaders(reader, zipEndOfCentralDirectoryRecord);
		foreach (ZipCentralDirectoryFileHeader item2 in enumerable)
		{
			ZipItem item = ZipItem.CreateFromCentralDirectoryHeader(item2, reader);
			ZipItems.Add(item);
		}
	}

	public void Read(Bytes zipArchiveBytes)
	{
		Read(new CobaltRandomAccessBinaryReader(zipArchiveBytes, 0L));
	}

	public uint WriteCentralDirectoryFileHeaders(BinaryWriter writer, bool isDryRun = false)
	{
		if (!isDryRun && writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		uint num = StartingPosition;
		uint num2 = 0u;
		checked
		{
			foreach (ZipItem zipItem in ZipItems)
			{
				ZipCentralDirectoryFileHeader zipCentralDirectoryFileHeader = zipItem.CreateCentralDirectoryFileHeader(num);
				if (!isDryRun)
				{
					zipCentralDirectoryFileHeader.Write(writer);
				}
				num2 += zipCentralDirectoryFileHeader.Length;
				num += zipItem.Length;
			}
			return num2;
		}
	}

	public uint WriteCentralDirectoryFileHeadersWithEndRecord(BinaryWriter writer, uint offsetOnDisk, string zipFileComment = "", bool isDryRun = false)
	{
		if (!isDryRun && writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		uint num = WriteCentralDirectoryFileHeaders(writer, isDryRun);
		if (ZipItems.Count > 65535)
		{
			throw new NotImplementedException("Too many zip items to store in a 32-bit zip file. Zip64 support has not been implemented yet.");
		}
		checked
		{
			ushort num2 = (ushort)ZipItems.Count;
			ZipEndOfCentralDirectoryRecord zipEndOfCentralDirectoryRecord = new ZipEndOfCentralDirectoryRecord();
			zipEndOfCentralDirectoryRecord.CentralDirectoryLengthOnThisDisk = num2;
			zipEndOfCentralDirectoryRecord.CentralDirectoryLength = num2;
			zipEndOfCentralDirectoryRecord.CentralDirectorySize = num;
			zipEndOfCentralDirectoryRecord.CentralDirectoryOffsetOnDisk = offsetOnDisk;
			zipEndOfCentralDirectoryRecord.ZipFileComment = zipFileComment;
			ZipEndOfCentralDirectoryRecord zipEndOfCentralDirectoryRecord2 = zipEndOfCentralDirectoryRecord;
			if (!isDryRun)
			{
				zipEndOfCentralDirectoryRecord2.Write(writer);
			}
			return num + zipEndOfCentralDirectoryRecord2.Length;
		}
	}

	private static void CheckForUnsupportedFeatures(ZipEndOfCentralDirectoryRecord endCdRecord)
	{
		if (endCdRecord == null)
		{
			throw new ArgumentNullException("endCdRecord");
		}
		if (endCdRecord.DiskNumber == ushort.MaxValue || endCdRecord.CentralDirectoryDiskNumber == ushort.MaxValue || endCdRecord.CentralDirectoryLength == ushort.MaxValue || endCdRecord.CentralDirectoryLengthOnThisDisk == ushort.MaxValue || endCdRecord.CentralDirectorySize == uint.MaxValue || endCdRecord.CentralDirectoryOffsetOnDisk == uint.MaxValue)
		{
			throw new NotImplementedException("Zip64 support has not been implemented yet.");
		}
		if (endCdRecord.DiskNumber != 0 || endCdRecord.CentralDirectoryDiskNumber != 0 || endCdRecord.CentralDirectoryLength != endCdRecord.CentralDirectoryLengthOnThisDisk)
		{
			throw new NotSupportedException("This Zip archive is a spanning archive (it spans multiple files/disks), which is not supported by this Zip implementation");
		}
	}

	private static IEnumerable<ZipCentralDirectoryFileHeader> ReadZipCentralDirectoryFileHeaders(CobaltRandomAccessBinaryReader reader, ZipEndOfCentralDirectoryRecord endRecord)
	{
		List<ZipCentralDirectoryFileHeader> list = new List<ZipCentralDirectoryFileHeader>(endRecord.CentralDirectoryLength);
		reader.Position = endRecord.CentralDirectoryOffsetOnDisk;
		while (reader.LogicalPosition < checked(reader.Length - endRecord.Length))
		{
			switch ((ZipRecordSignature)reader.PeekUInt32().Value)
			{
			case ZipRecordSignature.CentralDirectoryFileHeader:
				break;
			case ZipRecordSignature.LocalFileHeader:
			case ZipRecordSignature.EndOfCentralDirectory:
			case ZipRecordSignature.DataDescriptor:
				throw new Exception("Encountered an unexpected Zip record while reading the Central Directory.");
			case ZipRecordSignature.DigitalSignatureRecord:
			case ZipRecordSignature.Zip64EndOfCentralDirectory:
			case ZipRecordSignature.Zip64EndOfCentralDirectoryLocator:
			case ZipRecordSignature.ArchiveExtraDataRecord:
				throw new NotImplementedException("The given zip archive uses features not supported by this zip archive implementation.");
			default:
				throw new Exception("The zip archive is incomplete or corrupt.");
			}
			ZipCentralDirectoryFileHeader zipCentralDirectoryFileHeader = new ZipCentralDirectoryFileHeader();
			zipCentralDirectoryFileHeader.Read(reader);
			list.Add(zipCentralDirectoryFileHeader);
		}
		return list;
	}
}
