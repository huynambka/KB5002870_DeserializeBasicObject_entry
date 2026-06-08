namespace Microsoft.SharePoint.WebControls;

internal enum SPVirusReportStatus
{
	Clean,
	DownloadCleaned,
	DownloadInfected,
	UploadCleaned,
	UploadInfected,
	UploadCleanedM,
	UploadInfectedM,
	DownloadDeleted,
	Timeout,
	DownloadBlocked
}
