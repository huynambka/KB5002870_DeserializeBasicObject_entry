namespace Microsoft.SharePoint.FileSync;

internal class CobaltInformation
{
	public bool InitialUploadCompleted { get; private set; }

	public bool PartialUploadInProgress { get; private set; }

	public CobaltInformation()
		: this(initialUploadCompleted: false, partialUploadInProgress: false)
	{
	}

	public CobaltInformation(bool initialUploadCompleted, bool partialUploadInProgress)
	{
		InitialUploadCompleted = initialUploadCompleted;
		PartialUploadInProgress = partialUploadInProgress;
	}
}
