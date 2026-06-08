namespace Microsoft.SharePoint.Administration;

public enum SPSolutionOperationResult
{
	NoOperationPerformed,
	RetractionSucceeded,
	DeploymentSucceeded,
	RetractionWarningsOccurred,
	DeploymentWarningsOccurred,
	DeploymentFailedCabExtraction,
	DeploymentSolutionValidationFailed,
	DeploymentFailedFileCopy,
	DeploymentFailedFeatureInstall,
	RetractionFailedCouldNotRemoveFile,
	RetractionFailedCouldNotRemoveFeature,
	DeploymentFailedCallout
}
