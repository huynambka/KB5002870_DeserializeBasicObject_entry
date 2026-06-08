namespace Microsoft.Office.RecordsManagement.PolicyFeatures.ApplicationPages;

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
