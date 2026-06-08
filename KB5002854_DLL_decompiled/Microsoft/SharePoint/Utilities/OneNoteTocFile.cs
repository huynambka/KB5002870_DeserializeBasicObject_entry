using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Runtime.InteropServices;
using Cobalt;
using Cobalt.Base.IO;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities;

internal class OneNoteTocFile
{
	private struct FileChunkReference
	{
		public static FileChunkReference Zero = new FileChunkReference
		{
			Stp = 0u,
			Cb = 0u
		};

		public static FileChunkReference Nil = new FileChunkReference
		{
			Stp = uint.MaxValue,
			Cb = 0u
		};

		public uint Stp { get; set; }

		public uint Cb { get; set; }

		public void Write(BinaryWriter writer)
		{
			writer.Write(Stp);
			writer.Write(Cb);
		}
	}

	private struct FileChunkReference64x32
	{
		public static FileChunkReference64x32 Zero = new FileChunkReference64x32
		{
			Stp = 0uL,
			Cb = 0u
		};

		public static FileChunkReference64x32 Nil = new FileChunkReference64x32
		{
			Stp = ulong.MaxValue,
			Cb = 0u
		};

		public ulong Stp { get; set; }

		public uint Cb { get; set; }

		public void Write(BinaryWriter writer)
		{
			writer.Write(Stp);
			writer.Write(Cb);
		}
	}

	internal class TocHeader
	{
		private static Guid guidFileType = new Guid("43FF2FA1-EFD9-4C76-9EE2-10EA5722765F");

		public Guid guidFile;

		private Guid guidLegacyFileVersion = Guid.Empty;

		private Guid guidFileFormat = new Guid("109ADD3F-911B-49F5-A5D0-1791EDC8AED8");

		private uint ffvLastCodeThatWroteToThisFile = 27u;

		private uint ffvOldestCodeThatHasWrittenToThisFile = 27u;

		private uint ffvNewestCodeThatHasWrittenToThisFile = 27u;

		private uint ffvOldestCodeThatMayReadThisFile = 27u;

		private FileChunkReference fcrLegacyFreeChunkList = FileChunkReference.Zero;

		private FileChunkReference fcrLegacyTransactionLog = FileChunkReference.Nil;

		private uint cTransactionsInLog = 1u;

		private uint cbLegacyExpectedFileLength;

		private ulong rgbPlaceholder;

		private FileChunkReference fcrLegacyFileNodeListRoot = FileChunkReference.Nil;

		private uint cbLegacyFreeSpaceInFreeChunkList;

		private uint fFlags;

		public Guid guidAncestor;

		public uint crcName;

		private FileChunkReference64x32 fcrHashedChunkList = FileChunkReference64x32.Nil;

		private FileChunkReference64x32 fcrTransactionLog = new FileChunkReference64x32
		{
			Stp = 1180uL,
			Cb = 36u
		};

		private FileChunkReference64x32 fcrFileNodeListRoot = new FileChunkReference64x32
		{
			Stp = 1024uL,
			Cb = 96u
		};

		private FileChunkReference64x32 fcrFreeChunkList = FileChunkReference64x32.Nil;

		private ulong cbExpectedFileLength;

		private ulong cbFreeSpaceInFreeChunkList;

		private static Guid guidFileVersion = new Guid("F9996637-F0D5-4f1e-8A6D-6CFAA28EBA2C");

		private ulong nFileVersionGeneration = 1uL;

		private Guid guidDenyReadFileVersion = default(Guid);

		private uint grfDebugLogFlags;

		private FileChunkReference64x32 fcrDebugLog = FileChunkReference64x32.Zero;

		private FileChunkReference64x32 fcrAllocVerificationFreeChunkList = FileChunkReference64x32.Zero;

		private uint bnCreated = 2359296005u;

		private uint bnLastWroteToThisFile = 2359296005u;

		private uint bnOldestWritten = 2359296005u;

		private uint bnNewestWritten = 2359296005u;

		private byte[] rgbReserved = new byte[728];

