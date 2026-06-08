using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.AdministrationOperation;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("E704C31C-C25D-49D1-8F31-20C12E06C688")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPRequestManagementServiceInstance : SPServiceInstance
{
	public override string DisplayName => SPResource.GetString("RequestManagementServiceInstanceDisplayName");

	public override string TypeName => SPResource.GetString("RequestManagementServiceInstanceTypeName");

	public override string Description => SPResource.GetString("RequestManagementServiceInstanceDescription");

	public SPRequestManagementServiceInstance()
	{
	}

	public SPRequestManagementServiceInstance(string name, SPServer server, SPService parent)
		: base(name, server, parent)
	{
	}

	public override void Provision()
	{
		ULS.SendTraceTag(1120158u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Medium, "Request Management Service Instance is being provisioned");
		try
		{
			if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				SPProvisioningAssistant.ConfigureRequestManagementRegistryValues();
			}
			else
			{
				SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
				administrationOperation.DoConfigureRequestManagementRegistrySettings();
			}
		}
		catch
		{
			ULS.SendTraceTag(2397282u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.High, "Failed to set Request Management service instance registry settings");
		}
		base.Provision();
	}

	public override void Unprovision()
	{
		ULS.SendTraceTag(1120159u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Medium, "Request Management Service Instance is being unprovisioned");
		try
		{
			if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				SPProvisioningAssistant.UnconfigureRequestManagementRegistryValues();
			}
			else
			{
				SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
				administrationOperation.DoDisableRequestManagementRegistrySettings();
			}
		}
		catch
		{
			ULS.SendTraceTag(2397283u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.High, "Failed to remove Request Management service instance registry settings");
		}
		base.Unprovision();
	}

	public override bool ShouldProvision(SPServerRole serverRole)
	{
		if (SPServerRole.Application != serverRole && SPServerRole.SingleServerFarm != serverRole)
		{
			return SPServerRole.WebFrontEnd == serverRole;
		}
		return true;
	}
}
