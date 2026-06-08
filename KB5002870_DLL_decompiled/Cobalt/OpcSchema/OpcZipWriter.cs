using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Base.IO;
using Cobalt.Compression;
using Cobalt.Zip;

namespace Cobalt.OpcSchema;

public class OpcZipWriter
{
	private PackageRoot PackageRoot { get; set; }

	public OpcZipWriter(PackageRoot opcPackage)
	{
		PackageRoot = opcPackage;
	}

	public void SetData(Bytes data)
	{
		ZipArchiveFragment zipArchiveFragment = new ZipArchiveFragment();
		zipArchiveFragment.Read(data);
		UpdateGraphFromZipArchive(zipArchiveFragment);
	}

	private void UpdateGraphFromZipArchive(ZipArchiveFragment zipArchive)
	{
		ZipItem zipItem = null;
		PartRootDictionary partRootDictionary = new PartRootDictionary();
		List<ZipItem> list = new List<ZipItem>();
		foreach (ZipItem zipItem2 in zipArchive.ZipItems)
		{
			if (IsPartZipItem(zipItem2))
			{
				PartRoot orCreatePartRootFromZipItem = GetOrCreatePartRootFromZipItem(zipItem2);
				UpdatePartFromZipItem(orCreatePartRootFromZipItem, zipItem2);
				partRootDictionary.Add(orCreatePartRootFromZipItem);
			}
			else if (IsRelationshipsZipItem(zipItem2))
			{
				list.Add(zipItem2);
			}
			else if (IsContentTypesZipItem(zipItem2))
			{
				zipItem = zipItem2;
			}
		}
		if (zipItem == null)
		{
			throw new Exception("This package does not have a Content Types zip item.");
		}
		UpdateContentTypesFromZipItem(partRootDictionary, zipItem);
		UpdateRelationshipsFromZipItems(PackageRoot, partRootDictionary, list);
	}

	private PartRoot GetOrCreatePartRootFromZipItem(ZipItem zipItem)
	{
		PartUri partUri = PartUri.CreateFromZipItemName(zipItem.FileName);
		PartRoot part = PackageRoot.GetPart(partUri);
		if (part != null)
		{
			return part;
		}
		PartRoot partRoot = new PartRoot();
		partRoot.Uri = partUri;
		return partRoot;
	}

	private void UpdateContentTypesFromZipItem(PartRootDictionary partRoots, ZipItem contentTypesZipItem)
	{
		Atom contentTypesZipItem2 = DecompressFileDataIfNeeded(contentTypesZipItem);
		ContentTypesXml.ContentTypesHashTable contentTypesHashTable = new ContentTypesXml.ContentTypesHashTable(contentTypesZipItem2);
		foreach (PartRoot partRoot in partRoots)
		{
			contentTypesHashTable.GetContentType(partRoot.Uri, out var contentType);
			if (contentType == null)
			{
				throw new Exception($"The part '{partRoot}' has no content type.");
			}
			if (partRoot.ContentType != contentType)
			{
				partRoot.ContentType = contentType;
			}
		}
	}

	private static void UpdateRelationshipsFromZipItems(PackageRoot packageRoot, PartRootDictionary parts, IEnumerable<ZipItem> relZipItems)
	{
		foreach (ZipItem relZipItem in relZipItems)
		{
			PartUri partUri = PartUri.CreateFromZipItemName(relZipItem.FileName);
			RelationshipSource relSource;
			if (partUri == RelationshipsXml.PackageRootRelationshipsPartUri)
			{
				relSource = packageRoot;
			}
			else
			{
				PartUri sourcePartUri = RelationshipsXml.GetSourcePartUri(partUri);
				if (!parts.TryGetPartRoot(sourcePartUri, out var partRoot))
				{
					throw new Exception($"Cannot find the source part for Relationships part '{partUri}'.");
				}
				relSource = partRoot;
			}
			Atom relXml = DecompressFileDataIfNeeded(relZipItem);
			RelationshipsXml.UpdateRelationshipsFromXml(relSource, relXml, parts);
		}
	}

	private static bool IsPartZipItem(ZipItem zipItem)
	{
		if (zipItem.IsFolderItem || zipItem.IsVolumeLabel)
		{
			return false;
		}
		if (!IsRelationshipsZipItem(zipItem))
		{
			return !IsContentTypesZipItem(zipItem);
		}
		return false;
	}

	private static bool IsRelationshipsZipItem(ZipItem zipItem)
	{
		List<string> list = zipItem.FileName.Split('/').ToList();
		checked
		{
			int num = list.Count - 1;
			if (!list[num].EndsWith(".rels"))
			{
				return false;
			}
			if (list[num - 1] != "_rels")
			{
				return false;
			}
			return true;
		}
	}

	private static bool IsContentTypesZipItem(ZipItem zipItem)
	{
		string text = ContentTypesXml.ContentTypesPartUri.MakeZipItemName();
		return zipItem.FileName == text;
	}

	private static void UpdatePartFromZipItem(PartRoot partRoot, ZipItem zipItem)
	{
		if (partRoot.Crc != zipItem.Crc32 || partRoot.UncompressedDataSize != zipItem.UncompressedSize)
		{
			CompressionOption currentCompression = MapToOpcCompressionOption(zipItem.CompressionMethod, zipItem.DeflateCompressionOption);
			partRoot.SetCompressedData(zipItem.FileData, currentCompression, zipItem.UncompressedSize, zipItem.Crc32);
		}
	}

	private static CompressionOption MapToOpcCompressionOption(ZipCompressionMethod compressionMethod, ZipDeflateCompressionOption zipCompressionOption)
	{
		return compressionMethod switch
		{
			ZipCompressionMethod.None => CompressionOption.NotCompressed, 
			ZipCompressionMethod.Deflate => zipCompressionOption switch
			{
				ZipDeflateCompressionOption.Normal => CompressionOption.Normal, 
				ZipDeflateCompressionOption.Maximum => CompressionOption.Maximum, 
				ZipDeflateCompressionOption.Fast => CompressionOption.Fast, 
				ZipDeflateCompressionOption.SuperFast => CompressionOption.SuperFast, 
				_ => throw new ArgumentOutOfRangeException("zipCompressionOption"), 
			}, 
			_ => throw new NotSupportedException("Compression methods other than Deflate are not supported by OPC."), 
		};
	}

	private static Atom DecompressFileDataIfNeeded(ZipItem zipItem)
	{
		return zipItem.CompressionMethod switch
		{
			ZipCompressionMethod.Deflate => DeflateCompression.Decompress(zipItem.FileData), 
			ZipCompressionMethod.None => zipItem.FileData, 
			_ => throw new NotSupportedException("Unsupported compression method detected. OPC Packages only support Deflate compression."), 
		};
	}
}