		public void Write(BinaryWriter writer)
		{
			_ = writer.BaseStream.Position;
			writer.Write(guidFileType.ToByteArray());
			writer.Write(guidFile.ToByteArray());
			writer.Write(guidLegacyFileVersion.ToByteArray());
			writer.Write(guidFileFormat.ToByteArray());
			writer.Write(ffvLastCodeThatWroteToThisFile);
			writer.Write(ffvOldestCodeThatHasWrittenToThisFile);
			writer.Write(ffvNewestCodeThatHasWrittenToThisFile);
			writer.Write(ffvOldestCodeThatMayReadThisFile);
			fcrLegacyFreeChunkList.Write(writer);
			fcrLegacyTransactionLog.Write(writer);
			writer.Write(cTransactionsInLog);
			writer.Write(cbLegacyExpectedFileLength);
			writer.Write(rgbPlaceholder);
			fcrLegacyFileNodeListRoot.Write(writer);
			writer.Write(cbLegacyFreeSpaceInFreeChunkList);
			writer.Write(fFlags);
			writer.Write(guidAncestor.ToByteArray());
			writer.Write(crcName);
			fcrHashedChunkList.Write(writer);
			fcrTransactionLog.Write(writer);
			fcrFileNodeListRoot.Write(writer);
			fcrFreeChunkList.Write(writer);
			writer.Write(cbExpectedFileLength);
			writer.Write(cbFreeSpaceInFreeChunkList);
			writer.Write(guidFileVersion.ToByteArray());
			writer.Write(nFileVersionGeneration);
			writer.Write(guidDenyReadFileVersion.ToByteArray());
			writer.Write(grfDebugLogFlags);
			fcrDebugLog.Write(writer);
			fcrAllocVerificationFreeChunkList.Write(writer);
			writer.Write(bnCreated);
			writer.Write(bnLastWroteToThisFile);
			writer.Write(bnOldestWritten);
			writer.Write(bnNewestWritten);
			writer.Write(rgbReserved);
			_ = writer.BaseStream.Position;
		}
	}

	private class FileNodeListHeader
	{
		public uint FileNodeListId { get; set; }

