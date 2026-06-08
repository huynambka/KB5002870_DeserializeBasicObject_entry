namespace Microsoft.SharePoint.Deployment;

internal interface IAppSerializer
{
	void LogAppInstances(DeploymentLogger logger, SPWeb web);
}
