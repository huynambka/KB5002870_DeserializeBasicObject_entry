using System;
using System.IO;
using System.Security.Cryptography;

namespace Microsoft.SharePoint;

internal sealed class AzureHelperObj
{
	private class CryptoStreamWrapper : CryptoStream
	{
		public CryptoStreamWrapper(Stream str, ICryptoTransform t, CryptoStreamMode mode)
			: base(str, t, mode)
		{
		}

		protected override void Dispose(bool disposing)
		{
			if (!base.HasFlushedFinalBlock)
			{
				FlushFinalBlock();
			}
			base.Dispose(disposing: false);
		}
	}

	internal static class IngestionTaskWriter
	{
		internal static void LogJobQueuedForIngestion(IngestionTaskKey taskKey, SPSite site, string azureContainerManifestUri, string azureContainerSourceUri)
		{
			throw new InvalidOperationException();
		}

		internal static void LogJobStart(IngestionTaskKey taskKey, string siteId, string webId, string dbId)
		{
			throw new InvalidOperationException();
		}

		internal static void LogJobProgress(IngestionTaskKey taskKey, long filesCreated, long bytesProcessed, int objectsProcessed, int objectsTotal, uint totalErrors, uint totalWarnings, string lastObjectId)
		{
			throw new InvalidOperationException();
		}

		internal static void LogJobEnd(IngestionTaskKey taskKey, long filesCreated, long bytesProcessed, int objectsProcessed, uint totalErrors, uint totalWarnings, string errorLogFileLocation)
		{
			throw new InvalidOperationException();
		}
	}

	internal class ParallelDownloadSegment
	{
		public long StartPosition;

		public int BytesToRead;

		public Stream SegmentStream;
	}

	private const int SAS_EXPIRY_BUFFER_HOURS = 24;

	private const string keyname_IV = "IV";

	internal AzureHelperObj(byte[] key, SPMigrationJobEncryptionMethod encryptionMethod)
	{
		throw new InvalidOperationException();
	}

	internal void DownloadToStream(SPWeb web, string containerSas, string blobName, out Stream stm, out string contentMD5, out long bytesInAzure)
	{
		throw new InvalidOperationException();
	}

	internal void DownloadToStream(SPWeb web, string containerSas, string blobName, string manifestMD5, string manifestIV, out Stream stm, out string contentMD5, out long bytesInAzure)
	{
		throw new InvalidOperationException();
	}

	internal static void DecryptStream(Stream sourceStream, byte[] key, byte[] IV, Stream targetStream)
	{
		throw new InvalidOperationException();
	}

	internal void DownloadToStreamRequireSnapshot(SPWeb web, string container, string file, out Stream stm, out DateTimeOffset? dateTimeOffset, out string contentMD5, out long bytesInAzure)
	{
		throw new InvalidOperationException();
	}

	internal void DownloadToStreamRequireSnapshot(SPWeb web, string container, string file, string manifestMD5, string manifestIV, out Stream stm, out DateTimeOffset? dateTimeOffset, out string contentMD5, out long bytesInAzure)
	{
		throw new InvalidOperationException();
	}

	internal void UploadFromStream(string containerSas, Stream sourceStream, string blobName)
	{
		throw new InvalidOperationException();
	}

	internal static Uri GetAbsMigrationResourceSas(AbsMigrationResourceType resourceType)
	{
		throw new InvalidOperationException();
	}
}
