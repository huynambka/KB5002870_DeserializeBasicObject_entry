namespace Microsoft.SharePoint.Deployment;

internal enum DeploymentLogSeverity
{
	Important = -1,
	FatalError = 0,
	Error = 1,
	Warning = 3,
	Verbose = 7,
	ExtendedVerbose = 9,
	None = 10,
	Progress = 11,
	WorkItem = 15,
	Debug = 20,
	Success = 90
}
