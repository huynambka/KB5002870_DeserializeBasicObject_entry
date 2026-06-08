using System;

namespace Microsoft.Office.CompliancePolicy;

internal sealed class DownloadCompleteEventArgs : EventArgs
{
	public long BytesDownloaded { get; private set; }

	public long BytesUploaded { get; private set; }

	public DownloadCompleteEventArgs(long bytesDownloaded)
		: this(bytesDownloaded, 0L)
	{
	}

	public DownloadCompleteEventArgs(long bytesDownloaded, long bytesUploaded)
	{
		BytesDownloaded = bytesDownloaded;
		BytesUploaded = bytesUploaded;
	}
}