		public void Write(BinaryWriter writer)
		{
			writer.Write(11841787174971765956uL);
			writer.Write(FileNodeListId);
			writer.Write(0);
		}
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	private struct FileNodeListNextPointer
	{
		public static void Write(BinaryWriter writer)
		{
			FileChunkReference64x32.Nil.Write(writer);
			writer.Write(10070635646201084491uL);
		}
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	private struct TransactionLog
	{
		public const int Size = 36;

		public static void Write(BinaryWriter writer)
		{
			writer.Write(10u);
			writer.Write(2u);
			writer.Write(11u);
			writer.Write(1u);
			writer.Write(1u);
			writer.Write(1443051382u);
			FileChunkReference64x32.Nil.Write(writer);
		}
	}

	private class ObjectSpaceManifestListReferenceFND
	{
		private uint header = 2415955976u;

		public ExtendedGuid ObjectSpaceId { get; set; }

		public void Write(BinaryWriter writer)
		{
			writer.Write(header);
			FileChunkReference64x32 fileChunkReference64x = default(FileChunkReference64x32);
			fileChunkReference64x.Stp = 1120uL;
			fileChunkReference64x.Cb = 60u;
			fileChunkReference64x.Write(writer);
			writer.Write(ObjectSpaceId.ToByteArray());
		}
	}

	private class ObjectSpaceManifestRootFND
	{
		private uint header = 2155896836u;

		public ExtendedGuid ObjectSpaceId { get; set; }

		public void Write(BinaryWriter writer)
		{
			writer.Write(header);
			writer.Write(ObjectSpaceId.ToByteArray());
		}
	}

	private class ObjectSpaceManifestListStartFND
	{
		private uint header = 2155896844u;

		public ExtendedGuid ObjectSpaceId { get; set; }

		public void Write(BinaryWriter writer)
		{
			writer.Write(header);
			writer.Write(ObjectSpaceId.ToByteArray());
		}
	}

	private enum PropertyStorageType
	{
		NoData = 1,
		Bool = 2,
		OneByteOfData = 3,
		TwoBytesOfData = 4,
		FourBytesOfData = 5,
		EightBytesOfData = 6,
		FourBytesOfLengthFollowedByData = 7,
		ObjectID = 8,
		ArrayOfObjectIDs = 9,
		SubspaceID = 10,
		ArrayOfSubspaceIDs = 11,
		ContextID = 12,
		ArrayOfContextIDs = 13,
		ArrayOfPropertyValues = 16,
		PropertySet = 17
	}

	public const uint StubBuildNumber = 2359296005u;

	private const int HeaderSize = 1024;

	private const int RootListSize = 96;

	private const int RootOSMLSize = 60;

	public const int Size = 1216;

	private const uint priFileIdentityGuid = 469769620u;

	private const uint priFileAncestorIdentityGuid = 469769621u;

	private const uint priFileNameCRC = 335551891u;

	private static readonly CellId HeaderCellId = new CellId(SPStaticGuids.HeaderCellIdContext, SPStaticGuids.HeaderCellIdValue);

	private static readonly RootId DefaultRootId = new RootId(SPStaticGuids.DefaultRootIdValue);

	private static readonly ObjectId RootObjectId = new ObjectId(SPStaticGuids.RootObjectIdValue);

	public static Bytes GetStream(CobaltFilePartition cobaltFilePartition)
	{
		Bytes shreddedBytes = cobaltFilePartition.GetStream(CobaltFilePartition.ContentStreamId);
		return new OnDemandBytes(() => GetStreamInternal(cobaltFilePartition.CobaltEndpoint, shreddedBytes), null, null, new CachedLength((ulong)(1216 + shreddedBytes.Length)));
	}

	private static Bytes GetStreamInternal(CobaltEndpoint endpoint, Bytes shreddedBytes)
	{
		ULS.SendTraceTag(17364431u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Generating stub TOC file");
		try
		{
			Stream stream = new MemoryStream(1216);
			BinaryWriter binaryWriter = new BinaryWriter(stream);
			_ = binaryWriter.BaseStream.Position;
			CellId rootCellId = CellId.Nil;
			TocHeader tocHeader = null;
			try
			{
				tocHeader = BuildTocHeader(endpoint, out rootCellId);
			}
			catch (ErrorException ex)
			{
				if (ex.Error.ErrorValue != ErrorValue.OneNoteTocStoreCorrupt)
				{
					throw;
				}
				Log.Write(ComponentId.SharePoint, Log.Level.Error, "Unable to generate TOC header. {0}", ex.Error.Message);
			}
			if (tocHeader != null)
			{
				tocHeader.Write(binaryWriter);
				FileNodeListHeader fileNodeListHeader = new FileNodeListHeader();
				fileNodeListHeader.FileNodeListId = 10u;
				fileNodeListHeader.Write(binaryWriter);
				ObjectSpaceManifestListReferenceFND objectSpaceManifestListReferenceFND = new ObjectSpaceManifestListReferenceFND();
				objectSpaceManifestListReferenceFND.ObjectSpaceId = rootCellId.Value;
				objectSpaceManifestListReferenceFND.Write(binaryWriter);
				ObjectSpaceManifestRootFND objectSpaceManifestRootFND = new ObjectSpaceManifestRootFND();
				objectSpaceManifestRootFND.ObjectSpaceId = rootCellId.Value;
				objectSpaceManifestRootFND.Write(binaryWriter);
				FileNodeListNextPointer.Write(binaryWriter);
				FileNodeListHeader fileNodeListHeader2 = new FileNodeListHeader();
				fileNodeListHeader2.FileNodeListId = 11u;
				fileNodeListHeader2.Write(binaryWriter);
				ObjectSpaceManifestListStartFND objectSpaceManifestListStartFND = new ObjectSpaceManifestListStartFND();
				objectSpaceManifestListStartFND.ObjectSpaceId = rootCellId.Value;
				objectSpaceManifestListStartFND.Write(binaryWriter);
				FileNodeListNextPointer.Write(binaryWriter);
				TransactionLog.Write(binaryWriter);
				_ = binaryWriter.BaseStream.Position;
			}
			shreddedBytes.CopyTo(stream);
			if (stream.Length == shreddedBytes.Length)
			{
				binaryWriter.Seek((int)stream.Length, SeekOrigin.Begin);
				Utils.WriteFill(binaryWriter, 0, 1216uL);
			}
			return new BytesFromStream(stream);
		}
		catch (ErrorException ex2)
		{
			ULS.SendTraceTag(17364435u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.High, "Error generating TOC: " + ex2.Error);
			throw;
		}
	}

	internal static TocHeader BuildTocHeader(CobaltEndpoint endpoint, out CellId rootCellId)
	{
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		Roundtrip roundtrip = endpoint.CreateRoundtrip();
		QueryChangesRequest queryChangesRequest = roundtrip.QueryChanges();
		queryChangesRequest.Input = new QueryChangesRequest.InputType
		{
			ScopeToCellId = HeaderCellId,
			IncludeStorageManifestChanges = true,
			IncludeCellChanges = true
		};
		roundtrip.Execute();
		roundtrip.ThrowIfAnyError();
		DataElementCollection responseDataElementCollection = roundtrip.ResponseDataElementCollection;
		StorageIndex dataElement = responseDataElementCollection.GetDataElement<StorageIndex>(queryChangesRequest.Output.StorageIndexId);
		if (!dataElement.MapKey<StorageManifest>(IndexNodeId.Root, responseDataElementCollection, out var dataElement2))
		{
			throw new ErrorException(new Error(ErrorValue.OneNoteTocStoreCorrupt, "TOC file has no storage manifest"));
		}
		if (!dataElement.MapKey<CellManifest>(new IndexNodeId(HeaderCellId), responseDataElementCollection, out var dataElement3))
		{
			throw new ErrorException(new Error(ErrorValue.OneNoteTocStoreCorrupt, "TOC file has no root cell manifest"));
		}
		if (!dataElement.MapKey<RevisionManifest>(new IndexNodeId(dataElement3.CurrentRevisionId), responseDataElementCollection, out var dataElement4))
		{
			throw new ErrorException(new Error(ErrorValue.OneNoteTocStoreCorrupt, "TOC file root cell has no revision manifest"));
		}
		Enumerator<DataElementId> enumerator = dataElement4.ObjectGroupIds.GetEnumerator();
		try
		{
			if (enumerator.MoveNext())
			{
				DataElementId current = enumerator.Current;
				ObjectGroup dataElement5 = responseDataElementCollection.GetDataElement<ObjectGroup>(current);
				rootCellId = dataElement2.RootCells[RootId.Default];
				return BuildTocHeaderFromObjectGroup(dataElement4, dataElement5);
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
		}
		throw new ErrorException(new Error(ErrorValue.OneNoteTocStoreCorrupt, "TOC file revision has no object groups"));
	}

	private static TocHeader BuildTocHeaderFromObjectGroup(RevisionManifest revisionManifest, ObjectGroup objectGroup)
	{
		foreach (RootAndObjectId rootObjectId in revisionManifest.RootObjectIds)
		{
			_ = rootObjectId;
		}
		ObjectStateInObjectGroup objectState = objectGroup.GetObjectState(new ObjectPartitionId(RootObjectId, PartitionId.Default));
		BinaryReader binaryReader = new BinaryReader(new StreamFromBytes((objectState as ObjectStateInlinedData).Data));
		binaryReader.ReadUInt32();
		Dictionary<uint, object> dictionary = LoadPropertySet(binaryReader);
		if (!dictionary.ContainsKey(469769620u) || !dictionary.ContainsKey(469769621u) || !dictionary.ContainsKey(335551891u))
		{
			throw new ErrorException(new Error(ErrorValue.OneNoteTocStoreCorrupt, "TOC file identity does not contain all required properties"));
		}
		TocHeader tocHeader = new TocHeader();
		tocHeader.guidFile = new Guid(dictionary[469769620u] as byte[]);
		tocHeader.guidAncestor = new Guid(dictionary[469769621u] as byte[]);
		tocHeader.crcName = (uint)dictionary[335551891u];
		return tocHeader;
	}

	private static Dictionary<uint, object> LoadPropertySet(BinaryReader reader)
	{
		Dictionary<uint, object> dictionary = new Dictionary<uint, object>();
		ushort num = reader.ReadUInt16();
		uint[] array = new uint[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = reader.ReadUInt32();
		}
		for (int j = 0; j < num; j++)
		{
			switch ((PropertyStorageType)((array[j] >> 26) & 0x1F))
			{
			case PropertyStorageType.OneByteOfData:
				reader.ReadByte();
				break;
			case PropertyStorageType.TwoBytesOfData:
				reader.ReadUInt16();
				break;
			case PropertyStorageType.FourBytesOfData:
				dictionary[array[j]] = reader.ReadUInt32();
				break;
			case PropertyStorageType.EightBytesOfData:
				reader.ReadUInt64();
				break;
			case PropertyStorageType.FourBytesOfLengthFollowedByData:
			{
				int count = reader.ReadInt32();
				dictionary[array[j]] = reader.ReadBytes(count);
				break;
			}
			case PropertyStorageType.ObjectID:
				reader.ReadUInt32();
				break;
			case PropertyStorageType.ArrayOfObjectIDs:
				reader.ReadUInt32();
				break;
			case PropertyStorageType.SubspaceID:
				reader.ReadUInt32();
				break;
			case PropertyStorageType.ArrayOfSubspaceIDs:
				reader.ReadUInt32();
				break;
			case PropertyStorageType.ContextID:
				reader.ReadUInt32();
				break;
			case PropertyStorageType.ArrayOfContextIDs:
				reader.ReadUInt32();
				break;
			}
		}
		return dictionary;
	}
}
