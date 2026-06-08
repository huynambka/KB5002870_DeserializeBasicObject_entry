using System;
using System.IO;
using Cobalt.Base.IO;
using Cobalt.Zip;

namespace Cobalt.OpcSchema;

public class OpcZipReader
{
	public ulong DataLength
	{
		get
		{
			ulong num = 0uL;
			ZipArchiveFragment zipArchive = new ZipArchiveFragment();
			checked
			{
				num += GetDataLengthOfParts(zipArchive);
				num += GetDataLengthOfPackageRelationships(zipArchive);
				num += GetDataLengthOfContentTypes(zipArchive);
				return num + GetDataLengthOfZipCentralDirectory(zipArchive);
			}
		}
	}

	private PackageRoot PackageRoot { get; set; }

	public OpcZipReader(PackageRoot opcPackage)
	{
		PackageRoot = opcPackage;
	}

	public int ReadData(Range rangeToRead, byte[] buffer, int offset)
	{
		if (rangeToRead == null)
		{
			throw new ArgumentNullException("rangeToRead");
		}
		if (buffer == null)
		{
			throw new ArgumentNullException("buffer");
		}
		if (offset < 0)
		{
			throw new ArgumentOutOfRangeException("offset");
		}
		checked
		{
			if (rangeToRead.Length > (ulong)(buffer.Length - offset))
			{
				throw new ArgumentOutOfRangeException("rangeToRead", $"The length of rangeToRead ({rangeToRead.Length} bytes) exceeds the available size in the given buffer ({buffer.Length - offset} bytes).");
			}
			if (rangeToRead.IsNil)
			{
				return 0;
			}
			ulong seekPosition = 0uL;
			int num = offset;
			Range queryRange = rangeToRead;
			ZipArchiveFragment zipArchive = new ZipArchiveFragment();
			ReadDataFromParts(ref queryRange, ref seekPosition, buffer, ref offset, zipArchive);
			if (queryRange.IsNil)
			{
				return offset - num;
			}
			ReadDataFromPackageRelationships(ref queryRange, ref seekPosition, buffer, ref offset, zipArchive);
			if (queryRange.IsNil)
			{
				return offset - num;
			}
			ReadDataFromContentTypes(ref queryRange, ref seekPosition, buffer, ref offset, zipArchive);
			if (queryRange.IsNil)
			{
				return offset - num;
			}
			ReadDataFromZipCentralDirectory(ref queryRange, ref seekPosition, buffer, ref offset, zipArchive);
			return offset - num;
		}
	}

	private void ReadDataFromParts(ref Range queryRange, ref ulong seekPosition, byte[] buffer, ref int offset, ZipArchiveFragment zipArchive)
	{
		checked
		{
			foreach (PartRoot item in new DepthFirstPartTraverser(PackageRoot))
			{
				if (!queryRange.IsNil)
				{
					ZipArchiveFragment zipArchiveFragment = PartRootZipArchiveFragmentGenerator.Generate(item);
					Range range = Range.CreateFromFirstAndSize(seekPosition, zipArchiveFragment.Length);
					if (range.Min <= queryRange.Min && queryRange.Min < range.Max)
					{
						seekPosition = Math.Min(range.Max, queryRange.Max);
						Range rangeToRead = Range.CreateFromMinMax(queryRange.Min - range.Min, seekPosition - range.Min);
						offset += ReadDataFromZipArchiveFragment(zipArchiveFragment, rangeToRead, buffer, offset);
						queryRange = Range.CreateFromMinMax(seekPosition, queryRange.Max);
					}
					else
					{
						seekPosition = range.Max;
					}
					zipArchive.AddFragment(zipArchiveFragment);
					continue;
				}
				break;
			}
		}
	}

	private void ReadDataFromPackageRelationships(ref Range queryRange, ref ulong seekPosition, byte[] buffer, ref int offset, ZipArchiveFragment zipArchive)
	{
		ZipArchiveFragment zipArchiveFragment = GeneratePackageRelationshipsZipArchiveFragment();
		Range range = Range.CreateFromFirstAndSize(seekPosition, zipArchiveFragment.Length);
		checked
		{
			if (range.Min <= queryRange.Min && queryRange.Min < range.Max)
			{
				seekPosition = Math.Min(range.Max, queryRange.Max);
				Range rangeToRead = Range.CreateFromMinMax(queryRange.Min - range.Min, seekPosition - range.Min);
				offset += ReadPackageRelationshipsData(rangeToRead, buffer, offset);
				queryRange = Range.CreateFromMinMax(seekPosition, queryRange.Max);
			}
			else
			{
				seekPosition = range.Max;
			}
			zipArchive.AddFragment(zipArchiveFragment);
		}
	}

