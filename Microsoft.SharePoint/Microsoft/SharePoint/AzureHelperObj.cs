using System;
using System.IO;
using System.Security.Cryptography;

namespace Microsoft.SharePoint
{
	// Token: 0x020012A0 RID: 4768
	internal sealed class AzureHelperObj
	{
		// Token: 0x0600BCE7 RID: 48359 RVA: 0x004C8C48 File Offset: 0x004C6E48
		internal AzureHelperObj(byte[] key, SPMigrationJobEncryptionMethod encryptionMethod)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x0600BCE8 RID: 48360 RVA: 0x004C8C55 File Offset: 0x004C6E55
		internal void DownloadToStream(SPWeb web, string containerSas, string blobName, out Stream stm, out string contentMD5, out long bytesInAzure)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x0600BCE9 RID: 48361 RVA: 0x004C8C5C File Offset: 0x004C6E5C
		internal void DownloadToStream(SPWeb web, string containerSas, string blobName, string manifestMD5, string manifestIV, out Stream stm, out string contentMD5, out long bytesInAzure)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x0600BCEA RID: 48362 RVA: 0x004C8C63 File Offset: 0x004C6E63
		internal static void DecryptStream(Stream sourceStream, byte[] key, byte[] IV, Stream targetStream)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x0600BCEB RID: 48363 RVA: 0x004C8C6A File Offset: 0x004C6E6A
		internal void DownloadToStreamRequireSnapshot(SPWeb web, string container, string file, out Stream stm, out DateTimeOffset? dateTimeOffset, out string contentMD5, out long bytesInAzure)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x0600BCEC RID: 48364 RVA: 0x004C8C71 File Offset: 0x004C6E71
		internal void DownloadToStreamRequireSnapshot(SPWeb web, string container, string file, string manifestMD5, string manifestIV, out Stream stm, out DateTimeOffset? dateTimeOffset, out string contentMD5, out long bytesInAzure)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x0600BCED RID: 48365 RVA: 0x004C8C78 File Offset: 0x004C6E78
		internal void UploadFromStream(string containerSas, Stream sourceStream, string blobName)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x0600BCEE RID: 48366 RVA: 0x004C8C7F File Offset: 0x004C6E7F
		internal static Uri GetAbsMigrationResourceSas(AbsMigrationResourceType resourceType)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x04006F5F RID: 28511
		private const int SAS_EXPIRY_BUFFER_HOURS = 24;

		// Token: 0x04006F60 RID: 28512
		private const string keyname_IV = "IV";

		// Token: 0x020012A1 RID: 4769
		private class CryptoStreamWrapper : CryptoStream
		{
			// Token: 0x0600BCEF RID: 48367 RVA: 0x004C8C86 File Offset: 0x004C6E86
			public CryptoStreamWrapper(Stream str, ICryptoTransform t, CryptoStreamMode mode)
				: base(str, t, mode)
			{
			}

			// Token: 0x0600BCF0 RID: 48368 RVA: 0x004C8C91 File Offset: 0x004C6E91
			protected override void Dispose(bool disposing)
			{
				if (!base.HasFlushedFinalBlock)
				{
					base.FlushFinalBlock();
				}
				base.Dispose(false);
			}
		}

		// Token: 0x020012A2 RID: 4770
		internal static class IngestionTaskWriter
		{
			// Token: 0x0600BCF1 RID: 48369 RVA: 0x004C8CA8 File Offset: 0x004C6EA8
			internal static void LogJobQueuedForIngestion(IngestionTaskKey taskKey, SPSite site, string azureContainerManifestUri, string azureContainerSourceUri)
			{
				throw new InvalidOperationException();
			}

			// Token: 0x0600BCF2 RID: 48370 RVA: 0x004C8CAF File Offset: 0x004C6EAF
			internal static void LogJobStart(IngestionTaskKey taskKey, string siteId, string webId, string dbId)
			{
				throw new InvalidOperationException();
			}

			// Token: 0x0600BCF3 RID: 48371 RVA: 0x004C8CB6 File Offset: 0x004C6EB6
			internal static void LogJobProgress(IngestionTaskKey taskKey, long filesCreated, long bytesProcessed, int objectsProcessed, int objectsTotal, uint totalErrors, uint totalWarnings, string lastObjectId)
			{
				throw new InvalidOperationException();
			}

			// Token: 0x0600BCF4 RID: 48372 RVA: 0x004C8CBD File Offset: 0x004C6EBD
			internal static void LogJobEnd(IngestionTaskKey taskKey, long filesCreated, long bytesProcessed, int objectsProcessed, uint totalErrors, uint totalWarnings, string errorLogFileLocation)
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x020012A3 RID: 4771
		internal class ParallelDownloadSegment
		{
			// Token: 0x04006F61 RID: 28513
			public long StartPosition;

			// Token: 0x04006F62 RID: 28514
			public int BytesToRead;

			// Token: 0x04006F63 RID: 28515
			public Stream SegmentStream;
		}
	}
}
