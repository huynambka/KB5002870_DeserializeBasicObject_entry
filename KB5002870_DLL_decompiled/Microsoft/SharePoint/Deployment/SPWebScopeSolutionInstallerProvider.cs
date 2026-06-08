namespace Microsoft.SharePoint.Deployment;

internal sealed class SPWebScopeSolutionInstallerProvider
{
	public static ISPWebScopeSolutionInstaller GetInstaller(SPWeb web)
	{
		return new SPWebScopeSolutionInstaller(web);
	}
}