	private int ReadPackageRelationshipsData(Range rangeToRead, byte[] buffer, int offset)
	{
		Atom bytes;
		using (AtomBuilder atomBuilder = new AtomBuilder())
		{
			using CobaltBinaryWriter writer = new CobaltBinaryWriter(atomBuilder);
			ZipArchiveFragment zipArchiveFragment = GeneratePackageRelationshipsZipArchiveFragment();
			zipArchiveFragment.Write(writer);
			bytes = atomBuilder.FinishBuild();
		}
		if (rangeToRead.Min > long.MaxValue)
		{
			throw new ArgumentOutOfRangeException("rangeToRead", "rangeToRead.Min");
		}
		if (rangeToRead.Length > int.MaxValue)
		{
			throw new ArgumentOutOfRangeException("rangeToRead", "rangeToRead.Length");
		}
		return BytesUtils.ReadFromBytes(bytes, rangeToRead, buffer, offset);
	}

	private ZipArchiveFragment GeneratePackageRelationshipsZipArchiveFragment(uint startingPosition = 0u)
	{
		ZipArchiveFragment zipArchiveFragment = new ZipArchiveFragment(startingPosition);
		Atom uncompressedFileData = RelationshipsXml.BuildRelationshipsXml(PackageRoot);
		PartUri packageRootRelationshipsPartUri = RelationshipsXml.PackageRootRelationshipsPartUri;
		ZipItem item = ZipItem.CreateFromUncompressedData(packageRootRelationshipsPartUri.MakeZipItemName(), uncompressedFileData, compressFileData: true);
		zipArchiveFragment.ZipItems.Add(item);
		return zipArchiveFragment;
	}

	private void ReadDataFromContentTypes(ref Range queryRange, ref ulong seekPosition, byte[] buffer, ref int offset, ZipArchiveFragment zipArchive)
	{
		ZipArchiveFragment zipArchiveFragment = GenerateContentTypesZipArchiveFragment();
		Range range = Range.CreateFromFirstAndSize(seekPosition, zipArchiveFragment.Length);
		checked
		{
			if (range.Min <= queryRange.Min && queryRange.Min < range.Max)
			{
				seekPosition = Math.Min(range.Max, queryRange.Max);
				Range rangeToRead = Range.CreateFromMinMax(queryRange.Min - range.Min, seekPosition - range.Min);
				if (rangeToRead.Min > long.MaxValue)
				{
					throw new Exception("The range to read is beyond the range supported by System.IO.MemoryStream.");
				}
				offset += ReadContentTypesData(rangeToRead, buffer, offset);
				queryRange = Range.CreateFromMinMax(seekPosition, queryRange.Max);
			}
			else
			{
				seekPosition = range.Max;
			}
			zipArchive.AddFragment(zipArchiveFragment);
		}
	}

	private int ReadContentTypesData(Range rangeToRead, byte[] buffer, int offset)
	{
		Atom bytes;
		using (AtomBuilder atomBuilder = new AtomBuilder())
		{
			using CobaltBinaryWriter writer = new CobaltBinaryWriter(atomBuilder);
			ZipArchiveFragment zipArchiveFragment = GenerateContentTypesZipArchiveFragment();
			zipArchiveFragment.Write(writer);
			bytes = atomBuilder.FinishBuild();
		}
		if (rangeToRead.Min > long.MaxValue)
		{
			throw new ArgumentOutOfRangeException("rangeToRead", "rangeToRead.Min");
		}
		if (rangeToRead.Length > int.MaxValue)
		{
			throw new ArgumentOutOfRangeException("rangeToRead", "rangeToRead.Length");
		}
		return BytesUtils.ReadFromBytes(bytes, rangeToRead, buffer, offset);
	}

	private ZipArchiveFragment GenerateContentTypesZipArchiveFragment(uint startingPosition = 0u)
	{
		ZipArchiveFragment zipArchiveFragment = new ZipArchiveFragment(startingPosition);
		Atom uncompressedFileData = ContentTypesXml.BuildContentTypesXml(PackageRoot);
		PartUri contentTypesPartUri = ContentTypesXml.ContentTypesPartUri;
		ZipItem item = ZipItem.CreateFromUncompressedData(contentTypesPartUri.MakeZipItemName(), uncompressedFileData, compressFileData: true);
		zipArchiveFragment.ZipItems.Add(item);
		return zipArchiveFragment;
	}

