using System;
using System.IO;

namespace Microsoft.SharePoint.FileSync;

internal class BitsUploadInfo
{
	internal BitsOperation BitsOperation { get; set; }

	internal string SyncScope { get; set; }

	internal Guid BitsSessionId { get; set; }

	internal string BitsSupportedProtocol { get; set; }

	internal bool IsNewFile { get; set; }

	internal string ParentFolderId { get; set; }

	internal string FileId { get; set; }

	internal SPResourcePath Filename { get; set; }

	internal string FileETag { get; set; }

	internal long TotalBytes { get; set; }

	internal long StartingByte { get; set; }

	internal long EndingByte { get; set; }

	internal Stream BitsFileStream { get; set; }

	internal SyncRequestContext SyncRequestContext { get; set; }

	internal long? FileSize { get; set; }

	internal bool IsDiffGram { get; set; }

	internal long ContentLength { get; set; }
}
