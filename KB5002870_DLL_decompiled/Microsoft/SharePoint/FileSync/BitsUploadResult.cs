using System;
using Cobalt.PerformanceTracing;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileSync;

internal class BitsUploadResult
{
	internal BitsOperation BitsOperation { get; set; }

	internal bool IsNewFile { get; set; }

	internal Guid BitsSessionId { get; set; }

	internal string BitsSupportedProtocol { get; set; }

	internal string ResourceId { get; set; }

	internal string ETag { get; set; }

	internal long BytesSaved { get; set; }

	internal WriteStatus WriteStatus { get; set; }

	internal SPBITSSession.UploadStatus UploadStatus { get; set; }

	internal PerformanceTrace PerformanceTrace { get; set; }

	public BitsUploadResult()
	{
	}

	public BitsUploadResult(BitsUploadInfo uploadInfo)
	{
		WriteStatus = WriteStatus.Unknown;
		UploadStatus = null;
		if (uploadInfo != null)
		{
			BitsOperation = uploadInfo.BitsOperation;
			BitsSessionId = uploadInfo.BitsSessionId;
			IsNewFile = uploadInfo.IsNewFile;
			BitsSupportedProtocol = uploadInfo.BitsSupportedProtocol;
			ResourceId = uploadInfo.FileId;
			ETag = uploadInfo.FileETag;
		}
	}
}