	private void ReadDataFromZipCentralDirectory(ref Range queryRange, ref ulong seekPosition, byte[] buffer, ref int offset, ZipArchiveFragment zipArchive)
	{
		if (seekPosition > uint.MaxValue)
		{
			throw new NotImplementedException("Zip64 support is required, but not implemented yet.");
		}
		checked
		{
			uint num;
			Atom bytes;
			using (AtomBuilder atomBuilder = new AtomBuilder())
			{
				using BinaryWriter writer = new BinaryWriter(atomBuilder);
				num = zipArchive.WriteCentralDirectoryFileHeadersWithEndRecord(writer, (uint)seekPosition);
				bytes = atomBuilder.FinishBuild();
			}
			Range range = Range.CreateFromFirstAndSize(seekPosition, num);
			if (range.Min <= queryRange.Min && queryRange.Min < range.Max)
			{
				seekPosition = Math.Min(range.Max, queryRange.Max);
				Range rangeToRead = Range.CreateFromMinMax(queryRange.Min - range.Min, seekPosition - range.Min);
				if (rangeToRead.Min > long.MaxValue)
				{
					throw new Exception("The range to read is beyond the range supported by Cobalt.Bytes.");
				}
				if (rangeToRead.Length > int.MaxValue)
				{
					throw new Exception("The amount to read is beyond the size supported by Cobalt.Bytes.");
				}
				offset += BytesUtils.ReadFromBytes(bytes, rangeToRead, buffer, offset);
				queryRange = Range.CreateFromMinMax(seekPosition, queryRange.Max);
			}
			else
			{
				seekPosition = range.Max;
			}
		}
	}

	private ulong GetDataLengthOfParts(ZipArchiveFragment zipArchive)
	{
		ulong num = 0uL;
		foreach (PartRoot item in new DepthFirstPartTraverser(PackageRoot))
		{
			ZipArchiveFragment zipArchiveFragment = PartRootZipArchiveFragmentGenerator.Generate(item);
			num = checked(num + zipArchiveFragment.Length);
			zipArchive.AddFragment(zipArchiveFragment);
		}
		return num;
	}

	private ulong GetDataLengthOfPackageRelationships(ZipArchiveFragment zipArchive)
	{
		ZipArchiveFragment zipArchiveFragment = GeneratePackageRelationshipsZipArchiveFragment();
		zipArchive.AddFragment(zipArchiveFragment);
		return zipArchiveFragment.Length;
	}

	private ulong GetDataLengthOfContentTypes(ZipArchiveFragment zipArchive)
	{
		ZipArchiveFragment zipArchiveFragment = GenerateContentTypesZipArchiveFragment();
		zipArchive.AddFragment(zipArchiveFragment);
		return zipArchiveFragment.Length;
	}

	private ulong GetDataLengthOfZipCentralDirectory(ZipArchiveFragment zipArchive)
	{
		return zipArchive.WriteCentralDirectoryFileHeadersWithEndRecord(null, 0u, "", isDryRun: true);
	}

	private static int ReadDataFromZipArchiveFragment(ZipArchiveFragment zipArchiveFragment, Range rangeToRead, byte[] buffer, int offset)
	{
		if (rangeToRead == null)
		{
			throw new ArgumentNullException("rangeToRead");
		}
		if (buffer == null)
		{
			throw new ArgumentNullException("buffer");
		}
		if (offset < 0)
		{
			throw new ArgumentOutOfRangeException("offset");
		}
		if (rangeToRead.Length > checked((ulong)(buffer.Length - offset)))
		{
			throw new ArgumentOutOfRangeException("rangeToRead", "The length of rangeToRead exceeds the available size in the given buffer.");
		}
		Atom bytes;
		using (AtomBuilder atomBuilder = new AtomBuilder())
		{
			using CobaltBinaryWriter writer = new CobaltBinaryWriter(atomBuilder);
			zipArchiveFragment.Write(writer);
			bytes = atomBuilder.FinishBuild();
		}
		if (rangeToRead.Min > long.MaxValue)
		{
			throw new ArgumentOutOfRangeException("rangeToRead", "rangeToRead.Min");
		}
		if (rangeToRead.Length > int.MaxValue)
		{
			throw new ArgumentOutOfRangeException("rangeToRead", "rangeToRead.Length");
		}
		return BytesUtils.ReadFromBytes(bytes, rangeToRead, buffer, offset);
	}
}
