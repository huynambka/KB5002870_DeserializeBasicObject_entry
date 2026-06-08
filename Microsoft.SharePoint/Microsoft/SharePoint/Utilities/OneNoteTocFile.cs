using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using Cobalt;
using Cobalt.Base.IO;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001113 RID: 4371
	internal class OneNoteTocFile
	{
		// Token: 0x0600AFE0 RID: 45024 RVA: 0x0046C928 File Offset: 0x0046AB28
		public static Bytes GetStream(CobaltFilePartition cobaltFilePartition)
		{
			Bytes shreddedBytes = cobaltFilePartition.GetStream(CobaltFilePartition.ContentStreamId);
			return new OnDemandBytes(() => OneNoteTocFile.GetStreamInternal(cobaltFilePartition.CobaltEndpoint, shreddedBytes), null, null, new CachedLength((ulong)(1216L + shreddedBytes.Length)), null);
		}

		// Token: 0x0600AFE1 RID: 45025 RVA: 0x0046C984 File Offset: 0x0046AB84
		private static Bytes GetStreamInternal(CobaltEndpoint endpoint, Bytes shreddedBytes)
		{
			ULS.SendTraceTag(17364431U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Generating stub TOC file");
			Bytes bytes2;
			try
			{
				Stream stream = new MemoryStream(1216);
				BinaryWriter binaryWriter = new BinaryWriter(stream);
				long position = binaryWriter.BaseStream.Position;
				CellId nil = CellId.Nil;
				OneNoteTocFile.TocHeader tocHeader = null;
				try
				{
					tocHeader = OneNoteTocFile.BuildTocHeader(endpoint, out nil);
				}
				catch (ErrorException ex)
				{
					if (ex.Error.ErrorValue != ErrorValue.OneNoteTocStoreCorrupt)
					{
						throw;
					}
					Log.Write(ComponentId.SharePoint, Log.Level.Error, "Unable to generate TOC header. {0}", new object[] { ex.Error.Message });
				}
				if (tocHeader != null)
				{
					tocHeader.Write(binaryWriter);
					new OneNoteTocFile.FileNodeListHeader
					{
						FileNodeListId = 10U
					}.Write(binaryWriter);
					new OneNoteTocFile.ObjectSpaceManifestListReferenceFND
					{
						ObjectSpaceId = nil.Value
					}.Write(binaryWriter);
					new OneNoteTocFile.ObjectSpaceManifestRootFND
					{
						ObjectSpaceId = nil.Value
					}.Write(binaryWriter);
					OneNoteTocFile.FileNodeListNextPointer.Write(binaryWriter);
					new OneNoteTocFile.FileNodeListHeader
					{
						FileNodeListId = 11U
					}.Write(binaryWriter);
					new OneNoteTocFile.ObjectSpaceManifestListStartFND
					{
						ObjectSpaceId = nil.Value
					}.Write(binaryWriter);
					OneNoteTocFile.FileNodeListNextPointer.Write(binaryWriter);
					OneNoteTocFile.TransactionLog.Write(binaryWriter);
					long position2 = binaryWriter.BaseStream.Position;
				}
				shreddedBytes.CopyTo(stream);
				if (stream.Length == shreddedBytes.Length)
				{
					binaryWriter.Seek((int)stream.Length, SeekOrigin.Begin);
					Utils.WriteFill(binaryWriter, 0, 1216UL);
				}
				Bytes bytes = new BytesFromStream(stream);
				bytes2 = bytes;
			}
			catch (ErrorException ex2)
			{
				ULS.SendTraceTag(17364435U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.High, "Error generating TOC: " + ex2.Error);
				throw;
			}
			return bytes2;
		}

		// Token: 0x0600AFE2 RID: 45026 RVA: 0x0046CB68 File Offset: 0x0046AD68
		internal static OneNoteTocFile.TocHeader BuildTocHeader(CobaltEndpoint endpoint, out CellId rootCellId)
		{
			Roundtrip roundtrip = endpoint.CreateRoundtrip();
			QueryChangesRequest queryChangesRequest = roundtrip.QueryChanges();
			queryChangesRequest.Input = new QueryChangesRequest.InputType
			{
				ScopeToCellId = OneNoteTocFile.HeaderCellId,
				IncludeStorageManifestChanges = true,
				IncludeCellChanges = true
			};
			roundtrip.Execute();
			roundtrip.ThrowIfAnyError();
			DataElementCollection responseDataElementCollection = roundtrip.ResponseDataElementCollection;
			StorageIndex dataElement = responseDataElementCollection.GetDataElement<StorageIndex>(queryChangesRequest.Output.StorageIndexId, false, false);
			StorageManifest storageManifest;
			if (!dataElement.MapKey<StorageManifest>(IndexNodeId.Root, responseDataElementCollection, out storageManifest))
			{
				throw new ErrorException(new Error(ErrorValue.OneNoteTocStoreCorrupt, "TOC file has no storage manifest", 0U), 0U);
			}
			CellManifest cellManifest;
			if (!dataElement.MapKey<CellManifest>(new IndexNodeId(OneNoteTocFile.HeaderCellId), responseDataElementCollection, out cellManifest))
			{
				throw new ErrorException(new Error(ErrorValue.OneNoteTocStoreCorrupt, "TOC file has no root cell manifest", 0U), 0U);
			}
			RevisionManifest revisionManifest;
			if (!dataElement.MapKey<RevisionManifest>(new IndexNodeId(cellManifest.CurrentRevisionId), responseDataElementCollection, out revisionManifest))
			{
				throw new ErrorException(new Error(ErrorValue.OneNoteTocStoreCorrupt, "TOC file root cell has no revision manifest", 0U), 0U);
			}
			using (ImmutableList<DataElementId>.Enumerator enumerator = revisionManifest.ObjectGroupIds.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					DataElementId dataElementId = enumerator.Current;
					ObjectGroup dataElement2 = responseDataElementCollection.GetDataElement<ObjectGroup>(dataElementId, false, false);
					rootCellId = storageManifest.RootCells[RootId.Default];
					return OneNoteTocFile.BuildTocHeaderFromObjectGroup(revisionManifest, dataElement2);
				}
			}
			throw new ErrorException(new Error(ErrorValue.OneNoteTocStoreCorrupt, "TOC file revision has no object groups", 0U), 0U);
		}

		// Token: 0x0600AFE3 RID: 45027 RVA: 0x0046CCD8 File Offset: 0x0046AED8
		private static OneNoteTocFile.TocHeader BuildTocHeaderFromObjectGroup(RevisionManifest revisionManifest, ObjectGroup objectGroup)
		{
			foreach (RootAndObjectId rootAndObjectId in revisionManifest.RootObjectIds)
			{
			}
			ObjectStateInObjectGroup objectState = objectGroup.GetObjectState(new ObjectPartitionId(OneNoteTocFile.RootObjectId, PartitionId.Default));
			BinaryReader binaryReader = new BinaryReader(new StreamFromBytes((objectState as ObjectStateInlinedData).Data, default(PositiveInt), false));
			binaryReader.ReadUInt32();
			Dictionary<uint, object> dictionary = OneNoteTocFile.LoadPropertySet(binaryReader);
			if (!dictionary.ContainsKey(469769620U) || !dictionary.ContainsKey(469769621U) || !dictionary.ContainsKey(335551891U))
			{
				throw new ErrorException(new Error(ErrorValue.OneNoteTocStoreCorrupt, "TOC file identity does not contain all required properties", 0U), 0U);
			}
			return new OneNoteTocFile.TocHeader
			{
				guidFile = new Guid(dictionary[469769620U] as byte[]),
				guidAncestor = new Guid(dictionary[469769621U] as byte[]),
				crcName = (uint)dictionary[335551891U]
			};
		}

		// Token: 0x0600AFE4 RID: 45028 RVA: 0x0046CDF4 File Offset: 0x0046AFF4
		private static Dictionary<uint, object> LoadPropertySet(BinaryReader reader)
		{
			Dictionary<uint, object> dictionary = new Dictionary<uint, object>();
			ushort num = reader.ReadUInt16();
			uint[] array = new uint[(int)num];
			for (int i = 0; i < (int)num; i++)
			{
				array[i] = reader.ReadUInt32();
			}
			for (int j = 0; j < (int)num; j++)
			{
				switch ((array[j] >> 26) & 31U)
				{
				case 3U:
					reader.ReadByte();
					break;
				case 4U:
					reader.ReadUInt16();
					break;
				case 5U:
					dictionary[array[j]] = reader.ReadUInt32();
					break;
				case 6U:
					reader.ReadUInt64();
					break;
				case 7U:
				{
					int num2 = reader.ReadInt32();
					dictionary[array[j]] = reader.ReadBytes(num2);
					break;
				}
				case 8U:
					reader.ReadUInt32();
					break;
				case 9U:
					reader.ReadUInt32();
					break;
				case 10U:
					reader.ReadUInt32();
					break;
				case 11U:
					reader.ReadUInt32();
					break;
				case 12U:
					reader.ReadUInt32();
					break;
				case 13U:
					reader.ReadUInt32();
					break;
				}
			}
			return dictionary;
		}

		// Token: 0x040064B6 RID: 25782
		public const uint StubBuildNumber = 2359296005U;

		// Token: 0x040064B7 RID: 25783
		private const int HeaderSize = 1024;

		// Token: 0x040064B8 RID: 25784
		private const int RootListSize = 96;

		// Token: 0x040064B9 RID: 25785
		private const int RootOSMLSize = 60;

		// Token: 0x040064BA RID: 25786
		public const int Size = 1216;

		// Token: 0x040064BB RID: 25787
		private const uint priFileIdentityGuid = 469769620U;

		// Token: 0x040064BC RID: 25788
		private const uint priFileAncestorIdentityGuid = 469769621U;

		// Token: 0x040064BD RID: 25789
		private const uint priFileNameCRC = 335551891U;

		// Token: 0x040064BE RID: 25790
		private static readonly CellId HeaderCellId = new CellId(SPStaticGuids.HeaderCellIdContext, SPStaticGuids.HeaderCellIdValue);

		// Token: 0x040064BF RID: 25791
		private static readonly RootId DefaultRootId = new RootId(SPStaticGuids.DefaultRootIdValue);

		// Token: 0x040064C0 RID: 25792
		private static readonly ObjectId RootObjectId = new ObjectId(SPStaticGuids.RootObjectIdValue);

		// Token: 0x02001114 RID: 4372
		private struct FileChunkReference
		{
			// Token: 0x1700350B RID: 13579
			// (get) Token: 0x0600AFE7 RID: 45031 RVA: 0x0046CF61 File Offset: 0x0046B161
			// (set) Token: 0x0600AFE8 RID: 45032 RVA: 0x0046CF69 File Offset: 0x0046B169
			public uint Stp { get; set; }

			// Token: 0x1700350C RID: 13580
			// (get) Token: 0x0600AFE9 RID: 45033 RVA: 0x0046CF72 File Offset: 0x0046B172
			// (set) Token: 0x0600AFEA RID: 45034 RVA: 0x0046CF7A File Offset: 0x0046B17A
			public uint Cb { get; set; }

			// Token: 0x0600AFEB RID: 45035 RVA: 0x0046CF83 File Offset: 0x0046B183
			public void Write(BinaryWriter writer)
			{
				writer.Write(this.Stp);
				writer.Write(this.Cb);
			}

			// Token: 0x040064C1 RID: 25793
			public static OneNoteTocFile.FileChunkReference Zero = new OneNoteTocFile.FileChunkReference
			{
				Stp = 0U,
				Cb = 0U
			};

			// Token: 0x040064C2 RID: 25794
			public static OneNoteTocFile.FileChunkReference Nil = new OneNoteTocFile.FileChunkReference
			{
				Stp = uint.MaxValue,
				Cb = 0U
			};
		}

		// Token: 0x02001115 RID: 4373
		private struct FileChunkReference64x32
		{
			// Token: 0x1700350D RID: 13581
			// (get) Token: 0x0600AFED RID: 45037 RVA: 0x0046CFE9 File Offset: 0x0046B1E9
			// (set) Token: 0x0600AFEE RID: 45038 RVA: 0x0046CFF1 File Offset: 0x0046B1F1
			public ulong Stp { get; set; }

			// Token: 0x1700350E RID: 13582
			// (get) Token: 0x0600AFEF RID: 45039 RVA: 0x0046CFFA File Offset: 0x0046B1FA
			// (set) Token: 0x0600AFF0 RID: 45040 RVA: 0x0046D002 File Offset: 0x0046B202
			public uint Cb { get; set; }

			// Token: 0x0600AFF1 RID: 45041 RVA: 0x0046D00B File Offset: 0x0046B20B
			public void Write(BinaryWriter writer)
			{
				writer.Write(this.Stp);
				writer.Write(this.Cb);
			}

			// Token: 0x040064C5 RID: 25797
			public static OneNoteTocFile.FileChunkReference64x32 Zero = new OneNoteTocFile.FileChunkReference64x32
			{
				Stp = 0UL,
				Cb = 0U
			};

			// Token: 0x040064C6 RID: 25798
			public static OneNoteTocFile.FileChunkReference64x32 Nil = new OneNoteTocFile.FileChunkReference64x32
			{
				Stp = ulong.MaxValue,
				Cb = 0U
			};
		}

		// Token: 0x02001116 RID: 4374
		internal class TocHeader
		{
			// Token: 0x0600AFF3 RID: 45043 RVA: 0x0046D074 File Offset: 0x0046B274
			public void Write(BinaryWriter writer)
			{
				long position = writer.BaseStream.Position;
				writer.Write(OneNoteTocFile.TocHeader.guidFileType.ToByteArray());
				writer.Write(this.guidFile.ToByteArray());
				writer.Write(this.guidLegacyFileVersion.ToByteArray());
				writer.Write(this.guidFileFormat.ToByteArray());
				writer.Write(this.ffvLastCodeThatWroteToThisFile);
				writer.Write(this.ffvOldestCodeThatHasWrittenToThisFile);
				writer.Write(this.ffvNewestCodeThatHasWrittenToThisFile);
				writer.Write(this.ffvOldestCodeThatMayReadThisFile);
				this.fcrLegacyFreeChunkList.Write(writer);
				this.fcrLegacyTransactionLog.Write(writer);
				writer.Write(this.cTransactionsInLog);
				writer.Write(this.cbLegacyExpectedFileLength);
				writer.Write(this.rgbPlaceholder);
				this.fcrLegacyFileNodeListRoot.Write(writer);
				writer.Write(this.cbLegacyFreeSpaceInFreeChunkList);
				writer.Write(this.fFlags);
				writer.Write(this.guidAncestor.ToByteArray());
				writer.Write(this.crcName);
				this.fcrHashedChunkList.Write(writer);
				this.fcrTransactionLog.Write(writer);
				this.fcrFileNodeListRoot.Write(writer);
				this.fcrFreeChunkList.Write(writer);
				writer.Write(this.cbExpectedFileLength);
				writer.Write(this.cbFreeSpaceInFreeChunkList);
				writer.Write(OneNoteTocFile.TocHeader.guidFileVersion.ToByteArray());
				writer.Write(this.nFileVersionGeneration);
				writer.Write(this.guidDenyReadFileVersion.ToByteArray());
				writer.Write(this.grfDebugLogFlags);
				this.fcrDebugLog.Write(writer);
				this.fcrAllocVerificationFreeChunkList.Write(writer);
				writer.Write(this.bnCreated);
				writer.Write(this.bnLastWroteToThisFile);
				writer.Write(this.bnOldestWritten);
				writer.Write(this.bnNewestWritten);
				writer.Write(this.rgbReserved);
				long position2 = writer.BaseStream.Position;
			}

			// Token: 0x040064C9 RID: 25801
			private static Guid guidFileType = new Guid("43FF2FA1-EFD9-4C76-9EE2-10EA5722765F");

			// Token: 0x040064CA RID: 25802
			public Guid guidFile;

			// Token: 0x040064CB RID: 25803
			private Guid guidLegacyFileVersion = Guid.Empty;

			// Token: 0x040064CC RID: 25804
			private Guid guidFileFormat = new Guid("109ADD3F-911B-49F5-A5D0-1791EDC8AED8");

			// Token: 0x040064CD RID: 25805
			private uint ffvLastCodeThatWroteToThisFile = 27U;

			// Token: 0x040064CE RID: 25806
			private uint ffvOldestCodeThatHasWrittenToThisFile = 27U;

			// Token: 0x040064CF RID: 25807
			private uint ffvNewestCodeThatHasWrittenToThisFile = 27U;

			// Token: 0x040064D0 RID: 25808
			private uint ffvOldestCodeThatMayReadThisFile = 27U;

			// Token: 0x040064D1 RID: 25809
			private OneNoteTocFile.FileChunkReference fcrLegacyFreeChunkList = OneNoteTocFile.FileChunkReference.Zero;

			// Token: 0x040064D2 RID: 25810
			private OneNoteTocFile.FileChunkReference fcrLegacyTransactionLog = OneNoteTocFile.FileChunkReference.Nil;

			// Token: 0x040064D3 RID: 25811
			private uint cTransactionsInLog = 1U;

			// Token: 0x040064D4 RID: 25812
			private uint cbLegacyExpectedFileLength;

			// Token: 0x040064D5 RID: 25813
			private ulong rgbPlaceholder;

			// Token: 0x040064D6 RID: 25814
			private OneNoteTocFile.FileChunkReference fcrLegacyFileNodeListRoot = OneNoteTocFile.FileChunkReference.Nil;

			// Token: 0x040064D7 RID: 25815
			private uint cbLegacyFreeSpaceInFreeChunkList;

			// Token: 0x040064D8 RID: 25816
			private uint fFlags;

			// Token: 0x040064D9 RID: 25817
			public Guid guidAncestor;

			// Token: 0x040064DA RID: 25818
			public uint crcName;

			// Token: 0x040064DB RID: 25819
			private OneNoteTocFile.FileChunkReference64x32 fcrHashedChunkList = OneNoteTocFile.FileChunkReference64x32.Nil;

			// Token: 0x040064DC RID: 25820
			private OneNoteTocFile.FileChunkReference64x32 fcrTransactionLog = new OneNoteTocFile.FileChunkReference64x32
			{
				Stp = 1180UL,
				Cb = 36U
			};

			// Token: 0x040064DD RID: 25821
			private OneNoteTocFile.FileChunkReference64x32 fcrFileNodeListRoot = new OneNoteTocFile.FileChunkReference64x32
			{
				Stp = 1024UL,
				Cb = 96U
			};

			// Token: 0x040064DE RID: 25822
			private OneNoteTocFile.FileChunkReference64x32 fcrFreeChunkList = OneNoteTocFile.FileChunkReference64x32.Nil;

			// Token: 0x040064DF RID: 25823
			private ulong cbExpectedFileLength;

			// Token: 0x040064E0 RID: 25824
			private ulong cbFreeSpaceInFreeChunkList;

			// Token: 0x040064E1 RID: 25825
			private static Guid guidFileVersion = new Guid("F9996637-F0D5-4f1e-8A6D-6CFAA28EBA2C");

			// Token: 0x040064E2 RID: 25826
			private ulong nFileVersionGeneration = 1UL;

			// Token: 0x040064E3 RID: 25827
			private Guid guidDenyReadFileVersion = default(Guid);

			// Token: 0x040064E4 RID: 25828
			private uint grfDebugLogFlags;

			// Token: 0x040064E5 RID: 25829
			private OneNoteTocFile.FileChunkReference64x32 fcrDebugLog = OneNoteTocFile.FileChunkReference64x32.Zero;

			// Token: 0x040064E6 RID: 25830
			private OneNoteTocFile.FileChunkReference64x32 fcrAllocVerificationFreeChunkList = OneNoteTocFile.FileChunkReference64x32.Zero;

			// Token: 0x040064E7 RID: 25831
			private uint bnCreated = 2359296005U;

			// Token: 0x040064E8 RID: 25832
			private uint bnLastWroteToThisFile = 2359296005U;

			// Token: 0x040064E9 RID: 25833
			private uint bnOldestWritten = 2359296005U;

			// Token: 0x040064EA RID: 25834
			private uint bnNewestWritten = 2359296005U;

			// Token: 0x040064EB RID: 25835
			private byte[] rgbReserved = new byte[728];
		}

		// Token: 0x02001117 RID: 4375
		private class FileNodeListHeader
		{
			// Token: 0x1700350F RID: 13583
			// (get) Token: 0x0600AFF6 RID: 45046 RVA: 0x0046D3BC File Offset: 0x0046B5BC
			// (set) Token: 0x0600AFF7 RID: 45047 RVA: 0x0046D3C4 File Offset: 0x0046B5C4
			public uint FileNodeListId { get; set; }

			// Token: 0x0600AFF8 RID: 45048 RVA: 0x0046D3CD File Offset: 0x0046B5CD
			public void Write(BinaryWriter writer)
			{
				writer.Write(11841787174971765956UL);
				writer.Write(this.FileNodeListId);
				writer.Write(0);
			}
		}

		// Token: 0x02001118 RID: 4376
		private struct FileNodeListNextPointer
		{
			// Token: 0x0600AFFA RID: 45050 RVA: 0x0046D3F9 File Offset: 0x0046B5F9
			public static void Write(BinaryWriter writer)
			{
				OneNoteTocFile.FileChunkReference64x32.Nil.Write(writer);
				writer.Write(10070635646201084491UL);
			}
		}

		// Token: 0x02001119 RID: 4377
		private struct TransactionLog
		{
			// Token: 0x0600AFFB RID: 45051 RVA: 0x0046D415 File Offset: 0x0046B615
			public static void Write(BinaryWriter writer)
			{
				writer.Write(10U);
				writer.Write(2U);
				writer.Write(11U);
				writer.Write(1U);
				writer.Write(1U);
				writer.Write(1443051382U);
				OneNoteTocFile.FileChunkReference64x32.Nil.Write(writer);
			}

			// Token: 0x040064ED RID: 25837
			public const int Size = 36;
		}

		// Token: 0x0200111A RID: 4378
		private class ObjectSpaceManifestListReferenceFND
		{
			// Token: 0x17003510 RID: 13584
			// (get) Token: 0x0600AFFC RID: 45052 RVA: 0x0046D452 File Offset: 0x0046B652
			// (set) Token: 0x0600AFFD RID: 45053 RVA: 0x0046D45A File Offset: 0x0046B65A
			public ExtendedGuid ObjectSpaceId { get; set; }

			// Token: 0x0600AFFE RID: 45054 RVA: 0x0046D464 File Offset: 0x0046B664
			public void Write(BinaryWriter writer)
			{
				writer.Write(this.header);
				OneNoteTocFile.FileChunkReference64x32 fileChunkReference64x = default(OneNoteTocFile.FileChunkReference64x32);
				fileChunkReference64x.Stp = 1120UL;
				fileChunkReference64x.Cb = 60U;
				fileChunkReference64x.Write(writer);
				writer.Write(this.ObjectSpaceId.ToByteArray());
			}

			// Token: 0x040064EE RID: 25838
			private uint header = 2415955976U;
		}

		// Token: 0x0200111B RID: 4379
		private class ObjectSpaceManifestRootFND
		{
			// Token: 0x17003511 RID: 13585
			// (get) Token: 0x0600B000 RID: 45056 RVA: 0x0046D4CA File Offset: 0x0046B6CA
			// (set) Token: 0x0600B001 RID: 45057 RVA: 0x0046D4D2 File Offset: 0x0046B6D2
			public ExtendedGuid ObjectSpaceId { get; set; }

			// Token: 0x0600B002 RID: 45058 RVA: 0x0046D4DC File Offset: 0x0046B6DC
			public void Write(BinaryWriter writer)
			{
				writer.Write(this.header);
				writer.Write(this.ObjectSpaceId.ToByteArray());
			}

			// Token: 0x040064F0 RID: 25840
			private uint header = 2155896836U;
		}

		// Token: 0x0200111C RID: 4380
		private class ObjectSpaceManifestListStartFND
		{
			// Token: 0x17003512 RID: 13586
			// (get) Token: 0x0600B004 RID: 45060 RVA: 0x0046D51C File Offset: 0x0046B71C
			// (set) Token: 0x0600B005 RID: 45061 RVA: 0x0046D524 File Offset: 0x0046B724
			public ExtendedGuid ObjectSpaceId { get; set; }

			// Token: 0x0600B006 RID: 45062 RVA: 0x0046D530 File Offset: 0x0046B730
			public void Write(BinaryWriter writer)
			{
				writer.Write(this.header);
				writer.Write(this.ObjectSpaceId.ToByteArray());
			}

			// Token: 0x040064F2 RID: 25842
			private uint header = 2155896844U;
		}

		// Token: 0x0200111D RID: 4381
		private enum PropertyStorageType
		{
			// Token: 0x040064F5 RID: 25845
			NoData = 1,
			// Token: 0x040064F6 RID: 25846
			Bool,
			// Token: 0x040064F7 RID: 25847
			OneByteOfData,
			// Token: 0x040064F8 RID: 25848
			TwoBytesOfData,
			// Token: 0x040064F9 RID: 25849
			FourBytesOfData,
			// Token: 0x040064FA RID: 25850
			EightBytesOfData,
			// Token: 0x040064FB RID: 25851
			FourBytesOfLengthFollowedByData,
			// Token: 0x040064FC RID: 25852
			ObjectID,
			// Token: 0x040064FD RID: 25853
			ArrayOfObjectIDs,
			// Token: 0x040064FE RID: 25854
			SubspaceID,
			// Token: 0x040064FF RID: 25855
			ArrayOfSubspaceIDs,
			// Token: 0x04006500 RID: 25856
			ContextID,
			// Token: 0x04006501 RID: 25857
			ArrayOfContextIDs,
			// Token: 0x04006502 RID: 25858
			ArrayOfPropertyValues = 16,
			// Token: 0x04006503 RID: 25859
			PropertySet
		}
	}
}
