namespace Microsoft.Office.Project.Server.Administration;

internal interface IAdminPostConfigSetup
{
	void PostProvisioningSetup(ProjectInstance projectInstance);
}
