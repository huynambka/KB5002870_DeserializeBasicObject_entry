namespace Microsoft.SharePoint.Utilities;

internal class SPDocumentLibraryRestoreJobStatus
{
	public double Percentage { get; private set; }

	public SPDocumentLibraryRestoreWorkItemState Status { get; private set; }

	public SPDocumentLibraryRestoreJobStatus(double currentPercentage, SPDocumentLibraryRestoreWorkItemState currentStatus)
	{
		Percentage = currentPercentage;
		Status = currentStatus;
	}
}
