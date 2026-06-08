namespace Microsoft.SharePoint.Administration;

public interface IServiceStaticDeployment : IServiceAdministration
{
	SPServiceApplication CreateStaticApplication();
}
