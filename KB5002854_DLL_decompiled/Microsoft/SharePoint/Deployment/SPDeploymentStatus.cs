namespace Microsoft.SharePoint.Deployment;

public enum SPDeploymentStatus
{
	Unknown = 0,
	Started = 1,
	InProgress = 2,
	Compressing = 4,
	Uncompressing = 5,
	Completed = 6,
	Canceled = 7,
	FinalFixup = 10
}
